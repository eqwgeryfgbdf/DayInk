using System.Threading;
using Microsoft.Win32;
namespace SeasonWisp;

static class Program
{
    const string Signal=@"Local\SeasonWisp.";
    [STAThread] public static int Main(string[] args){
        if(args.Contains("--quit")){
            if(args.Contains("--uninstall")){
                using var run=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true);
                if(run?.GetValue("SeasonWisp") is string value&&value==$"\"{Environment.ProcessPath}\" --tray")
                    run.DeleteValue("SeasonWisp",false);
            }
            if(EventWaitHandle.TryOpenExisting(Signal+"quit",out var ev)){
                ev.Set();ev.Dispose();
                for(int i=0;i<50&&Mutex.TryOpenExisting(Signal+"running",out var other);i++){other.Dispose();Thread.Sleep(100);}
            }
            return 0;
        }
        if(args.Contains("--ui")||args.Contains("--sweep")||args.Contains("--matrix")||args.Contains("--test")||args.Contains("--bench")||args.Contains("--render-test")||args.Contains("--proof"))return Tests.Run(args);
        using var single=new Mutex(true,Signal+"running",out bool first);
        if(!first){
            if(EventWaitHandle.TryOpenExisting(Signal+"show",out var ev)){ev.Set();ev.Dispose();}
            return 0;
        }
        
        using var open=new EventWaitHandle(false,EventResetMode.AutoReset,Signal+"show");
        using var quit=new EventWaitHandle(false,EventResetMode.AutoReset,Signal+"quit");
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        try{
            using var store=Store.OpenProfile(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
            using var engine=new Engine(store);
            app.DispatcherUnhandledException+=(_,e)=>{
                store.Log("ui."+e.Exception.GetType().Name);
                engine.Stop();e.Handled=true;
                MessageBox.Show(T("已安全停用桌布。請從設定匯出診斷紀錄。"),T("時景"));
            };
            var a=ThreadPool.RegisterWaitForSingleObject(open,(_,_)=>app.Dispatcher.BeginInvoke(engine.Open),null,-1,false);
            var b=ThreadPool.RegisterWaitForSingleObject(quit,(_,_)=>app.Dispatcher.BeginInvoke(app.Shutdown),null,-1,true);
            if(!args.Contains("--tray")||store.S.First)engine.Open();
            int result=app.Run();a.Unregister(null);b.Unregister(null);return result;
        }catch(Exception e){
            MessageBox.Show(T("無法啟動時景。請確認本機資料目錄可寫入。")+"\n"+e.GetType().Name,"SeasonWisp");return 1;
        }
    }
}

sealed class Engine:IDisposable
{
    public readonly Store Data;
    public Settings S=>Data.S;
    public Library Lib=>Data.Lib;
    readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromSeconds(1)};
    readonly Forms.NotifyIcon? tray;
    readonly Desktop.Power power;
    readonly Func<DateTime> now;
    readonly bool simulate;
    public DateTime Today=>now().Date;
    public Scene Current=>Lib.Pick(Almanac.Get(Today,S),S);
    string status="未啟用";
    public string Status=>T(status);
    public bool Manual{get;private set;}
    public string? Active{get;private set;}
    public bool Blocked=>tries>=3;
    internal DateTime DisplayedDate{get;private set;}
    public string PlaybackAction=>T(S.Still?"恢復動態":Manual?"繼續播放":"暫停");
    Desktop? host;
    int tries;
    DateTime retry,stable,last;
    Shell? main;
    public event Action? Changed;
    public bool Eco=>power.Sleeping||S.Battery&&Forms.SystemInformation.PowerStatus.PowerLineStatus==Forms.PowerLineStatus.Offline||S.Fullscreen&&Desktop.Fullscreen();
    public Engine(Store store,Func<DateTime>? clock=null){
        Data=store;Locale.Use(S.Language);now=clock??(()=>DateTime.Now);simulate=clock!=null;
        power=new(refresh=>{if(refresh)Detach();Update();});
        if(simulate)return;
        if(S.Startup&&Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run","SeasonWisp",null)==null){
            // An MSI upgrade removes the previous Run entry before the new app starts.
            if(store.Migrated)Startup(true);
            else{S.Startup=false;store.Save();}
        }
        int failures=0;
        if(File.Exists(store.Marker)){
            int.TryParse(File.ReadAllText(store.Marker),out failures);
            store.Log("recovery.unclean");
            if(failures>=2){S.Enabled=false;store.Save();failures=0;}
        }
        File.WriteAllText(store.Marker,(failures+1).ToString());
        tray=new Forms.NotifyIcon{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!),Visible=true,Text=TrayTitle};
        var menu=new Forms.ContextMenuStrip();
        var launch=menu.Items.Add("開啟時景",null,(_,_)=>Open());
        var today=menu.Items.Add("今日主題",null,(_,_)=>{Open();main?.Go(0);});
        var pause=menu.Items.Add("暫停",null,(_,_)=>Toggle());
        var still=menu.Items.Add("切換至靜止",null,(_,_)=>SetRate(0));
        var next=menu.Items.Add("下一張適用桌布",null,(_,_)=>Next());
        var stop=menu.Items.Add("停用桌布",null,(_,_)=>{if(S.Enabled)Stop();else Apply(S.Fixed,false,S.FixedVariant);});
        menu.Items.Add(new Forms.ToolStripSeparator());
        var exit=menu.Items.Add("結束時景",null,(_,_)=>Application.Current.Shutdown());
        menu.Opening+=(_,_)=>{
            launch.Text=T("開啟時景");exit.Text=T("結束時景");
            still.Text=T("切換至靜止");next.Text=T("下一張適用桌布");
            today.Text=T("今日")+" · "+Current.DisplayName;
            pause.Enabled=next.Enabled=S.Enabled;
            pause.Text=PlaybackAction;still.Visible=!S.Still;still.Enabled=S.Enabled;
            stop.Text=T(S.Enabled?"停用桌布":"啟用桌布");
        };
        tray.ContextMenuStrip=menu;
        tray.DoubleClick+=(_,_)=>Open();
        timer.Tick+=(_,_)=>Update();
        timer.Start();Update();
    }
    internal static string TrayTitle=>Locale.English?"SeasonWisp":T("時景")+" SeasonWisp";
    public void ChangeLanguage(string code){
        Locale.Use(code);
        S.Language=Locale.Codes[Locale.Index];
        if(tray!=null)tray.Text=TrayTitle;
        Refresh();
    }
    public void Open(){
        if(main==null){
            main=new Shell(this);main.Closed+=(_,_)=>main=null;
            main.Show();
        }
        if(main.WindowState==WindowState.Minimized)main.WindowState=WindowState.Normal;
        main.Activate();
    }
    public void Startup(bool enabled){
        if(!simulate){
            using var key=Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
            if(enabled)key.SetValue("SeasonWisp",$"\"{Environment.ProcessPath}\" --tray");
            else key.DeleteValue("SeasonWisp",false);
        }
        S.Startup=enabled;Data.Save();
    }
    public void Apply(string id,bool temporary=false,int variant=0){
        S.FixedVariant=variant;
        S.First=false;S.Enabled=true;
        S.Fixed=temporary?"":id;S.Temporary=temporary?id:"";S.Until=temporary?Today:default;
        Manual=false;Lib.Failed.Clear();Refresh();
    }
    public void Next(){
        var options=Lib.All.Where(x=>x.Exists&&!Lib.Failed.Contains(x.Id)).ToList();
        var item=options[(options.FindIndex(x=>x.Id==Current.Id)+1)%options.Count];
        Apply(item.Id,S.Fixed=="");
    }
    internal void HideForBenchmark()=>host?.HideForBenchmark();
    public void SetRate(int rate){
        bool changed=S.Rate!=rate;
        S.ChooseRate(rate);
        Manual=false;
        if(changed)Refresh();else Update();
        if(changed)Changed?.Invoke();
    }
    public void Toggle(){
        if(!S.Enabled)return;
        if(S.Still){SetRate(S.Economy?8:S.Fps);return;}
        Manual=!Manual;Update();
    }
    public void Stop(){
        Manual=false;S.Enabled=false;tries=0;Detach();Data.Save();Update();
    }
    public void Refresh(){tries=0;retry=default;Data.Save();Detach();Update();}
    void Detach(){host?.Dispose();host=null;Active=null;}
    void Reject(Scene scene){
        Lib.Failed.Add(scene.Id);Data.Log("media.failed."+scene.Kind);
        if(Active==scene.Id){Active=null;Update();}
    }
    public void Update()=>Update(power.Sleeping);
    internal void Update(bool sleeping){
        var before=(Active,Status,last);
        last=Today;
        if(S.Temporary!=""&&S.Until!=last){S.Temporary="";Data.Save();}
        if(!S.Enabled)status="未啟用";
        else{
            bool auto=Eco;
            if(host!=null&&!host.Valid){Data.Log("shell.lost");Detach();tries++;}
            if(!Blocked&&!sleeping&&DateTime.UtcNow>=retry){
                try{
                    if(!simulate&&host==null){
                        host=new Desktop();stable=DateTime.UtcNow;Data.Log("shell."+host.Layout);
                    }
                    for(int i=0;i<Lib.All.Count;i++){
                        var item=Current;
                        if(Active==item.Id && (DisplayedDate==last || item.Variant==0))break;
                        if(simulate){Active=item.Id;DisplayedDate=last;break;}
                        SceneView next;
                        try{next=new(item,S,false,()=>Reject(item));}
                        catch when(item!=Lib.Safe){Lib.Failed.Add(item.Id);Data.Log("media.invalid");continue;}
                        try{host!.Display(next);}catch{next.Dispose();throw;}
                        Active=item.Id;DisplayedDate=last;break;
                    }
                    if((DateTime.UtcNow-stable).TotalSeconds>60)tries=0;
                }catch(Exception e){
                    Detach();tries++;retry=DateTime.UtcNow.AddSeconds(3);Data.Log("shell.error."+e.GetType().Name);
                }
            }
            host?.Pause(auto||S.Still||Manual);
            status=Blocked?"掛載失敗 · 保留原桌布":Active==null?"等待桌面":S.Still?"靜止模式":Manual?"已暫停":auto?"自動暫停":Current.Kind=="靜態"?"靜態顯示":"播放中";
        }
        if(before!=(Active,Status,last))Changed?.Invoke();
    }
    public void Dispose(){
        timer.Stop();Detach();power.Dispose();
        if(tray!=null){tray.Visible=false;tray.ContextMenuStrip?.Dispose();tray.Dispose();File.Delete(Data.Marker);}
    }
}

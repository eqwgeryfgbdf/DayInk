using System.Text;
namespace SeasonWisp;
sealed class Desktop:IDisposable
{
    [StructLayout(LayoutKind.Sequential)]struct Box{public int Left,Top,Right,Bottom;}
    [StructLayout(LayoutKind.Sequential)]struct XY{public int X,Y;}
    delegate bool Each(nint window,nint data);
    [DllImport("user32",CharSet=CharSet.Unicode)]static extern nint FindWindow(string type,string? title);
    [DllImport("user32",CharSet=CharSet.Unicode)]static extern nint FindWindowEx(nint parent,nint after,string type,string? title);
    [DllImport("user32")]static extern bool EnumWindows(Each callback,nint data);
    [DllImport("user32")]static extern nint SendMessageTimeout(nint h,uint msg,nint wp,nint lp,uint flags,uint timeout,out nint result);
    [DllImport("user32")]static extern bool SetWindowPos(nint h,nint after,int x,int y,int w,int ht,int flags);
    [DllImport("user32",SetLastError=true)]static extern bool SetLayeredWindowAttributes(nint h,uint key,byte alpha,uint flags);
    [DllImport("user32")]static extern nint GetWindowLongPtrW(nint h,int index);
    [DllImport("user32",CharSet=CharSet.Unicode,SetLastError=true)]static extern nint CreateWindowEx(int ex,string cls,string title,int style,int x,int y,int w,int height,nint parent,nint menu,nint instance,nint param);
    [DllImport("user32")]static extern bool DestroyWindow(nint h);
    [DllImport("user32")]static extern bool ScreenToClient(nint h,ref XY p);
    [DllImport("user32")]static extern bool GetWindowRect(nint h,out Box box);
    [DllImport("user32")]static extern bool IsWindow(nint h);
    [DllImport("user32")]static extern nint GetParent(nint h);
    [DllImport("user32")]static extern nint GetWindow(nint h,uint cmd);
    [DllImport("user32")]static extern nint GetForegroundWindow();
    [DllImport("user32")]static extern uint GetWindowThreadProcessId(nint h,out uint id);
    [DllImport("user32",CharSet=CharSet.Unicode)]static extern int GetClassName(nint h,StringBuilder value,int length);
    [DllImport("user32")]static extern int GetSystemMetrics(int index);
    [DllImport("user32")]static extern nint RegisterPowerSettingNotification(nint window,ref Guid setting,int flags);
    [DllImport("user32")]static extern bool UnregisterPowerSettingNotification(nint h);
    public static bool Fullscreen(){
        nint fg=GetForegroundWindow();
        if(fg==0||!GetWindowRect(fg,out var r))return false;
        GetWindowThreadProcessId(fg,out uint id);
        if(id==Environment.ProcessId)return false;
        var name=new StringBuilder(100);GetClassName(fg,name,100);
        if(name.ToString() is "WorkerW" or "Progman" or "Shell_TrayWnd" or "Shell_SecondaryTrayWnd")return false;
        return r.Left<=0&&r.Top<=0&&r.Right>=GetSystemMetrics(0)&&r.Bottom>=GetSystemMetrics(1);
    }
    readonly HwndSource shell;
    readonly nint parent,icons,worker,container;
    readonly bool raised;
    SceneView? view;
    bool disposed;
    public string Layout=>raised?"Progman / Raised":"WorkerW";
    public bool Valid=>!disposed&&!shell.IsDisposed&&IsWindow(shell.Handle)&&GetParent(shell.Handle)==container&&GetParent(container)==parent&&IsWindow(icons)&&IsWindow(worker)
        &&(!raised||Behind(icons,container)&&Behind(container,worker));
    static bool Behind(nint first,nint second){
        for(int i=0;i<100&&first!=0;i++){
            first=GetWindow(first,2);if(first==second)return true;
        }
        return false;
    }
    public Desktop(){
        nint prog=FindWindow("Progman",null);
        if(prog==0)throw new InvalidOperationException("找不到桌面");
        SendMessageTimeout(prog,0x52c,0xd,1,2,1000,out _);
        var def=FindWindowEx(prog,0,"SHELLDLL_DefView",null);
        nint layer=FindWindowEx(prog,0,"WorkerW",null);
        raised=def!=0&&layer!=0&&(GetWindowLongPtrW(prog,-20)&0x200000)!=0;
        if(!raised){
            layer=0;
            EnumWindows((h,_)=>{
                var candidate=FindWindowEx(h,0,"SHELLDLL_DefView",null);
                if(candidate==0)return true;
                var w=FindWindowEx(0,h,"WorkerW",null);
                if(w==0)return true;
                def=candidate;layer=w;return false;
            },0);
        }
        if(layer==0||def==0)throw new InvalidOperationException("不支援的桌面結構");
        GetWindowThreadProcessId(prog,out var owner);GetWindowThreadProcessId(layer,out var other);
        if(owner==0||owner!=other)throw new InvalidOperationException($"shell owner {owner}/{other}, raised={raised}");
        worker=layer;icons=def;
        parent=raised?prog:layer;
        var pos=new XY();
        if(!ScreenToClient(parent,ref pos))throw new InvalidOperationException("coordinates");
        int w=GetSystemMetrics(0),height=GetSystemMetrics(1);
        container=CreateWindowEx(raised?0x080800a0:0x080000a0,"Static","SeasonWisp",0x4e000000,pos.X,pos.Y,w,height,parent,0,0,0);
        if(container==0)throw new InvalidOperationException($"container {Marshal.GetLastWin32Error()}");
        try{
            var h=container;
            if(raised&&!SetLayeredWindowAttributes(h,0,255,2))throw new InvalidOperationException($"layer {Marshal.GetLastWin32Error()}");
            shell=new HwndSource(new HwndSourceParameters("SeasonWisp.Desktop",w,height){
                ParentWindow=h,WindowStyle=0x5c000000,ExtendedWindowStyle=0x080000a0,PositionX=0,PositionY=0
            });
            shell.AddHook(HitTest);
            if(!SetWindowPos(h,raised?icons:0,pos.X,pos.Y,w,height,0x10)||!Valid)throw new InvalidOperationException($"Z order raised={raised},parent={GetParent(h)==parent},def={Behind(icons,h)},worker={Behind(h,worker)}");
        }catch{Dispose();throw;}
    }
    static nint HitTest(nint h,int msg,nint wp,nint lp,ref bool handled){
        if(msg==0x84){handled=true;return -1;}return 0;
    }
    public void Display(SceneView next){
        if(!Valid)throw new InvalidOperationException();
        shell.RootVisual=next;
        view?.Dispose();view=next;
        if(!SetWindowPos(container,raised?icons:0,0,0,0,0,0x53)||!Valid)throw new InvalidOperationException();
    }
    public void Pause(bool value)=>view?.Pause(value);
    internal void HideForBenchmark()=>SetWindowPos(container,0,0,0,0,0,0x97);
    public void Dispose(){
        disposed=true;view?.Dispose();
        if(shell!=null&&!shell.IsDisposed)shell.Dispose();
        if(IsWindow(container))DestroyWindow(container);
    }
    public sealed class Power:IDisposable
    {
        readonly HwndSource sink=new(new HwndSourceParameters("SeasonWisp.Events",0,0){WindowStyle=0,ExtendedWindowStyle=128});
        readonly nint notification;
        readonly Action<bool> changed;
        bool asleep,off;
        public bool Sleeping=>asleep||off;
        public Power(Action<bool> callback){
            changed=callback;
            Guid display=new("6FE69556-704A-47A0-8F24-C28D936FDA47");
            sink.AddHook(Hook);
            notification=RegisterPowerSettingNotification(sink.Handle,ref display,0);
        }
        nint Hook(nint h,int msg,nint wp,nint lp,ref bool handled){
            bool rebuild=false;
            switch(msg){
                case 0x218:
                    if(wp==4)asleep=true;
                    if(wp==7||wp==18){asleep=off=false;rebuild=true;}
                    if(wp==0x8013&&lp!=0&&Marshal.ReadInt32(lp,16)==4)off=Marshal.ReadInt32(lp,20)==0;
                    break;
                case 0x7e:rebuild=true;break;
                case 0x1e:case 0x1a:TimeZoneInfo.ClearCachedData();break;
                default:return 0;
            }
            bool refresh=rebuild;
            sink.Dispatcher.BeginInvoke(()=>changed(refresh));return 0;
        }
        public void Dispose(){if(notification!=0)UnregisterPowerSettingNotification(notification);sink.Dispose();}
    }
}

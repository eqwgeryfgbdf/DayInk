using Microsoft.Win32;
using System.Windows.Controls.Primitives;
namespace ChronoWall;
sealed partial class Shell
{
    ComboBox StyleChoice(Action? reselect=null)=>Combo(["水彩插畫","幾何插畫"],S.Watercolor?"水彩插畫":"幾何插畫",choice=>{
        S.Watercolor=choice=="水彩插畫";
        app.Refresh();
        reselect?.Invoke();
    });
    void Gallery(){
        Heading("桌布庫","選擇作品先預覽，再決定是否套用到桌面。",Btn("＋  匯入素材",Import,true));
        var grid=new UniformGrid{Columns=3};
        var input=new TextBox{Text=search,ToolTip="搜尋名稱、作者或標籤",MinWidth=150};
        System.Windows.Automation.AutomationProperties.SetName(input,"搜尋桌布");
        void Populate(){
            Release();grid.Children.Clear();
            var matches=Lib.All.Where(x=>filter switch{"收藏"=>Lib.Favorites.Contains(x.Id),"已匯入"=>x.Local,"節日" or "節氣"=>!x.Local&&x.Tags?.Contains(filter)==true,"全部"=>true,_=>x.Kind==filter})
                .Where(x=>(x.Name+x.Author+string.Join(' ',x.Tags??[])).Contains(search,StringComparison.OrdinalIgnoreCase)).ToList();
            if(matches.Count==0){grid.Children.Add(Txt("找不到符合條件的桌布。",14,"Dim"));return;}
            foreach(var item in matches){
                bool starred=Lib.Favorites.Contains(item.Id);
                var star=Btn(starred?"★":"☆",()=>{app.Data.Star(item);Populate();});
                star.Foreground=B("Accent");star.FontSize=20;star.Padding=new(8,2,8,2);star.ToolTip=starred?"移除收藏":"加入收藏";star.Margin=new(0);
                var art=Btn(item.Name,()=>Detail(item));
                art.Content=Art(item,132,true);art.Padding=new(0);art.HorizontalContentAlignment=HorizontalAlignment.Stretch;
                art.Margin=new(0);art.ToolTip=item.Name+" · 預覽";
                var info=Btn(item.Name,()=>Detail(item));info.Margin=new(0);info.Padding=new(1,2,1,2);info.Background=Brushes.Transparent;
                info.Content=Stack(Themed(item.Name,16,item),Gap(3),Txt(item.Kind+"  ·  "+(item.Local?"已匯入":"內建"),12,"Dim"));
                info.HorizontalContentAlignment=HorizontalAlignment.Left;
                var card=Card(Stack(art,Gap(8),Pair(info,star)),10);card.Margin=new(0,0,12,13);
                grid.Children.Add(card);
            }
        }
        input.TextChanged+=(_,_)=>{search=input.Text.Trim();Populate();};
        var combo=Combo(["全部","節日","節氣","動畫","影片","靜態","收藏","已匯入"],filter,s=>{filter=s;Populate();});
        Add(Txt("搜尋名稱、作者或標籤",13,"Dim"),Gap(5),Pair(input,combo),Gap(17),grid);
        Populate();
    }
    void Detail(Scene item){
        Release();body.Children.Clear();
        Heading(item.Name,item.Kind+"    ·    "+item.Author+"    ·    "+item.License,Btn("返回桌布庫",()=>Go(1)));
        if(Design.Find(item.Id)!=null)Add(Pair(Txt("內建桌布畫風 · 選擇後同步套用至所有內建插畫",13,"Dim"),StyleChoice(()=>Detail(item))),Gap(10));
        Add(Art(item,Math.Clamp(Height*.53,245,475)),Gap(18));
        var buttons=Row(Btn("套用並固定",()=>{app.Apply(item.Id);Go(0);},true),
            Btn("僅套用到今天",()=>{app.Apply(item.Id,true);Go(0);}),
            Btn(Lib.Favorites.Contains(item.Id)?"★  已收藏":"☆  收藏",()=>{app.Data.Star(item);Detail(item);}));
        if(item.Local&&item.Tags is {Length:>0})buttons.Children.Add(Btn(S.Scheduled.Contains(item.Id)?"取消節日排程":"套用至對應節日",()=>{
            if(!S.Scheduled.Add(item.Id))S.Scheduled.Remove(item.Id);
            app.Data.Save();app.Update();Detail(item);
        }));
        if(item.Local)buttons.Children.Add(Btn("刪除",()=>{
            if(MessageBox.Show(this,"從桌布庫刪除此副本？原始檔案會保留。","刪除桌布",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            Release();
            if(app.Active==item.Id)app.Stop();
            if(S.Fixed==item.Id)S.Fixed="";if(S.Temporary==item.Id)S.Temporary="";
            S.Scheduled.Remove(item.Id);app.Data.Delete(item);app.Data.Save();Go(1);
        }));
        Add(buttons,Gap(),Txt("來源   "+item.Source,13,"Dim"),Gap(6),Txt("固定模式會保留這張桌布。僅套用到今天會在午夜恢復智慧模式。",13,"Dim"));
    }
    void Import(){
        var dlg=new OpenFileDialog{Title="匯入本機桌布",Filter="支援的素材|*.png;*.jpg;*.jpeg;*.webp;*.mp4;*.chronowall"};
        if(dlg.ShowDialog(this)!=true)return;
        try{var x=MediaFiles.Import(app.Data,dlg.FileName);Detail(x);}
        catch(Exception e){
            app.Data.Log("import."+e.GetType().Name);
            MessageBox.Show(this,"無法匯入，請確認檔案未損壞且不超過 512 MB。\n支援 PNG、JPEG、WebP、H.264 MP4 和第 1 版場景套件。","時景");
        }
    }
    void Calendar(){
        var d=Almanac.Get(selected,S);var item=Lib.Pick(d,S,true);
        void Pick(DateTime value){selected=value.Date;Go(2);}
        var first=new DateTime(selected.Year,selected.Month,1);
        var pick=new DatePicker{SelectedDate=selected,VerticalAlignment=VerticalAlignment.Center,Width=140,Margin=new(0,0,8,0)};
        pick.SelectedDateChanged+=(_,_)=>{if(pick.SelectedDate is DateTime value)Pick(value);};
        Heading("行事曆","預覽當日的智慧主題。節日標示不代表放假或補假。",Row(pick,Btn("今天",()=>Pick(app.Today))));
        var month=new UniformGrid{Columns=7};
        foreach(char c in "日一二三四五六"){
            var t=Txt(c.ToString(),13,"Dim",true);t.HorizontalAlignment=HorizontalAlignment.Center;t.Margin=new(0,4,0,7);
            month.Children.Add(t);
        }
        for(int i=0;i<(int)first.DayOfWeek;i++)month.Children.Add(Gap());
        for(int i=1;i<=DateTime.DaysInMonth(selected.Year,selected.Month);i++){
            var date=first.AddDays(i-1);
            var info=Almanac.Get(date,S);
            var b=Btn(date.Day.ToString(),()=>Pick(date));b.Margin=new(2);b.Padding=new(1,6,1,6);
            bool active=selected==date;
            b.Background=active?B("Solid"):date==app.Today?B("Tint"):Brushes.Transparent;
            var num=Txt(i.ToString(),16,"Ink",active);num.TextAlignment=TextAlignment.Center;
            var note=Txt(info.Events.FirstOrDefault()?.Name??Daily.Title(date),11,info.Events.Count==0?"Dim":"Accent");
            note.TextWrapping=TextWrapping.NoWrap;note.TextTrimming=TextTrimming.CharacterEllipsis;note.TextAlignment=TextAlignment.Center;
            if(active)num.Foreground=note.Foreground=Brushes.White;
            b.HorizontalContentAlignment=HorizontalAlignment.Stretch;
            b.Content=Stack(num,Gap(4),note);b.ToolTip=info.Summary+"\n"+Daily.Title(date);month.Children.Add(b);
        }
        var back=Btn("‹",()=>Pick(first.AddMonths(-1)));var forward=Btn("›",()=>Pick(first.AddMonths(1)));
        back.IsEnabled=first>DateTime.MinValue;forward.IsEnabled=first.Year<9999||first.Month<12;
        var panel=Card(Stack(Pair(Txt(selected.ToString("yyyy 年 M 月"),20,"Ink",true),Row(back,forward)),Gap(),month),14);
        var infoStack=Stack(Art(item,165),Gap(14),Txt($"{selected:M/d}    {d.Lunar}",15,"Ink",true),Gap(6));
        if(d.Events.Count==0)infoStack.Children.Add(Txt(d.Summary,13,"Dim"));
        foreach(var ev in d.Events)infoStack.Children.Add(Themed(ev.Name+"  ·  "+ev.Category,16,item,"Accent"));
        infoStack.Children.Add(Gap(10));infoStack.Children.Add(Txt("智慧主題   "+item.Name,14,"Ink",true));infoStack.Children.Add(Gap());
        infoStack.Children.Add(Btn("套用並固定此場景",()=>{app.Apply(item.Id,false,item.Variant);Go(0);}));
        var details=Card(infoStack,14);details.Width=252;details.Margin=new(14,0,0,14);
        Add(Pair(panel,details),DailyCard(d));
    }
    void Performance(){
        Heading("效能","靜止模式每天自動換景。暫停會暫時停在目前畫面。");
        var pause=Btn(app.PlaybackAction,app.Toggle,true);pause.IsEnabled=S.Enabled;
        Add(Card(Pair(Stack(Txt(app.Status,21,"Accent",true),Gap(7),Txt($"WPF 硬體加速等級 {RenderCapability.Tier>>16}   ·   主螢幕",13,"Dim")),pause)),
        Card(Pair(Stack(Txt("播放模式",16,"Ink",true),Gap(6),Txt("靜止保留完整構圖。動態依所選級別增加細節，影片依來源播放。",13,"Dim")),
            Combo(["靜止","節能 8 FPS","均衡 15 FPS","細緻 30 FPS"],
                S.Rate switch{0=>"靜止",8=>"節能 8 FPS",15=>"均衡 15 FPS",_=>"細緻 30 FPS"},
                value=>app.SetRate(value switch{"靜止"=>0,"節能 8 FPS"=>8,"均衡 15 FPS"=>15,_=>30})))),
        Card(Stack(Txt("自動暫停",16,"Ink",true),Gap(9),
            Check("使用全螢幕應用程式時暫停",S.Fullscreen,v=>{S.Fullscreen=v;app.Update();}),
            Check("使用電池供電時暫停",S.Battery,v=>{S.Battery=v;app.Update();}),
            Gap(9),Txt("螢幕關閉或睡眠時會自動暫停，喚醒後重新檢查桌面。",13,"Dim"))));
    }
    void Options(){
        Heading("設定","偏好設定只會保存在這台電腦。");
        Add(Card(Stack(Pair(Txt("介面外觀",16,"Ink",true),Combo(["系統","淺色","深色"],S.Theme,v=>{S.Theme=v;app.Data.Save();Go(4);})),
            Gap(6),Txt("繁體中文   ·   台灣   ·   本機時區",14,"Dim"),Gap(8),
            Check("登入 Windows 時在系統匣啟動",S.Startup,app.Startup),
            Txt("關閉視窗後可從系統匣開啟、暫停或結束時景。",13,"Dim"))),
        Card(Stack(Pair(Txt("內建桌布畫風",16,"Ink",true),StyleChoice()),Gap(6),
            Txt("水彩插畫搭配分層動效，題字依主題選用文楷、宋體或黑體。兩種畫風都能切換靜止模式。",13,"Dim"))),
        Card(Stack(Txt("文化與日期",16,"Ink",true),Gap(7),
            Row(Check("台灣節慶",S.Taiwan,v=>{S.Taiwan=v;app.Update();}),Check("國際日",S.International,v=>{S.International=v;app.Update();}),Check("二十四節氣",S.Terms,v=>{S.Terms=v;app.Update();})),
            Check("顯示內建桌布題字，智慧模式加上日期與短句",S.Caption,v=>{S.Caption=v;app.Refresh();}),
            Txt($"2026–2035 年曆表取自香港天文台。另收錄 {Daily.World.Count} 個聯合國國際日及 366 則原創時景日題。",13,"Dim"))),
        Card(Stack(Pair(Txt("桌布縮放",16,"Ink",true),Combo(["填滿","符合","延展"],S.Fit,v=>{S.Fit=v;app.Refresh();})),Gap(),
            Txt("素材無法讀取時會改用季節或靜態場景。桌面掛載失敗時保留 Windows 原桌布。",13,"Dim"))),
        Card(Stack(Txt("本機診斷",16,"Ink",true),Gap(8),Row(Btn("匯出紀錄",Export),Btn("恢復預設值",()=>{
            if(MessageBox.Show(this,"停用桌布並重設偏好？已匯入的素材與收藏會保留。","時景",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            app.Stop();app.Startup(false);app.Data.S=new();app.Data.Save();Go(0);
        }),Btn("結束時景",()=>Application.Current.Shutdown())))));
    }
    void Export(){
        var save=new SaveFileDialog{Filter="文字紀錄|*.txt",FileName="ChronoWall-log.txt"};
        if(save.ShowDialog(this)==true){
            app.Data.Log($"report.OS={Environment.OSVersion.Version}.tier={RenderCapability.Tier>>16}.fps={S.Rate}");
            File.Copy(app.Data.LogPath,save.FileName,true);
        }
    }
}

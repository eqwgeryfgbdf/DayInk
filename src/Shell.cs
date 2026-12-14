using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Microsoft.Win32;
namespace ChronoWall;

sealed partial class Shell:Window
{
    readonly Engine app;
    Settings S=>app.S;
    Library Lib=>app.Lib;
    readonly Grid root=new();
    StackPanel body=new();
    readonly List<SceneView> views=new();
    readonly DispatcherTimer poll=new(){Interval=TimeSpan.FromSeconds(1)};
    SceneView? preview;
    TextBlock status=new();
    Border indicator=new();
    ScrollViewer scroll=new();
    Action? adapt;
    double galleryOffset;
    bool updating,enlarged;
    BitmapSource? landscape;
    BitmapSource? logo;
    int page;
    DateTime selected;
    string search="",filter="全部";
    bool dark;
    int shownRate;
    static readonly CultureInfo Tw=CultureInfo.GetCultureInfo("zh-TW");
    static Brush ColorOf(string hex)=>(Brush)new BrushConverter().ConvertFromString("#"+hex)!;
    Brush B(string key)=>(Brush)Resources[key];
    string TitleAt(int index)=>(string)FindResource("Page"+index);
    public Shell(Engine engine){
        app=engine;selected=app.Today;
        Title="時景  ·  ChronoWall";
        FontFamily=new FontFamily("Microsoft JhengHei UI");FontSize=14;
        Width=Math.Min(1200,SystemParameters.WorkArea.Width);Height=Math.Min(850,SystemParameters.WorkArea.Height);
        MinWidth=880;MinHeight=580;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        UseLayoutRounding=true;
        foreach(var file in new[]{"Styles","zh-TW"})
            Resources.MergedDictionaries.Add(new ResourceDictionary{Source=new Uri($"/ChronoWall;component/{file}.xaml",UriKind.Relative)});
        Content=root;
        SizeChanged+=(_,_)=>ResizeContent();
        PreviewKeyDown+=(_,e)=>{
            if(e.KeyboardDevice.Modifiers==ModifierKeys.Control&&e.Key>=Key.D1&&e.Key<=Key.D5){
                e.Handled=true;Go(e.Key-Key.D1);
            }
        };
        app.Changed+=UpdateStatus;
        Closed+=(_,_)=>{Release();poll.Stop();app.Changed-=UpdateStatus;};
        poll.Tick+=(_,_)=>{
            if(page==0&&selected!=app.Today)Go(0);
            else if(S.Theme=="系統"&&dark!=SystemDark())Go(page);
            preview?.Pause(enlarged||app.Eco||S.Still||app.Manual||WindowState==WindowState.Minimized);
        };
        poll.Start();Go(0);
    }
    static bool SystemDark()=>Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1) is 0;
    void Palette(){
        dark=S.Theme=="深色"||S.Theme=="系統"&&SystemDark();
        void Set(string key,string light,string night)=>Resources[key]=ColorOf(dark?night:light);
        Set("Bg","F4F6F5","101A1B");Set("Card","FFFFFF","192627");
        Set("Soft","EDF2F0","263738");Set("Edge","DFE6E3","304142");
        Set("Ink","172F30","EDF6F2");Set("Dim","566D6C","A1B7B4");
        Set("Accent","076D61","86DFCA");Set("Tint","E0F3EB","203F3B");
        Set("Solid","087264","127D6C");Set("Track","A4B5B2","546B6C");
        Set("Hover","120B6758","17FFFFFF");Set("Outline","67AA9F","77C4B6");
        Set("Gold","9E5323","FFBF8C");Set("Cream","FBEEE0","473729");
        Set("Alert","AC4145","FF999F");Set("Side","123938","102E30");
        Set("SideText","D1E3DF","D1E3DF");Set("SideDim","A2C0BA","9BBAB4");
        Set("Selected","29554F","275049");Set("Jade","A6EBD1","A6EBD1");
        Set("White","FFFFFF","FFFFFF");
        Foreground=B("Ink");Background=B("Bg");root.Background=Background;
    }
    TextBlock Txt(string value,double size=14,string color="Ink",bool bold=false)=>new(){
        Text=value,FontSize=size,Foreground=B(color),FontWeight=bold?FontWeights.Bold:FontWeights.Normal,
        VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap};
    TextBlock Single(string value,double size=14,string color="Ink",bool bold=false){
        var t=Txt(value,size,color,bold);t.TextWrapping=TextWrapping.NoWrap;
        t.TextTrimming=TextTrimming.CharacterEllipsis;t.ToolTip=value;
        return t;
    }
    static StackPanel Stack(params UIElement[] children){
        var s=new StackPanel();foreach(var c in children)s.Children.Add(c);return s;
    }
    static StackPanel Line(params UIElement[] children){
        var s=Stack(children);s.Orientation=Orientation.Horizontal;s.VerticalAlignment=VerticalAlignment.Center;return s;
    }
    static WrapPanel Row(params UIElement[] children){
        var s=new WrapPanel{VerticalAlignment=VerticalAlignment.Center};foreach(var c in children)s.Children.Add(c);return s;
    }
    static Grid Columns(UIElement left,UIElement right,GridLength first,GridLength last,double gap=0){
        var g=new Grid();
        foreach(var w in new[]{first,new GridLength(gap),last})g.ColumnDefinitions.Add(new(){Width=w});
        g.Children.Add(left);Grid.SetColumn(right,2);g.Children.Add(right);return g;
    }
    static readonly GridLength Star=new(1,GridUnitType.Star);
    static Grid Pair(UIElement left,UIElement right,double gap=12)=>Columns(left,right,Star,GridLength.Auto,gap);
    static Grid Lead(UIElement icon,UIElement content,double gap=12)=>Columns(icon,content,GridLength.Auto,Star,gap);
    static Border Gap(double h=12)=>new(){Height=h};
    static Border Space(double w=10)=>new(){Width=w};
    Border Rule(double gap=12)=>new(){Height=1,Background=B("Edge"),Margin=new(0,gap,0,gap)};
    Border Card(UIElement child,int padding=20)=>new(){
        Background=B("Card"),BorderBrush=B("Edge"),BorderThickness=new(1),CornerRadius=new(17),
        Padding=new(padding),Margin=new(0,0,0,16),Child=child};
    static void NameFor(DependencyObject element,string name)=>System.Windows.Automation.AutomationProperties.SetName(element,name);
    TextBlock Glyph(string code,double size=18,string color="Dim"){
        var t=Txt(code,size,color);t.FontFamily=new("Segoe Fluent Icons, Segoe MDL2 Assets");
        t.TextWrapping=TextWrapping.NoWrap;t.HorizontalAlignment=HorizontalAlignment.Center;
        t.IsHitTestVisible=false;return t;
    }
    Border Pill(string label,string color="Accent",string bg="Tint")=>new(){
        CornerRadius=new(14),Background=B(bg),Padding=new(11,5,11,5),VerticalAlignment=VerticalAlignment.Center,
        Child=Txt(label,12,color,true)};
    Button Btn(string text,Action action,bool primary=false,string? glyph=null){
        var button=new Button{Content=text,VerticalAlignment=VerticalAlignment.Center,MinHeight=39};
        NameFor(button,text);
        if(primary){button.Foreground=Brushes.White;button.Background=B("Solid");button.FontWeight=FontWeights.Bold;}
        if(glyph!=null)button.Content=Line(Glyph(glyph,16,primary?"White":"Ink"),Space(8),Txt(text,14,primary?"White":"Ink",primary));
        button.Click+=(_,_)=>{try{action();}catch(Exception e){app.Data.Log("action."+e.GetType().Name);MessageBox.Show(this,"操作未完成，請檢查素材與檔案權限。","時景");}};
        return button;
    }
    Button Tool(string label,string glyph,Action action,string color="Dim",bool overlay=false){
        var b=Btn(label,action);b.Content=Glyph(glyph,17,overlay?"White":color);
        b.Width=b.Height=38;b.MinHeight=0;b.ToolTip=label;b.Padding=new(0);
        b.Background=overlay?ColorOf("A40E2629"):B("Card");
        b.BorderBrush=overlay?ColorOf("40FFFFFF"):B("Edge");return b;
    }
    CheckBox Check(string label,bool value,Action<bool> change,bool inline=true){
        var box=new CheckBox{Content=inline?label:null,IsChecked=value};
        NameFor(box,label);box.Click+=(_,_)=>{change(box.IsChecked==true);app.Data.Save();};return box;
    }
    Border Segments(string name,string[] values,string current,Action<string> pick){
        var group=new UniformGrid{Rows=1};
        var surface=new Border{Background=B("Soft"),CornerRadius=new(12),Padding=new(3),Child=group,VerticalAlignment=VerticalAlignment.Center};
        void Select(string value){
            foreach(Button b in group.Children){
                bool on=(string)b.Tag==value;
                b.Background=on?B("Card"):Brushes.Transparent;b.Foreground=B(on?"Accent":"Dim");
                b.BorderBrush=on?B("Edge"):Brushes.Transparent;b.FontWeight=on?FontWeights.Bold:FontWeights.Normal;
                NameFor(b,name+" "+b.Tag+(on?"，已選取":""));
            }
        }
        foreach(string value in values){
            var b=Btn(value,()=>{if(current==value)return;pick(value);current=value;Select(value);});
            b.Tag=value;b.Padding=new(13,7,13,7);b.MinHeight=32;b.FontSize=13;group.Children.Add(b);
        }
        Select(current);return surface;
    }
    void Release(){foreach(var v in views)v.Dispose();views.Clear();preview=null;}
    void ShowStatus(){
        status.Text=app.Status;
        indicator.Background=app.Blocked?ColorOf("FFAA88"):!S.Enabled?B("SideDim"):app.Manual?ColorOf("FFD199"):B("Jade");
    }
    void UpdateStatus(){
        ShowStatus();
        if(!IsLoaded||updating||!(page is 0 or 3||shownRate!=S.Rate))return;
        int target=page;updating=true;
        Dispatcher.BeginInvoke(()=>{updating=false;if(IsLoaded&&page==target)Go(page);});
    }
    void ResizeContent(){
        if(root.ColumnDefinitions.Count==0)return;
        bool compact=ActualWidth<1030;
        root.ColumnDefinitions[0].Width=new(compact?166:208);
        scroll.Padding=compact?new(20,22,20,18):new(34,28,34,18);
        adapt?.Invoke();
    }
    Grid Navigation(){
        var nav=new Grid{Background=B("Side"),ClipToBounds=true};
        var scene=SceneView.PaintingPath("term19");
        if(landscape==null&&File.Exists(scene)){
            try{landscape=MediaFiles.Load(scene,700);}catch(IOException){}catch(NotSupportedException){}
        }
        if(landscape!=null){
            var mask=new LinearGradientBrush{StartPoint=new(0,0),EndPoint=new(0,1)};
            mask.GradientStops.Add(new(Colors.Transparent,0));mask.GradientStops.Add(new(Colors.White,.56));
            mask.GradientStops.Add(new(Colors.Transparent,1));
            var bg=new Image{Source=landscape,Opacity=.47,OpacityMask=mask,VerticalAlignment=VerticalAlignment.Bottom,
                Stretch=Stretch.UniformToFill,Margin=new(0,0,0,42),IsHitTestVisible=false};
            bg.Height=275;nav.Children.Add(bg);
        }
        var side=new DockPanel{LastChildFill=false};nav.Children.Add(side);
        if(logo==null){
            using var ico=System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!)!;
            logo=Imaging.CreateBitmapSourceFromHIcon(ico.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());
        }
        var mark=new Image{Width=43,Height=43,Source=logo};
        var brand=Line(mark,Space(11),Stack(Txt("時景",22,"White",true),Gap(2),Txt("ChronoWall",12,"SideText")));
        brand.Margin=new(21,29,0,33);DockPanel.SetDock(brand,Dock.Top);side.Children.Add(brand);
        string[] glyphs=["\uE80F","\uE91B","\uE787","\uE9D9","\uE713"];
        for(int i=0;i<5;i++){
            if(i==3){
                var rule=new Border{Height=1,Background=ColorOf("26FFFFFF"),Margin=new(26,17,26,17)};
                DockPanel.SetDock(rule,Dock.Top);side.Children.Add(rule);
            }
            int n=i;bool active=i==page;
            var b=Btn(TitleAt(i),()=>Go(n));
            var edge=new Border{CornerRadius=new(3),Width=3,Height=19,Background=active?B("Jade"):Brushes.Transparent};
            b.Content=Line(edge,Space(14),Glyph(glyphs[i],19,active?"Jade":"SideText"),Space(15),Txt(TitleAt(i),15,active?"White":"SideText",active));
            b.HorizontalContentAlignment=HorizontalAlignment.Left;b.Margin=new(14,3,14,3);b.Padding=new(0);b.Height=47;
            b.Background=active?B("Selected"):Brushes.Transparent;b.ToolTip=TitleAt(i)+"   Ctrl+"+(i+1);
            DockPanel.SetDock(b,Dock.Top);side.Children.Add(b);
        }
        status=Txt("",12,"SideText");indicator=new(){CornerRadius=new(4),Width=7,Height=7};ShowStatus();
        var foot=Stack(Line(Glyph("\uE7F4",17,"SideText"),Space(9),Txt("主螢幕",14,"White",true)),
            Gap(9),Line(indicator,Space(9),status),Gap(18),Txt("ChronoWall   "+AppVersion,11,"SideDim"));
        foot.Margin=new(26,0,12,22);DockPanel.SetDock(foot,Dock.Bottom);side.Children.Add(foot);
        return nav;
    }
    static string AppVersion=>"v"+typeof(Shell).Assembly.GetName().Version!.ToString(3);
    public void Go(int index){
        Release();page=index;shownRate=S.Rate;Palette();adapt=null;
        root.Children.Clear();root.ColumnDefinitions.Clear();body=new(){MaxWidth=1420};
        root.ColumnDefinitions.Add(new());root.ColumnDefinitions.Add(new());
        root.Children.Add(Navigation());
        scroll=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
        Grid.SetColumn(scroll,1);root.Children.Add(scroll);
        ResizeContent();
        switch(page){case 0:Today();break;case 1:Gallery();break;case 2:Calendar();break;case 3:Performance();break;case 4:Options();break;}
        adapt?.Invoke();
    }
    void Add(params UIElement[] controls){foreach(var x in controls)body.Children.Add(x);}
    void Heading(string title,string description,UIElement? tail=null){
        Add(Pair(Stack(Txt(title,28,"Ink",true),Gap(6),Txt(description,14,"Dim")),tail??Gap()),Gap(21));
    }
    FrameworkElement Art(Scene scene,double height,bool thumb=false){
        var box=new Border{Height=height,CornerRadius=new(14),Background=B("Soft")};
        box.SizeChanged+=(_,_)=>box.Clip=new RectangleGeometry(new Rect(0,0,box.ActualWidth,box.ActualHeight),14,14);
        void Error(){box.Child=Txt("無法預覽這項素材，請檢查檔案或媒體解碼器。",14,"Dim");}
        try{
            var v=new SceneView(scene,S,thumb,Error,true);views.Add(v);box.Child=v;
            if(!thumb){preview=v;v.Pause(S.Still||app.Manual||app.Eco);}
        }catch{Error();}
        return box;
    }
    string Speed=>S.Rate switch{0=>"靜止",8=>"節能 8 FPS",15=>"均衡 15 FPS",_=>"細緻 30 FPS"};
    string ArtworkName(Scene item)=>Design.Find(item.Id)!=null?(S.Watercolor?"水彩插畫":"幾何插畫"):item.Kind;
    Button Heart(Scene scene,bool overlay,Action? changed=null){
        Button button=null!;
        void Sync(){
            var saved=Lib.Favorites.Contains(scene.Id);
            button.Content=Glyph(saved?"\uEB52":"\uEB51",18,saved?(overlay?"White":"Alert"):overlay?"White":"Dim");
            button.Background=overlay?saved?ColorOf("C34A5B"):ColorOf("A40E2629"):Brushes.Transparent;
            string label=saved?"移除收藏":"加入收藏";
            button.ToolTip=label;NameFor(button,label+" · "+scene.Name);
        }
        button=Tool("收藏","\uEB51",()=>{app.Data.Star(scene);Sync();changed?.Invoke();},overlay:overlay);
        if(!overlay)button.BorderBrush=Brushes.Transparent;
        Sync();return button;
    }
    internal Window PreviewWindow(Scene scene,SceneView full){
        var panel=new Grid{Background=Brushes.Black};panel.Children.Add(full);
        var dialog=new Window{Owner=this,Content=panel,Title=scene.Name,WindowStyle=WindowStyle.None,
            ResizeMode=ResizeMode.NoResize,WindowState=WindowState.Maximized,ShowInTaskbar=false,Resources=Resources};
        var close=Tool("關閉預覽 (Esc)","\uE711",dialog.Close,overlay:true);
        close.HorizontalAlignment=HorizontalAlignment.Right;close.VerticalAlignment=VerticalAlignment.Top;close.Margin=new(20);
        panel.Children.Add(close);dialog.PreviewKeyDown+=(_,e)=>{if(e.Key==Key.Escape)dialog.Close();};
        dialog.Deactivated+=(_,_)=>full.Pause(true);
        dialog.Activated+=(_,_)=>full.Pause(S.Still||app.Manual||app.Eco);
        return dialog;
    }
    void Enlarge(Scene scene){
        using var full=new SceneView(scene,S,preview:true);
        var dialog=PreviewWindow(scene,full);
        preview?.Pause(true);
        enlarged=true;
        try{dialog.ShowDialog();}finally{enlarged=false;preview?.Pause(S.Still||app.Manual||app.Eco);}
    }
    Grid ArtworkPanel(Scene item,double height,string? state=null){
        var hero=new Grid();hero.Children.Add(Art(item,height));
        if(state!=null){
            var dot=new Border{Width=7,Height=7,CornerRadius=new(4),Background=B("Jade")};
            var badge=new Border{HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Top,
                Margin=new(18),Padding=new(12,7,12,7),CornerRadius=new(18),Background=ColorOf("AE0E2629"),
                Child=Line(dot,Space(8),Txt(state,12,"White",true))};
            hero.Children.Add(badge);
        }
        var tools=Line(Heart(item,true),Space(8),Tool("全螢幕預覽","\uE740",()=>Enlarge(item),overlay:true));
        tools.HorizontalAlignment=HorizontalAlignment.Right;tools.VerticalAlignment=VerticalAlignment.Top;tools.Margin=new(16);
        hero.Children.Add(tools);
        return hero;
    }
    Border DailyCard(Day d){
        var title=Pair(Line(Glyph("\uE8A5",16,"Accent"),Space(8),Txt("時景日題",13,"Accent",true)),
            Txt($"{Daily.Key(d.Date):000}  /  366",12,"Dim"));
        var note=Stack(title,Gap(12),Txt(Daily.Title(d.Date),18,"Ink",true),Gap(5),Txt(Daily.Text(d.Date)+"。",13,"Dim"));
        return Card(note,18);
    }
    Border Upcoming(Day? next){
        var more=Tool("查看行事曆","\uE72A",()=>{selected=next?.Date??app.Today;Go(2);},"Accent");
        more.MinHeight=0;more.Height=24;more.Width=30;more.Background=Brushes.Transparent;more.BorderBrush=Brushes.Transparent;
        var title=Pair(Line(Glyph("\uE787",16,"Gold"),Space(8),Txt("接下來的日子",13,"Gold",true)),more);
        var info=Stack(title,Gap(6));
        if(next!=null){
            var date=Txt(next.Date.ToString("dd"),20,"Gold",true);
            date.FontFamily=new("Segoe UI");date.HorizontalAlignment=HorizontalAlignment.Center;
            var label=Txt(next.Date.ToString("M 月"),11,"Gold",true);label.HorizontalAlignment=HorizontalAlignment.Center;
            var tile=new Border{Background=B("Cream"),CornerRadius=new(10),Width=51,Padding=new(1,4,1,4),Child=Stack(label,date)};
            var until=(next.Date-app.Today).Days;
            string when=until==1?"明天":$"{until} 天後";
            info.Children.Add(Lead(tile,Stack(Single(next.Summary,17,"Ink",true),Gap(6),Txt(next.Date.ToString("dddd",Tw)+"   ·   "+when,13,"Dim"))));
        }else info.Children.Add(Txt("瀏覽行事曆，探索其他日期的桌布。",14,"Dim"));
        return Card(info,18);
    }
    void Today(){
        selected=app.Today;
        var d=Almanac.Get(selected,S);var next=Almanac.Next(selected,S);var current=app.Current;
        var date=Line(Txt(selected.ToString("M 月 d 日",Tw),29,"Ink",true),Space(14),Pill(selected.ToString("dddd",Tw)));
        var heading=Stack(date,Gap(6),Single($"{selected.Year} 年    ·    {d.Lunar}    ·    {d.Summary}",14,"Dim"));
        var refresh=Tool("重新整理","\uE72C",()=>{Lib.Failed.Clear();app.Update();Go(0);});
        Add(Pair(heading,Line(refresh,Space(9),Tool("開啟行事曆","\uE787",()=>Go(2)))),Gap(21));
        var hero=ArtworkPanel(current,310,S.Enabled?app.Status:"桌布預覽");
        string mode=S.Fixed!=""?"固定模式":S.Temporary!=""?"今日限定":"智慧模式";
        var buttons=Line();
        if(S.Fixed!=""||S.Temporary!=""){
            var smart=Btn("套用智慧模式",()=>{app.Apply("");Go(0);});
            smart.Padding=new(10,8,10,8);smart.Foreground=B("Accent");
            buttons.Children.Add(smart);
            buttons.Children.Add(Space(8));
        }
        if(S.Enabled){buttons.Children.Add(Tool("停用桌布","\uE71A",app.Stop));buttons.Children.Add(Space(8));}
        var choose=Btn("選擇桌布",()=>Go(1),false,"\uE91B");
        buttons.Children.Add(choose);buttons.Children.Add(Space(9));
        if(!S.Enabled)buttons.Children.Add(Btn("套用桌布",()=>{app.Apply(S.Fixed,false,S.FixedVariant);Go(0);},true,"\uE73E"));
        else if(app.Blocked)buttons.Children.Add(Btn("重新掛載",app.Refresh,true,"\uE72C"));
        else buttons.Children.Add(Btn(app.PlaybackAction,app.Toggle,true,S.Still||app.Manual?"\uE768":"\uE769"));
        string meta=ArtworkName(current)+"   ·   "+(current.Kind=="動畫"?Speed:current.Author);
        var name=Single(current.Name,21,"Ink",true);
        var summary=Stack(Pair(name,Pill(mode),8),Gap(5),Single(meta,13,"Dim"));
        summary.HorizontalAlignment=HorizontalAlignment.Left;
        var actions=Pair(summary,buttons);actions.Margin=new(19,15,19,16);
        var card=Card(Stack(hero,actions),0);
        Add(card,Columns(DailyCard(d),Upcoming(next),Star,Star,16));
        var prefs=Btn("智慧偏好",()=>Go(4),false,"\uE713");prefs.Padding=new(12,8,12,8);
        if(S.First){
            var choices=Row();
            foreach(var c in new[]{Check("台灣節慶",S.Taiwan,v=>{S.Taiwan=v;Go(0);}),Check("國際日",S.International,v=>{S.International=v;Go(0);}),
                    Check("二十四節氣",S.Terms,v=>{S.Terms=v;Go(0);}),Check("登入時啟動",S.Startup,app.Startup)}){
                c.Margin=new(0,0,21,0);choices.Children.Add(c);
            }
            Add(Pair(choices,prefs));
        }else Add(Pair(Single($"主螢幕   ·   {current.Author}   ·   {S.Fit}",13,"Dim"),prefs));
        adapt=()=>{
            ((FrameworkElement)hero.Children[0]).Height=Math.Clamp(ActualHeight*.44,238,Math.Min(570,Math.Max(300,ActualWidth*.4)));
            choose.Padding=ActualWidth<1030?new(9,8,9,8):new(16,10,16,10);
        };
    }
}

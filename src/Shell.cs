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
        Width=Math.Min(1160,SystemParameters.WorkArea.Width);Height=Math.Min(822,SystemParameters.WorkArea.Height);
        MinWidth=880;MinHeight=580;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        UseLayoutRounding=true;
        foreach(var file in new[]{"Styles","zh-TW"})
            Resources.MergedDictionaries.Add(new ResourceDictionary{Source=new Uri($"/ChronoWall;component/{file}.xaml",UriKind.Relative)});
        Content=root;
        app.Changed+=UpdateStatus;
        Closed+=(_,_)=>{Release();poll.Stop();app.Changed-=UpdateStatus;};
        poll.Tick+=(_,_)=>{
            if(page==0&&selected!=app.Today)Go(0);
            else if(S.Theme=="系統"&&dark!=SystemDark())Go(page);
            preview?.Pause(app.Eco||S.Still||app.Manual||WindowState==WindowState.Minimized);
        };
        poll.Start();Go(0);
    }
    static bool SystemDark()=>Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1) is 0;
    void Palette(){
        dark=S.Theme=="深色"||S.Theme=="系統"&&SystemDark();
        void Set(string key,string light,string night)=>Resources[key]=ColorOf(dark?night:light);
        Set("Bg","F4F6F9","10171E");Set("Side","EAF0F4","151F29");Set("Card","FFFFFF","1B2732");
        Set("Soft","E9EFF3","2B3A49");Set("Edge","DFE6EA","2E3D4A");Set("Ink","162F40","EDF5FA");
        Set("Dim","536A7A","A9C0CF");Set("Accent","08756B","7CDECA");Set("Tint","D1EAE5","204541");
        Set("Solid","096D66","14776D");
        Foreground=B("Ink");Background=B("Bg");root.Background=Background;
    }
    TextBlock Txt(string value,double size=14,string color="Ink",bool bold=false)=>new(){
        Text=value,FontSize=size,Foreground=B(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,
        VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap};
    static StackPanel Stack(params UIElement[] children){
        var s=new StackPanel();foreach(var c in children)s.Children.Add(c);return s;
    }
    static WrapPanel Row(params UIElement[] children){
        var s=new WrapPanel{VerticalAlignment=VerticalAlignment.Center};foreach(var c in children)s.Children.Add(c);return s;
    }
    static Grid Pair(UIElement left,UIElement right){
        var g=new Grid();
        g.ColumnDefinitions.Add(new ColumnDefinition());g.ColumnDefinitions.Add(new(){Width=GridLength.Auto});
        g.Children.Add(left);Grid.SetColumn(right,1);g.Children.Add(right);return g;
    }
    static Border Gap(double h=12)=>new(){Height=h};
    Border Card(UIElement child,int padding=18)=>new(){
        Background=B("Card"),BorderBrush=B("Edge"),BorderThickness=new(1),CornerRadius=new(15),
        Padding=new(padding),Margin=new(0,0,0,14),Child=child};
    Button Btn(string text,Action action,bool primary=false){
        var button=new Button{Content=text,Margin=new(0,2,8,2),VerticalAlignment=VerticalAlignment.Center};
        if(primary){button.Foreground=Brushes.White;button.Background=B("Solid");}
        button.Click+=(_,_)=>{try{action();}catch(Exception e){app.Data.Log("action."+e.GetType().Name);MessageBox.Show(this,"操作未完成，請檢查素材與檔案權限。","時景");}};
        return button;
    }
    CheckBox Check(string label,bool value,Action<bool> change){
        var box=new CheckBox{Content=label,IsChecked=value};
        box.Click+=(_,_)=>{change(box.IsChecked==true);app.Data.Save();};
        return box;
    }
    ComboBox Combo(string[] values,string value,Action<string> pick){
        var c=new ComboBox{ItemsSource=values,SelectedItem=value};
        c.SelectionChanged+=(_,_)=>{if(c.SelectedItem is string text)pick(text);};return c;
    }
    void Release(){foreach(var v in views)v.Dispose();views.Clear();preview=null;}
    void UpdateStatus(){
        status.Text="●   "+app.Status;status.Foreground=B("Accent");status.TextWrapping=TextWrapping.Wrap;
        if(IsLoaded && (page is 0 or 3 || shownRate!=S.Rate))
            Dispatcher.BeginInvoke(()=>{if(IsLoaded)Go(page);});
    }
    public void Go(int index){
        Release();page=index;shownRate=S.Rate;Palette();
        root.Children.Clear();root.ColumnDefinitions.Clear();body=new();status=new();
        root.ColumnDefinitions.Add(new(){Width=new(186)});root.ColumnDefinitions.Add(new());
        var side=new DockPanel{LastChildFill=false,Background=B("Side")};
        var mark=new Image{Width=42,Height=42,Margin=new(0,0,10,0)};
        using(var ico=System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!)!)
            mark.Source=Imaging.CreateBitmapSourceFromHIcon(ico.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());
        var brand=Row(mark,Stack(Txt("時景",21,"Ink",true),Txt("ChronoWall",12,"Dim")));
        brand.Margin=new(22,29,8,36);DockPanel.SetDock(brand,Dock.Top);side.Children.Add(brand);
        string[] glyphs=["\uE80F","\uE91B","\uE787","\uE9D9","\uE713"];
        for(int i=0;i<5;i++){
            int n=i;
            var b=Btn(TitleAt(i),()=>Go(n));
            var icon=Txt(glyphs[i],18,i==page?"Accent":"Dim");icon.FontFamily=new("Segoe Fluent Icons");icon.Margin=new(0,0,15,0);
            b.Content=Row(icon,Txt(TitleAt(i),15,i==page?"Accent":"Ink",i==page));
            b.HorizontalContentAlignment=HorizontalAlignment.Left;b.Margin=new(13,3,13,3);b.Padding=new(13,12,4,12);
            b.Background=i==page?B("Tint"):Brushes.Transparent;
            DockPanel.SetDock(b,Dock.Top);side.Children.Add(b);
        }
        status.Text="●   "+app.Status;status.Foreground=B("Accent");status.TextWrapping=TextWrapping.Wrap;
        var foot=Stack(status,Gap(8),Txt("主螢幕   ·   v0.4.0",12,"Dim"));
        foot.Margin=new(24,0,16,26);DockPanel.SetDock(foot,Dock.Bottom);side.Children.Add(foot);
        root.Children.Add(side);
        var scroll=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Padding=new(30,23,30,18)};
        Grid.SetColumn(scroll,1);root.Children.Add(scroll);
        switch(page){case 0:Today();break;case 1:Gallery();break;case 2:Calendar();break;case 3:Performance();break;case 4:Options();break;}
    }
    void Add(params UIElement[] controls){foreach(var x in controls)body.Children.Add(x);}
    void Heading(string title,string description,UIElement? tail=null){
        Add(Pair(Stack(Txt(title,27,"Ink",true),Gap(6),Txt(description,14,"Dim")),tail??Gap()),Gap(18));
    }
    TextBlock Themed(string label,double size,Scene item,string color="Ink"){
        var block=Txt(label,size,color,true);
        if(Design.Find(item.Id) is Design art){
            block.FontFamily=Lettering.Family(art.Face);block.FontWeight=art.Weight;
        }
        return block;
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
    FrameworkElement DailyCard(Day d){
        var label=Txt("時景日題   /   "+Daily.Title(d.Date),16,"Accent",true);
        var note=Txt(Daily.Text(d.Date)+"。",14);
        return Card(Pair(Stack(label,Gap(6),note),Txt($"{Daily.Key(d.Date):000}  /  366",16,"Dim")),16);
    }
    void Today(){
        selected=app.Today;
        var d=Almanac.Get(selected,S);var next=Almanac.Next(selected,S);var current=app.Current;
        Heading(selected.ToString("M 月 d 日  dddd",Tw),$"{selected.Year} 年    ·    {d.Lunar}    ·    {d.Summary}",
            Btn("重新整理",()=>{Lib.Failed.Clear();app.Update();Go(0);}));
        var hero=new Grid();
        var art=Art(current,Math.Clamp(Height*.39,224,335));
        hero.Children.Add(art);
        var badge=new Border{HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Top,Margin=new(17),Padding=new(13,7,13,7),CornerRadius=new(18),Background=ColorOf("BF0B2132"),
            Child=new TextBlock{Text="●   "+(S.Enabled?app.Status:"桌布預覽"),Foreground=Brushes.White,FontSize=13}};
        hero.Children.Add(badge);Add(hero,Gap(12));
        string mode=S.Fixed!=""?"固定模式":S.Temporary!=""?"今日限定":"智慧模式";
        var buttons=Row();
        if(!S.Enabled)buttons.Children.Add(Btn("套用桌布",()=>{app.Apply(S.Fixed,false,S.FixedVariant);Go(0);},true));
        else{
            if(app.Blocked)buttons.Children.Add(Btn("重新掛載",app.Refresh,true));
            else buttons.Children.Add(Btn(app.PlaybackAction,app.Toggle,true));
            buttons.Children.Add(Btn("停用",app.Stop));
        }
        buttons.Children.Add(Btn("選擇桌布",()=>Go(1)));
        if(S.Fixed!=""||S.Temporary!="")buttons.Children.Add(Btn("套用智慧模式",()=>{app.Apply("");Go(0);}));
        Add(Pair(Stack(Themed(current.Name,25,current),Gap(3),Txt($"{mode}    ·    {current.Kind}    ·    {current.Author}",13,"Dim")),buttons),Gap(15));
        if(S.First){
            Add(Card(Stack(Pair(Txt("初次設定   ·   繁體中文 / 台灣",15,"Ink",true),Btn("文化偏好",()=>Go(4))),
                Row(Check("台灣節慶",S.Taiwan,v=>{S.Taiwan=v;Go(0);}),Check("國際日",S.International,v=>{S.International=v;Go(0);}),
                    Check("二十四節氣",S.Terms,v=>{S.Terms=v;Go(0);}),Check("登入時啟動",S.Startup,app.Startup))),12));
        }
        Add(DailyCard(d));
        string coming=next==null?"瀏覽其他日期":$"下一個事件     {next.Date:M/d}    {next.Summary}";
        Add(Pair(Txt(coming,14,"Dim"),Btn("查看行事曆  →",()=>{selected=next?.Date??app.Today;Go(2);})));
    }
}

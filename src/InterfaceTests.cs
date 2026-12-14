using System.Windows.Automation;
namespace SeasonWisp;

static partial class Tests
{
    static IEnumerable<T> Descendants<T>(DependencyObject root) where T:DependencyObject{
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(root);i++){
            var child=VisualTreeHelper.GetChild(root,i);
            if(child is T match)yield return match;
            foreach(var node in Descendants<T>(child))yield return node;
        }
    }
    static int InterfaceTest(Engine engine,string root,TextWriter log){
        int failed=0;
        void Check(bool pass,string message){
            log.WriteLine((pass?"PASS ":"FAIL ")+message);
            if(!pass)failed++;
        }
        var prefs=engine.S;
        prefs.Theme="淺色";
        var window=new Shell(engine){ShowActivated=false,ShowInTaskbar=false,
            WindowStartupLocation=WindowStartupLocation.Manual,Left=-15000,Top=-15000};
        var content=(FrameworkElement)window.Content;
        IEnumerable<T> Elements<T>() where T:FrameworkElement=>Descendants<T>(content).Where(t=>t.IsVisible);
        T Named<T>(string title) where T:FrameworkElement=>
            Elements<T>().FirstOrDefault(t=>AutomationProperties.GetName(t)==title)??throw new InvalidOperationException("Missing control "+title);
        void Click(string text){
            var button=Named<Button>(text);
            if(!button.IsEnabled)throw new InvalidOperationException("Disabled control "+text);
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Wait(110);
        }
        void Shot(string name){
            Wait(120);Capture(content,Path.Combine(root,name+".png"));
            var overflow=Elements<Button>().Where(b=>b.ActualWidth>0).Where(b=>{
                var origin=b.TranslatePoint(new Point(),content);
                return origin.X < -1||origin.X+b.ActualWidth>content.ActualWidth+1;
            }).Select(b=>AutomationProperties.GetName(b)).Distinct().ToArray();
            Check(overflow.Length==0&&Elements<Button>().Any(),$"{name} within width {content.ActualWidth} {string.Join(", ",overflow)}".TrimEnd());
        }
        window.Show();
        try{
            Check(window.Title=="時景 SeasonWisp"&&typeof(Shell).Assembly.GetName().Name=="SeasonWisp","traditional brand and executable");

            foreach(var (name,theme,width,height) in new[]{("light","淺色",1200,850),("dark","深色",1200,850),("compact","淺色",880,660)}){
                prefs.Theme=theme;window.Width=width;window.Height=height;
                for(int page=0;page<5;page++){
                    window.Go(page);Shot(name+page);
                    var labels=Elements<TextBlock>().Select(t=>t.Text).ToHashSet();
                    Check(!labels.Contains("主螢幕")&&!labels.Contains(engine.Status),name+page+" no sidebar status");
                    if(page is 0 or 2)
                        Check(!labels.Contains("時景日題")&&!labels.Contains(Daily.Text(engine.Today)+"。"),name+page+" no daily card");
                    if(page is 0 or 4){
                        var options=Elements<CheckBox>().Select(b=>AutomationProperties.GetName(b)).ToHashSet();
                        Check(options.IsSupersetOf(["常見節慶","國際日","二十四節氣"]),name+page+" calendar options");
                    }
                    if(page==4)
                        Check(!labels.Any(x=>x.Contains("本機時區"))&&Elements<CheckBox>().Any(b=>AutomationProperties.GetName(b)=="國際日"),
                            name+" settings retain switches without calendar statistics");
                }
            }
            foreach(var (code,button,scene,term,home) in new[]{
                ("en","語言 English","Forest Light","Rain Water","Today"),
                ("zh-Hans","Language 简体中文","林间微光","惊蛰","今天")}){
                window.Go(4);Wait(100);Click(button);
                Check(window.Title==(code=="en"?"SeasonWisp":"时景 SeasonWisp")&&Elements<TextBlock>().Any(t=>t.Text=="SeasonWisp"),
                    code+" window and navigation brand");
                using(var saved=new Store(engine.Data.Root))
                    Check(saved.S.Language==code&&prefs.Language==code&&saved.S.Festivals&&saved.S.Theme=="淺色",
                        code+" language persists independently of other preferences");
                Check(engine.Current.DisplayName==scene&&engine.Current.Caption.Contains(scene)
                    &&Elements<Button>().Any(b=>AutomationProperties.GetName(b)==home),code+" immediate language change");
                bool HasHan(string value)=>value.Any(c=>c is >= '\u3400' and <= '\u9fff');
                var dates=Enumerable.Range(0,3652).Select(i=>new DateTime(2026,1,1).AddDays(i)).ToList();
                Check(dates.Select(Daily.Title).Distinct().Count()==366&&dates.All(date=>{
                    var day=Almanac.Get(date,prefs);
                    var caption=engine.Lib.Pick(day,prefs).Caption;
                    string text=day.Lunar+day.Summary+caption+Daily.Title(date)+Daily.Text(date);
                    return Daily.Text(date).Length>0&&caption.Length>0&&(code=="en"?!HasHan(text):HasHan(caption));
                }),code+" 366 daily stories and 3652 calendar dates with captions");
                foreach(int width in new[]{1200,880}){
                    window.Width=width;window.Height=width==1200?850:660;
                    for(int page=0;page<5;page++){
                        window.Go(page);Shot(code+"-"+width+"-"+page);
                        if(code=="en"){
                            var untranslated=Elements<TextBlock>().Select(t=>t.Text).Where(HasHan)
                                .Except(Locale.Names).Distinct().ToArray();
                            Check(untranslated.Length==0,$"English page {page} at {width} {string.Join(", ",untranslated)}".TrimEnd());
                        }
                    }
                }
                window.Go(2);Wait(120);
                var dayButton=Named<Button>(code=="en"?"December 18 International Migrants Day":"12 月 18 日 国际移民日");
                Check((string)dayButton.ToolTip==T("國際移民日")&&Locale.MonthCell(T("國際移民日"))==(code=="en"?"Migrants Day":"国际移民日"),
                    code+" full calendar tooltip and short label");
                window.Go(1);Wait(120);Click(T("節氣"));
                var query=Named<TextBox>(T("搜尋桌布"));
                query.Text=term;Wait(100);
                Check(Elements<SceneView>().Count()==1,code+" localized search in solar terms");
                Click(term);Shot(code+"-detail");Click(T("返回桌布庫"));Click(T("清除搜尋"));Click(T("全部"));
            }
            window.Go(4);Wait(100);Click("语言 繁體中文");
            Check(prefs.Language==Locale.Default&&engine.Current.DisplayName=="林間微光","restore traditional Chinese");
            window.Width=1200;window.Height=850;
            using(var full=new SceneView(engine.Current,prefs,preview:true)){
                var dialog=window.PreviewWindow(engine.Current,full);
                Check(dialog.Owner==window&&dialog.WindowState==WindowState.Maximized&&dialog.WindowStyle==WindowStyle.None,"full screen preview configuration");
                dialog.WindowState=WindowState.Normal;dialog.Width=960;dialog.Height=540;dialog.ShowActivated=false;
                dialog.WindowStartupLocation=WindowStartupLocation.Manual;dialog.Left=dialog.Top=-15000;
                dialog.Show();Wait(150);
                Capture((FrameworkElement)dialog.Content,Path.Combine(root,"preview.png"));
                var close=Descendants<Button>(dialog).Single(b=>AutomationProperties.GetName(b)=="關閉預覽 (Esc)");
                close.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check(!dialog.IsVisible&&full.Painted,"paint and close preview");
            }
            window.Go(0);Wait(120);Click("查看行事曆");
            Check(Elements<DatePicker>().Single().SelectedDate==Almanac.Next(engine.Today,prefs)?.Date,"upcoming date link");
            Click("今天");
            window.Width=1200;window.Height=850;window.Go(2);Wait(120);
            double DayY(string day)=>Elements<Button>().First(b=>AutomationProperties.GetName(b).StartsWith(day+" ")).TranslatePoint(new Point(),content).Y;
            Check(Math.Abs(DayY("12 月 1 日")-DayY("12 月 2 日"))<1,"calendar dates aligned across multi-line labels");
            window.Width=880;window.Height=660;
            Click("桌布庫");
            Check(Elements<SceneView>().Count()==engine.Lib.All.Count,"all library entries");
            var sample=Elements<SceneView>().ToList();
            Click("節氣");
            Check(Elements<SceneView>().Count()==24&&Elements<SceneView>().All(sample.Contains),"reuse 24 solar term cards");
            var input=Named<TextBox>("搜尋桌布");
            input.Text="雨水";Wait(100);
            Check(Elements<SceneView>().Count()==1,"search within category");
            Click("加入收藏 · 雨水");Click("收藏");
            Check(engine.Lib.Favorites.SetEquals(["term04"]),"favorite added");
            Click("雨水");Shot("detail");
            Click("內建桌布畫風 幾何插畫");
            Check(!prefs.Watercolor&&!Elements<SceneView>().Single().Painted,"change artwork in detail");
            Click("返回桌布庫");
            Check(Named<TextBox>("搜尋桌布").Text=="雨水"&&Elements<SceneView>().Count()==1,"search restored on back");
            Click("移除收藏 · 雨水");
            Check(!Elements<SceneView>().Any()&&engine.Lib.Favorites.Count==0,"empty favorites");
            Click("顯示所有作品");
            var scroller=Elements<ScrollViewer>().First();
            scroller.ScrollToVerticalOffset(360);Wait(120);
            var offset=scroller.VerticalOffset;
            Click("雨水");Click("返回桌布庫");
            Check(offset>0&&Math.Abs(Elements<ScrollViewer>().First().VerticalOffset-offset)<2,"return to scroll position");
            Click("雨水");Click("內建桌布畫風 水彩插畫");Click("僅套用到今天");Shot("temporary");
            Check(prefs.Enabled&&engine.Current.Id=="term04"&&prefs.Temporary=="term04","apply for today");
            Click("套用智慧模式");
            Check(prefs.Temporary==""&&prefs.Fixed=="","resume smart mode");
            Click("行事曆");
            Check(Elements<DatePicker>().Single().Text.Length>0,"date text populated");
            Click("下個月");
            Check(Elements<DatePicker>().Single().SelectedDate==new DateTime(2027,1,1),"December to January");
            Click("上個月");
            Elements<DatePicker>().Single().SelectedDate=new DateTime(2026,12,25);Wait(100);
            Check(Elements<TextBlock>().Any(b=>b.Text=="聖誕節"),"date picker updates festival preview");
            Click("套用並固定此場景");
            Check(prefs.Fixed=="christmas","pin preview from calendar");
            Click("效能");Click("均衡 15 FPS");Click("靜止 無動畫");
            Check(prefs.Still&&prefs.Rate==0,"still selection");
            Click("恢復動態");Check(prefs.Rate==15,"restore balanced playback");
            Click("暫停");Check(engine.Manual,"manual pause");
            Click("繼續播放");Check(!engine.Manual,"resume playback");
            Click("設定");Click("介面外觀 深色");Click("桌布縮放 符合");
            var caption=Named<CheckBox>("顯示桌布題字");
            caption.IsChecked=false;caption.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));Wait(100);
            Check(!prefs.Caption&&prefs.Fit=="符合"&&prefs.Theme=="深色","appearance, fit and caption toggle");
            Click("今日");Click("停用桌布");
            Check(!prefs.Enabled&&engine.Active==null,"disable desktop");
            return failed==0?0:1;
        }finally{window.Close();}
    }
}

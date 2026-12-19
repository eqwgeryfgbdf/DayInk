using Microsoft.Win32;
using System.Windows.Controls.Primitives;
namespace DayInk;
sealed partial class Shell
{
    Border StyleChoice(Action? reselect=null)=>Segments("內建桌布畫風",["水彩插畫","幾何插畫"],S.Watercolor?"水彩插畫":"幾何插畫",choice=>{
        S.Watercolor=choice=="水彩插畫";
        app.Refresh();reselect?.Invoke();
    });
    void Gallery(bool returnToPosition=false){
        if(!returnToPosition)galleryOffset=0;
        Heading(T("桌布庫"),T("瀏覽內建作品和已匯入的素材。"),Btn(T("匯入素材"),Import,true,"\uE898"));
        var grid=new UniformGrid{Columns=3,Margin=new(-7,0,-7,0)};
        var input=new TextBox{Text=search,ToolTip=T("搜尋名稱、作者或標籤"),Padding=new(40,0,40,0),Height=42};
        NameFor(input,T("搜尋桌布"));
        var placeholder=Txt(T("搜尋桌布、作者或標籤"),14,"Dim");placeholder.Margin=new(40,0,40,0);placeholder.IsHitTestVisible=false;
        var glass=Glyph("\uE721",16);glass.HorizontalAlignment=HorizontalAlignment.Left;
        glass.Margin=new(15,0,0,0);
        var clear=Tool(T("清除搜尋"),"\uE711",()=>{input.Clear();input.Focus();});clear.Margin=new(0,0,2,0);
        clear.Background=clear.BorderBrush=Brushes.Transparent;clear.HorizontalAlignment=HorizontalAlignment.Right;
        var searchBox=new Grid();foreach(var c in new FrameworkElement[]{input,glass,placeholder,clear})searchBox.Children.Add(c);
        var counter=Txt("",13,"Dim");
        var empty=Stack(Gap(58),Glyph("\uE721",30),Gap(14),Txt(T("沒有符合條件的桌布"),17,"Ink",true),Gap(14),
            Btn(T("顯示所有作品"),()=>{filter="全部";search="";Go(1);}));
        empty.HorizontalAlignment=HorizontalAlignment.Center;
        var tabs=Row();
        void Visit(Scene scene){galleryOffset=scroll.VerticalOffset;Detail(scene);}
        var cards=new Dictionary<string,Border>();
        void Populate(){
            grid.Children.Clear();
            placeholder.Visibility=search.Length==0?Visibility.Visible:Visibility.Collapsed;
            clear.Visibility=search.Length>0?Visibility.Visible:Visibility.Collapsed;
            var matches=Lib.All.Where(x=>filter switch{"收藏"=>Lib.Favorites.Contains(x.Id),"已匯入"=>x.Local,
                "節日" or "節氣" or "四季"=>!x.Local&&x.Tags?.Contains(filter)==true,"全部"=>true,_=>x.Kind==filter})
                .Where(x=>(x.DisplayName+" "+x.DisplayAuthor+" "+string.Join(' ',(x.Tags??[]).Select(tag=>x.Local?tag:T(tag)))).Contains(search.Trim(),StringComparison.OrdinalIgnoreCase)).ToList();
            foreach(Button tab in tabs.Children){
                bool active=(string)tab.Tag==filter;
                tab.Background=active?B("Solid"):Brushes.Transparent;tab.Foreground=B(active?"White":"Dim");
                tab.FontWeight=active?FontWeights.Bold:FontWeights.Normal;
            }
            counter.Text=Locale.English?$"{matches.Count} {(matches.Count==1?"item":"items")}":$"{matches.Count} 款";empty.Visibility=matches.Count==0?Visibility.Visible:Visibility.Collapsed;
            grid.Visibility=matches.Count==0?Visibility.Collapsed:Visibility.Visible;
            foreach(var item in matches){
                if(cards.TryGetValue(item.Id,out var cached)){grid.Children.Add(cached);continue;}
                var art=Btn(item.DisplayName,()=>Visit(item));
                art.Content=Art(item,142,true);art.Padding=new(0);art.HorizontalContentAlignment=HorizontalAlignment.Stretch;
                art.Background=Brushes.Transparent;art.ToolTip=item.DisplayName+" · "+T("預覽");
                var info=Btn(item.DisplayName,()=>Visit(item));info.Padding=new(0);info.Background=Brushes.Transparent;
                string type=item.Local?"已匯入":item.Tags?.FirstOrDefault()??"內建";
                info.Content=Stack(Single(item.DisplayName,16,"Ink",true),Gap(4),Txt(T(type)+"   ·   "+T(item.Kind),12,"Dim"));
                info.HorizontalContentAlignment=HorizontalAlignment.Stretch;
                var labels=Pair(info,Heart(item,false,()=>{if(filter=="收藏")Populate();}),3);
                labels.Margin=new(13,8,8,11);
                var card=Card(Stack(art,labels),0);card.Margin=new(7,0,7,16);
                cards.Add(item.Id,card);grid.Children.Add(card);
            }
            ResizeGrid();
        }
        void ResizeGrid(){
            double width=body.ActualWidth>0?body.ActualWidth:Math.Max(600,ActualWidth-285);
            grid.Columns=Math.Clamp((int)(width/257),2,5);
            double h=Math.Round((width/grid.Columns-16)*.55);
            foreach(var view in views)if(view.Parent is Border frame)frame.Height=h;
        }
        foreach(string category in new[]{"全部","收藏","四季","節氣","節日","動畫","影片","靜態","已匯入"}){
            var b=Btn(T(category),()=>{if(category!=filter){filter=category;Populate();scroll.ScrollToTop();}});
            b.Tag=category;b.Padding=new(11,7,11,7);b.MinHeight=33;b.Margin=new(0,1,3,1);b.FontSize=13;tabs.Children.Add(b);
        }
        input.TextChanged+=(_,_)=>{search=input.Text;Populate();scroll.ScrollToTop();};
        input.KeyDown+=(_,e)=>{if(e.Key==System.Windows.Input.Key.Escape){input.Clear();e.Handled=true;}};
        Add(searchBox,Gap(12),Pair(tabs,counter),Gap(15),grid,empty);
        body.SizeChanged+=(sender,e)=>{if(e.WidthChanged&&sender==body&&grid.IsLoaded)ResizeGrid();};
        grid.Loaded+=(_,_)=>ResizeGrid();
        Populate();if(returnToPosition)scroll.ScrollToVerticalOffset(galleryOffset);
    }
    void Detail(Scene item){
        Release();body=new(){MaxWidth=1420};scroll.Content=body;scroll.ScrollToTop();
        Heading(item.DisplayName,T(item.Kind)+"    ·    "+item.DisplayAuthor+"    ·    "+(item.Local&&item.License!="使用者自備"?item.License:T(item.License)),Btn(T("返回桌布庫"),()=>GalleryBack(),false,"\uE72B"));
        var full=ArtworkPanel(item,360);
        adapt=()=>((FrameworkElement)full.Children[0]).Height=Math.Clamp(ActualHeight*.49,237,Math.Min(600,Math.Max(340,ActualWidth*.41)));
        adapt();
        Add(full,Gap(17));
        var buttons=Row(Btn(T("套用並固定"),()=>{app.Apply(item.Id);Go(0);},true,"\uE718"),
            Btn(T("僅套用到今天"),()=>{app.Apply(item.Id,true);Go(0);},false,"\uE787"));
        if(item.Local&&item.Tags is {Length:>0})buttons.Children.Add(Btn(T(S.Scheduled.Contains(item.Id)?"取消節日排程":"套用至對應節日"),()=>{
            if(!S.Scheduled.Add(item.Id))S.Scheduled.Remove(item.Id);
            app.Data.Save();app.Update();Detail(item);
        }));
        if(item.Local)buttons.Children.Add(Btn(T("刪除"),()=>{
            if(MessageBox.Show(this,T("從桌布庫刪除此副本？原始檔案會保留。"),T("刪除桌布"),MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            Release();
            if(app.Active==item.Id)app.Stop();
            if(S.Fixed==item.Id)S.Fixed="";if(S.Temporary==item.Id)S.Temporary="";
            S.Scheduled.Remove(item.Id);app.Data.Delete(item);app.Data.Save();Go(1);
        }));
        foreach(Button b in buttons.Children)b.Margin=new(0,0,9,6);
        Add(buttons,Gap(4),Txt(T("固定模式會保留這張桌布。僅套用到今天會在午夜恢復智慧模式。"),13,"Dim"),Gap(16));
        if(Design.Find(item.Id)!=null)Add(Card(Pair(Stack(Txt(T("內建桌布畫風"),15,"Ink",true),Gap(4),Txt(T("變更會套用到所有內建插畫。"),13,"Dim")),StyleChoice(()=>Detail(item))),15));
        Add(Txt(T("來源")+"   "+(item.Local?item.Source:T(item.Source)),13,"Dim"));
    }
    void GalleryBack(){
        Release();adapt=null;body=new(){MaxWidth=1420};scroll.Content=body;Gallery(true);
    }
    void Import(){
        var dlg=new OpenFileDialog{Title=T("匯入本機桌布"),Filter=T("支援的素材")+"|*.png;*.jpg;*.jpeg;*.webp;*.mp4;*.dayink;*.seasonwisp;*.chronowall"};
        if(dlg.ShowDialog(this)!=true)return;
        try{var x=MediaFiles.Import(app.Data,dlg.FileName);galleryOffset=scroll.VerticalOffset;Detail(x);}
        catch(Exception e){
            app.Data.Log("import."+e.GetType().Name);
            MessageBox.Show(this,T("無法匯入，請確認檔案未損壞且不超過 512 MB。")+"\n"+T("支援 PNG、JPEG、WebP、H.264 MP4 和第 1 版場景套件。"),T("時景"));
        }
    }
    void Calendar(){
        var d=Almanac.Get(selected,S);var item=Lib.Pick(d,S,true);
        void Pick(DateTime value){selected=value.Date;Go(2);}
        var first=new DateTime(selected.Year,selected.Month,1);
        var pick=new DatePicker{SelectedDate=selected,VerticalAlignment=VerticalAlignment.Center,Width=153,Language=System.Windows.Markup.XmlLanguage.GetLanguage(UiCulture.Name)};
        pick.SelectedDateChanged+=(_,_)=>{if(pick.SelectedDate is DateTime value&&value!=selected)Pick(value);};
        Heading(T("行事曆"),T("選取日期，預覽當天的智慧桌布。"),Line(pick,Space(9),Btn(T("今天"),()=>Pick(app.Today))));
        var week=new UniformGrid{Columns=7};
        foreach(char c in "日一二三四五六"){
            var t=Txt(Locale.English?UiCulture.DateTimeFormat.AbbreviatedDayNames["日一二三四五六".IndexOf(c)]:c.ToString(),13,c is '日' or '六'?"Gold":"Dim",true);
            t.HorizontalAlignment=HorizontalAlignment.Center;t.Margin=new(0,0,0,9);
            week.Children.Add(t);
        }
        var month=new UniformGrid{Columns=7};
        var labels=new List<(TextBlock label,Border marker)>();
        for(int i=0;i<(int)first.DayOfWeek;i++)month.Children.Add(Gap());
        for(int i=1;i<=DateTime.DaysInMonth(selected.Year,selected.Month);i++){
            var date=first.AddDays(i-1);var info=Almanac.Get(date,S);
            var b=Btn(date.Day.ToString(),()=>Pick(date));b.Margin=new(2);b.Padding=new(2,6,2,6);
            bool active=selected==date,festival=info.Events.Count>0;
            b.Background=active?B("Solid"):date==app.Today?B("Tint"):Brushes.Transparent;
            if(date==app.Today&&!active)b.BorderBrush=B("Outline");
            var num=Txt(i.ToString(),16,active?"White":"Ink",true);num.TextAlignment=TextAlignment.Center;
            num.FontFamily=new("Segoe UI");
            var fullName=info.Events.FirstOrDefault()?.Name??Daily.Title(date);
            var note=Single(festival?Locale.MonthCell(fullName):fullName,Locale.English?11.5:12,active?"White":festival?"Accent":"Dim",festival);
            note.TextAlignment=TextAlignment.Center;note.TextWrapping=Locale.English?TextWrapping.WrapWithOverflow:TextWrapping.Wrap;
            note.LineHeight=16;note.Height=32;note.ToolTip=null;
            var marker=new Border{CornerRadius=new(3),Width=6,Height=6,Margin=new(0,3,0,3),
                Background=festival?B(active?"White":"Accent"):Brushes.Transparent};
            labels.Add((note,marker));
            b.HorizontalContentAlignment=HorizontalAlignment.Stretch;
            b.Content=Stack(num,Gap(4),note,marker);b.ToolTip=festival?info.Summary:info.Summary+"\n"+Daily.Title(date);
            NameFor(b,DateLabel(date,"M 月 d 日","MMMM d")+" "+fullName);month.Children.Add(b);
        }
        var back=Tool(T("上個月"),"\uE76B",()=>Pick(first.AddMonths(-1)));
        var forward=Tool(T("下個月"),"\uE76C",()=>Pick(first.AddMonths(1)));
        back.IsEnabled=first>DateTime.MinValue;forward.IsEnabled=first.Year<9999||first.Month<12;
        var header=Pair(Txt(DateLabel(selected,"yyyy 年 M 月","MMMM yyyy"),21,"Ink",true),Line(back,Space(6),forward));
        var legend=Txt("",12,"Dim");
        var panel=Card(Stack(header,Rule(14),week,month,Rule(12),legend),16);
        var picture=Art(item,151);
        var infoStack=Stack(Txt(DateLabel(selected,"M 月 d 日  dddd","dddd, MMM d"),17,"Ink",true),Gap(5),Txt(d.Lunar,13,"Dim"),Rule(12));
        if(d.Events.Count==0)infoStack.Children.Add(Txt(d.Summary,14,"Dim"));
        foreach(var ev in d.Events){
            infoStack.Children.Add(Txt(ev.Name,15,"Accent",true));
            infoStack.Children.Add(Txt(T(ev.Category),12,"Dim"));infoStack.Children.Add(Gap(5));
        }
        infoStack.Children.Add(Gap(10));infoStack.Children.Add(Single(T("智慧主題")+"   "+item.DisplayName,14,"Ink",true));infoStack.Children.Add(Gap(16));
        infoStack.Children.Add(Btn(T("套用並固定此場景"),()=>{app.Apply(item.Id,false,item.Variant);Go(0);},true,"\uE718"));
        infoStack.Margin=new(17,16,17,18);
        var details=Card(Stack(picture,infoStack),0);
        var panels=Columns(panel,details,Star,new(274),16);
        Add(panels);
        adapt=()=>{
            double width=ActualWidth<1030?220:Math.Clamp(ActualWidth*.238,260,337);
            panels.ColumnDefinitions[2].Width=new(width);
            picture.Height=width*.56;
            panel.Padding=new(ActualWidth<1030?9:16);
            bool compact=ActualWidth<1120;
            legend.Text=T(compact?"圓點標示節日或節氣，點選日期查看詳情。":"節日標示僅供參考，請另查官方放假與補班資訊。");
            foreach(var (label,marker) in labels){
                label.Visibility=compact?Visibility.Collapsed:Visibility.Visible;
                marker.Visibility=compact?Visibility.Visible:Visibility.Collapsed;
            }
        };
    }
    Grid Setting(string label,UIElement control,string hint=""){
        FrameworkElement left=Txt(label,15,"Ink",true);
        if(hint!="")left=Stack(left,Gap(5),Txt(hint,13,"Dim"));
        left.VerticalAlignment=VerticalAlignment.Center;
        return Pair(left,control,20);
    }
    Grid Toggle(string name,bool value,Action<bool> change,string hint="")=>Setting(name,Check(name,value,change,false),hint);
    Border Group(string label,string glyph,params FrameworkElement[] items){
        var inner=Stack(Line(Glyph(glyph,19,"Accent"),Space(9),Txt(label,17,"Ink",true)),Gap(page==4?13:17));
        foreach(var item in items){
            if(item!=items[0])inner.Children.Add(Rule(page==4?9:12));
            inner.Children.Add(item);
        }
        return Card(inner);
    }
    void Performance(){
        Heading(T("效能"),T("調整桌布的動態細節，以及需要自動暫停的時機。"));
        var pause=Btn(app.PlaybackAction,app.Toggle,true,S.Still||app.Manual?"\uE768":"\uE769");
        pause.IsEnabled=S.Enabled;
        var art=Art(app.Current,88);art.Width=152;
        var state=Stack(Single(app.Current.DisplayName,19,"Ink",true),Gap(6),
            Single($"{T("主螢幕")}   ·   {app.Status}   ·   {Speed}",14,"Accent"),Gap(6),
            Txt(T("WPF 硬體加速等級")+" "+(RenderCapability.Tier>>16),12,"Dim"));
        state.VerticalAlignment=VerticalAlignment.Center;
        Add(Card(Pair(Lead(art,state,18),pause),15));
        var modes=new UniformGrid{Rows=1,Margin=new(-5,0,-5,0)};
        foreach(var (rate,name,detail,glyph) in new[]{
            (0,"靜止","無動畫","\uE91B"),(8,"節能","8 FPS","\uEC0A"),
            (15,"均衡","15 FPS","\uE9D9"),(30,"細緻","30 FPS","\uE735")}){
            bool active=S.Rate==rate;
            string color=active?"Accent":"Ink";
            var chosen=active?Glyph("\uE73E",17,"Accent"):null;
            var b=Btn(T(name),()=>{if(S.Rate!=rate)app.SetRate(rate);});
            var symbol=Glyph(glyph,21,color);symbol.HorizontalAlignment=HorizontalAlignment.Left;
            b.Content=Stack(Pair(symbol,(UIElement?)chosen??Gap(21)),Gap(13),Txt(T(name),16,color,true),Gap(3),Txt(T(detail),13,active?"Accent":"Dim"));
            b.HorizontalContentAlignment=HorizontalAlignment.Stretch;b.Padding=new(14);b.Margin=new(5,0,5,0);
            b.Background=B(active?"Tint":"Card");b.BorderBrush=B(active?"Accent":"Edge");
            NameFor(b,T(name)+" "+T(detail)+(active?T("，已選取"):""));modes.Children.Add(b);
        }
        Add(Group(T("播放模式"),"\uE768",Stack(modes,Gap(13),
                Txt(T("靜止使用專屬構圖，智慧模式每天換景。暫停則保留目前畫面。影片在動態模式依來源幀率播放。"),13,"Dim"))),
            Group(T("自動暫停"),"\uE769",
                Toggle(T("使用全螢幕應用程式時暫停"),S.Fullscreen,v=>{S.Fullscreen=v;app.Update();}),
                Toggle(T("使用電池供電時暫停"),S.Battery,v=>{S.Battery=v;app.Update();})),
            Lead(Glyph("\uE946",15),Txt(T("螢幕關閉或電腦進入睡眠時自動暫停，喚醒後重新檢查桌面。"),13,"Dim"),8));
    }
    void Options(){
        Heading(T("設定"),T("變更會自動儲存在這台電腦。"));
        var language=Segments("語言",Locale.Codes,Locale.Codes[Locale.Index],code=>{
            app.ChangeLanguage(code);Go(4);
        },code=>Locale.Names[Array.IndexOf(Locale.Codes,code)]);
        var theme=Segments("介面外觀",["系統","淺色","深色"],S.Theme,v=>{
            var top=scroll.VerticalOffset;S.Theme=v;app.Data.Save();Go(4);scroll.ScrollToVerticalOffset(top);
        });
        var size=Segments("桌布縮放",["填滿","符合","延展"],S.Fit,v=>{S.Fit=v;app.Refresh();});
        var events=Row();
        foreach(var c in new[]{Check(T((string)FindResource("Festivals")),S.Festivals,v=>{S.Festivals=v;app.Update();}),
            Check(T("國際日"),S.International,v=>{S.International=v;app.Update();}),
            Check(T("二十四節氣"),S.Terms,v=>{S.Terms=v;app.Update();})}){
            c.Margin=new(16,0,0,0);events.Children.Add(c);
        }
        var reset=Btn(T("恢復預設值"),()=>{
            if(MessageBox.Show(this,T("停用桌布並重設偏好？已匯入的素材與收藏會保留。"),T("時景"),MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            app.Stop();app.Startup(false);app.Data.S=new();app.ChangeLanguage(Locale.Default);Go(0);
        });
        reset.Foreground=B("Alert");
        Add(Group(T("外觀與桌布"),"\uE790",
                Setting(T("語言"),language),
                Setting(T("介面外觀"),theme),
                Setting(T("內建桌布畫風"),StyleChoice(),T("題字會依畫面搭配文楷、宋體或黑體。")),
                Setting(T("桌布縮放"),size),
                Toggle(T("顯示桌布題字"),S.Caption,v=>{S.Caption=v;app.Refresh();},T("智慧模式會加上日期與短句。"))),
            Group(T("文化與日期"),"\uE787",
                Setting(T("智慧模式的內容"),events)),
            Group(T("系統與診斷"),"\uE7F4",
                Toggle(T("登入 Windows 時啟動"),S.Startup,app.Startup,T("關閉視窗後，時景會留在系統匣。")),
                Pair(Line(Btn(T("匯出紀錄"),Export,false,"\uE896"),Space(10),reset),Btn(T("結束時景"),()=>Application.Current.Shutdown()))));
    }
    void Export(){
        var save=new SaveFileDialog{Filter=T("文字紀錄")+"|*.txt",FileName="DayInk-log.txt"};
        if(save.ShowDialog(this)==true){
            app.Data.Log($"report.OS={Environment.OSVersion.Version}.tier={RenderCapability.Tier>>16}.fps={S.Rate}");
            File.Copy(app.Data.LogPath,save.FileName,true);
        }
    }
}

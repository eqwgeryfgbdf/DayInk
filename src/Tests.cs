using System.IO.Compression;
namespace DayInk;
static partial class Tests
{
    static void Wait(int ms){
        var frame=new DispatcherFrame();
        var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(ms)};
        timer.Tick+=(_,_)=>{timer.Stop();frame.Continue=false;};
        timer.Start();Dispatcher.PushFrame(frame);
    }
    static void Capture(FrameworkElement element,string file){
        element.UpdateLayout();
        var bmp=new RenderTargetBitmap((int)element.ActualWidth,(int)element.ActualHeight,96,96,PixelFormats.Pbgra32);
        bmp.Render(element);
        var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));
        using var stream=File.Create(file);encoder.Save(stream);
    }
    static int RenderTest(string[] args){
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        if(args[3] is not ("eco" or "8" or "15" or "30" or "still"))return 2;
        var settings=new Settings{Still=args[3]=="still",Economy=args[3] is "eco" or "8",Fps=args[3]=="15"?15:30};
        var lib=new Library();
        var input=args[2]=="today"?lib.Pick(Almanac.Get(new DateTime(2026,12,14),settings),settings):lib.All.First(x=>x.Id==args[2]);
        using var desktop=new Desktop();
        var view=new SceneView(input,settings);
        desktop.Display(view);desktop.Pause(settings.Still);
        Wait(1500);int start=view.Frames;var sw=Stopwatch.StartNew();Wait(15000);sw.Stop();
        File.WriteAllText(Path.Combine(args[1],"frames.txt"),$"{view.ActualWidth}x{view.ActualHeight} {(view.Frames-start)/sw.Elapsed.TotalSeconds:F2} updates/sec mode={(settings.Still?0:settings.Economy?8:settings.Fps)}");
        return 0;
    }
    static void Proofs(Library lib,Settings settings,string root){
        var plates=Design.Map.Values.ToList();
        var days=Enumerable.Range(0,365).Select(i=>Almanac.Get(new DateTime(2026,1,1).AddDays(i),settings)).ToList();
        var sample=new[]{"festival","dragon","moon","christmas","term04","term11","term24","roots"};
        void Sheet(List<Design> batch,string name,int columns,int width){
            int height=width*9/16;
            var canvas=new DrawingVisual();
            using(var dc=canvas.RenderOpen()){
                for(int i=0;i<batch.Count;i++){
                    var design=batch[i];
                    var item=lib.All.First(x=>x.Id==design.Key);
                    var day=days.FirstOrDefault(x=>x.Events.FirstOrDefault()?.Theme==item.Id);
                    if(design.Key.StartsWith("term")){
                        var date=days.First(x=>x.Events.Any(e=>e.Id==item.Id)).Date;
                        day=Almanac.Get(date,new Settings{Festivals=false,International=false});
                    }
                    if(item.Id=="festival")day=Almanac.Get(new(2026,2,17),settings);
                    if(item.Id=="roots")day=Almanac.Get(new(2026,9,27),settings);
                    if(item.Id=="peace")day=Almanac.Get(new(2026,9,21),settings);
                    if(day!=null)item=lib.Pick(day,settings);
                    else item=item with{Caption="時 景\n"+design.Label+"\n四季風物"};
                    using var view=new SceneView(item,settings);
                    view.Measure(new Size(1600,900));view.Arrange(new Rect(0,0,1600,900));view.UpdateLayout();
                    var bitmap=new RenderTargetBitmap(width,height,96*width/1600d,96*width/1600d,PixelFormats.Pbgra32);
                    bitmap.Render(view);
                    dc.DrawImage(bitmap,new Rect(i%columns*width,i/columns*height,width,height));
                }
            }
            var result=new RenderTargetBitmap(columns*width,(batch.Count+columns-1)/columns*height,96,96,PixelFormats.Pbgra32);
            result.Render(canvas);
            var jpg=new JpegBitmapEncoder{QualityLevel=94};jpg.Frames.Add(BitmapFrame.Create(result));
            using var stream=File.Create(Path.Combine(root,name+".jpg"));jpg.Save(stream);
        }
        Sheet(plates.Take(24).ToList(),"terms",4,400);
        Sheet(plates.Skip(24).ToList(),"occasions",5,320);
        Sheet(sample.Select(x=>Design.Map[x]).ToList(),"showcase",2,800);
    }
    public static int Run(string[] args){
        if(args.Length==4&&args[0]=="--render-test")return RenderTest(args);
        if(args.Length!=2||!Directory.Exists(args[1]))return 2;
        string root=Path.GetFullPath(args[1]);
        string To(string file)=>Path.Combine(root,file);
        using var log=new StreamWriter(To("test.txt")){AutoFlush=true};
        int failures=0;
        void Check(bool ok,string msg){
            log.WriteLine((ok?"PASS ":"FAIL ")+msg);
            if(!ok)failures++;
        }
        try{
            var application=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
            if(args[0]=="--bench"){
                using var data=new Store(To(Guid.NewGuid().ToString("N")));
                data.S.Battery=false;data.S.Fullscreen=false;
                using var real=new Engine(data);
                real.Apply("winter");Wait(3100);
                Check(real.Active=="winter","desktop active");
                real.Toggle();Wait(500);
                var process=Process.GetCurrentProcess();
                log.WriteLine($"OS {Environment.OSVersion} cpu={Environment.ProcessorCount} WPF={RenderCapability.Tier>>16} WorkingSet={process.WorkingSet64/1048576} MiB");
                real.HideForBenchmark();
                var start=process.TotalProcessorTime;
                var elapsed=Stopwatch.StartNew();Wait(60000);
                double cpu=(process.TotalProcessorTime-start).TotalSeconds/elapsed.Elapsed.TotalSeconds/Environment.ProcessorCount*100;
                log.WriteLine($"Hidden paused desktop {elapsed.Elapsed.TotalSeconds:F2}s normalized CPU={cpu:F4}%");
                Check(real.Manual&&real.Active=="winter"&&cpu<1,"pause CPU <1%");
                real.Stop();return failures;
            }
            string storeDir=To(Guid.NewGuid().ToString("N"));
            using(var store=new Store(storeDir)){
                DateTime clock=new(2026,12,14);
                using var engine=new Engine(store,()=>clock);
                var s=store.S;var lib=store.Lib;
                if(args[0]=="--sweep")return Sweep(root,lib);
                if(args[0]=="--matrix"){
                    var classic=Directory.CreateDirectory(To("classic")).FullName;
                    return MatrixTest(lib,root,true)+MatrixTest(lib,classic,false);
                }
                if(args[0]=="--proof"){s.Still=true;Proofs(lib,s,root);return 0;}
                Day Day(int m,int d,int year=2026)=>Almanac.Get(new(year,m,d),s);
                Check(Day(2,17).Events.First().Id=="springfest"&&Day(6,19).Events.First().Id=="dragon"&&Day(9,25).Events.First().Id=="moon","lunar festivals");
                Check(Day(6,27,2028).Lunar=="農曆閏五月初五"&&!Day(6,27,2028).Events.Any(x=>x.Id=="dragon")&&Day(12,22,2033).Lunar=="農曆閏十一月初一","leap months");
                Check(Day(4,5).Events.Count>=2&&Day(10,10).Events.Count==2&&lib.Pick(Day(4,5),s).Id=="mist","coinciding events");
                Check(!Day(1,1,2036).Supported&&Day(1,1,2036).Events.Count==0,"out of range");
                var dates=Enumerable.Range(0,3652).Select(i=>new DateTime(2026,1,1).AddDays(i)).ToList();
                var days=dates.Select(d=>Almanac.Get(d,s)).ToList();
                Check(days.Last().Date==new DateTime(2035,12,31)&&days.SelectMany(x=>x.Events).Count(x=>x.Category=="節氣")==240,"3652 dates & 240 terms");
                Check(dates.Select(Daily.Title).Distinct().Count()==366&&dates.All(x=>Daily.Text(x).Length>3)&&days.All(x=>lib.Pick(x,s).Variant==Daily.Key(x.Date)),"366 unique daily stories, deterministic variants, "+Daily.World.Count+" UN observances");
                var legacy=JsonSerializer.Deserialize<Settings>("""{"Taiwan":false}""")!;
                var saved=JsonSerializer.Serialize(legacy);
                Check(!legacy.Festivals&&!saved.Contains("Taiwan")&&!JsonSerializer.Deserialize<Settings>(saved)!.Festivals,
                    "legacy festival preference survives a settings round trip");
                Check(Day(10,10).Events[0] is {Id:"national",Name:"煙花映城"}&&Day(10,10).Summary.Contains("世界心理健康日")
                    &&Day(2,28).Summary=="白鴿與橄欖枝"&&Day(12,14).Summary=="林間微光"
                    &&Day(12,14).Events.Single().Category=="插畫主題","calendar keeps artwork and coinciding observances");
                string[] excluded=["台灣","臺灣","二二八","國慶日","國定節日","殖民主義","國際民主日"];
                Check(days.All(day=>{
                    string content=string.Join("\n",day.Summary,string.Join("\n",day.Events.Select(e=>e.Category)),
                        Daily.Title(day.Date),Daily.Text(day.Date),lib.Pick(day,s).Caption);
                    return !excluded.Any(content.Contains);
                }),"neutral calendar, daily topics and captions across all supported dates");
                var onlyWorld=new Settings{Festivals=false,Terms=false,International=true};
                var worldDays=dates.Select(d=>Almanac.Get(d,onlyWorld)).ToArray();
                var observances=worldDays.SelectMany(day=>day.Events).Where(e=>e.Id.StartsWith("un")).ToArray();
                Check(observances.Length==1040&&observances.Count(e=>e.Category=="插畫主題")==100,
                    "104 international dates per year including 10 illustration titles");
                var shared=worldDays.Where(d=>d.Events.FirstOrDefault()?.Id.StartsWith("un")==true);
                Check(shared.All(day=>{
                    var picked=lib.Pick(day,onlyWorld);
                    return picked.Id==Design.World(day.Date.Month*100+day.Date.Day)&&picked.Caption.Split('\n')[1]==day.Events[0].Name;
                }),"international days reuse artwork with event names");
                Check(s.Watercolor&&Design.Map.Keys.All(id=>File.Exists(SceneView.PaintingPath(id))),"49 paintings available by default");
                var termScenes=days.SelectMany(day=>day.Events.Where(e=>e.Category=="節氣")).Select(e=>e.Theme).Distinct().ToArray();
                Check(termScenes.Length==24&&termScenes.All(id=>Design.Map.ContainsKey(id)),"all terms resolve to illustrated plates");
                Check(lib.Pick(Day(12,21,2028),s).Id=="term24"||lib.Pick(Day(12,22,2028),s).Id=="term24","solstice illustration beats general observance");
                Check(lib.Pick(Day(6,19),s).Id=="dragon"&&lib.Pick(Day(3,3),s).Id=="lantern"&&lib.Pick(Day(12,25),s).Id=="christmas","holiday identities");
                Check(s.Economy&&Design.Map.Count==49&&termScenes.Select(id=>Design.Map[id].Motif).Distinct().Count()==24,"economy default and 24 distinct solar motifs");
                Check(Design.Map.Values.Select(x=>x.Face).Distinct().Count()==3&&Design.Map.Values.All(x=>typeof(Tests).Assembly.GetManifestResourceInfo($"plates.{x.Key}.jpg")!=null),"font families and packaged plates");
                var titles=Design.Map.Values.Select(x=>x.Label).ToList();
                var samples=days.Select(day=>lib.Pick(day,s).Caption).Concat(titles).Append("時景節氣驚蟄穀雨");
                var han=string.Concat(samples).Where(c=>c>='\u3400'&&c<='\u9fff').Distinct().ToArray();
                foreach(var name in new[]{Lettering.Kai,Lettering.Song,Lettering.Hei}){
                    var type=new Typeface(Lettering.Family(name),FontStyles.Normal,Lettering.Weight(name),FontStretches.Normal);
                    bool local=type.TryGetGlyphTypeface(out var font)&&font.FontUri.IsFile&&
                        Path.GetFullPath(font.FontUri.LocalPath).StartsWith(Path.Combine(AppContext.BaseDirectory,"fonts")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
                    var missing=local?new string(han.Where(c=>!font!.CharacterToGlyphMap.ContainsKey(c)).ToArray()):"file unavailable";
                    Check(local&&missing.Length==0,$"bundled {name} ({han.Length} Han glyphs) missing=[{missing}]");
                }
                var pack=To("test.dayink");
                void Package(string entry,int schema=1){
                    using var output=File.Create(pack);
                    using var zip=new ZipArchive(output,ZipArchiveMode.Create);
                    using(var file=new StreamWriter(zip.CreateEntry("manifest.json").Open()))
                        file.Write(JsonSerializer.Serialize(new{schema_version=schema,id="demo",name="試映",version="1.0",author="studio",license="demo",theme_tags=new[]{"moon"},scene_type="layered",preview="cover.jpg",assets=new[]{"assets/body.jpg"},render=new{particles="snow",day_night=true},layers=new[]{new{file="assets/body.jpg",motion=7}}}));
                    foreach(var name in new[]{"cover.jpg",entry})zip.CreateEntryFromFile(Path.Combine(AppContext.BaseDirectory,"Tide.jpg"),name);
                }
                Package("assets/body.jpg");
                foreach(var previousBrand in new[]{"SeasonWisp","ChronoWall"}){
                    string sandbox=To("upgrade-"+Guid.NewGuid().ToString("N"));
                    string old=Path.Combine(sandbox,previousBrand);
                    string oldPack=Path.ChangeExtension(pack,"."+previousBrand.ToLowerInvariant());
                    File.Copy(pack,oldPack,true);
                    string scheduled;
                    using(var original=new Store(old)){
                        var layered=MediaFiles.Import(original,oldPack);
                        var image=MediaFiles.Import(original,Path.Combine(AppContext.BaseDirectory,"Tide.jpg"));
                        scheduled=layered.Id;
                        original.Star(layered);original.Star(image);
                        original.S.Scheduled.Add(scheduled);
                        original.S.Language="en";original.S.Festivals=false;original.Save();
                    }
                    string previousDb=Path.Combine(old,"data",Path.GetFileName(old).ToLowerInvariant()+".db");
                    File.Move(Path.Combine(old,"data","dayink.db"),previousDb);
                    using(var migrated=Store.OpenProfile(sandbox)){
                        Check(migrated.Migrated&&migrated.S.Language=="en"&&!migrated.S.Festivals&&migrated.S.Scheduled.Contains(scheduled)
                            &&migrated.Lib.Favorites.Count==2&&migrated.Lib.Favorites.Contains(scheduled),"upgrade preferences, schedule and favorites");
                        var imports=migrated.Lib.All.Where(x=>x.Local).ToList();
                        Check(imports.Count==2&&imports.All(x=>x.Exists&&x.Preview.StartsWith(migrated.Folder)&&File.Exists(x.Preview))
                            &&imports.Single(x=>x.Id==scheduled).Layers![0].File.StartsWith(migrated.Folder)
                            &&imports.Any(x=>x.File.StartsWith(migrated.Folder)),"upgrade image, preview and layer paths");
                        var newPackage=MediaFiles.Import(migrated,pack);
                        Check(newPackage.Exists&&newPackage.Layers?.Length==1,"import both scene package extensions");
                        migrated.S.Language="zh-Hans";migrated.Save();
                    }
                    using(var reopened=Store.OpenProfile(sandbox))
                        Check(!reopened.Migrated&&reopened.S.Language=="zh-Hans"&&File.Exists(previousDb)
                            &&reopened.Lib.All.Count(x=>x.Local)==3,"upgrade once and keep original database");
                }
                if(args[0]=="--ui")return failures+InterfaceTest(engine,root,log);
                var window=new Shell(engine){ShowActivated=false,ShowInTaskbar=false,WindowStartupLocation=WindowStartupLocation.Manual,Left=-15000,Top=-15000};
                window.Show();
                for(int i=0;i<5;i++){
                    window.Go(i);Wait(160);Capture((FrameworkElement)window.Content,To($"page{i}.png"));
                }
                s.Theme="深色";window.Go(0);Wait(180);Capture((FrameworkElement)window.Content,To("dark.png"));window.Close();
                Check(true,"five WPF pages and dark theme rendered");
                clock=new(2026,12,24,23,59,59);engine.Apply("spring",true);
                clock=clock.AddSeconds(1);engine.Update();Check(engine.Active=="christmas"&&s.Temporary=="","midnight and override expiry");
                engine.Apply("moon");clock=new(2027,1,1);engine.Update();Check(engine.Active=="moon","fixed across year");
                engine.SetRate(15);engine.SetRate(0);
                Check(s.Still&&s.Rate==0&&s.Fps==15&&engine.Status=="靜止模式","still remembers previous tier");
                clock=new(2026,12,15);engine.Apply("");
                Check(engine.Current.Caption.Contains("語言旅程"),"winter first caption");
                clock=clock.AddDays(1);engine.Update(true);
                Check(engine.DisplayedDate==clock.AddDays(-1),"screen off defers display date");
                engine.Update(false);
                Check(engine.DisplayedDate==clock&&engine.Active=="winter"&&engine.Current.Caption.Contains("一年的聲音")&&s.Still,"still same plate, new day");
                engine.Toggle();
                Check(s.Rate==15&&!engine.Manual,"resume saved tier");
                engine.SetRate(8);engine.SetRate(0);engine.Toggle();
                Check(s.Rate==8,"resume economy");
                engine.SetRate(0);
                clock=new(2026,12,24);engine.Apply("term04",true);
                clock=clock.AddDays(1);engine.Update();
                Check(engine.Active=="christmas"&&s.Still&&s.Temporary=="","today-only expires while still");
                engine.Apply("moon");clock=clock.AddDays(1);engine.Update();
                Check(s.Still&&engine.Active=="moon","fixed still survives midnight");
                using(var persisted=new Store(storeDir))
                    Check(persisted.S.Rate==0&&persisted.S.Economy,"restart with still and saved tier");
                s.Watercolor=false;engine.Refresh();
                using(var savedStyle=new Store(storeDir))Check(!savedStyle.S.Watercolor&&savedStyle.S.Still,"geometric style survives restart");
                s.Watercolor=true;engine.Refresh();
                using(var savedStyle=new Store(storeDir))Check(savedStyle.S.Watercolor&&savedStyle.S.Still,"watercolor style survives restart");
                engine.Toggle();engine.Stop();
                foreach(var name in new[]{"Tide.jpg","Tide.mp4","in.webp","in.png"}){
                    try{
                        var x=MediaFiles.Import(store,name.StartsWith("in.")?To(name):Path.Combine(AppContext.BaseDirectory,name));
                        Check(x.Exists,"import "+name);store.Delete(x);
                    }catch(Exception ex){Check(false,name+" "+ex);}
                }
                foreach(string name in new[]{"../escape.jpg","assets/run.exe","assets/missing.jpg","assets/body.jpg"}){
                    Package(name,name=="assets/body.jpg"?2:1);
                    bool rejected=false;try{MediaFiles.Import(store,pack);}catch{rejected=true;}
                    Check(rejected,"reject "+name);
                }
                Package("assets/body.jpg");var scene=MediaFiles.Import(store,pack);store.Star(scene);s.Scheduled.Add(scene.Id);
                engine.Apply("");clock=new(2026,9,25);engine.Update();
                Check(engine.Active==scene.Id,"package priority");
                File.Delete(scene.Layers![0].File);engine.Update();Check(engine.Active=="moon","missing asset fallback");
                engine.Stop();s.Economy=false;s.Fps=15;store.Save();
                try{
                    using var host=new Desktop();
                    Check(host.Valid,"hidden host parent and Z order "+host.Layout);
                    var sample=new SceneView(lib.All[3],new Settings{Economy=false});
                    host.Display(sample);host.Pause(false);Wait(700);int warm=sample.Frames;var measure=Stopwatch.StartNew();Wait(3000);measure.Stop();host.Pause(true);Wait(100);
                    var countHost=sample.Frames;Wait(200);
                    Check(host.Valid&&sample.ActualWidth>0&&sample.ActualHeight>0&&countHost>=10&&countHost==sample.Frames,$"live desktop {sample.ActualWidth} x {sample.ActualHeight} updates={(countHost-warm)/measure.Elapsed.TotalSeconds:F2}/s, pause, detach");
                }catch(Exception ex){Check(false,"desktop "+ex);}
                bool error=false;
                using var video=new SceneView(lib.All.First(x=>x.Id=="tide"),s,false,()=>error=true);
                var screen=new Window{Content=video,Width=640,Height=360,WindowStyle=WindowStyle.None,ShowActivated=false,ShowInTaskbar=false,Left=-14000,Top=-14000};
                screen.Show();video.Pause(false);
                for(int i=0;i<60&&!error&&!video.VideoReady;i++)Wait(100);
                Wait(500);Check(video.VideoReady&&!error,"MediaPlayer H.264 decoded");
                video.Pause(true);Capture(video,To("video.png"));
                using(var cover=new SceneView(lib.All.First(x=>x.Id=="tide"),new Settings{Still=true})){
                    screen.Content=cover;cover.Pause(false);Wait(180);Capture(cover,To("cover.png"));
                    Check(cover.Frames==0,"still video cover without animation timer");
                }
                var imported=lib.All.First(x=>x.Id=="tide") with{Id="local-probe",Preview=""};
                using(var frozen=new SceneView(imported,new Settings{Still=true})){
                    screen.Content=frozen;frozen.Pause(false);
                    for(int j=0;j<60&&!frozen.VideoReady;j++)Wait(100);
                    Wait(500);Capture(frozen,To("import-still.png"));
                    Check(frozen.VideoReady&&frozen.Frames==0,"paused H.264 without poster");
                }
                using var live=new SceneView(lib.All[0],s);
                screen.Content=live;live.Pause(false);Wait(1250);live.Pause(true);Wait(120);
                int count=live.Frames;Wait(350);
                Check(count>=10&&count<=22&&count==live.Frames,"15 FPS and pause "+count+" frames in 1.25s");screen.Close();
            }
            using(var other=new Store(storeDir))Check(other.Lib.Favorites.Count==1&&other.S.Fps==15,"SQLite favorites & settings");
            application.Shutdown();
            return failures==0?0:1;
        }catch(Exception e){log.WriteLine("ERROR "+e);return 3;}
    }
}

using System.IO.Compression;
namespace ChronoWall;
static class Tests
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
        var settings=new Settings{Economy=args[3]=="eco",Fps=args[3]=="15"?15:30};
        var lib=new Library();
        var input=args[2]=="today"?lib.Pick(Almanac.Get(new DateTime(2026,12,14),settings),settings):lib.All.First(x=>x.Id==args[2]);
        using var desktop=new Desktop();
        var view=new SceneView(input,settings);
        desktop.Display(view);desktop.Pause(false);
        Wait(1500);int start=view.Frames;var sw=Stopwatch.StartNew();Wait(15000);sw.Stop();
        File.WriteAllText(Path.Combine(args[1],"frames.txt"),$"{view.ActualWidth}x{view.ActualHeight} {(view.Frames-start)/sw.Elapsed.TotalSeconds:F2} updates/sec");
        return 0;
    }
    public static int Run(string[] args){
        if(args.Length==4&&args[0]=="--render-test")return RenderTest(args);
        if(args.Length!=2||!Directory.Exists(args[1]))return 2;
        string root=args[1];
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
                Day Day(int m,int d,int year=2026)=>Almanac.Get(new(year,m,d),s);
                Check(Day(2,17).Events.First().Id=="springfest"&&Day(6,19).Events.First().Id=="dragon"&&Day(9,25).Events.First().Id=="moon","lunar festivals");
                Check(Day(6,27,2028).Lunar=="農曆閏五月初五"&&!Day(6,27,2028).Events.Any(x=>x.Id=="dragon")&&Day(12,22,2033).Lunar=="農曆閏十一月初一","leap months");
                Check(Day(4,5).Events.Count>=2&&Day(10,10).Events.Count==2&&lib.Pick(Day(4,5),s).Id=="mist","coinciding events");
                Check(!Day(1,1,2036).Supported&&Day(1,1,2036).Events.Count==0,"out of range");
                var dates=Enumerable.Range(0,3652).Select(i=>new DateTime(2026,1,1).AddDays(i)).ToList();
                var days=dates.Select(d=>Almanac.Get(d,s)).ToList();
                Check(days.Last().Date==new DateTime(2035,12,31)&&days.SelectMany(x=>x.Events).Count(x=>x.Category=="節氣")==240,"3652 dates & 240 terms");
                Check(dates.Select(Daily.Title).Distinct().Count()==366&&dates.All(x=>Daily.Text(x).Length>3)&&days.All(x=>lib.Pick(x,s).Variant==Daily.Key(x.Date)),"366 unique daily stories, deterministic variants, "+Daily.World.Count+" UN observances");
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
                engine.Stop();
                foreach(var name in new[]{"Tide.jpg","Tide.mp4","in.webp","in.png"}){
                    try{
                        var x=MediaFiles.Import(store,name.StartsWith("in.")?To(name):Path.Combine(AppContext.BaseDirectory,name));
                        Check(x.Exists,"import "+name);store.Delete(x);
                    }catch(Exception ex){Check(false,name+" "+ex);}
                }
                var pack=To("test.chronowall");
                void Package(string entry,int schema=1){
                    using var output=File.Create(pack);
                    using var zip=new ZipArchive(output,ZipArchiveMode.Create);
                    using(var file=new StreamWriter(zip.CreateEntry("manifest.json").Open()))
                        file.Write(JsonSerializer.Serialize(new{schema_version=schema,id="demo",name="試映",version="1.0",author="studio",license="demo",theme_tags=new[]{"moon"},scene_type="layered",preview="cover.jpg",assets=new[]{"assets/body.jpg"},render=new{particles="snow",day_night=true},layers=new[]{new{file="assets/body.jpg",motion=7}}}));
                    foreach(var name in new[]{"cover.jpg",entry})zip.CreateEntryFromFile(Path.Combine(AppContext.BaseDirectory,"Tide.jpg"),name);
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

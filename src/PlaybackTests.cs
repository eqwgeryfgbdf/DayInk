namespace ChronoWall;
static partial class Tests
{
    // Keep the same desktop host throughout the run. Use a fresh view per tier
    // like the real settings switch, with a short warm-up after each change.
    static int Sweep(string root,Library lib){
        using var desktop=new Desktop();
        using var log=new StreamWriter(Path.Combine(root,"timings.csv")){AutoFlush=true};
        log.WriteLine("Id,Fps,Sample,StartTicks,EndTicks,Updates,CPUmsPerSec,MemoryMiB");
        var settings=new Settings();
        using var process=Process.GetCurrentProcess();
        foreach(var id in new[]{"term04","term13","term23","winter","lantern","term19","autumn"}){
            var scene=lib.All.Single(s=>s.Id==id);
            foreach(int rate in new[]{30,0,8,15}){
                settings.ChooseRate(rate);
                var v=new SceneView(scene,settings);
                desktop.Display(v);desktop.Pause(settings.Still);
                Wait(550);
                for(int sample=1;sample<=3;sample++){
                    var start=DateTime.UtcNow.Ticks;
                    int first=v.Frames;
                    var cpu=process.TotalProcessorTime;
                    Wait(1840);
                    process.Refresh();
                    var end=DateTime.UtcNow.Ticks;
                    double duration=(end-start)/1e7;
                    double cost=(process.TotalProcessorTime-cpu).TotalMilliseconds/duration;
                    log.WriteLine(FormattableString.Invariant($"{id},{rate},{sample},{start},{end},{(v.Frames-first)/duration:F3},{cost:F3},{process.WorkingSet64/1048576d:F1}"));
                }
                desktop.Pause(true);
                int stopped=v.Frames;Wait(100);
                if(stopped!=v.Frames||!desktop.Valid)return 1;
            }
        }
        return 0;
    }
}

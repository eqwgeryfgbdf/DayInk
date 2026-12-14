using System.Security.Cryptography;
namespace ChronoWall;

static partial class Tests
{
    static string Fingerprint(SceneView v,int width,int height,out RenderTargetBitmap shot){
        shot=new(width,height,96,96,PixelFormats.Pbgra32);
        shot.Render(v);
        var bytes=new byte[width*height*4];
        shot.CopyPixels(bytes,width*4,0);
        return Convert.ToHexString(SHA256.HashData(bytes));
    }
    static void SizeView(SceneView view,int w,int h){
        view.Measure(new Size(w,h));view.Arrange(new Rect(0,0,w,h));view.UpdateLayout();
    }
    static void SaveSheet(DrawingVisual sheet,string file,int w,int h){
        var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);bmp.Render(sheet);
        var enc=new JpegBitmapEncoder{QualityLevel=93};enc.Frames.Add(BitmapFrame.Create(bmp));
        using var stream=File.Create(file);enc.Save(stream);
    }
    static int MatrixTest(Library lib,string root,bool watercolor){
        int failures=0;
        using var csv=new StreamWriter(Path.Combine(root,"matrix.csv"));
        csv.WriteLine("Id,Title,Fps,Steps,UniqueSamples,LoopClosed,TitleInBounds,TierDistinct,Result");
        using var layouts=new StreamWriter(Path.Combine(root,"layouts.csv"));
        layouts.WriteLine("Id,Fit,Width,Height,TitleInBounds");
        var samples=new DrawingVisual();
        using(var frames=samples.RenderOpen()){
            int row=0;
            foreach(var d in Design.Map.Values){
                var scene=lib.All.First(x=>x.Id==d.Key) with{Variant=210,Caption=$"09 · 25\n{(d.Key=="space"?"女性與女孩參與科學國際日":d.Label)}\n遠近留白，四時光影"};
                var fingerprints=new HashSet<string>();
                bool show=d.Key is "term04" or "term13" or "lantern" or "term23" or "winter" or "dragon" or "play" or "space";
                foreach(int rate in new[]{0,8,15,30}){
                    var prefs=new Settings{Watercolor=watercolor};prefs.ChooseRate(rate);
                    using var v=new SceneView(scene,prefs);
                    const int w=384,h=216;
                    SizeView(v,w,h);
                    var unique=new HashSet<string>();
                    var alignedSamples=new List<string>();
                    string first="",last="";
                    int steps=(int)Illustration.Period*Math.Max(1,rate);
                    for(int i=0;i<=steps;i++)v.Sample(i*Illustration.Period/steps);
                    // Compare identical half-second poses, including the midpoint of each paddle stroke.
                    for(int i=0;i<=24;i++){
                        v.Sample(i*.5);
                        last=Fingerprint(v,w,h,out var shot);
                        if(i==0)first=last;
                        unique.Add(last);
                        alignedSamples.Add(last);
                        if(show&&rate==30&&i%3==0&&i<24)frames.DrawImage(shot,new Rect(i/3*288,row*162,288,162));
                    }
                    bool contained=new Rect(0,0,w,h).Contains(v.VisibleWords)&&!v.VisibleWords.IsEmpty;
                    bool distinct=fingerprints.Add(string.Join("-",alignedSamples));
                    bool ok=v.Painted==watercolor&&contained&&distinct&&first==last&&(rate==0?unique.Count==1:unique.Count>1);
                    csv.WriteLine($"{d.Key},{d.Label},{rate},{steps},{unique.Count},{first==last},{contained},{distinct},{(ok?"PASS":"FAIL")}");
                    if(!ok)failures++;
                }
                if(show)row++;
                foreach(string fit in new[]{"填滿","符合","延展"}){
                    using var view=new SceneView(scene,new Settings{Still=true,Fit=fit,Watercolor=watercolor});
                    foreach(var (w,h) in new[]{(360,640),(840,360),(480,270)}){
                        SizeView(view,w,h);
                        bool inside=new Rect(0,0,w,h).Contains(view.VisibleWords)&&!view.VisibleWords.IsEmpty;
                        layouts.WriteLine($"{d.Key},{fit},{w},{h},{inside}");
                        if(!inside)failures++;
                        if(fit=="填滿"&&d.Key is "space" or "term04")Capture(view,Path.Combine(root,$"{d.Key}-{w}.png"));
                    }
                }
            }
        }
        SaveSheet(samples,Path.Combine(root,"motion.jpg"),2304,1296);
        return failures==0?0:1;
    }
}

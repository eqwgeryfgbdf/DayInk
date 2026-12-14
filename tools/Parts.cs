using System.IO;
using static System.Math;
namespace ChronoWall;
partial class Studio
{
    // Render independently moving objects once, with two logical pixels of bleed.
    // The embedded filename carries the crop origin in art coordinates.
    void Part(int index,Action paint){
        var parent=d;
        var v=new DrawingVisual();
        using(var child=v.RenderOpen()){d=child;paint();}
        d=parent;
        Rect box=v.ContentBounds;
        int x=(int)Floor(box.Left)-2,y=(int)Floor(box.Top)-2;
        var layer=new DrawingVisual();
        using(var context=layer.RenderOpen()){
            context.PushTransform(new MatrixTransform(1.5,0,0,1.5,-x*1.5,-y*1.5));
            context.DrawDrawing(v.Drawing);context.Pop();
        }
        var image=new RenderTargetBitmap((int)Ceiling((box.Right-x+2)*1.5),(int)Ceiling((box.Bottom-y+2)*1.5),96,96,PixelFormats.Pbgra32);
        image.Render(layer);
        var png=new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(image));
        Directory.CreateDirectory("assets/parts");
        using var file=File.Create($"assets/parts/{style.Key}.{index:D2}.{x}.{y}.png");
        png.Save(file);
    }
}

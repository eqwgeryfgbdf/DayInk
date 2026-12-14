using static System.Math;
namespace ChronoWall;

sealed partial class Illustration
{
    sealed record Part(int Index,BitmapSource Image,Rect Box);
    static readonly ILookup<string,string> Resources=typeof(Illustration).Assembly.GetManifestResourceNames()
        .Where(n=>n.StartsWith("parts.")).OrderBy(n=>n,StringComparer.Ordinal).ToLookup(n=>n.Split('.')[1]);
    Part[]? parts;
    Part ReadPart(string resource){
        var fields=resource.Split('.');
        using var input=typeof(Illustration).Assembly.GetManifestResourceStream(resource)!;
        var image=new BitmapImage();
        image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;image.StreamSource=input;image.EndInit();image.Freeze();
        return new(int.Parse(fields[2]),image,new(int.Parse(fields[3]),int.Parse(fields[4]),image.PixelWidth/1.5,image.PixelHeight/1.5));
    }
    void Objects(){
        parts??=Resources[key].Select(ReadPart).ToArray();
        foreach(var part in parts){
            int i=part.Index;
            Rect box=part.Box;
            double x=box.X+box.Width/2,y=box.Y+box.Height/2;
            double a=0,dx=0,dy=0,sy=1;
            double breeze=Beat(2,.58*i),lift=Beat(1,i*.3);
            switch(key){
                case "term03":case "term16":case "seven":
                    if(key=="seven"?High:Medium){
                        if(High||i==2)sy=1+.33*Beat(6,i);
                        if(key!="seven"){dx=lift*(key=="term03"?42:23);dy=breeze*11;}
                    }
                    break;
                case "term06":
                    if(i==0){x=1198;y=295;if(Medium)a=breeze*6;}
                    else a=Beat(4,i)*13;
                    break;
                case "term10":case "term11":case "term19":
                    y=900;
                    if(Medium)a=(key=="term19"?1.5:1.1)*breeze;break;
                case "term15":case "autumn":
                    y=box.Bottom;if(Medium)a=breeze*3;break;
                case "summer":
                    if(Medium){a=Beat(3)*1.7;dy=Beat(4)*6;}break;
                case "dragon":
                    x=850+i*75;y=514;
                    if(Medium)a=Beat(6)*13;break;
                case "play":
                    if(i==1||Medium){dy=14*Beat(i==1?2:1,i);dx=lift*9;}break;
            }
            if(level!=0){
                var m=Matrix.Identity;
                m.ScaleAt(1,sy,x,y);m.RotateAt(a,x,y);m.Translate(dx,dy);
                dc.PushTransform(new MatrixTransform(m));
            }
            dc.DrawImage(part.Image,box);
            if(level!=0)dc.Pop();
        }
    }
}

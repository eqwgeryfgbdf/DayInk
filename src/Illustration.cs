using static System.Math;
namespace ChronoWall;

// All effects use the original 1600 × 900 art coordinates, before mirroring.
// An integer number of cycles fits in 12 seconds. Level zero is an authored pose.
sealed partial class Illustration(string key,int level)
{
    internal const double Period=12;
    readonly Dictionary<string,SolidColorBrush> paints=new();
    readonly Dictionary<(string,double),Pen> lines=new();
    readonly Dictionary<string,Geometry> paths=new();
    DrawingContext dc=null!;
    double phase;
    bool Medium=>level>=15;
    bool High=>level==30;
    Brush Paint(string color){
        if(!paints.TryGetValue(color,out var b)){
            b=new SolidColorBrush((Color)ColorConverter.ConvertFromString("#"+color));b.Freeze();
            paints[color]=b;
        }
        return b;
    }
    Pen Stroke(string color,double w){
        if(!lines.TryGetValue((color,w),out var pen)){
            pen=new Pen(Paint(color),w);pen.Freeze();lines[(color,w)]=pen;
        }
        return pen;
    }
    void Oval(string color,double x,double y,double w,double h)=>dc.DrawEllipse(Paint(color),null,new(x,y),w,h);
    void Line(string color,double width,double x,double y,double x2,double y2)=>dc.DrawLine(Stroke(color,width),new(x,y),new(x2,y2));
    void Ring(string color,double x,double y,double w,double h,double weight=2)=>dc.DrawEllipse(null,Stroke(color,weight),new(x,y),w,h);
    void Path(string color,string path){
        if(!paths.TryGetValue(path,out var g)){g=Geometry.Parse(path);g.Freeze();paths[path]=g;}
        dc.DrawGeometry(Paint(color),null,g);
    }
    void Pin(double x,double y,double angle=0,double size=1){
        var m=Matrix.Identity;m.Scale(size,size);m.Rotate(angle);m.Translate(x,y);
        dc.PushTransform(new MatrixTransform(m));
    }
    void Fade(double a)=>dc.PushOpacity(Clamp(a,0,1));
    double Beat(int n=1,double offset=0)=>Sin(n*phase*Tau+offset);
    double Cycle(int n=1,double offset=0)=>level==0?(.38+offset)%1:(phase*n+offset)%1;
    void Shine(double x,double y,double size,double light,string color="fffad2"){
        Fade(light);Pin(x,y,0,size);
        Oval("36fff2ae",0,0,18,18);
        Path(color,"M0 -17 Q2 -2 12 0 Q2 2 0 17 Q-2 2 -12 0 Q-2 -2 0 -17");
        dc.Pop();dc.Pop();
    }
    void Drop(double x,double y,double r){
        Oval("6646868b",x+1,y+3,r,r*1.14);
        Oval("9cf3fff7",x,y,r,r*1.07);
        Oval("f9ffffff",x-r*.34,y-r*.4,r*.33,r*.33);
    }
    void Wake(double x,double y,double progress,double width){
        Fade(1-progress);
        Ring("c8fffcdf",x,y,5+progress*width,2+progress*width*.124);
        Ring("7456989c",x,y+3,4+progress*width*.83,1+progress*width*.095,1.4);
        dc.Pop();
    }
    void Haze(double x,double y,double width,string tint="38fff6d8"){
        double u=Beat(1,x*.02);
        Pin(x+u*74,y+Beat(2,x)*6,0,width/300);
        Path(tint,"M-310 10 Q-166 -4 -128 -11 Q-67 -37 0 -9 Q57 -19 131 -4 L314 9 Q127 17 -310 10");
        dc.Pop();
    }
    readonly Dictionary<(string,int),SolidColorBrush> flakes=new();
    readonly Dictionary<(string,int),Pen> rainPens=new();
    SolidColorBrush Particle(string color,int alpha){
        var bucket=(color,alpha);
        if(!flakes.TryGetValue(bucket,out var brush)){
            var c=((SolidColorBrush)Paint(color)).Color;
            c.A=(byte)(c.A*alpha/24);
            brush=new SolidColorBrush(c);brush.Freeze();flakes[bucket]=brush;
        }
        return brush;
    }
    void Flurry(int count,string color,bool rain=false,double scale=1){
        for(int i=0;i<count;i++){
            double k=(i*31%29)/29d;
            double f=(phase*(rain?5+i%3:1+i%2)+i*.61803+.17)%1;
            double x=12+i*437%1580+Beat(2,i)*18,y=-55+f*1010;
            if(rain)x-=f*172;
            double dist=Max(Max(text.Left-x,x-text.Right),Max(text.Top-y,y-text.Bottom));
            if(dist<0)continue;
            // Bake edge opacity into frozen paint. A per-particle opacity group
            // can force the compositor to allocate an intermediate surface.
            int alpha=dist>=45?24:(int)(dist*24/45);
            if(alpha==0)continue;
            var bucket=(color,alpha);
            var brush=Particle(color,alpha);
            if(rain){
                if(!rainPens.TryGetValue(bucket,out var pen)){
                    pen=new Pen(brush,1.5);pen.Freeze();rainPens[bucket]=pen;
                }
                dc.DrawLine(pen,new(x,y),new(x-6,y+28));
            }else dc.DrawEllipse(brush,null,new(x,y),(2+k*3)*scale,(2+k*3)*scale);
        }
    }
    Rect text;
    public void Draw(DrawingContext context,double seconds,Rect caption,bool painted){
        dc=context;text=caption;phase=level==0?0:seconds%Period/Period;
        if(painted){Watercolor();dc=null!;return;}
        Objects();
        switch(key){
            case "term04":
                // The last umbrella rib ends at (1529, 574). One impact per cycle.
                double f=Cycle(5);
                if(level!=0)Flurry(High?93:Medium?60:29,"9beeffff",true);
                Drop(931,324,4);Drop(1398,364,5);
                if(level==0){Drop(1529,578,7);Wake(1438,816,.45,102);}
                else{
                    if(Medium&&f<.34){
                        double fall=f/.34;
                        Drop(1529-92*fall*fall,575+241*fall*fall,6);
                    }
                    if(f>=.34)Wake(1437,816,(f-.34)/.66,121);
                    Wake(1004,783,Cycle(4,.19),92);
                }
                if(High){Haze(742,698,330);Haze(352,543,210);}
                break;
            case "term13":
                dc.PushClip(FanMask);
                Pin(1081+Beat()*32,448,18+Beat(2)*4);
                Line("5530493c",7,-190,-338,214,79);
                for(int i=0;i<12;i++){
                    Pin(-136+i*28,-282+i*29,(i%2==0?84:-28)+5*Beat(2,i),.8+i%3*.22);
                    Path("53364b48","M0 0 Q77 -61 153 -29 Q85 -30 0 0");dc.Pop();
                }
                dc.Pop();
                if(Medium)for(int i=0;i<9;i++){
                    Pin(1112,704,-72+i*13);
                    Fade(.09+.08*Beat(2,i));Path("ffed93","M0 0 L-12 -459 L23 -457Z");dc.Pop();dc.Pop();
                }
                dc.Pop();
                if(High){Pin(1451,338+Beat()*61,-45+Beat()*18);Path("b0376551","M0 0 Q77 -61 153 -29 Q85 -30 0 0");dc.Pop();}
                break;
            case "lantern":
                foreach(var (x,y) in Lamps){
                    Fade(.53+.4*Beat(5,x));Oval("42ffdb78",x,y,79,107);Oval("affff6b0",x,y+64,28,15);dc.Pop();
                }
                if(Medium)for(int i=0;i<(High?6:1);i++){
                    double u=Cycle(1,.137+i*.19);
                    Fade(Sin(PI*u));Pin(801+i*144+Beat(2,i)*27,755-812*u,Beat(1,i)*6,i%2==0?.51:.28);
                    Oval("29ffc45e",0,0,154,154);Path("ed8044","M-72 -85 Q0 -114 72 -85 L46 81 Q0 104 -46 81Z");
                    Oval("ffcb60",0,0,35,90);Oval("ffffd5",0,74,41,10);dc.Pop();dc.Pop();
                }
                break;
            case "term23":
                if(level!=0)Flurry(Medium?62:25,"adfffdee");
                if(Medium)Flurry(23,"ceffffff",false,1.8);
                if(High){
                    double u=Cycle(3);
                    var snow=Particle("b3fffdfa",(int)(24*Sin(u*PI)));
                    for(int i=0;i<17;i++)dc.DrawEllipse(snow,null,new(1296+i*3+u*i*5,638+u*u*171+i),2+u*3,3);
                }
                break;
            case "winter":
                Haze(1145,393,333,"3346638b");
                if(Medium){Haze(1291,570,460);Haze(846,646,219,"27456281");}
                if(High)for(int i=0;i<32;i++){
                    double u=Cycle(2,i*.073);
                    dc.DrawEllipse(Particle("beffffff",(int)(24*Sin(u*PI))),null,new(859+u*601,421+Cos(u*Tau)*31+i*3),6,2);
                }
                break;
            default:Season();break;
        }
        dc=null!;
    }
    static readonly (int,int)[] Lamps=[(995,473),(1373,237)];
    static readonly Geometry FanMask=Geometry.Parse("M1112 704 L669 587 A458 458 0 0 1 1513 486Z");
}

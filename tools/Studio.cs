global using System;
global using System.Windows;
global using System.Windows.Media;
global using System.Windows.Media.Imaging;
global using System.Collections.Generic;
global using System.Linq;
using System.IO;
using System.Globalization;
using static System.Math;
namespace ChronoWall;

// Vector plates authored on a 1600 x 900 canvas. Only the final stills ship with the app.
partial class Studio(Design style)
{
    DrawingContext d=null!;
    readonly Random rand=new(style.Key.Sum(c=>(int)c));
    string A=>style.Color;
    string K=>style.Ink;
    const string W="fff5dc",N="132d43",G="235752";
    string M=>style.Motif;
    static Color C(string s)=>(Color)ColorConverter.ConvertFromString("#"+s)!;
    static Brush B(string s)=>new SolidColorBrush(C(s));
    void O(string fill,double x,double y,double r,double? ry=null)=>d.DrawEllipse(B(fill),null,new(x,y),r,ry??r);
    void Ring(string c,double x,double y,double r,double width=2,double? ry=null)=>d.DrawEllipse(null,new(B(c),width),new(x,y),r,ry??r);
    void R(string fill,double x,double y,double w,double h,double round=0)=>d.DrawRoundedRectangle(B(fill),null,new(x,y,w,h),round,round);
    void P(string c,string path)=>d.DrawGeometry(B(c),null,Geometry.Parse(path));
    void L(string c,double w,double x,double y,double u,double v)=>d.DrawLine(new Pen(B(c),w),new(x,y),new(u,v));
    void Curve(string c,double w,string path)=>d.DrawGeometry(null,new Pen(B(c),w),Geometry.Parse(path));
    void At(double x,double y,double scale,double degrees,Action draw){
        var t=Matrix.Identity;t.Scale(scale,scale);t.Rotate(degrees);t.Translate(x,y);
        d.PushTransform(new MatrixTransform(t));draw();d.Pop();
    }
    void Star(string c,double x,double y,double s)=>At(x,y,s,0,()=>P(c,"M0 -20 Q2 -2 14 0 Q2 2 0 20 Q-2 2 -14 0 Q-2 -2 0 -20"));
    void Stars(int count=150){
        for(int i=0;i<count;i++){
            int x=rand.Next(1600),y=rand.Next(730);
            if(i%13==0)Star("a0ffebbe",x,y,.4+rand.NextDouble()*.5);
            else O("affff4ce",x,y,rand.NextDouble()*2.4);
        }
    }
    void Ridge(string c,int baseline,int amplitude,int phase){
        var p=new StreamGeometry();
        using(var g=p.Open()){
            g.BeginFigure(new(0,900),true,true);
            double a=0;
            for(int x=0;x<=1600;x+=4){
                a=a*.87+rand.NextDouble()*8-4;
                double y=baseline+(Sin(x/154.0+phase)*.65+Cos(x/67.0+phase)*.25+Sin(x/38.0)*.11)*amplitude+a;
                g.LineTo(new(x,y),true,false);
            }
            g.LineTo(new(1600,900),true,false);
        }
        d.DrawGeometry(B(c),null,p);
    }
    void Wave(string c,int y,int height,int phase){
        var p=new StreamGeometry();
        using(var g=p.Open()){
            g.BeginFigure(new(0,900),true,true);
            for(int x=0;x<=1600;x+=5)g.LineTo(new(x,y+Sin(x/107d+phase)*height+Sin(x/58d-phase)*height/3),true,false);
            g.LineTo(new(1600,900),true,false);
        }
        d.DrawGeometry(B(c),null,p);
    }
    void Water(){
        Wave("773c9599",645,25,1);Wave("226880",692,22,4);Wave("164762",769,43,0);
        for(int i=0;i<105;i++)O("66ffefc5",rand.Next(1600),rand.Next(690,900),rand.Next(7,54),rand.Next(1,4));
    }
    void Bird(string c,double x,double y,double s,double angle=0)=>At(x,y,s,angle,()=>
        P(c,"M-102 -47 Q-47 -55 0 -5 Q36 -50 118 -31 Q27 -20 6 11 L-16 38 L-7 13 Q-41 -32 -102 -47"));
    void Rabbit(double x,double y,double scale){
        At(x,y,scale,-5,()=>{
            O("600c2348",4,8,109,13);
            O(W,0,-74,73,82);O("fffafa",-40,-165,62,54);
            O("fffafa",-57,-255,17,82);
            At(0,-255,1,18,()=>{O(W,0,0,20,87);O("e8a8a4",0,-4,7,67);});
            O("eba5a6",-57,-268,6,55);O(N,-72,-170,6);O("ce8e89",-99,-153,5);
            O("fffafa",80,-60,26);O("fffafa",12,-48,57,49);O(W,-39,-14,57,15);
        });
    }
    void Light(double x,double y,double scale,bool floating){
        At(x,y,scale,0,()=>{
            if(!floating)L("592131",4,0,0,0,-650);
            O("20ffb142",0,0,192);O("20ffb142",0,0,149);
            if(floating){
                P("ff9d42","M-86 -99 Q0 -155 86 -99 L53 97 Q0 130 -53 97Z");
                P("ffd171","M-34 -118 L45 -118 L20 108 L-16 104Z");O(W,0,92,52,16);
            }else{
                O("d73524",0,0,123,134);O("f65024",0,0,99,134);O("ff792a",0,0,68,134);O("ffd06e",0,0,36,134);
                for(int i=-2;i<=2;i++)L("f4af48",6,i*6,132,i*8,264-Abs(i)*12);
                for(int i=-1;i<=1;i+=2)R("f7bc5e",-56,i*128-10,112,20,6);
                O("ffc362",0,168,18);
            }
        });
    }
    void WavesOfGold(){
        for(int row=0;row<5;row++)for(int i=-1;i<12;i++){
            int x=160*i+80*(row%2),y=792+48*row;
            O("852139",x,y,83);
            for(int r=20;r<=80;r+=15)Ring("b4ffc770",x,y,r,2);
        }
    }
    void Festival(){
        switch(M){
            case "lantern":
                for(int i=0;i<7;i++)Ring("68fbce78",1125,392,260+i*14,2);
                Light(811,162,.62,false);Light(1416,234,1.05,false);Light(1081,354,1.62,false);
                WavesOfGold();break;
            case "lights":
                Stars();O("ffe6b3",1180,360,203);
                for(int i=0;i<16;i++)Light(rand.Next(660,1570),rand.Next(90,700),.15+rand.NextDouble()*.32,true);
                Light(995,473,.96,true);Light(1373,237,.66,true);
                Ridge("4c2140",754,58,2);Ridge("271b36",835,84,4);break;
            case "boat":
                O("ffe3a5",1150,366,216);Ring("ffdb85",1150,366,237,3);
                for(int i=0;i<4;i++)Bird("af12474c",810+i*62,259-i*27,.24);
                P("bf471d","M690 497 Q921 575 1360 485 L1322 629 Q1000 715 690 497");
                P("f3ae37","M655 458 Q847 573 1366 473 L1362 514 Q881 608 655 458");
                for(int i=0;i<6;i++){
                    int x=850+i*75;
                    O("d43226",x,481,21);R("e3cd84",x-24,504,55,38,6);
                    L("76301c",10,x+40,459,x-41,640);
                    L(W,21,x-35,618,x-57,666);
                }
                P("b53028","M1310 558 Q1390 436 1270 339 L1330 356 L1230 266 L1355 290 L1335 208 L1410 285 L1527 311 L1536 367 L1402 374 L1534 394 L1517 416 L1419 410 Q1418 520 1340 576Z");
                P("ffce4e","M1290 312 L1424 331 L1526 311 L1526 349 L1378 369Z M1328 295 L1261 186 L1364 261 L1363 199 L1400 285Z");
                O(W,1413,304,22);O(N,1419,302,11);
                Curve("ffcf4f",6,"M1506 353 Q1531 462 1583 389");
                Water();break;
            case "moon":case "hare":
                if(M=="moon")Stars();
                O("18fff8c3",1110,413,342);O("28fff8c3",1110,413,297);O(A,1110,413,261);
                for(int i=0;i<7;i++)O("18bd8039",rand.Next(959,1230),rand.Next(236,494),rand.Next(18,56));
                Ridge(M=="moon"?"4d4d7e":"87a6c1",659,86,3);
                Ridge(M=="moon"?"272651":"d5dfed",696,70,1);
                Wave(M=="moon"?"101737":"fff9ea",778,69,1);
                Rabbit(1160,715,M=="moon"?.66:1.17);
                if(M=="moon")Rabbit(1040,724,.43);
                break;
            case "milky":
                for(int i=0;i<2200;i++){
                    double x=rand.Next(600,1720);
                    double y=1480-.92*x+(rand.NextDouble()+rand.NextDouble()-1)*240;
                    O(i%2==0?"98ffe4ba":"7bb4b9fc",x,y,rand.NextDouble()*2.4);
                }
                Star(W,905,319,3);Star(A,1292,580,3.7);
                for(int i=0;i<12;i++)Bird(N,699+i*84,690-Sin(i*.29)*180,.5,.8*i);
                Ridge(N,822,79,7);break;
            case "tree":
                Stars();O("13fffb9f",1120,393,340);
                for(int i=0;i<6;i++){
                    int y=174+i*87;
                    At(1122,y,1+i*.4,0,()=>P(i%2==0?"256a56":"1c5649","M0 0 Q43 79 102 91 Q12 122 -102 91 Q-43 79 0 0"));
                    for(int j=0;j<=i*2;j++)O(j%3==0?"ef674c":"ffdf89",1122+(j-i)*41,y+81+i*32,7+i);
                }
                Star(A,1122,186,3);Star(W,1122,186,1.7);
                Wave("d9e9db",807,42,3);Wave(W,867,48,5);
                for(int i=0;i<4;i++){
                    int x=825+i*115,y=754-(i%2)*42;R(i%2==0?"e04c33":"e2a340",x,y,103,89);R(W,x+41,y,14,89);R(W,x,y+20,103,10);
                }
                break;
            case "pumpkin":
                Stars();O("ffc253",1154,333,237);Ridge("3f204c",617,99,5);
                for(int i=0;i<6;i++)Bird("24142d",840+i*103,244+Sin(i*4)*110,.5,10);
                P("497454","M1014 485 Q1116 427 1037 342 Q1150 334 1121 490Z");
                for(int i=-2;i<=2;i++)O(i%2==0?"e26b23":"ff9437",1083+i*68,584,114,171-Abs(i)*14);
                P("341525","M914 571 L982 494 L1036 583Z M1133 580 L1212 495 L1259 566Z M940 620 L1021 657 L1043 631 L1112 675 L1198 644 L1236 620 Q1095 819 940 620");
                Wave("271531",798,58,2);break;
            case "bowl":
                O("22ffe5b3",1115,459,363);Ring("90f7ddaf",1115,459,340,4);
                P("dae3dc","M796 476 Q806 716 1113 745 Q1418 718 1443 476Z");
                R("e6d5ae",977,718,273,35,11);
                O("fff7d6",1119,478,326,123);O("ce8a52",1119,478,298,100);
                for(int j=0;j<8;j++){
                    double x=1117+Cos(j*.81)*199,y=472+Sin(j*.81)*62;
                    O(j%2==0?W:"f6abb1",x,y,54,45);O("bbfff3da",x+16,y-18,13,6);
                }
                O(W,1110,466,66,52);
                for(int i=0;i<5;i++)At(1000+i*66,358,1,0,()=>Curve("70ffeac9",7,"M0 0 C-58 -61 43 -102 1 -175"));
                break;
        }
    }
    [STAThread] static void Main(string[] args){
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        foreach(string id in args)if(!Design.Map.ContainsKey(id))throw new ArgumentException($"Unknown plate: {id}");
        Directory.CreateDirectory("assets/plates");
        foreach(var s in Design.Map.Values.Where(x=>args.Length==0||args.Contains(x.Key))){
            var studio=new Studio(s);var v=new DrawingVisual();
            using(var dc=v.RenderOpen()){
                studio.d=dc;dc.PushTransform(new ScaleTransform(1.5,1.5));
                dc.DrawRectangle(new LinearGradientBrush(C(s.Sky),C(s.Paper),74),null,new Rect(0,0,1600,900));
                studio.Before();studio.Compose();studio.Finish();dc.Pop();
            }
            int w=2400,h=1350;
            var surface=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);surface.Render(v);
            byte[] bytes=new byte[w*h*4];surface.CopyPixels(bytes,w*4,0);
            uint state=7751;
            for(int i=0;i<bytes.Length;i+=4){
                state=unchecked(1664525*state+1013904223);
                int noise=(int)(state>>28)-7;
                for(int j=0;j<3;j++)bytes[i+j]=(byte)Clamp(bytes[i+j]+noise,0,255);
            }
            var image=BitmapSource.Create(w,h,96,96,PixelFormats.Bgr32,null,bytes,w*4);
            var jpeg=new JpegBitmapEncoder{QualityLevel=91};
            jpeg.Frames.Add(BitmapFrame.Create(image));
            using var file=File.Create($"assets/plates/{s.Key}.jpg");jpeg.Save(file);
            Console.WriteLine(s.Key);
        }
    }
}

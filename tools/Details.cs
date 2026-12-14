using static System.Math;
namespace ChronoWall;

partial class Studio
{
    // Compose in the original (unmirrored) art coordinates. Use a separate
    // random stream so adding details does not move the original landmarks.
    readonly Random fine=new(4917);
    void Aura(double x,double y,double w,double h,string rgb,byte alpha){
        var c=C(rgb); c.A=alpha;
        var edge=c;edge.A=0;
        d.DrawEllipse(new RadialGradientBrush(c,edge),null,new(x,y),w,h);
    }
    void Bank(double y,double amplitude,string hue,int phase){
        var shape=new StreamGeometry();
        using(var g=shape.Open()){
            g.BeginFigure(new(0,900),true,true);
            double drift=0;
            for(int i=0;i<=1600;i+=4){
                drift=drift*.92+fine.NextDouble()*4-2;
                g.LineTo(new(i,y+amplitude*(Sin(i*.008+phase)+.38*Cos(i*.021)+.14*Sin(i*.052))+drift),true,false);
            }
            g.LineTo(new(1600,900),true,false);
        }
        d.DrawGeometry(B(hue),null,shape);
    }
    void Roof(double x,double y,double size,string color)=>At(x,y,size,0,()=>{
        P(color,"M-160 3 Q-70 5 0 -46 Q70 5 160 3 L113 19 L-113 19Z");
        for(int i=-2;i<=2;i++)R(color,i*46-3,17,6,43);
        R(color,-113,55,226,9);
        L(color,6,0,-42,0,-77);
        for(int i=-3;i<=3;i++)R("74ffd99b",i*30-5,26,10,17);
    });
    void RippleField(double x,double y,double width,double height,string color,int n){
        for(int i=0;i<n;i++){
            double u=fine.NextDouble(),v=fine.NextDouble();
            O(color,x+(u-.5)*width,y+v*height,(4+fine.NextDouble()*34)*(.45+v),.5+v*1.5);
        }
    }
    void Clouds(double x,double y,double scale,string hue)=>At(x,y,scale,0,()=>{
        P(hue,"M-273 0 Q-232 -7 -161 -10 Q-128 -48 -92 -36 Q-27 -112 38 -45 Q102 -54 132 -15 Q191 -12 251 -4 L119 4 L-273 4Z");
        L(hue,3,-145,16,311,16);L(hue,2,-234,24,69,24);
    });
    void RainGarden(){
        Aura(1140,311,764,430,"fffedc",175);
        Bank(564,46,"17478282",4);Bank(601,56,"20547a74",0);
        Roof(772,617,.62,"55709187");Roof(772,584,.45,"54709187");
        Roof(486,667,.48,"36668e85");Roof(1531,596,.92,"4c437465");
        Bank(724,22,"4857847c",3);
        R("c8cfdfd6",0,741,1600,170);
        RippleField(800,740,1610,165,"7bfffcea",133);
        RippleField(1200,763,531,125,"2fde753d",75);
        for(int i=0;i<11;i++)Ring("82ffffed",fine.Next(54,1500),fine.Next(748,896),fine.Next(24,88),1.5,fine.Next(3,10));
        for(int i=0;i<78;i++){
            int x=fine.Next(785,1628),y=fine.Next(38,709);
            L("72f4fff8",1,x,y,x-8,y+25);
        }
    }
    void Before(){
        Aura(1102,353,580,540,W,32);
        switch(style.Key){
            case "term04":RainGarden();break;
            case "term13":
                Aura(1008,413,555,453,"ffea9f",128);
                for(int j=0;j<3;j++)At(865+j*314,900,1,j*9-11,()=>{
                    for(int i=0;i<6;i++){
                        R("1958795a",0,-168*i,16,162,5);
                        for(int k=0;k<3;k++)Leaf(0,-168*i,1.4,k*30+(i%2==0?151:0),"1e4b7657");
                    }
                });break;
            case "winter":Bank(533,74,"4656849c",2);Clouds(1200,264,1.2,"68fffdfa");break;
            case "term23":Bank(565,94,"606b82ac",5);Aura(1116,286,490,472,"bfdbfe",86);break;
            case "lantern":Aura(1148,331,680,641,"ff8c52",91);break;
            default:Landscape();break;
        }
    }
    void Finish(){
        switch(style.Key){
            case "term04":case "term13":
                bool fan=M=="fan";
                At(fan?1112:1178,fan?704:540,1,fan?-7:12,()=>{
                    int n=fan?21:9;
                    double sweep=fan?137:166,r=fan?450:345;
                    for(int i=0;i<n;i++)At(0,0,1,-sweep/2+i*sweep/n,()=>{
                        double edge=r*Sin(sweep/n*PI/180);
                        L("dafff4c6",1.5,3,-24,3,-r);
                        for(int k=1;k<=9;k++)L(k<4?"24fff3ac":"22462231",2,0,-16,k*edge/10,-r+19);
                        for(int k=1;k<=3;k++)L("a6ffeab4",1.6,0,-r+25+k*4,edge*.92,-r+29+k*4);
                        if(!fan)for(int k=0;k<9;k++){
                            int y=fine.Next(137,299);double x=fine.NextDouble()*y*.29+4;
                            O("7a783729",x,y*-1,3,4);O("c8fff5c0",x-1,1-y,1.8);
                        }
                    });
                });break;
            case "term23":case "winter":
                RippleField(1241,833,810,64,"64f7fbff",54);
                for(int i=0;i<38;i++){
                    int x=fine.Next(839,1597),y=fine.Next(194,750);
                    if(M=="snow")O("abfffafd",x,y,fine.Next(1,4));
                }
                if(style.Key=="winter")Aura(1100,314,500,292,"ffce79",81);
                else for(int i=0;i<54;i++)O("affff3cb",fine.Next(0,1600),fine.Next(0,225),fine.NextDouble()*2);
                break;
            case "lantern":
                for(int i=0;i<8;i++)Roof(751+109*i,745+19*Sin(i*2),.26+i*.03,"ea372035");
                RippleField(1160,819,802,86,"64ffac65",48);break;
            default:Accents();break;
        }
        // Uncoated paper fibres and soft edge falloff.
        for(int i=0;i<3600;i++){
            double x=fine.Next(1600),y=fine.Next(900);
            L(i%3==0?"123d2430":"21fff8da",.6,x,y,x+fine.Next(2,11),y+fine.Next(-2,3));
        }
        d.DrawRectangle(new RadialGradientBrush(C("00ffefcd"),C("23391e2a")){RadiusX=.82,RadiusY=.82},null,new Rect(0,0,1600,900));
    }
}

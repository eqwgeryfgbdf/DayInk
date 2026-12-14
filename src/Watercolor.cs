using static System.Math;
namespace ChronoWall;

sealed partial class Illustration
{
    // All positions below are in the painting's unmirrored 1600 x 900 space.
    // The backdrop never moves. Far light, middle-distance weather and close
    // accents have independent cycles and the title remains above all of them.
    int Density(int still,int economy,int balanced,int fine)=>level switch{
        0=>still,8=>economy,15=>balanced,_=>fine
    };
    readonly Dictionary<string,RadialGradientBrush> washes=new();
    void Wash(string color,double x,double y,double rx,double ry){
        if(!washes.TryGetValue(color,out var brush)){
            var c=((SolidColorBrush)Paint(color)).Color;
            brush=new RadialGradientBrush(c,Color.FromArgb(0,c.R,c.G,c.B));
            brush.Freeze();washes[color]=brush;
        }
        dc.DrawEllipse(brush,null,new(x,y),rx,ry);
    }
    void Light(double x,double y,double size,string color="60ffe09b"){
        double radius=size*(1+.16*Beat(2,x*.02)+.05*Beat(5,y));
        Wash(color,x,y,radius,radius*.91);
    }
    void Vapor(double x,double y,double span){
        for(int i=0;i<Density(2,1,2,3);i++){
            double dx=Beat(1,2*i+.25)*span*.33;
            Wash("48fff9eb",x+dx+i*67,y+38*i+9*Beat(2,i),span*(1-.12*i),42+i*15);
        }
    }
    // Motes curve under a lateral breeze. Keep a soft clearance around the caption.
    double Clearance(double x,double y)=>text.IsEmpty?1:
        Clamp(Max(Max(text.Left-x,x-text.Right),Max(text.Top-y,y-text.Bottom))/54,0,1);
    void Motes(double x,double y,double width,double height,string color="eaffedaf",bool rise=false){
        for(int i=0;i<Density(8,10,19,32);i++){
            double d=(i*13%23)/23d;
            double u=Cycle(1+i%2,.617*i);
            double px=x+width*Sin(1.713*i)+22*Beat(1,i*4);
            double py=y+height*(rise?1-2*u:Cos(2.487*i))+16*Beat(2,i);
            double energy=(.54+.46*Beat(2+i%4,2.27*i))*Clearance(px,py);
            if(rise)energy*=Sin(u*PI);
            if(energy<.05)continue;
            double size=(.9+d*2.4)*(.6+.6*energy);
            if(i%4==0)Wash("8effdc89",px,py,size*4.7,size*4.7);
            dc.DrawEllipse(Particle(color,(int)(24*energy)),null,new(px,py),size,size);
        }
    }
    void Falling(string color,bool petal=false){
        for(int i=0;i<Density(6,7,13,21);i++){
            double depth=(i*11%19)/19d;
            double u=Cycle(depth>.65?2:1,i*.38197);
            double tilt=Beat(2+i%3,i*2.7);
            double x=720+i*151%934+70*tilt-176*u+32*Beat(3,i);
            double y=1070*u-92+14*Beat(3,i+.71);
            int alpha=(int)(Clearance(x,y)*Min(1,Sin(u*PI)*6)*24);
            if(alpha==0)continue;
            double scale=.34+depth*.69;
            var m=Matrix.Identity;
            m.Scale(scale,scale*(.21+.79*Abs(Beat(3,i))));
            m.Rotate(u*360+tilt*52+i*57);m.Translate(x,y);
            dc.PushTransform(new MatrixTransform(m));
            string outline=petal?"M-11 0 Q-2 -12 10 -7 Q16 -3 10 0 Q14 3 9 6 Q-2 9 -11 0Z":
                "M-16 1 Q-7 -12 9 -5 Q14 -3 20 -6 Q11 11 -4 7 Q-11 5 -16 1";
            if(!paths.TryGetValue(outline,out var leaf)){leaf=Geometry.Parse(outline);leaf.Freeze();paths[outline]=leaf;}
            dc.DrawGeometry(Particle(i%3==0?(petal?"e5fff1df":"e4eba03a"):color,alpha),null,leaf);
            if(depth>.5)Line("8fffe6bb",1,-12,1,petal?4:13,-1);
            dc.Pop();
        }
    }
    void Water(double x,double y,double width,double height){
        for(int i=0;i<Density(14,18,29,45);i++){
            double wave=Beat(2+i%3,i*5.7),d=(Sin(i*5.45)+1)*.5;
            double px=x+width*Cos(3.62*i)*(.35+d*.65)+wave*12;
            double py=y+(d-.5)*height+Beat(3,i)*2;
            int alpha=(int)((12+11*wave)*Clearance(px,py));
            if(alpha<1)continue;
            dc.DrawEllipse(Particle("bafff5cd",alpha),null,new(px,py),2+(4+3*wave)*(1+2*d),.6+d*.9);
        }
    }
    void Rain(double x,double y,int spread){
        Flurry(Density(19,38,65,103),"9bdaf4ff",true);
        if(spread==0)return;
        for(int i=0;i<Density(2,3,5,8);i++){
            double px=x+spread*Sin(i*1.76),py=y+51*Cos(i*2.3);
            double u=Cycle(3+i%3,.14+i*.23);
            if(Clearance(px,py)<1)continue;
            if(u<.21){
                if(Medium)Drop(px,py-79*(1-Pow(u/.21,2)),2.5);
            }else Wake(px,py,(u-.21)/.79,54+8*(i%4));
        }
    }
    void Snowfall(double x,double y){
        Flurry(Density(23,28,48,71),"cafffdfa",false,.64);
        if(Medium||level==0)Flurry(13,"b4fffefa",false,1.42);
        if(High)for(int i=0;i<8;i++){
            double u=Cycle(2,i*.143);
            Wash("d5ffffff",x+455*Sin(5*i)+91*Beat(2,i),y+1050*(u-.5),10,10);
        }
    }
    void Steam(){
        for(int i=0;i<Density(2,2,3,4);i++){
            double u=Cycle(2,i*.27);
            for(int j=0;j<6;j++){
                double a=(u+j*.043)%1;
                double x=1070+i*69+25*Sin(9*a+i)+23*Beat(2,i);
                Wash("26ffedd7",x,458-275*a,(22+35*a)*Sin(PI*a),52*Sin(PI*a));
            }
        }
    }
    void NightSky(){
        for(int i=0;i<Density(12,15,24,36);i++){
            double x=35+i*389%1530,y=25+i*179%505;
            double glow=(.55+.45*Beat(i%4+1,i*1.24))*Clearance(x,y);
            if(glow<.06)continue;
            var b=Particle("eefff5d9",(int)(24*glow));
            double r=.85+i%4*.46;
            dc.DrawEllipse(b,null,new(x,y),r,r);
            if(i%4==1)Wash("8abddfff",x,y,11*glow,11*glow);
        }
        if(High){
            double u=Cycle(1,.04)*7;
            if(u<1){
                double x=975-369*u,y=37+209*u;
                Fade(Sin(u*PI));Line("dcfffbd2",2,x,y,x+47,y-26);Line("88fdf7ff",1,x,y,x+99,y-56);dc.Pop();
            }
        }
    }
    void SkyLanterns(){
        for(int i=0;i<Density(2,2,4,6);i++){
            double u=Cycle(1,.18+i*.177);
            double x=735+i*94+32*Beat(1,i),y=536-635*u;
            double power=Min(1,Sin(PI*u)*4)*Clearance(x,y);
            if(power<.04)continue;
            Fade(power);Pin(x,y,Beat(2,i)*7,.43+i*.126);
            Wash("a9ffa447",0,0,38,47);
            Path("e8ffa054","M-12 -15 Q0 -20 13 -15 Q15 -12 9 14 Q0 18 -8 14 Q-13 -5 -12 -15Z");
            Wash("fffffeba",0,6,12,17);Oval("ffffdf",0,12,5,2);dc.Pop();dc.Pop();
        }
    }
    void Burst(){
        for(int j=0;j<Density(1,1,2,3);j++){
            double u=Cycle(2,j*.37);
            double x=892+j*221,y=258-96*(j%2);
            for(int i=0;i<33;i++){
                double angle=Tau*i/33;
                double r=148*(1-Exp(-u*4))*(.74+.21*Cos(i*13));
                int alpha=(int)(24*Sin(PI*u)*(1-u*u));
                if(alpha<=0)continue;
                dc.DrawEllipse(Particle(j==1?"fffab1a4":"ffffe597",alpha),null,
                    new(x+r*Cos(angle),y+r*Sin(angle)+104*u*u),2.4,2.4+2*u);
            }
        }
    }
    void Watercolor(){
        switch(key){
            case "winter":Vapor(649,503,346);Snowfall(1050,448);Water(1093,746,98,88);break;
            case "term01":Snowfall(973,450);if(Medium)Falling("dbb33446",true);break;
            case "term02":Light(1257,104,99,"52b8e5ff");Snowfall(1080,465);Water(1086,743,238,166);break;
            case "term03":case "term06":case "spring":
                Vapor(654,514,289);Falling("f4ed9dad",true);
                if(Medium&&key=="spring")Water(912,739,255,117);
                if(High)Motes(1110,478,314,256);break;
            case "term04":Vapor(471,393,252);Rain(423,773,329);
                if(High)Falling("dff89994",true);break;
            case "term05":
                Light(1314,267,141+64*Beat(1),"5fffbd8c");Rain(0,0,0);
                if(Medium)Water(1118,713,133,136);break;
            case "term07":case "mist":
                Vapor(677,467,454);Water(668,737,389,139);
                if(Medium)Falling("b78da851");break;
            case "term08":Vapor(640,475,190);Rain(0,0,0);
                if(Medium){double u=Cycle(4);Drop(975,446+211*u*u,4*(1-u*u));}break;
            case "river":Vapor(587,435,218);Rain(788,789,209);
                if(High)Water(787,726,252,147);break;
            case "term09":Light(1191,498,183,"40ffebaa");Water(641,718,196,107);
                if(Medium)Motes(1172,533,313,176);break;
            case "term10":case "term11":
                Vapor(492,415,352);Motes(1112,533,425,223,"faffefaf",true);
                if(High)Falling("d6e0b456");break;
            case "term12":case "summer":case "dawn":
                Water(key=="summer"?678:957,673,355,217);
                if(key=="dawn")Light(1025,419,108);
                if(Medium)Motes(1042,524,330,77,"dafffdef");
                if(High)Vapor(644,432,300);break;
            case "term13":case "term14":case "pages":
                Light(924,326,251,"37ffda8d");Motes(1042,490,502,319,"e3fffbd8",true);
                if(High)Falling("bd99b567");break;
            case "autumn":case "term15":case "term18":case "double":
                Vapor(644,512,324);Falling("eec84b22");
                if(Medium)Motes(1182,444,290,227);
                if(High&&key=="term18")Water(811,598,208,124);break;
            case "term16":case "term19":
                Vapor(837,456,380);Water(872,619,268,119);
                if(High)Motes(1134,626,350,160);break;
            case "term17":Light(962,348,39,"8ffffff1");Motes(999,459,443,253,"eeffffff");
                if(Medium)Shine(970,337,.59,.48+.45*Beat(3));break;
            case "term20":case "term21":case "term22":
                Vapor(690,537,325);Snowfall(1010,454);
                if(key=="term21")Light(1461,278,88);
                if(High&&key=="term20")Falling("dfc86c30");break;
            case "term23":Light(1268,577,89);Snowfall(990,457);
                if(Medium)Vapor(726,636,235);break;
            case "term24":Light(1464,190,204);Steam();
                if(Medium)Motes(1191,372,187,136,"93ffdc9f",true);break;
            case "moon":NightSky();Water(1040,685,149,136);break;
            case "festival":Light(1276,411,176);Motes(1076,523,399,325,"f9ffd289",true);
                if(High)Falling("cbec6654",true);break;
            case "lantern":SkyLanterns();Water(521,795,152,91);
                if(Medium)Motes(1103,525,404,246,"fffbd187",true);break;
            case "dragon":Water(914,737,335,218);
                for(int i=0;i<Density(9,12,22,36);i++){
                    double u=Cycle(i%3+5,i*.237);
                    double x=945+i*83%493-u*91;
                    double y=648+i*67%166-4*u*(1-u)*(40+i%8*11);
                    dc.DrawEllipse(Particle("d8d5fffc",(int)(24*Sin(PI*u))),null,new(x,y),2,2.7);
                }break;
            case "blossom":case "heart":Falling("f2e77d91",true);if(Medium)Motes(1112,487,399,214);break;
            case "violet":Light(1252,603,99);Motes(1059,649,288,218,"ffffb54f",true);break;
            case "christmas":Snowfall(979,454);Motes(1225,418,136,228);break;
            case "fireworks":Burst();Water(982,727,310,213);break;
            case "seven":case "space":case "earth":NightSky();if(Medium)Vapor(942,713,260);break;
            case "peace":case "roots":case "play":
                Vapor(643,487,276);Motes(967,522,380,226,"f9fffad7",true);
                if(High&&key=="roots")Falling("cb739531");break;
            case "city":Vapor(643,433,284);Water(794,714,402,132);if(Medium)Falling("d8f1a597",true);break;
            default:throw new InvalidOperationException(key);
        }
    }
}

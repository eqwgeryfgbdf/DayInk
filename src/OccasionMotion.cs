using static System.Math;
namespace ChronoWall;
sealed partial class Illustration
{
    void Occasion(){
        switch(key){
            case "moon":
                Haze(1119,217,289,"9bffefd3");
                if(Medium)Shine(1164,499,.46,.55+.39*Beat(2));
                if(High){Haze(893,730,304,"338b8db0");Glints(10,1120,233,382,196);}break;
            case "festival":
                Fade(.44+.33*Beat(2));Oval("94ffde75",1081,354,110,212);dc.Pop();
                if(Medium)for(int i=-3;i<=3;i++)Line("bef7b439",5,1081+i*10,574,1081+i*10+Beat(3)*14,729);
                if(High)Glints(14,1122,816,409,46);break;
            case "dragon":
                for(int i=0;i<6;i++){
                    var hit=Cycle(6,.5);
                    Wake(793+i*75,673,hit,56);
                    if(High&&hit<.47)for(int k=0;k<6;k++)
                        Oval("dbfffddd",793+i*75-hit*28*k,673-Sin(hit*PI/.47)*k*8,3,3);
                }
                break;
            case "river":
                Surface(775,26);
                if(Medium)Flurry(48,"9ed2eced",true);
                if(High)for(int i=0;i<10;i++)Wake(829+i%6*143,830+i%2*48,Cycle(2,i*.27),110);
                break;
            case "blossom":
                Glints(18,1121,397,325,228);
                if(Medium){Pin(1123,711,Beat(2)*9);Path("aaac4d62","M0 0 Q0 103 75 169 L35 149 L16 165Z");dc.Pop();}
                if(High)Drift(6,"ddf4a4b1");break;
            case "violet":
                Fade(.47+.32*Beat(5)+.13*Beat(8));
                Path("ffffae40","M914 571 L982 494 L1036 583Z M1133 580 L1212 495 L1259 566Z M940 620 L1021 657 L1043 631 L1112 675 L1198 644 L1236 620 Q1095 819 940 620");dc.Pop();
                if(Medium)Haze(1135,281,351,"54241443");
                if(High){Pin(1150+Beat()*261,268+Beat(3)*44,Beat(2)*9);Path("231738","M0 0 Q-16 -35 -70 -19 Q-49 -13 -41 5 Q-18 -1 0 21 Q23 1 41 5 Q42 -11 72 -24 Q22 -38 0 0");dc.Pop();}break;
            case "christmas":
                for(int i=1;i<6;i++)for(int j=0;j<=i*2;j++)Shine(1122+(j-i)*41,255+i*119,.9,.47+.45*Beat(2,i+j));
                if(Medium)Flurry(High?59:24,"cefffbe9");
                if(High)for(int j=0;j<4;j++)Shine(875+j*115,777-j%2*42,.93,.52+.43*Beat(3,j));break;
            case "fireworks":
                for(int j=0;j<4;j++){
                    double x=847+j*190,y=j%2==0?399:208;
                    double z=Cycle(3,j*.23);
                    Fade(.48+.47*Beat(3,j));
                    for(int i=0;i<36;i+=2){
                        double angle=i*PI/18,r=177*(j==0?1.18:.94);
                        Oval("ffe09c",x+r*Cos(angle),y+r*Sin(angle),5,5);
                    }
                    dc.Pop();
                    if(Medium){
                        Fade(Sin(PI*z));
                        for(int i=0;i<32;i++){
                            double a=i*Tau/32;
                            Oval("fff5cf",x+z*190*Sin(a),y+z*190*Cos(a)+(High?80*z*z:0),3,4);
                        }dc.Pop();
                    }
                }
                if(High)Windows();break;
            case "seven":
                Shine(905,319,3.4,.5+.5*Beat(2));Shine(1292,580,3.5,.5-.5*Beat(2));
                if(Medium)for(int i=0;i<26;i++){
                    double f=Cycle(1,i*.07),x=797+689*f;
                    Shine(x,1480-.92*x+Sin(i)*87,.26,Sin(PI*f));
                }break;
            case "double":
                Glints(15,1101,428,282,215);
                if(Medium)for(int i=0;i<12;i++){Pin(1117,453,i*30+3*Beat(3,i));Oval("a4ffdd8f",0,-71,5,24);dc.Pop();}
                if(High)Drift(8,"c3985c21");break;
            case "peace":
                Haze(873,675,295,"86ffffea");
                if(Medium){Pin(1446,506,9*Beat(2));Path("8841745d","M0 0 Q43 -39 82 -22 Q27 7 0 0");dc.Pop();}
                if(High)Shine(915+Beat()*71,342+Beat()*41,.76,.82);break;
            case "roots":
                for(int i=0;i<3;i++){
                    double f=Cycle(2,i/3d);
                    Fade(Sin(f*PI));Ring("ac957661",1149,429,351+f*79,351+f*79,1.8);dc.Pop();
                }
                if(Medium)Haze(1104,388,132,"5ffff3c6");
                if(High){Pin(1349+Beat()*115,643+Beat(2)*22);Path("194b4f","M-44 -14 Q-15 -17 0 0 Q3 -17 44 -28 Q18 -16 0 10Z");dc.Pop();}break;
            case "pages":
                Shine(1300+117*Beat(),547-7*Beat(2),.73,.83);
                if(Medium){Pin(1475,533,-6+6*Beat(2));
                    if(High)Path("665d4032","M-73 4 Q-27 -14 1 -51 L1 4Z");
                    Path("efd59d","M-64 0 Q-38 -11 0 -58 L0 0Z");dc.Pop();}
                if(High)Glints(12,1143,238,215,161);break;
            case "space":
                Pin(1116,429,-28);
                double orbit=phase*Tau*2+.47;
                if(Sin(orbit)>0||Abs(394*Cos(orbit))>229)Shine(394*Cos(orbit),90*Sin(orbit),1.38,1);
                dc.Pop();
                if(Medium)Haze(1122,477,114,"41fff4ce");
                if(High)Oval("ede3f7",1116+332*Cos(phase*Tau),429+300*Sin(phase*Tau),10,10);break;
            case "earth":
                Fade(.5+.44*Beat(2));Ring("99adfcea",1116,429,239,239,8);dc.Pop();
                if(Medium){dc.PushClip(Globe);Haze(1107,393,224,"94fff5de");Haze(1232,554,224,"82fffafc");dc.Pop();}
                if(High)Glints(4,1050,373,63,51);break;
            case "heart":
                Fade(.51+.45*Beat(2));Oval("6bffd5c8",1129,432,68,68);dc.Pop();
                if(Medium)for(int i=0;i<4;i++){
                    Fade(.24+.18*Beat(2,i));Pin(1129,414,0,1-i*.17);Path("be943451","M-201 68 Q-99 235 0 312 Q-102 223 -201 68");dc.Pop();dc.Pop();
                }
                if(High)Drift(9,"ebdb6682");break;
            case "play":if(High)Haze(1162,780,360,"4144766e");break;
            case "city":
                Windows();
                if(Medium){Fade(.49+.45*Beat(2));Line("adfce5ba",6,1197+29*Beat(),378,1197+29*Beat(),704);dc.Pop();}
                if(High)Haze(1306,514,380,"29346777");break;
            default:throw new InvalidOperationException(key);
        }
    }
    static readonly Geometry Globe=new EllipseGeometry(new Point(1116,429),229,229);
    void Windows(){
        for(int i=0;i<29;i++){
            Fade(.48+.47*Beat(2,i));dc.DrawRectangle(Paint("ffdfa3"),null,new(465+i*38,838+i%3*19,8,12));dc.Pop();
        }
    }
}

using static System.Math;
namespace ChronoWall;
sealed partial class Illustration
{
    void Drift(int n,string hue,double width=1){
        for(int i=0;i<n;i++){
            double u=Cycle(1+i%2,.171*i);
            double x=831+i*163%757+Beat(2,i)*51;
            Fade(Min(1,Sin(PI*u)*5));Pin(x,953*u-31,Beat(2,i)*86+u*360,width*(.65+i%4*.22));
            Path(hue,"M0 0 Q11 -22 28 -12 Q26 3 0 0");
            Line("98fffacc",1,0,0,21,-9);dc.Pop();dc.Pop();
        }
    }
    void Glints(int n,double x,double y,double w,double h){
        for(int i=0;i<n;i++)
            Shine(x+Sin(i*5.1)*w,y+Cos(i*3.7)*h,.26+i%4*.09,.5+.48*Beat(3,i));
    }
    void Surface(double y,int n,string tint="abfffddd"){
        for(int i=0;i<n;i++){
            double k=Beat(i%3+2,i);
            Oval(tint,1110+Sin(43*i)*247+14*k,y+i*13%126+2*k,17+13*k,1.8);
        }
    }
    void Season(){
        switch(key){
            case "term01":
                Flurry(High?53:24,"dbfffaf9");
                if(Medium){Pin(1085,391,12*Beat(3));Path("b3b43b49","M0 0 Q-43 -43 8 -51 Q28 -26 0 0");dc.Pop();}
                if(High)Powder(1028,351);break;
            case "term02":
                for(int i=0;i<6;i++){Fade(.48+.43*Beat(2,i));Line("dbfaffff",3,740+i*82,678,411+i*189,920);dc.Pop();}
                if(Medium)Flurry(39,"baffffff");
                if(High)Haze(1021,809,510,"6effffff");break;
            case "term03":case "spring":
                Drift(High?18:6,"cfffaa9f",1.1);
                if(Medium&&key=="spring")Glints(8,1115,431,291,149);
                if(High)Drift(11,"d3fffcec",.7);
                break;
            case "term05":
                Flurry(High?112:42,"95afcee3",true);
                if(Medium){Fade(.22+.2*Beat(2));Oval("88fbdea1",1205,183,187,65);dc.Pop();}
                if(High)Flurry(21,"cae2e5ef",true);
                break;
            case "term06":
                if(High){Haze(1199,196,221);Drift(6,"acfca589");}
                break;
            case "term07":case "mist":
                Haze(994,key=="mist"?602:777,350,"8ff8fbe9");
                if(key=="mist"){
                    if(Medium)Haze(953,479,404,"7fe3ece5");
                    if(High)Haze(1284,709,397,"67e6f7ed");
                }else{
                    if(Medium)for(int i=0;i<4;i++){
                        Pin(927+i*93,235,Beat(2,i)*3);
                        Line("8a487456",2,0,0,-17,236);
                        for(int j=0;j<6;j++){Pin(-3*j,52+34*j,65+9*Beat(2,j));Path("a9548762","M0 0 Q39 -12 66 0 Q24 1 0 0");dc.Pop();}
                        dc.Pop();
                    }
                    if(High)Wake(967,767,Cycle(3),116);
                }break;
            case "term08":
                Flurry(High?69:22,"b2effefb",true);
                Pin(1254,397,High?4*Beat(4):0);
                Path("e039704f","M0 0 Q92 20 144 105 Q70 79 0 0");
                double u=Medium?Cycle(4):0;
                Fade(u<.77?1:(1-u)/.23);Drop(144,105+251*u*u,6);dc.Pop();dc.Pop();
                break;
            case "term09":
                Shine(1171+82*Beat(1),657+17*Beat(2),.72,.82);
                if(Medium)Drop(1047+53*Beat(),652+11*Beat(),7);
                if(High)Surface(758,16,"baffbfb8");break;
            case "term10":case "term11":
                bool green=key=="term10";
                if(green)Glints(14,1159,372,303,184);
                else for(int i=0;i<9;i++){Fade(.35+.32*Beat(2,i));Line("8ffffaa4",4,1050,700,i*140-200,940);dc.Pop();}
                if(High){
                    if(green)Haze(939,795,478,"55e5eeab");
                    else Drift(27,"fff4c8",.42);
                }break;
            case "term12":case "dawn":case "summer":
                Surface(693,High?31:14);
                if(Medium&&key=="term12")Wake(1164,768,Cycle(4),230);
                if(Medium&&key=="dawn"){Haze(911,411,273);Haze(1348,434,284);}
                if(High){
                    if(key=="summer")Wake(911,694,Cycle(3),108);
                    else if(key=="term12")Haze(1138,564,387,"33709aa5");
                    else Surface(744,20,"a8ffb862");
                }break;
            case "term14":
                Glints(7,1137,545,115,52);
                if(Medium){double z=Cycle(3);Fade(Sin(PI*z));Drop(814+124*z,533+133*z-43*z*z,7);dc.Pop();}
                if(High)for(int i=0;i<4;i++){
                    Pin(1248+i*71,183,16+Beat(2,i)*12);Path("22666c45","M0 0 Q-128 72 -23 222 Q22 110 0 0");dc.Pop();
                }break;
            case "term15":case "autumn":
                if(key=="term15")Drift(High?13:5,"dfc14a22",1.49);
                else{
                    Glints(8,1114,426,224,229);
                    if(Medium)Drift(5,"cc893523",1.64);
                    if(High)Haze(1065,726,458,"38ffd7ae");
                }break;
            case "term16":
                Haze(1140,657,372,"70ffe2bd");break;
            case "term17":
                Shine(1119+67*Beat(1),439+18*Beat(2),1.18,.89);
                if(Medium){
                    double j=Cycle(2);
                    Fade(Sin(PI*j));Drop(1252+68*j,632+23*j,12);Drop(1321-19*j,653,High&&j>.77?19:12);
                    if(High)Line("6bffffff",3,1250,631,1250+68*j,631+23*j);dc.Pop();
                }break;
            case "term18":
                Glints(7,1205,425,66,83);
                if(Medium)Haze(990,367,92,"86ffeeb8");
                if(High)Haze(1279,514,142,"46d1d9f3");break;
            case "term19":
                Haze(990,739,470,"49fffefa");
                if(High)Surface(784,14);break;
            case "term20":
                Glints(11,1108,498,304,123);
                if(Medium)Drift(2,"a065783a",1.75);
                if(High)Powder(1270,477);break;
            case "term21":
                Fade(.5+.47*Beat(3));Oval("70ffed96",1364,383,42,81);dc.Pop();
                if(Medium){dc.PushClip(Panes);Haze(1179,566,286,"acfff9ed");dc.Pop();}
                if(High)Line("563c3446",7,1366,486,1366+14*Beat(2),602);break;
            case "term22":
                Flurry(High?46:21,"e4ffffff");
                if(Medium){Pin(1129,486,Beat(3)*4);Oval("d8ffc4c1",0,-44,6,46);dc.Pop();}
                if(High)Powder(1215,717);break;
            case "term24":
                for(int i=0;i<(High?5:1);i++){
                    Pin(1121+(i==0?0:(i%2==0?1:-1)*((i+1)/2)*65),375,Beat(2,i)*7);
                    Fade(.49+.25*Beat(2,i));
                    Path("bdffefd0","M0 0 C-58 -61 43 -102 1 -175 C62 -95 -44 -56 0 0");
                    dc.Pop();dc.Pop();
                }
                if(Medium)Wake(1110,472,Cycle(4),247);break;
            default:Occasion();break;
        }
    }
    static readonly Geometry Panes=Geometry.Parse("M1006 503H1076V589H1006Z M1085 503H1155V589H1085Z M1164 503H1234V589H1164Z M1243 503H1313V589H1243Z");
    void Powder(double x,double y){
        double u=Cycle(3);Fade(Sin(u*PI));
        for(int i=0;i<14;i++)Oval("d9fffdfa",x+i*3+u*i*6,y+u*u*142+i,2+u*3,3);
        dc.Pop();
    }
}

using static System.Math;
namespace ChronoWall;

partial class Studio
{
    void Landscape(){
        string key=style.Key;
        switch(key){
            case "term01":case "spring":case "term20":
                Bank(641,52,key=="spring"?"29ba7084":"22496a6d",0);
                Bank(727,55,key=="spring"?"459e617d":"32497273",3);
                Bank(834,42,"8efff9df",2);
                if(key=="spring")for(int i=0;i<240;i++){
                    var x=fine.Next(0,1600);O(i%2==0?"4cffdee5":"43994368",x,720+Sin(.008*x+3)*54+fine.Next(-31,32),fine.Next(5,21));
                }
                if(key=="term20")for(int i=0;i<12;i++)L("92fffdf7",2,1112,779,i*185-201,900);
                break;
            case "term02":Aura(1116,282,435,438,"d5ffff",125);Bank(554,96,"52527990",3);break;
            case "term03":Clouds(1262,323,1.2,"64fffdfa");Bank(628,86,"1c75965e",4);break;
            case "term05":Bank(734,78,"69393163",3);Aura(1090,341,553,381,"fdbf92",106);break;
            case "term06":Clouds(1111,179,1.6,"68ffffed");Clouds(657,352,.71,"58fffefd");Bank(691,49,"33568575",2);break;
            case "term07":case "mist":
                Bank(key=="mist"?415:540,72,"20758877",1);
                if(key=="term07")Roof(706,652,.44,"76576f69");
                else{Bank(571,80,"285a7272",3);Clouds(1026,465,1.2,"8cfbfbea");}
                break;
            case "term08":case "river":
                Bank(407,91,"14507667",3);
                for(int i=0;i<14;i++)L("1e415f4b",5,799+i*70,0,697+i*80,749);break;
            case "term09":case "term17":
                Bank(671,44,"25468271",1);R("3a76a395",0,743,1600,157);
                RippleField(797,752,1580,150,"91fffedf",103);
                if(key=="term09")for(int i=0;i<24;i++)O("55ff92aa",1111+fine.Next(-49,59),753+6*i,99-i*3,2);
                break;
            case "term10":case "term11":case "term19":
                Bank(647,36,"32687e52",1);Clouds(1326,254,.7,"5af9f7d4");
                if(key=="term19"){R("70628392",0,788,1600,115);RippleField(828,791,1530,101,"89ffedc9",82);}
                else for(int i=0;i<6;i++)Bank(717+i*38,28,i%2==0?"3bc0a454":"377c9948",i);
                break;
            case "summer":case "term12":case "dawn":
                Aura(1124,key=="dawn"?547:394,529,504,"ffdf7e",91);
                Clouds(864,215,1.26,"67fffcc8");Clouds(1546,367,.84,"63fff8dd");
                if(key!="term12"){Bank(634,72,key=="summer"?"83539283":"6a8f6869",1);Bank(711,70,"67447173",0);}
                break;
            case "term14":
                for(int j=0;j<36;j++)L("25b26d37",2,0,697+j*6,1600,650+j*6);
                for(int j=0;j<140;j++)L("25b26d37",2,j*12,697,j*12+47,925);
                Aura(1160,682,391,52,"783d26",127);break;
            case "term15":case "autumn":
                Bank(697,73,key=="autumn"?"62624965":"23964b32",0);Bank(787,51,key=="autumn"?"8757344c":"31a44c29",4);
                Curve("76583530",5,"M1610 40 Q1254 89 934 18 M1520 60 Q1460 157 1480 255");break;
            case "term16":Bank(599,48,"415e4348",1);Clouds(1132,394,1.16,"3cfff3db");break;
            case "term18":Clouds(1056,287,1.41,"5dfff0d1");Bank(704,27,"23a95757",1);break;
            case "term21":Bank(610,94,"39477f81",2);Aura(1352,366,383,360,"ffcc81",146);break;
            case "term22":case "moon":Aura(1124,400,575,539,"fffbdc",84);Clouds(706,303,1,"33fff3df");break;
            case "term24":
                for(int i=0;i<14;i++)L("22ffbf82",2,0,787+i*9,1600,736+i*9);
                Aura(1110,762,437,49,"381d25",165);break;
            case "festival":for(int j=0;j<30;j++)for(int k=0;k<16;k++)Ring("18ffe390",j*70,k*69,49,1);break;
            case "dragon":Bank(589,43,"473cb8ab",3);Clouds(920,189,1.12,"52fff4ce");break;
            case "blossom":case "double":
                if(key=="double"){Bank(667,70,"34686040",0);Bank(759,44,"477d6421",2);P("52fffae8","M0 891 L708 764 L972 762 L731 779 L229 910Z");}
                else P("6189686a","M802 434 L1410 489 L1144 866Z");
                Aura(1156,512,452,459,"fff8d9",198);break;
            case "violet":Aura(1179,354,555,535,"f99459",100);Bank(532,56,"43322356",4);break;
            case "christmas":Bank(698,62,"44619791",5);Aura(1122,194,215,215,"ffd988",96);break;
            case "fireworks":case "city":
                for(int i=0;i<68;i++)R(i%2==0?"34275569":"3326324a",i*25,527+fine.Next(-49,212),41,438);
                if(key=="city")Clouds(1292,316,1.7,"69fff8e7");break;
            case "seven":Aura(1170,430,569,281,"f2afff",54);Bank(792,60,"42505889",1);break;
            case "peace":Clouds(890,350,1.3,"5ff5fff6");Clouds(1309,591,.9,"6dfff5df");break;
            case "roots":RippleField(1120,492,840,366,"67a36d49",81);break;
            case "pages":Aura(1132,659,491,77,"794f29",133);Clouds(1284,206,1.2,"79fff5d2");break;
            case "space":case "earth":Aura(1116,429,504,496,key=="earth"?"45ffed":"907fee",155);break;
            case "heart":Aura(1130,453,509,498,"fffbdf",202);Aura(1124,726,282,31,"8a3349",99);break;
            case "play":Clouds(853,248,1,"8bffffff");Clouds(1160,482,1.43,"9cfffad9");Bank(729,57,"406c8872",3);break;
        }
    }
    void Accents(){
        switch(style.Key){
            case "term01":case "term20":
                Curve("dbfffaf2",5,"M836 346 Q1041 345 1165 409 M890 551 Q1035 600 1139 582");
                for(int i=0;i<44;i++)O("acfffdf2",fine.Next(796,1600),fine.Next(283,604),fine.Next(1,4));break;
            case "term02":for(int i=0;i<8;i++)L("abf6fafa",3,744+i*82,680,415+i*189,920);break;
            case "term05":L("a7fff4c9",3,1141,105,883,509);break;
            case "term07":case "mist":
                if(style.Key=="mist")Clouds(1024,673,1.72,"b4e0e9de");
                else{RippleField(1035,757,836,87,"acfffadd",74);L("acfffdeb",3,1014,547,1014,717);}
                break;
            case "term08":
                for(int i=0;i<3;i++)At(862+i*131,912,1,i*12-12,()=>{
                    P("568344","M-37 0 L0 -177 L43 0Z");for(int k=0;k<4;k++)L("cae0a4",3,-7-k*7,-107+k*34,16+k*6,-128+k*34);
                });break;
            case "river":
                Wave("639ab1",753,18,0);RippleField(814,765,1612,145,"affffce9",131);
                for(int i=0;i<6;i++){int x=829+i*143,y=824+i%2*48;O("365d5b",x,y,69,23);O("849253",x-6,y-12,58,13);Ring("8bfffee9",x,y+8,92,1.6,23);}break;
            case "term12":case "dawn":RippleField(1124,674,367,224,"a9fff38a",97);break;
            case "term14":for(int j=0;j<47;j++)O("60ffdec5",fine.Next(1025,1173),fine.Next(483,554),2.8,1.7);break;
            case "term18":for(int i=0;i<22;i++)O("89fffce0",fine.Next(1128,1273),fine.Next(422,531),1.8);break;
            case "term21":for(int i=0;i<9;i++)L("4abca278",1,922+i*4,254,922+i*4,806);break;
            case "term22":for(int i=0;i<7;i++)O("7988a9cb",1241+i*45,806+Sin(i*.62)*54,13-i,6);break;
            case "term24":Ring("b7ffe99f",1119,478,315,3,115);Curve("c8ffffee",9,"M853 585 Q895 652 929 662");break;
            case "festival":
                foreach(var (x,y,s) in new[]{(811,162,.62),(1416,234,1.05),(1081,354,1.62)})
                    At(x,y,s,0,()=>{for(int i=-6;i<=6;i++)L("66ffd489",1.6,-94,i*15,94,i*15);Ring("88ffe2a1",0,0,117,2,129);});break;
            case "dragon":
                for(int i=0;i<3;i++)for(int j=0;j<4;j++)Ring("bcffcf6c",1347+i*16-j*4,412+j*21,8,1.7,11);break;
            case "blossom":P("c7d16375","M1120 708 Q996 636 997 752 L1120 719 Q1245 787 1237 669Z");break;
            case "violet":Aura(1090,760,376,56,"ff7b15",156);break;
            case "christmas":for(int i=0;i<4;i++)At(875+115*i,755-i%2*42,1,0,()=>{Ring("ffd698",13,-8,15,4,10);Ring("ffd698",-13,-8,15,4,10);});break;
            case "fireworks":case "city":for(int i=0;i<8;i++)L("7cfff6af",2,1142,368+i*48,1251,368+i*48);break;
            case "peace":for(int i=0;i<6;i++)Curve("49758c8b",2,$"M{795+26*i} {294+27*i} q87 49 199 49");break;
            case "pages":for(int k=0;k<12;k++)L("23a16947",1,1118+k,303,1118+k,568);break;
            case "space":case "earth":
                Aura(1217,314,194,203,"fffdcf",85);
                Ring("77ffeed1",1116,429,231,2);break;
            case "heart":for(int i=0;i<5;i++)At(1129,418,1-i*.17,0,()=>Curve("48a43750",6,"M-232 22 Q-195 154 0 312"));break;
        }
    }
}

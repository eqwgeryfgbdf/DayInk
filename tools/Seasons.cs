using static System.Math;
using System.Windows;
namespace SeasonWisp;
partial class Studio
{
    void Petal(double x,double y,double size,int petals,string c){
        for(int j=0;j<petals;j++)At(x,y,size,j*360d/petals,()=>{
            O(c,0,-31,petals==5?23:12,32);
            L("66fff0cf",2,0,0,0,-48);
        });
        O("ffc562",x,y,size*11);
        for(int j=0;j<8;j++)O("8d5e40",x+Cos(j*.8)*11*size,y+Sin(j*.8)*11*size,size*2);
    }
    void Leaf(double x,double y,double scale,double angle,string c){
        At(x,y,scale,angle,()=>{
            P(c,"M0 0 Q37 -79 155 -40 Q78 24 0 0");
            Curve("88ffeace",2,"M0 0 Q68 -27 142 -37");
        });
    }
    void Branch(){
        P("503b38","M1630 799 Q1457 610 1363 543 L1145 434 Q1050 373 770 350 Q1050 350 1165 412 L1394 508 1607 721Z");
        Curve("654343",11,"M1261 473 Q1179 279 901 142 M1514 665 Q1392 442 1408 175 M1358 543 Q1180 633 826 562 M1032 379 L932 248");
        for(int i=0;i<15;i++){
            double x=825+i*51,y=366+Pow(i/14d,2)*280;
            Leaf(x,y,.58,i%2==0?-65:93,M=="plum"?"5a645b":"71865d");
            if(M=="persimmon"){
                if(i%3==0){L("67392e",5,x,y,x,y+65);O(A,x,y+96,62,49);O("ffac45",x-18,y+75,24,10);O(G,x,y+47,22,8);}
            }else Petal(x,y,rand.Next(45,99)/100d,5,i%4==0?"fff6e0":A);
        }
        if(M!="persimmon")for(int i=0;i<18;i++){
            var x=i<9?960+i*28:1400+Sin(i)*21;var y=178+i%9*30;
            Petal(x,y,i%2==0?.54:.35,5,i%3==0?W:A);
        }
    }
    void Grove(){
        Ridge("20607567",620,77,1);
        Ridge("4669897c",722,94,6);
        if(M=="willow"){
            for(int i=0;i<22;i++){
                double x=912+i*34,h=246+rand.Next(350);
                At(x,0,h/450,0,()=>{
                    Curve("8e325655",2,"M0 0 Q-125 235 -44 450");
                    for(int k=1;k<9;k++)Leaf(-104*(k/9d)*(2-1.6*k/9d),k*48,.45,k%2==0?76:122,"a05c8372");
                });
            }
            P("395758","M861 731 L1211 731 L1170 758 L911 758Z M1020 717 L1020 537 Q880 679 940 717Z");
            Bird("3a5252",836,414,.37);Bird("3a5252",749,396,.24);
        }else for(int i=0;i<5;i++)At(1010+i*148,961,.63+rand.NextDouble()*.63,i*5-15,()=>{
            for(int k=0;k<7;k++){
                R(i%2==0?"356750":"719264",-11,-k*154,24,150,6);
                if(k>1)for(int n=0;n<4;n++)Leaf(0,-k*154,.92,n*28+(k%2==0?0:141),"cd346e4c");
            }
        });
        Wave("34577970",836,50,3);
    }
    void Grains(){
        O("80fff2c0",1146,319,227);
        if(M=="fields"){
            Wave("a1a346",579,58,5);Wave("d99a35",687,71,2);
            for(int i=0;i<16;i++)L("f4ba58",9,1050,700,i*140-200,940);
        }else Wave("5682a16d",790,51,3);
        for(int i=0;i<12;i++){
            double x=733+i*82,y=rand.Next(M=="fields"?360:211,684);
            var blade=M=="reeds"?"273854":G;
            Part(i,()=>{
                Curve(blade,5,$"M{x} {y} q90 175 38 750");
                Leaf(x+53,y+287,1.1,i%2==0?-40:-124,blade);
                At(x,y,1,-20,()=>{
                    if(M=="reeds"){
                        for(int j=0;j<18;j++)At(0,0,1,rand.Next(-23,22),()=>O("7cfff0bc",0,-107,6,rand.Next(67,127)));
                    }else{
                        L(blade,3,0,0,0,-200);
                        for(int j=0;j<10;j++)At(0,-j*19,.92,j%2==0?-28:28,()=>{
                            O(A,0,-22,12,24);L(A,2,0,-22,0,-76);
                        });
                    }
                });
            });
        }
    }
    void Snow(){
        if(M=="ice")Stars();
        O(A,1116,282,107);
        for(int i=0;i<4;i++)At(919+i*253,688,.82+(i==1?.38:0),0,()=>{
            P("58748c","M-337 0 L0 -372 344 0Z");P("cfdee0","M-337 0 L0 -372 -35 -163 0 -82 -45 0Z");
            P("f5f0e9","M-167 -188 L0 -372 133 -230 65 -247 59 -196 20 -239 -47 -164 -52 -245Z");
        });
        Wave("e7eef0",641,27,0);
        if(M=="ice"){
            for(int i=0;i<9;i++)L("6d86ad",3,740+i*82,678,411+i*189,920);
        }else{
            for(int i=0;i<32;i++)At(rand.Next(859,1610),rand.Next(712,895),rand.Next(25,101)/100d,0,()=>{
                for(int k=0;k<5;k++)At(0,-389+k*58,.67+.18*k,0,()=>{
                    P("213e52","M0 -90 L-66 78 65 78Z");P("dfedef","M0 -90 L-65 78 -13 14 6 35Z");
                });
            });
        }
        Wave("b2cadb",887,35,5);
    }
    void Compose(){
        switch(M){
            case "plum":case "blossom":case "persimmon":Branch();break;
            case "bamboo":case "willow":Grove();break;
            case "wheat":case "fields":case "reeds":Grains();break;
            case "ice":case "snow":Snow();break;
            case "maple":
                O("fff1c7",1099,414,style.Key=="autumn"?248:163);
                for(int i=0;i<23;i++){
                    double x=rand.Next(790,1650),y=rand.Next(10,885);
                    Part(i,()=>{
                        At(x,y,rand.Next(52,148)/100d,rand.Next(360),()=>{
                            P(i%2==0?A:"e28a29","M0 44 L-68 54 -57 32 -124 -28 -65 -17 -78 -81 -28 -42 0 -144 26 -38 78 -92 62 -16 115 -35 64 32 74 56Z");
                            L("8d4734",3,0,-79,0,124);
                    for(int side=-1;side<=1;side+=2)for(int k=0;k<3;k++)L("7a963b34",1.8,0,10+k*6,side*(31+k*24),-55+k*38);
                        });
                    });
                }break;
            case "swallow":case "geese":
                O(A,1166,399,172);
                for(int i=0;i<8;i++)Part(i,()=>Bird(M=="geese"?N:K,772+104*i,515-219*Sin(i*.61),i==2?1.04:.32+i*.045,i*3-22));
                Ridge("61827655",740,108,9);Ridge("9a405054",810,90,1);
                if(M=="swallow")for(int i=0;i<27;i++)Petal(690+i*37,737+Sin(i)*87,.6,5,i%2==0?A:W);
                break;
            case "umbrella":case "fan":
                bool fan=M=="fan";
                if(!fan)Curve(N,13,"M1180 269 L1180 691 Q1150 807 1067 697");
                At(fan?1112:1178,fan?704:540,1,fan?-7:12,()=>{
                    int sectors=fan?21:9;
                    double sweep=fan?137:166;
                    for(int i=0;i<sectors;i++)At(0,0,1,-sweep/2+sweep*i/sectors,()=>{
                        P(i%2==0?A:fan?"54b5a8":"f3b057",fan?"M0 0 L0 -462 L54 -458Z":"M0 0 L0 -354 Q54 -322 114 -335Z");
                        L(fan?"635447":"75402b",3,0,0,0,fan?-390:-342);
                        if(fan)O(W,18,-345,7);
                    });
                    O("dfaa51",0,0,17);
                });break;
            case "storm":
                for(int i=0;i<8;i++)O("333466",780+i*134,91+i%3*31,183);
                P(A,"M1137 100 L870 520 1097 432 949 814 1428 282 1204 352 1378 100Z");
                Ridge("1a203a",810,106,2);break;
            case "kite":
                Curve(W,4,"M1198 281 Q1211 603 743 806");
                Part(0,()=>{
                    At(1198,295,1,20,()=>{
                        P(A,"M0 -147 L167 -32 0 258 -167 -32Z");P("ffcf48","M0 -147 L167 -32 0 -32 -167 -32 0 258Z");
                        L(N,4,0,-147,0,258);L(N,4,-167,-32,167,-32);
                    for(int j=1;j<9;j++)L("55fffbcd",1,1198,295,1095+j*21,372);
                    });
                });
                for(int i=0;i<4;i++)Part(i+1,()=>At(1070-i*85,579+i*61,1,-32,()=>P(i%2==0?A:W,"M-50 -15 L50 15 50 -15 -50 15Z")));
                Wave("5d956c",787,70,2);break;
            case "lotus":case "dew":
                for(int i=0;i<8;i++){
                    double x=rand.Next(807,1560),y=rand.Next(481,872);
                    At(x,y,.7+rand.NextDouble(),rand.Next(-29,29),()=>{
                        O(i%2==0?"487f61":"1b6457",0,0,170,92);
                        for(int k=0;k<20;k++)L("488fca8a",2,0,0,Cos(k*.314)*161,Sin(k*.314)*87);
                    });
                }
                if(M=="lotus"){
                    L(G,11,1120,449,1149,790);
                    for(int i=0;i<=10;i++)At(1120,469,1,(i-5)*15,()=>P(i%2==0?"ffe3cb":A,"M0 0 Q-102 -107 0 -246 Q102 -107 0 0"));
                    O("efbf46",1120,453,65,24);
                }else{
                    for(int i=0;i<8;i++){
                        int x=rand.Next(832,1487),y=rand.Next(506,805);O("7accf4ee",x,y,33);O(W,x-13,y-13,7);
                    }
                    At(1127,410,1,0,()=>{P("9be2df","M0 -247 Q-276 94 0 133 Q276 94 0 -247");O(W,-63,12,17,42);});
                }break;
            case "sun":case "sail":
                O(A,1124,style.Key=="dawn"?547:394,196);
                for(int i=0;i<4;i++)Ring("99ffe593",1124,style.Key=="dawn"?547:394,217+i*29,2);
                Water();
                if(M=="sail"){
                    Part(0,()=>{
                        P("fff9df","M1112 323 L1112 599 895 599 Q1045 511 1112 323Z");P("ee653e","M1138 393 L1138 599 1290 599Z");
                        P("182c4a","M858 612 L1320 612 1256 666 933 666Z");
                    Curve("986c603f",2,"M1102 378 Q1057 527 951 588 L1102 588Z");L("9e785447",4,1124,313,1124,626);
                    for(int j=0;j<8;j++)O("efac58",950+j*40,639,4);
                    });
                }break;
            case "melon":
                for(int i=0;i<2;i++)At(1058+i*187,412+i*48,1,i==0?27:-24,()=>{
                    P("255848","M-283 0 A283 283 0 0 0 283 0Z");P(W,"M-258 0 A258 258 0 0 0 258 0Z");
                    P(A,"M-241 0 A241 241 0 0 0 241 0Z");for(int k=0;k<10;k++)O(N,187*Cos(.313*k),160*Sin(.313*k)+35,7,15);
                });break;
            case "balance":
                O(A,1110,398,254);P("303356","M1110 144 A254 254 0 0 1 1110 652Z");O(W,1225,340,49);O("303356",1250,322,43);
                L(K,4,704,670,1525,670);Wave("bc5b4f",776,37,2);Wave("353654",836,71,1);break;
            case "gate":
                Ridge("71849a",716,82,4);R("39475b",920,252,469,585);R("dbdfdb",962,295,385,514);
                for(int i=0;i<5;i++)R("4c6170",997+i*79,292,8,552);
                for(int j=0;j<6;j++)R("4c6170",950,316+j*91,404,8);
                Light(1364,383,.72,false);Wave("edf4f3",822,27,0);break;
            case "mum":case "bouquet":
                for(int i=0;i<29;i++)Leaf(1157,503,rand.NextDouble()+1.7,i*37,"638b61");
                for(int i=0;i<16;i++)Petal(1117+Cos(i*2.4)*72*Sqrt(i),453+Sin(i*2.4)*72*Sqrt(i),1.65,M=="mum"?16:5,i%3==0?W:i%3==1?A:"efa956");break;
            case "fireworks":case "city":
                if(M=="fireworks")for(int j=0;j<4;j++){
                    double x=847+j*190,y=j%2==0?399:208;
                    for(int i=0;i<36;i++)At(x,y,j==0?1.18:.94,i*10,()=>{L(i%2==0?A:"ef6460",4,0,41,0,rand.Next(96,165));O(W,0,177,4);});
                }
                for(int i=0;i<44;i++){
                    int y=rand.Next(593,830);R(N,i*38,y,51,900-y);
                    for(int k=0;k<6;k++)R(A,i*38+9,y+10+k*28,9,13);
                }
                // A low stone viaduct ties the two sides of the river together.
                Wave("386077",771,10,1);
                for(int j=0;j<5;j++)At(705+j*186,685,1,0,()=>{
                    P(N,"M0 0 L187 0 187 149 174 149 Q154 18 93 25 Q28 32 14 149 L0 149Z");
                    R("ffda94",0,-11,187,6);
                    L(N,5,1,0,1,-51);O("ffe2a7",1,-51,9);
                });
                for(int i=0;i<68;i++)R(i%3==0?"93ffe6b5":"525a989b",rand.Next(610,1570),rand.Next(817,898),rand.Next(9,68),3,1);
                break;
            case "dove":
                O("68fffdef",1136,410,303);
                P("fffdf6","M838 604 L958 468 Q855 218 920 138 Q1012 299 1153 360 Q1247 247 1355 354 L1421 370 1357 391 Q1248 623 1044 560 L858 675 892 609Z");
                P("dce9e3","M1194 445 Q982 550 773 274 Q982 306 1194 445Z");O(N,1304,353,7);
                L(G,6,1366,345,1477,534);for(int i=0;i<4;i++)Leaf(1413+i*11,427+i*25,.54,i%2==0?-15:151,G);break;
            case "grove":
                O("f4cc84",1097,390,290);
                Ridge("8fa48b",678,48,4);Wave("446e63",785,36,4);
                P("493f38","M813 819 Q1192 718 1082 370 Q1164 509 1118 190 Q1241 345 1212 481 Q1278 466 1383 303 Q1343 451 1211 561 Q1177 751 1488 826 Q1278 796 1152 737 Q1033 789 813 819Z");
                Curve("b77d51",8,"M947 789 Q1196 724 1141 420 M1177 531 Q1136 731 1300 779");
                for(int i=0;i<17;i++){
                    double a=i*2.4,x=1138+Cos(a)*Sqrt(i)*88,y=284+Sin(a)*Sqrt(i)*46;
                    Curve("493f38",14,$"M1176 535 Q{x} 379 {x} {y}");
                }
                for(int i=0;i<74;i++){
                    double a=i*2.4,x=1138+Cos(a)*Sqrt(i)*40,y=280+Sin(a)*Sqrt(i)*24;
                    O(i%4==0?"94b774":i%3==0?"4d936b":G,x,y,rand.Next(44,100),rand.Next(32,69));
                    Leaf(x,y,.48,rand.Next(0,176),"a3dabf6b");
                }
                for(int i=0;i<18;i++)Leaf(755+i*47,851,rand.NextDouble()*.52+.29,rand.Next(-151,0),"7fa45c");
                break;
            case "book":
                O("e3ad61",1112,378,219);
                for(int j=0;j<4;j++)At(1125,645-26*j,1,0,()=>{
                    P(j==0?K:W,"M0 0 Q-138 -98 -350 -35 L-350 -282 Q-184 -361 0 -264 Q184 -361 350 -282 L350 -35 Q138 -98 0 0");
                    Curve(A,4,"M0 0 L0 -264 M-350 -35 Q-138 -98 0 0 Q138 -98 350 -35");
                });
                for(int i=0;i<6;i++)Curve("87634a",3,$"M827 {356+i*24} q128 -42 246 0 M1174 {356+i*24} q128 -42 246 0");
                Bird(K,1205,206,.48);Bird(K,1057,146,.3);break;
            case "orbit":case "earth":
                Stars();O(A,1116,429,229);
                if(M=="orbit"){
                    At(1116,429,1,-28,()=>{Ring(W,0,0,394,14,90);Ring("88ffe9c8",0,0,433,3,117);});
                    O("b46b53",1009,345,54);O("d78a5b",1109,288,24);O("ced9fd",1371,169,49);
                }else{
                    P("197c91","M997 234 Q1125 180 1246 248 L1203 331 1098 318 1129 422 1025 518 1072 642 Q841 583 895 363 L946 327 967 413 1006 389 1038 292Z M1290 299 Q1428 555 1150 655 L1231 514 1184 489Z");
                    for(int i=0;i<3;i++)Ring("73b3ecd6",1116,429,250+29*i,2);
                }break;
            case "heart":
                for(int i=0;i<5;i++)At(1129,412,1-i*.17,0,()=>P(i%2==0?A:W,"M0 -110 C-221 -410 -552 -21 0 312 C552 -21 221 -410 0 -110"));break;
            case "balloon":
                for(int j=0;j<3;j++)Part(j,()=>At(829+j*302,j==1?306:437,j==1?1.45:.7,0,()=>{
                    L(N,3,-57,121,-37,214);L(N,3,57,121,37,214);R(N,-38,207,76,52,7);
                    O(A,0,0,148,160);O(W,0,0,105,160);O("ec9b35",0,0,56,160);
                    for(int k=-1;k<=1;k++)R("d89a52",k*20-6,216,12,32);
                    Ring("55ffc389",0,0,139,2,156);
                }));Wave("6ba578",806,49,3);break;
            default:Festival();break;
        }
    }
}

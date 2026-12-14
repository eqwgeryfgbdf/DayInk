namespace ChronoWall;

// Art direction and lettering are keyed by occasion, independently of the user's calendar settings.
record Design(string Key,string Label,string Motif,string Sky,string Paper,string Ink,string Color,string Style,string Effect,string Kicker="")
{
    public bool Reverse=>Motif is "ice" or "kite" or "lotus" or "melon" or "geese" or "snow" or "bamboo" or "sail" or "moon" or "heart" or "fan" or "milky" or "orbit" or "tree" or "book";
    public string Face=>Style switch {
        "brush" or "seal"=>"DFKai-SB, BiauKai, Noto Serif TC, PMingLiU",
        "book" or "moon"=>"Noto Serif TC, PMingLiU, MingLiU",
        "fine"=>"PMingLiU, Noto Serif TC, MingLiU",
        "bold"=>"Noto Sans TC, Microsoft JhengHei",
        _=>"Microsoft JhengHei UI, Noto Sans TC"
    };
    public FontWeight Weight=>Style switch {"bold" or "seal"=>FontWeights.Bold,"light"=>FontWeights.Light,_=>FontWeights.Normal};
    public static readonly Dictionary<string,Design> Map=Build();
    public static Design? Find(string key)=>Map.GetValueOrDefault(key);
    static Dictionary<string,Design> Build(){
        Design[] looks=[
            new("term01","小寒","plum","b7ced1","f9f3e6","243b50","b63e47","brush","snow"),
            new("term02","大寒","ice","243964","97bace","f5f7df","c2e7f4","fine","snow"),
            new("term03","立春","swallow","fff3d4","d9e8bf","204d3e","e08267","brush","pink"),
            new("term04","雨水","umbrella","bbdcd7","e9ecda","194955","df6e42","fine","rain"),
            new("term05","驚蟄","storm","222648","62659a","fff2ca","f7c951","bold","rain"),
            new("term06","春分","kite","66b5c4","faeabe","173b48","d74e43","light","pink"),
            new("term07","清明","willow","c2d3c9","faf7e7","2b4845","427679","brush","fog"),
            new("term08","穀雨","bamboo","88af89","edf3d5","133e37","519a64","book","rain"),
            new("term09","立夏","lotus","94c4aa","f0e8b7","124a48","f69290","brush","firefly"),
            new("term10","小滿","wheat","dbeaa2","fcf2c8","455334","87aa50","book","firefly"),
            new("term11","芒種","fields","ffe4a5","efd18b","374333","c48122","seal","firefly"),
            new("term12","夏至","sun","155879","5bc8c6","fff5db","ffda77","bold","shimmer"),
            new("term13","小暑","fan","e3dfc2","fff1d3","24395a","1c8790","fine","shimmer"),
            new("term14","大暑","melon","ffd086","f0deb2","692c32","f65543","bold","shimmer"),
            new("term15","立秋","maple","edd7b5","ffedc8","643529","c84a26","brush","leaves"),
            new("term16","處暑","geese","9b5355","ffc48c","fff6df","ffd589","fine","leaves"),
            new("term17","白露","dew","94bbbb","f2efe1","193f42","398676","light","shimmer"),
            new("term18","秋分","balance","f5c38f","f5e3cb","422d4a","ce6547","book","leaves"),
            new("term19","寒露","reeds","274266","7dabb0","fff8df","efe4ba","fine","fog"),
            new("term20","霜降","persimmon","d7e5e5","f5eada","3d4351","ee6d23","seal","snow"),
            new("term21","立冬","gate","d5dbea","f9f2e8","34465a","be4440","book","fog"),
            new("term22","小雪","hare","aac5df","fcf3e5","283c68","faeee2","light","snow"),
            new("term23","大雪","snow","152846","446e98","faf6ed","e5f8ff","bold","snow"),
            new("term24","冬至","bowl","78333a","bd6550","fff6da","ffb58e","brush","steam"),
            new("spring","春櫻漫山","blossom","f0d7d8","fff4da","663750","db788b","brush","pink"),
            new("summer","青嶼晴波","sail","1386a1","55c9c5","fff9df","ffe896","light","shimmer"),
            new("autumn","楓紅薄暮","maple","f9ba85","f1cb94","582433","bc3d21","book","leaves"),
            new("winter","雪落群峰","snow","79a1bf","dbe1eb","112d4f","ffdf98","fine","snow"),
            new("moon","月滿山河","moon","091638","344779","ffedbb","ffe4a2","moon","stars","MID-AUTUMN"),
            new("festival","燈火迎春","lantern","86132a","ce3727","ffe1a1","ffb34b","seal","embers","新 春"),
            new("lantern","元宵夜遊","lights","2e2146","97333e","ffedbd","ffc45f","brush","embers","上 元"),
            new("dragon","端午競渡","boat","084956","199385","fff1be","ffd36d","seal","shimmer","端 陽"),
            new("river","竹雨溪流","bamboo","9bbda9","ede9d1","183836","36775f","brush","rain"),
            new("dawn","曙光初現","sun","df7753","ffe196","562f38","fff2c4","bold","shimmer"),
            new("mist","靜謐遠山","willow","bccac6","ece8d6","31423f","435f57","brush","fog"),
            new("blossom","花間微光","bouquet","f4c0bf","fff2df","76384b","c93b61","book","pink"),
            new("violet","南瓜之夜","pumpkin","201335","482573","ffba54","fd8524","bold","embers","HALLOWEEN"),
            new("christmas","雪夜星燈","tree","092e32","146058","fff1d2","f6c45f","book","snow","Christmas"),
            new("fireworks","煙花映城","fireworks","102140","333b70","fff4cc","ffc470","bold","stars","TAIWAN"),
            new("seven","銀河相會","milky","221749","634b85","fff2d6","f7c7d9","moon","stars"),
            new("double","重陽菊影","mum","fff1c4","e3c16e","59352a","df8830","brush","leaves"),
            new("peace","白鴿與橄欖枝","dove","a5babe","e4e3d7","203845","fff9e8","fine","fog"),
            new("roots","島嶼的名字","island","e9daba","eedcb6","183f46","be4d39","book","fog"),
            new("pages","書頁之間","book","f3e3c0","e9ce9e","283347","33877d","book","shimmer"),
            new("space","星際軌道","orbit","0b1b38","23315f","cdeaff","edac76","bold","stars"),
            new("earth","蔚藍行星","earth","083a46","136469","eff2cb","9bdd9d","light","stars"),
            new("heart","心意相連","heart","f5c7cf","ffe8d7","8b234c","c72e51","book","pink"),
            new("play","乘風遠行","balloon","93cdda","fff0c5","194765","de493b","bold","shimmer"),
            new("city","城市剪影","city","ebba7e","fce1bc","3f3642","b54a35","bold","shimmer")
        ];
        return looks.ToDictionary(x=>x.Key);
    }
    public static string World(int md)=>md switch{
        1214 or 809 or 927 or 1211=>"roots",
        127 or 620 or 830 or 1210 or 921 or 1002 or 1202 or 612 or 220 or 128 or 718 or 915 or 1017 or 1209=>"peace",
        412 or 630 or 720 or 211 or 323=>"space",
        202 or 301 or 322 or 608 or 625 or 827 or 1105 or 1207=>"summer",
        303 or 321 or 422 or 522 or 605 or 629 or 907 or 916 or 920 or 1023 or 1205 or 126 or 330=>"earth",
        104 or 124 or 213 or 221 or 420 or 421 or 423 or 426 or 430 or 503 or 715 or 908 or 923 or 930 or 1005 or 1009 or 1027 or 1121=>"pages",
        210 or 521 or 607 or 618 or 1016=>"earth",
        603 or 611 or 812 or 1120 or 320 or 712=>"play",
        1031 or 1126 or 1024 or 310 or 529=>"city",
        _=>"heart"
    };
}

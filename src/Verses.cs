namespace ChronoWall;
static class Verses
{
    static readonly string[] Verse=[
        "寒枝上，幾點梅紅先報春。","山河凝雪，靜候春回。","燕子掠過新綠的田埂。","簷下聽雨，一把紙傘走過小巷。",
        "一聲春雷，萬物醒來。","風箏升起，晝夜平分。","柳色入煙，遙寄思念。","春雨落盡，竹筍破土。",
        "風從荷塘來，夏天到了。","麥穗漸飽，尚有餘地。","風過金黃的田，正是收種時。","把一年最長的白晝留給海。",
        "一把摺扇，搖來午後微風。","切開一顆冰涼的西瓜。","第一片紅葉，寫下秋意。","暑氣漸散，雁影向南。",
        "晨光藏在葉尖的一滴露。","一半日光，一半月色。","蘆花泛白，水岸添涼。","枝頭柿紅，等一場霜。",
        "掩窗點燈，收好一季的秋。","雪花輕落，兔足留痕。","松林披白，群峰無聲。","一碗湯圓，暖過最長的夜。"
    ];
    public static string Line(Event? e,DateTime date){
        if(e==null)return Daily.Text(date);
        if(e.Id.StartsWith("term"))return Verse[int.Parse(e.Id[4..])-1];
        return e.Id switch{
            "springfest"=>"開門迎春，願新歲平安。","eve"=>"燈火團圓，一起守歲。","lantern"=>"花燈照夜，月圓人團圓。",
            "dragon"=>"艾草迎風，鼓聲催舟。","moon"=>"一輪明月，千里同看。","seven"=>"銀河兩岸，今夜相逢。",
            "double"=>"登高望遠，籬下菊黃。","qingming"=>Verse[6],"peace"=>"願記憶留存，願和平長在。",
            "national"=>"湖畔燈明，煙花映照萬家。","un1214"=>"沿著溪流，聽葉間的風。","new"=>"迎接新年的第一道曙光。",
            "christmas"=>"雪落松枝，燈火映著每一份心意。","halloween"=>"南瓜燈亮了，今晚有糖嗎？",
            "mother"=>"一束花，送給一路照顧我的人。","father"=>"記得那些並肩走過的路。","child"=>"今天，讓想像力乘風起飛。",
            "valentine"=>"把喜歡說給在意的人聽。","labor"=>"謝謝每一雙讓城市運轉的手。",
            _=>Daily.Title(date)+"  ·  "+Daily.Text(date)
        };
    }
}

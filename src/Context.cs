global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
global using System.Windows;
global using System.Windows.Controls;
global using System.Windows.Media;
global using System.Windows.Media.Imaging;
global using System.Windows.Threading;
global using System.Runtime.InteropServices;
global using System.Text.Json;
global using System.Globalization;
global using System.Diagnostics;
global using System.Windows.Interop;
global using Forms = System.Windows.Forms;
namespace SeasonWisp;

record Event(string Id,string Name,string Category,string Theme,int Priority);
record Day(DateTime Date,string Lunar,List<Event> Events,string Season,bool Supported)
{
    public string Summary => Events.Count==0 ? T(Supported ? "四季日常" : "曆表範圍外 · 使用季節主題") : string.Join("  ·  ",Events.Select(x=>x.Name));
}
static class Almanac
{
    static readonly string[] Terms="小寒 大寒 立春 雨水 驚蟄 春分 清明 穀雨 立夏 小滿 芒種 夏至 小暑 大暑 立秋 處暑 白露 秋分 寒露 霜降 立冬 小雪 大雪 冬至".Split();
    static readonly string[] Months="正 二 三 四 五 六 七 八 九 十 十一 十二".Split();
    static readonly List<(DateTime date,int m,bool leap)> Starts=new();
    static readonly Dictionary<DateTime,int> Solar=new();
    static Almanac(){
        using var f=new StreamReader(typeof(Almanac).Assembly.GetManifestResourceStream("dates.csv")!);
        while(f.ReadLine() is string line){
            var a=line.Split(',');
            var date=DateTime.ParseExact(a[0],"yyyyMMdd",CultureInfo.InvariantCulture);
            if(a[1]=="0") Solar.Add(date,int.Parse(a[2]));
            else Starts.Add((date,int.Parse(a[1]),a[2]=="1"));
        }
    }
    public static Day Get(DateTime date,Settings s){
        date=date.Date;
        var season=date.Month switch{3 or 4 or 5=>"spring",6 or 7 or 8=>"summer",9 or 10 or 11=>"autumn",_=>"winter"};
        var events=new List<Event>();
        if(date.Year is <2026 or >2035)return new(date,T("支援 2026–2035 年"),events,season,false);
        var start=Starts.Last(x=>x.date<=date);
        int d=(date-start.date).Days+1;
        string day=d switch{10=>"初十",20=>"二十",30=>"三十",_=>"初十廿"[d/10].ToString()+"一二三四五六七八九"[d%10-1]};
        string lunar=Locale.English
            ?$"Lunar month {start.m}{(start.leap?" (leap)":"")}, day {d}"
            :(Locale.Index==1?"农历"+(start.leap?"闰":""):"農曆"+(start.leap?"閏":""))+Months[start.m-1]+"月"+day;
        void Add(string id,string name,string type,string theme,int weight){
            if(!s.Disabled.Contains(id)) events.Add(new(id,T(name),type,theme,weight));
        }
        void AddArt(string id,string theme,int weight)=>Add(id,Design.Map[theme].Label,"插畫主題",theme,weight);
        if(s.Festivals){
            switch(date.Month*100+date.Day){
                case 101: Add("new","元旦","固定節日","dawn",85);break;
                case 228: AddArt("peace","peace",120);break;
                case 404: Add("child","兒童節","固定節日","play",60);break;
                case 501: Add("labor","勞動節","固定節日","city",65);break;
                case 808: Add("father","父親節","文化紀念日","dawn",52);break;
                case 1010: AddArt("national","fireworks",89);break;
            }
            if(date.Month==5 && date.DayOfWeek==DayOfWeek.Sunday && date.Day is >=8 and <=14)
                Add("mother","母親節","文化紀念日","blossom",55);
            if(!start.leap)switch(start.m*100+d){
                case 101: Add("springfest","春節","傳統節日","festival",110);break;
                case 115: Add("lantern","元宵節","傳統節日","lantern",100);break;
                case 505: Add("dragon","端午節","傳統節日","dragon",100);break;
                case 707: Add("seven","七夕","傳統節日","seven",80);break;
                case 815: Add("moon","中秋節","傳統節日","moon",105);break;
                case 909: Add("double","重陽節","傳統節日","double",90);break;
            }
            if(start.m==12 && Starts.Any(x=>x.date==date.AddDays(1)&&x.m==1))Add("eve","除夕","傳統節日","festival",108);
        }
        if(s.International)switch(date.Month*100+date.Day){
            case 214: Add("valentine","情人節","國際主題日","heart",50);break;
            case 1031: Add("halloween","萬聖節","國際主題日","violet",50);break;
            case 1225: Add("christmas","聖誕節","國際主題日","christmas",54);break;
        }
        int md=date.Month*100+date.Day;
        if(s.International&&Daily.World.TryGetValue(md,out string? world)){
            var topic=Design.World(md);
            if(world==null)AddArt("un"+md,topic,30);
            else Add("un"+md,world,"國際日",topic,30);
        }
        if(Solar.TryGetValue(date,out int n)){
            if(s.Festivals&&n==7)Add("qingming","清明節","傳統節日","mist",118);
            if(s.Terms)Add($"term{n:00}",Terms[n-1],"節氣",$"term{n:00}",42);
        }
        return new(date,lunar,events.OrderByDescending(x=>x.Priority).ThenBy(x=>x.Id,StringComparer.Ordinal).ToList(),season,true);
    }
    public static Day? Next(DateTime date,Settings s){
        for(int i=1;i<=366;i++){var day=Get(date.AddDays(i),s);if(day.Events.Count>0)return day;}
        return null;
    }
}

class Settings
{
    public string Language{get;set;}=Locale.Default;
    public bool Enabled{get;set;}
    public string Fixed{get;set;}="";
    public string Temporary{get;set;}="";
    public DateTime Until{get;set;}
    public bool Startup{get;set;}
    public int Fps{get;set;}=30;
    public bool Economy{get;set;}=true;
    public bool Battery{get;set;}=true;
    public bool Fullscreen{get;set;}=true;
    public bool Still{get;set;}
    [System.Text.Json.Serialization.JsonIgnore]
    public int Rate=>Still?0:Economy?8:Fps;
    public void ChooseRate(int rate){
        if(rate is not (0 or 8 or 15 or 30))throw new ArgumentOutOfRangeException(nameof(rate));
        Still=rate==0;
        if(Still)return; // Keep the previous tier for 恢復動態.
        Economy=rate==8;
        if(!Economy)Fps=rate;
    }
    public bool Watercolor{get;set;}=true;
    public bool Caption{get;set;}=true;
    public HashSet<string> Scheduled{get;set;}=new();
    public int FixedVariant{get;set;}
    public bool Festivals{get;set;}=true;
    // Accept the old key on load. Only Festivals is written on save.
    [System.Text.Json.Serialization.JsonPropertyName("Taiwan")]
    public bool LegacyFestivals{set=>Festivals=value;}
    public bool International{get;set;}=true;
    public bool Terms{get;set;}=true;
    public HashSet<string> Disabled{get;set;}=new();
    public string Theme{get;set;}="系統";
    public string Fit{get;set;}="填滿";
    public string Fallback{get;set;}="safe";
    public bool First{get;set;}=true;
}
record Layer(string File,double Motion=0,double Rotation=0,double Zoom=0,double Opacity=1,double Seconds=12);
record Scene(string Id,string Name,string Kind="動畫",string File="",string Preview="",string Author="EMO Lab",string License="隨附使用",string Source="內建",string[]? Tags=null,Layer[]? Layers=null,string Particles="none",bool Cycle=false,int Variant=0,string Caption="")
{
    [System.Text.Json.Serialization.JsonIgnore]
    public string DisplayName=>Local?Name:T(Name);
    [System.Text.Json.Serialization.JsonIgnore]
    public string DisplayAuthor=>Local&&License=="使用者自備"&&Author=="未指定"?T(Author):Author;
    public bool Local=>Id.StartsWith("local-");
    public bool Exists=> (File==""||System.IO.File.Exists(File)) && (Layers?.All(l=>System.IO.File.Exists(l.File))??true);
}
class Library
{
    public readonly List<Scene> All=[
        new("spring","春櫻漫山"),new("summer","青嶼晴波"),new("autumn","楓紅薄暮"),new("winter","雪落群峰"),
        new("moon","月滿山河"),new("festival","燈火迎春"),new("river","竹雨溪流"),new("dawn","曙光初現"),
        new("mist","靜謐遠山"),new("blossom","花間微光"),new("violet","紫夜迷霧"),new("christmas","雪夜星燈"),
        new("tide","極光之潮","影片",Path.Combine(AppContext.BaseDirectory,"Tide.mp4"),Path.Combine(AppContext.BaseDirectory,"Tide.jpg")),
        new("safe","湖山靜影","靜態")];
    public Library(){
        foreach(var look in Design.Map.Values){
            var index=All.FindIndex(x=>x.Id==look.Key);
            string category=look.Key.StartsWith("term")?"節氣":look.Key is "spring" or "summer" or "winter" or "autumn"?"四季":"節日";
            var entry=new Scene(look.Key,look.Label,Tags:[category]);
            if(index<0)All.Add(entry);else All[index]=entry;
        }
    }
    public HashSet<string> Favorites=new();
    public readonly HashSet<string> Failed=new();
    public Scene Safe=>All.First(x=>x.Id=="safe");
    public Scene Pick(Day day,Settings s,bool forecast=false){
        IEnumerable<string> Candidates(){
            if(!forecast){
                if(s.Fixed!="")yield return s.Fixed;
                else if(s.Until.Date==day.Date)yield return s.Temporary;
            }
            foreach(var e in day.Events){
                foreach(var local in All.Where(x=>x.Local&&s.Scheduled.Contains(x.Id)&&x.Tags?.Contains(e.Id)==true).OrderBy(x=>x.Id,StringComparer.Ordinal))yield return local.Id;
                yield return e.Theme;
            }
            yield return day.Season;
            yield return s.Fallback;
        }
        foreach(var id in Candidates()){
            var item=All.Find(x=>x.Id==id);
            if(item!=null&&!Failed.Contains(id)&&item.Exists){
                bool daily=forecast||s.Fixed==""&&(s.Temporary==""||s.Until.Date!=day.Date);
                if(item.Local||item.Kind!="動畫")return item;
                if(!daily)return item with{Variant=s.Fixed==item.Id?s.FixedVariant:0};
                var current=day.Events.FirstOrDefault();
                string title=current?.Name??Daily.Title(day.Date);
                string detail=T(Verses.Line(current,day.Date));
                return item with{Variant=Daily.Key(day.Date),Caption=s.Caption?$"{day.Date:MM · dd}\n{title}\n{detail}":""};
            }
        }
        return Safe;
    }
}

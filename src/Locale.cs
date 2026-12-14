global using static ChronoWall.Locale;
namespace ChronoWall;

// One UI thread owns the shell, tray and wallpaper. Keep stored keys independent of display text.
static class Locale
{
    public const string Default="zh-Hant";
    public static readonly string[] Codes=[Default,"zh-Hans","en"];
    public static readonly string[] Names=["繁體中文","简体中文","English"];
    static readonly Dictionary<string,string[]> Texts=ReadLines("strings.tsv")
        .Select(line=>line.Split('\t')).ToDictionary(row=>row[0],StringComparer.Ordinal);
    // Optional fourth column supplies a short English label for month cells only.
    static readonly Dictionary<string,string> ShortNames=Texts.Values
        .Where(row=>row.Length==4).ToDictionary(row=>row[2],row=>row[3]);
    public static string MonthCell(string name)=>English?ShortNames.GetValueOrDefault(name,name):name;
    public static int Index{get;private set;}
    public static bool English=>Index==2;
    public static CultureInfo Culture=>CultureInfo.GetCultureInfo(Index switch{1=>"zh-CN",2=>"en-US",_=>"zh-TW"});
    public static void Use(string? code){
        Index=Math.Max(0,Array.IndexOf(Codes,code));
        CultureInfo.CurrentUICulture=Culture;
    }
    public static string T(string key)=>Index!=0&&Texts.TryGetValue(key,out var row)?row[Index]:key;
    public static string DateLabel(DateTime date,string chinese,string english)=>date.ToString(English?english:chinese,Culture);
    public static IEnumerable<string> ReadLines(string name){
        using var reader=new StreamReader(typeof(Locale).Assembly.GetManifestResourceStream(name)!);
        while(reader.ReadLine() is string line)if(line.Length>0)yield return line;
    }
}

using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;
namespace DayInk;

sealed class Store:IDisposable
{
    [DllImport("winsqlite3",CharSet=CharSet.Unicode)] static extern int sqlite3_open16(string name,out nint db);
    [DllImport("winsqlite3")] static extern int sqlite3_close(nint db);
    [DllImport("winsqlite3",CharSet=CharSet.Unicode)] static extern int sqlite3_prepare16_v2(nint db,string sql,int bytes,out nint statement,nint tail);
    [DllImport("winsqlite3")] static extern int sqlite3_step(nint stmt);
    [DllImport("winsqlite3")] static extern nint sqlite3_column_text16(nint stmt,int column);
    [DllImport("winsqlite3")] static extern int sqlite3_finalize(nint stmt);
    readonly nint db;
    readonly string config;
    public readonly string Root,Folder,LogPath,Marker;
    public Settings S=new();
    public readonly Library Lib=new();
    public bool Migrated{get;private init;}

    // Build a complete, independent profile before publishing it. Never edit the previous installation.
    public static Store OpenProfile(string local){
        string root=Path.Combine(local,"DayInk");
        string old=Path.Combine(local,"SeasonWisp");
        if(!File.Exists(Path.Combine(old,"data","seasonwisp.db")))old=Path.Combine(local,"ChronoWall");
        string database=Path.Combine(old,"data",Path.GetFileName(old).ToLowerInvariant()+".db");
        if(Directory.Exists(root)||!File.Exists(database))return new Store(root);

        string stage=Path.Combine(local,"DayInk-migration-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        try{
            using(var input=File.Open(database,FileMode.Open,FileAccess.Read,FileShare.None)){
                string copy=Path.Combine(stage,"data","dayink.db");
                Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
                using(var output=File.Create(copy))input.CopyTo(output);
                foreach(string suffix in new[]{"-wal","-journal"})
                    if(File.Exists(database+suffix))File.Copy(database+suffix,copy+suffix);

                string settings=Path.Combine(old,"config","settings.json");
                if(File.Exists(settings)){
                    Directory.CreateDirectory(Path.Combine(stage,"config"));
                    File.Copy(settings,Path.Combine(stage,"config","settings.json"));
                }
                string library=Path.Combine(old,"library");
                if(Directory.Exists(library)){
                    var options=new EnumerationOptions{RecurseSubdirectories=true,IgnoreInaccessible=false,AttributesToSkip=FileAttributes.ReparsePoint};
                    foreach(string file in Directory.EnumerateFiles(library,"*",options)){
                        string target=Path.Combine(stage,Path.GetRelativePath(old,file));
                        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                        File.Copy(file,target);
                    }
                }
                using var staged=new Store(stage);
                staged.RebaseLibrary(library,Path.Combine(root,"library"));
            }
            Directory.Move(stage,root);
        }catch{
            if(Directory.Exists(stage))Directory.Delete(stage,true);
            throw;
        }
        return new Store(root){Migrated=true};
    }

    void RebaseLibrary(string previous,string current){
        string prefix=previous+Path.DirectorySeparatorChar;
        string Rebase(string path)=>path.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)
            ?Path.Combine(current,path[prefix.Length..]):path;
        foreach(var scene in Lib.All.Where(item=>item.Local)){
            var updated=scene with{
                File=Rebase(scene.File),Preview=Rebase(scene.Preview),
                Layers=scene.Layers?.Select(layer=>layer with{File=Rebase(layer.File)}).ToArray()
            };
            Query($"UPDATE library SET json={Q(JsonSerializer.Serialize(updated))} WHERE id={Q(scene.Id)}");
        }
    }

    public Store(string root){
        Root=root;
        foreach(string x in new[]{"library","logs","config","data","cache","recovery"})Directory.CreateDirectory(Path.Combine(root,x));
        Folder=Path.Combine(root,"library");
        LogPath=Path.Combine(root,"logs","session.log");
        Marker=Path.Combine(root,"recovery","running");
        config=Path.Combine(root,"config","settings.json");
        if(File.Exists(config))try{S=JsonSerializer.Deserialize<Settings>(File.ReadAllText(config))??new();}catch{Log("settings.reset");}
        if(S.Fps!=15)S.Fps=30;
        S.Disabled??=new();S.Scheduled??=new();
        if(sqlite3_open16(Path.Combine(root,"data","dayink.db"),out db)!=0)throw new IOException("無法開啟本機資料庫");
        Query("CREATE TABLE IF NOT EXISTS library(id TEXT PRIMARY KEY, json TEXT NOT NULL)");
        Query("CREATE TABLE IF NOT EXISTS favorites(id TEXT PRIMARY KEY)");
        foreach(var row in Query("SELECT json FROM library ORDER BY rowid")){
            try{
                var item=JsonSerializer.Deserialize<Scene>(row)!;
                if(!item.Local||!Regex.IsMatch(item.Id,"^local-[0-9a-f]{32}$"))throw new InvalidDataException();
                Lib.All.Add(item);
            }catch{Log("library.invalid");}
        }
        Lib.Favorites=new(Query("SELECT id FROM favorites"));
    }
    List<string> Query(string sql){
        if(sqlite3_prepare16_v2(db,sql,-1,out var st,0)!=0)throw new IOException("無法讀取索引");
        try{
            var results=new List<string>();
            int code;
            while((code=sqlite3_step(st))==100)results.Add(Marshal.PtrToStringUni(sqlite3_column_text16(st,0))!);
            if(code!=101)throw new IOException("無法更新索引");
            return results;
        }finally{sqlite3_finalize(st);}
    }
    static string Q(string s)=>"'"+s.Replace("'","''")+"'";
    public void Add(Scene scene){
        Query($"INSERT INTO library VALUES ({Q(scene.Id)},{Q(JsonSerializer.Serialize(scene))})");
        Lib.All.Add(scene);
    }
    public void Star(Scene item){
        bool on=!Lib.Favorites.Contains(item.Id);
        Query(on?$"INSERT INTO favorites VALUES ({Q(item.Id)})":$"DELETE FROM favorites WHERE id={Q(item.Id)}");
        if(on)Lib.Favorites.Add(item.Id);else Lib.Favorites.Remove(item.Id);
    }
    public void Delete(Scene item){
        if(!item.Local||!Regex.IsMatch(item.Id,"^local-[0-9a-f]{32}$"))return;
        string dir=Path.Combine(Folder,item.Id);
        if(Directory.Exists(dir))Directory.Delete(dir,true);
        if(Lib.Favorites.Contains(item.Id))Star(item);
        Query($"DELETE FROM library WHERE id={Q(item.Id)}");
        Lib.All.Remove(item);
    }
    public void Save(){
        File.WriteAllText(config+".new",JsonSerializer.Serialize(S));
        File.Move(config+".new",config,true);
    }
    public void Log(string msg){
        try{
            if(File.Exists(LogPath)&&new FileInfo(LogPath).Length>262144)File.Move(LogPath,LogPath+".old",true);
            File.AppendAllText(LogPath,$"{DateTimeOffset.Now:O} {msg}\n");
        }catch{}
    }
    public void Dispose()=>sqlite3_close(db);
}

static class MediaFiles
{
    const int MB=1024*1024;
    static readonly string[] Images=[".png",".jpg",".jpeg",".webp"];
    public static BitmapSource Load(string path,int width=4096){
        using var f=File.OpenRead(path);
        var decoder=BitmapDecoder.Create(f,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.None);
        var frame=decoder.Frames[0];
        if(frame.PixelWidth>12288||frame.PixelHeight>12288||(long)frame.PixelWidth*frame.PixelHeight>40_000_000)
            throw new InvalidDataException("圖片解析度過高");
        var bitmap=new BitmapImage();
        f.Position=0;
        bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;
        bitmap.StreamSource=f;bitmap.DecodePixelWidth=Math.Min(width,frame.PixelWidth);
        bitmap.EndInit();bitmap.Freeze();
        return bitmap;
    }
    static void Require(bool condition){if(!condition)throw new InvalidDataException("素材格式、資源或安全檢查未通過");}
    static void ValidateMedia(string path){
        var ext=Path.GetExtension(path).ToLowerInvariant();
        using var file=File.OpenRead(path);
        Span<byte> head=stackalloc byte[12];
        file.ReadExactly(head);
        Require(ext switch{
            ".webp"=>head[..4].SequenceEqual("RIFF"u8)&&head[8..].SequenceEqual("WEBP"u8),
            ".jpg" or ".jpeg"=>head[0]==255&&head[1]==216&&head[2]==255,
            ".png"=>head.StartsWith(new byte[]{137,80,78,71,13,10,26,10}),
            ".mp4"=>head[4..8].SequenceEqual("ftyp"u8),_=>false});
        if(ext!=".mp4"){
            Require(file.Length<=48L*MB);
            var b=Load(path);
            _=b.PixelWidth;
        }else{
            byte[] buf=new byte[Math.Min(file.Length,MB*4)];
            file.Position=0; file.ReadExactly(buf);
            if(buf.AsSpan().IndexOf("avc1"u8)<0){
                file.Position=file.Length-buf.Length;file.ReadExactly(buf);
                Require(buf.AsSpan().IndexOf("avc1"u8)>=0||buf.AsSpan().IndexOf("avc3"u8)>=0);
            }
        }
    }
    public static Scene Import(Store store,string source){
        string id="local-"+Guid.NewGuid().ToString("N"), folder=Path.Combine(store.Folder,id);
        Require(new FileInfo(source).Length is >0 and <=512L*MB);
        Directory.CreateDirectory(folder);
        try{
            string ext=Path.GetExtension(source).ToLowerInvariant();
            Scene item;
            if(ext is ".dayink" or ".seasonwisp" or ".chronowall")item=Package(source,folder,id);
            else{
                Require(Images.Contains(ext)||ext==".mp4");
                string path=Path.Combine(folder,"media"+ext);
                File.Copy(source,path);
                ValidateMedia(path);
                item=new(id,Path.GetFileNameWithoutExtension(source),ext==".mp4"?"影片":"靜態",path,
                    ext==".mp4"?"":path,"未指定","使用者自備",Path.GetFileName(source));
            }
            store.Add(item);
            return item;
        }catch{Directory.Delete(folder,true);throw;}
    }
    record Manifest(int SchemaVersion,string Id,string Name,string Version,string Author,string License,string[] ThemeTags,
                    string SceneType,string Preview,string[] Assets,Render Render,Layer[]? Layers,string? Video,string? Image);
    record Render(string Particles,bool DayNight,bool? Loop,bool? Muted);
    static Scene Package(string source,string dir,string id){
        using var zip=ZipFile.OpenRead(source);
        Require(zip.Entries.Count is >=3 and <=32);
        var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        long total=0;
        string Local(string name)=>Path.Combine(dir,name);
        foreach(var e in zip.Entries){
            string n=e.FullName;
            Require(((e.ExternalAttributes>>16)&0xf000)!=0xa000 && (e.ExternalAttributes&0x400)==0);
            if(n=="assets/"&&e.Length==0)continue;
            Require(names.Add(n)&&n.Length<=104&&e.Length>0&&(total+=e.Length)<=512L*MB);
            Require(n is "manifest.json" or "LICENSE.txt" ? e.Length<=65536 :
                Regex.IsMatch(n,@"\A(?:assets/)?[a-zA-Z0-9_-]{1,80}\.(png|webp|jpeg|jpg|mp4)\z")&&
                !Regex.IsMatch(Path.GetFileNameWithoutExtension(n),@"^(CON|NUL|AUX|PRN|COM\d|LPT\d)$",RegexOptions.IgnoreCase));
            string p=Local(n);
            Require(Path.GetFullPath(p).StartsWith(dir+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase));
            Directory.CreateDirectory(Path.GetDirectoryName(p)!);
            using(var input=e.Open())using(var output=new FileStream(p,FileMode.CreateNew)){
                byte[] buffer=new byte[65536];int read;
                while((read=input.Read(buffer))>0){Require(output.Length+read<=e.Length);output.Write(buffer,0,read);}
                Require(output.Length==e.Length);
            }
            if(n!="manifest.json"&&n!="LICENSE.txt")ValidateMedia(p);
        }
        Require(names.Contains("manifest.json"));
        var m=JsonSerializer.Deserialize<Manifest>(File.ReadAllText(Local("manifest.json")),new JsonSerializerOptions{
            PropertyNamingPolicy=JsonNamingPolicy.SnakeCaseLower,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,
            RespectRequiredConstructorParameters=false,MaxDepth=8})!;
        Require(m.SchemaVersion==1 && new[]{m.Id,m.Name,m.Author,m.License,m.Version}.All(x=>!string.IsNullOrWhiteSpace(x)&&x.Length<160&&!x.Any(char.IsControl))
            &&m.ThemeTags is {Length:<=40}&&m.ThemeTags.All(x=>x!=null&&x.Length<=40)
            &&m.Render.Particles is "none" or "rain" or "snow" or "leaves"&&m.Assets is {Length:>0 and <=16});
        bool Picture(string n)=>names.Contains(n)&&Images.Contains(Path.GetExtension(n));
        Require(Picture(m.Preview)&&m.Assets.All(n=>names.Contains(n)&&(Picture(n)||n.EndsWith(".mp4"))));
        string kind,file="";
        Layer[]? layers=null;
        switch(m.SceneType){
            case "layered":
                Require(m.Layers is {Length:>=1 and <=8});
                long pixels=0;
                foreach(var l in m.Layers!){
                    Require(Picture(l.File)&&m.Assets.Contains(l.File)&&Math.Abs(l.Motion)<=200&&Math.Abs(l.Rotation)<=90&&
                        Math.Abs(l.Zoom)<=0.5&&l.Opacity is >=0 and <=1&&l.Seconds is >=1 and <=600);
                    var b=Load(Local(l.File));
                    Require((pixels+=(long)b.PixelWidth*b.PixelHeight)<=32_000_000);
                }
                layers=m.Layers.Select(l=>l with{File=Local(l.File)}).ToArray();kind="動畫";break;
            case "video":
                Require(m.Video!=null&&m.Assets.Contains(m.Video)&&m.Video.EndsWith(".mp4")&&m.Render.Loop==true&&m.Render.Muted==true);
                file=Local(m.Video!);kind="影片";break;
            case "image":
                Require(m.Image!=null&&m.Assets.Contains(m.Image)&&Picture(m.Image));
                file=Local(m.Image!);kind="靜態";break;
            default:throw new InvalidDataException();
        }
        return new(id,m.Name,kind,file,Local(m.Preview),m.Author,m.License,Path.GetFileName(source),m.ThemeTags,layers,m.Render.Particles,m.Render.DayNight);
    }
}

namespace SeasonWisp;

// Refer only to this app's unmodified open-source releases, never a synced font cache.
static class Lettering
{
    internal const string Kai="LXGW WenKai TC",Song="Source Han Serif TC",Hei="Source Han Sans TC";
    static readonly Uri Folder=new(Path.Combine(AppContext.BaseDirectory,"fonts")+Path.DirectorySeparatorChar);
    static readonly Dictionary<string,FontFamily> Families=new();
    internal static FontFamily Family(string name){
        if(!Families.TryGetValue(name,out var font)){
            if(name is Kai or Song or Hei){
                var bundled=new FontFamily(Folder,"./#"+name);
                var face=new Typeface(bundled,FontStyles.Normal,Weight(name),FontStretches.Normal);
                font=face.TryGetGlyphTypeface(out var glyph)&&glyph.FontUri.IsFile&&
                    Folder.IsBaseOf(glyph.FontUri)?bundled:new FontFamily("Microsoft JhengHei UI");
            }else font=new FontFamily(name);
            Families[name]=font;
        }
        return font;
    }
    internal static string Title(Design art)=>art.Key switch{
        "term01" or "term03" or "term04" or "term07" or "term08" or "term09" or "term13" or
        "term15" or "term20" or "term21" or "term24" or "spring" or "river" or "mist" or
        "blossom" or "lantern" or "double" or "heart" or "play" => Kai,
        "term05" or "term12" or "term14" or "dragon" or "festival" or "fireworks" or
        "city" or "space" or "earth" or "violet" => Hei,
        _=>Song
    };
    internal static FontWeight Weight(string name)=>name==Hei?FontWeights.Bold:FontWeights.Normal;
}

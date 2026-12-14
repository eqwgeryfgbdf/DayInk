namespace ChronoWall;

sealed class SceneView:FrameworkElement,IDisposable
{
    readonly Scene scene;
    readonly Settings prefs;
    readonly DispatcherTimer tick=new(DispatcherPriority.Render);
    readonly Stopwatch clock=new();
    readonly BitmapSource[] layers=[];
    readonly BitmapSource? photo;
    readonly MediaPlayer? player;
    readonly bool thumbnail,previewOnly,still;
    readonly Design? design;
    readonly Action? failed;
    bool paused=true,disposed,ready;
    int minute=-1;
    DrawingGroup? lettering;
    BitmapSource? background;
    int lastDecodeWidth;
    internal bool Painted{get;private set;}
    internal static string PaintingPath(string id)=>Path.Combine(AppContext.BaseDirectory,"paintings",id+".png");
    void ReadLandscape(int pixels){
        if(background!=null&&Math.Abs(lastDecodeWidth-pixels)<=96)return;
        BitmapSource Load(Stream input){
            var image=new BitmapImage();
            image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;
            if(pixels<(Painted?1600:2400))image.DecodePixelWidth=pixels;
            image.StreamSource=input;image.EndInit();image.Freeze();
            return image;
        }
        lastDecodeWidth=pixels;
        if(Painted){
            try{
                using var source=File.OpenRead(PaintingPath(scene.Id));
                background=Load(source);
                return;
            }catch(Exception e) when(e is IOException or NotSupportedException or FileFormatException or UnauthorizedAccessException or ArgumentException){
                Painted=false;
                lettering=null;veilDrawing=null;words=Rect.Empty;
            }
        }
        using var plate=typeof(Design).Assembly.GetManifestResourceStream($"plates.{scene.Id}.jpg")!;
        background=Load(plate);
    }
    readonly DrawingVisual motion=new();
    readonly DrawingVisual titles=new();
    protected override int VisualChildrenCount=>2;
    protected override Visual GetVisualChild(int index)=>index==0?motion:index==1?titles:throw new ArgumentOutOfRangeException(nameof(index));
    MatrixTransform? layout;
    // Retain the expensive landscape on its own surface. The animated child
    // can be redrawn without rebuilding geometry or submitting thousands of paths.
    void Advance(){
        if(disposed||paused)return;
        if(layers.Length>0||minute!=(int)DateTime.Now.TimeOfDay.TotalMinutes){InvalidateVisual();return;}
        if(layout!=null)DrawMotion(clock.Elapsed.TotalSeconds);
    }
    Illustration? illustration;
    Rect captionArea=Rect.Empty;
    MatrixTransform? plateTransform;
    internal void Sample(double seconds)=>DrawMotion(seconds);
    void DrawMotion(double t){
        using var dc=motion.RenderOpen();
        dc.PushTransform(layout!);
        dc.PushClip(ClipArea);
        if(design?.Reverse==true)dc.PushTransform(Flip);
        if(illustration!=null){
            dc.PushTransform(plateTransform!);
            illustration.Draw(dc,t,captionArea,Painted);
            dc.Pop();
        }else Effects(dc,t);
        if(design?.Reverse==true)dc.Pop();
        dc.Pop();dc.Pop();
        Frames++;
    }
    static readonly MatrixTransform Flip=CreateFlip();
    static MatrixTransform CreateFlip(){var t=new MatrixTransform(-1,0,0,1,1600,0);t.Freeze();return t;}
    static readonly RectangleGeometry ClipArea=CreateClip();
    static RectangleGeometry CreateClip(){var clip=new RectangleGeometry(new Rect(0,0,1600,900));clip.Freeze();return clip;}
    Drawing? veilDrawing;
    bool stackedCaption;
    Rect words=Rect.Empty;
    internal Rect VisibleWords{get;private set;}=Rect.Empty;
    DrawingGroup Caption(){
        var content=new DrawingGroup();
        var art=design!;
        string[] parts=scene.Caption.Length>0?scene.Caption.Split('\n'):["",T(art.Label),""];
        var ink=BrushOf(art.Ink);
        var culture=Locale.Culture;
        string title=parts[1];
        bool traditional=!Locale.English&&(art.Style is "brush" or "seal" or "fine")&&title.Length<=3;
        using(var dc=content.Open()){
            void Text(string value,string face,double size,double x,double y,double limit,Brush color,FontWeight weight=default){
                var type=new Typeface(Lettering.Family(face),FontStyles.Normal,weight==default?FontWeights.Normal:weight,FontStretches.Normal);
                FormattedText Format(double em)=>new(value,culture,FlowDirection.LeftToRight,type,em,color,1);
                var text=Format(size);
                if(Locale.English&&text.Width>limit&&value.Contains(' ')&&(value==title||value==parts[2])){
                    // Split close to the middle so both lines remain readable on the wallpaper.
                    int split=Enumerable.Range(1,value.Length-1).Where(i=>value[i]==' ').MinBy(i=>Math.Abs(i*2-value.Length));
                    value=value[..split]+"\n"+value[(split+1)..];
                    size=Math.Min(size,y<550?51:25);
                    text=Format(size);
                }
                if(text.Width>limit)text=Format(size*limit/text.Width);
                if(Locale.English&&value.Contains('\n')&&y<550)y=429-text.Height/2;
                words.Union(new Rect(x,y,text.Width,text.Height));
                dc.DrawText(text,new(x,y));
            }
            var foreground=Hex(art.Ink);
            var baseTone=foreground.R+foreground.G+foreground.B>510?Hex("09192c"):Hex(art.Paper);
            if(!stackedCaption && (Painted||art.Motif is ("ice" or "snow" or "bamboo" or "geese" or "fields" or "reeds" or "lotus" or "sun" or "city"))){
                var veil=new LinearGradientBrush(Color.FromArgb((byte)(Painted?182:108),baseTone.R,baseTone.G,baseTone.B),Color.FromArgb(0,baseTone.R,baseTone.G,baseTone.B),
                    new Point(art.Reverse?1:0,.5),new Point(art.Reverse?0:1,.5));
                var layer=new DrawingGroup();
                using(var shade=layer.Open())shade.DrawRectangle(veil,null,art.Reverse?new Rect(-320,0,1350,900):new Rect(-580,0,1400,900));
                layer.Freeze();veilDrawing=layer;
            }
            string date=parts[0];
            string dateFace=date.Any(c=>c>='\u3400')?Lettering.Song:art.Style=="bold"?"Bahnschrift, Segoe UI":"Georgia, Segoe UI";
            if(traditional){
                double em=title.Length==3?102:136;
                double top=title.Length==3?255:271;
                for(int i=0;i<title.Length;i++)Text(title[i].ToString(),art.Face,em,302,top+i*em,em*1.08,ink,art.Weight);
                if(date.Length>0)Text(date,dateFace,28,186,top+22,111,ink);
                var seal=BrushOf(art.Sky is "86132a" or "78333a" or "2e2146" or "084956"?"ffdd95":"ae392f");
                dc.DrawRoundedRectangle(seal,null,new Rect(449,top+em*title.Length-64,41,68),5,5);
                var stampInk=((SolidColorBrush)seal).Color.R>220?BrushOf("822331"):Brushes.White;
                Text(T("時"),Lettering.Kai,23,458,top+em*title.Length-60,27,stampInk);
                Text("景",Lettering.Kai,23,458,top+em*title.Length-32,27,stampInk);
            }else{
                double left=230;
                bool script=art.Key=="christmas";
                string kicker=art.Kicker!=""?T(art.Kicker):scene.Id.StartsWith("term")?T("節 氣")+"   /   "+scene.Id[4..]:"";
                if(date.Length>0)Text(date,dateFace,34,left,284,180,ink);
                if(kicker!="")Text(kicker,script?"Gabriola, Georgia":art.Key=="violet"?"Impact":Lettering.Song,script?62:29,date.Length==0?left:430,script?247:286,324,ink);
                var label=!Locale.English&&title.Length<=4?string.Join(art.Style=="bold"?"":" ",title.ToCharArray()):title;
                double em=title.Length<=4?111:title.Length<=7?74:59;
                Text(label,art.Face,em,left-6,429-em*.58,554,ink,art.Weight);
                dc.DrawRectangle(ink,null,new Rect(left,550,art.Style=="bold"?184:85,art.Style=="bold"?8:2));
            }
            if(parts[2].Length>0&&(!previewOnly||ActualWidth>480))
                Text(parts[2],Lettering.Song,27,232,588,535,ink);
        }
        content.Freeze();return content;
    }
    static readonly Random Seed=new(113);
    static readonly (double x,double y,double speed)[] Dust=Enumerable.Range(0,165).Select(i=>(Seed.NextDouble()*1680,Seed.NextDouble()*966,.4+Seed.NextDouble())).ToArray();
    static readonly Rect Full=new(0,0,1600,900);
    public bool VideoReady=>ready;
    public int Frames{get;private set;}
    public SceneView(Scene item,Settings settings,bool thumb=false,Action? error=null,bool preview=false){
        design=Design.Find(item.Id);previewOnly=preview;still=settings.Still||thumb;
        scene=item;prefs=settings;thumbnail=thumb;failed=error;
        AddVisualChild(motion);AddVisualChild(titles);
        ClipToBounds=true;IsHitTestVisible=false;
        if((thumb||still&&item.Kind=="影片")&&item.Preview!="")photo=MediaFiles.Load(item.Preview,thumb?640:4096);
        else if(item.Kind=="影片"){
            player=new(){IsMuted=true,Volume=0,ScrubbingEnabled=true};
            player.MediaOpened+=(_,_)=>{
                if(disposed)return;
                if(!player.HasVideo){Fail();return;}
                ready=true;player.Position=TimeSpan.Zero;
                if(!paused)player.Play();else player.Pause();
                InvalidateVisual();
            };
            player.MediaEnded+=(_,_)=>{if(!disposed&&!paused){player.Position=TimeSpan.Zero;player.Play();}};
            player.MediaFailed+=(_,_)=>Fail();
            player.Open(new Uri(item.File));player.Pause();
        }
        else if(item.File!="")photo=MediaFiles.Load(item.File,thumb?640:4096);
        else if(item.Layers!=null)layers=item.Layers.Select(l=>MediaFiles.Load(l.File)).ToArray();
        if(design!=null){
            Painted=settings.Watercolor;
            illustration=new Illustration(item.Id,still?0:settings.Rate);
        }
        double step=1000.0/(settings.Economy?8:preview?Math.Min(15,settings.Fps):settings.Fps);
        tick.Interval=TimeSpan.FromMilliseconds(step);
        tick.Tick+=(_,_)=>{
            double ms=clock.Elapsed.TotalMilliseconds;
            double until=step-(ms%step);
            if(until<step*.28)until+=step;
            tick.Interval=TimeSpan.FromMilliseconds(until);
            Advance();
        };
    }
    void Fail(){if(!disposed&&failed!=null)Dispatcher.BeginInvoke(()=>{if(!disposed)failed();});}
    public void Pause(bool pause){
        pause|=still;
        if(disposed||pause==paused)return;
        paused=pause;
        if(paused){clock.Stop();tick.Stop();player?.Pause();}
        else{
            clock.Start();
            if(ready)player?.Play();
            if(scene.Kind=="動畫")tick.Start();
        }
    }
    public void Dispose(){disposed=true;tick.Stop();player?.Close();clock.Stop();}
    static string Sky(Design design){
        var ink=Hex(design.Ink);
        return ink.R+ink.G+ink.B>510?"14233c":design.Paper;
    }
    static Color Hex(string hex)=>(Color)ColorConverter.ConvertFromString("#"+hex)!;
    static SolidColorBrush Paint(Color c){var b=new SolidColorBrush(c);b.Freeze();return b;}
    static Brush BrushOf(string c)=>Paint(Hex(c));
    static double Night(double hour)=>Math.Clamp(Math.Max((hour-16.5)/3.5,(8-hour)/3),0,1);
    Brush[]? inks;
    Pen? stroke;
    void Effects(DrawingContext dc,double t){
        string fx=scene.Local?scene.Particles:"none";
        if(fx=="none")return;
        var tint=fx switch{"rain"=>"c0edff","leaves"=>"ff9a48",_=>"ffffff"};
        inks??=Enumerable.Range(0,9).Select(i=>{var c=Hex(tint);c.A=(byte)(40+i*22);return (Brush)Paint(c);}).ToArray();
        if(stroke==null){stroke=new Pen(inks[5],1.5);stroke.Freeze();}
        int count=fx is "rain" or "snow"?115:48;
        if(prefs.Economy)count/=3;
        for(int i=0;i<count;i++){
            var (x,y,v)=Dust[i];
            double a=t*v+i;
            x+=Math.Sin(a*.56)*36;
            y=(y+v*t*(fx=="rain"?365:26))%966-32;
            var brush=inks[(int)Math.Round(4+4*Math.Sin(a))];
            if(fx=="rain")dc.DrawLine(stroke,new(x,y),new(x-7,y+24));
            else if(fx is "leaves" or "pink"){
                dc.PushTransform(new RotateTransform(a*55,x,y));
                dc.DrawEllipse(brush,null,new(x,y),8*v,3.4*v);dc.Pop();
            }else dc.DrawEllipse(brush,null,new(x,y),2.7*v,2.7*v);
        }
    }
    protected override void OnRender(DrawingContext dc){
        double w=ActualWidth,h=ActualHeight;
        if(w<=0||h<=0)return;
        dc.DrawRectangle(BrushOf("12253b"),null,new(0,0,w,h));
        Rect Fit(double iw,double ih){
            if(prefs.Fit=="延展")return new(0,0,w,h);
            double scale=prefs.Fit=="符合"?Math.Min(w/iw,h/ih):Math.Max(w/iw,h/ih);
            return new((w-iw*scale)/2,(h-ih*scale)/2,iw*scale,ih*scale);
        }
        if(photo!=null){dc.DrawImage(photo,Fit(photo.PixelWidth,photo.PixelHeight));return;}
        if(player!=null){
            if(ready&&player.NaturalVideoWidth>0)dc.DrawVideo(player,Fit(player.NaturalVideoWidth,player.NaturalVideoHeight));
            return;
        }
        var r=Fit(1600,900);
        // On tall screens keep the subject at the bottom and put the title in
        // the open sky. Mirrored plates have their focal point on the left.
        bool stacked=design!=null&&prefs.Fit=="填滿"&&w/h<1.16;
        if(stacked){
            double size=Math.Min(w/888,h/(prefs.Caption?1330:900));
            double center=design!.Reverse?451:1149;
            double origin=Math.Clamp(w*.5-center*size,w-1600*size,0);
            r=new(origin,h-900*size,1600*size,900*size);
            dc.DrawRectangle(BrushOf(Sky(design)),null,new Rect(0,0,w,h));
        }
        layout=new MatrixTransform(r.Width/1600,0,0,r.Height/900,r.X,r.Y);layout.Freeze();
        dc.PushTransform(layout);
        dc.PushClip(ClipArea);
        double t=still?0:clock.Elapsed.TotalSeconds;
        var now=still?TimeSpan.FromHours(12):DateTime.Now.TimeOfDay;
        if(layers.Length>0){
            for(int i=0;i<layers.Length;i++){
                var l=scene.Layers![i];
                double f=Math.Sin(t*Math.Tau/l.Seconds);
                dc.PushTransform(new TranslateTransform(l.Motion*f,0));
                dc.PushTransform(new RotateTransform(l.Rotation*f,800,450));
                dc.PushTransform(new ScaleTransform(1+l.Zoom*f,1+l.Zoom*f,800,450));
                dc.PushOpacity(l.Opacity);dc.DrawImage(layers[i],Full);dc.Pop();dc.Pop();dc.Pop();dc.Pop();
            }
            if(scene.Cycle){dc.PushOpacity(Night(now.TotalHours)*.53);dc.DrawRectangle(BrushOf("0b1740"),null,Full);dc.Pop();}
        }else{
            double dpi=VisualTreeHelper.GetDpi(this).DpiScaleX;
            int pixels=Math.Clamp((int)Math.Ceiling(r.Width*dpi/16)*16,320,thumbnail?480:2560);
            if(design!=null){
                minute=(int)now.TotalMinutes;
                ReadLandscape(pixels);
                double pan=(scene.Variant*37%31);
                if(design.Reverse)dc.PushTransform(Flip);
                var plate=scene.Variant==0?Full:new Rect(-pan,-pan*.55,1632,918);
                plateTransform=new MatrixTransform(plate.Width/1600,0,0,plate.Height/900,plate.X,plate.Y);
                plateTransform.Freeze();
                dc.DrawImage(background!,plate);
                if(design.Reverse)dc.Pop();
                double shade=Night(now.TotalHours)*.21;
                if(shade>0)dc.DrawRectangle(Paint(Color.FromArgb((byte)(shade*255),8,21,48)),null,Full);
                var warm=Math.Max(0,1-Math.Abs(now.TotalHours-17.5)/1.6);
                if(warm>0)dc.DrawRectangle(Paint(Color.FromArgb((byte)(warm*25),255,116,42)),null,Full);
            }else{
                // Asset-independent static fallback, even if a media decoder is unavailable.
                dc.DrawRectangle(new LinearGradientBrush(Hex("4d93bb"),Hex("ffe3a5"),90),null,Full);
                dc.DrawEllipse(BrushOf("fff2ce"),null,new(1100,365),92,92);
                dc.DrawGeometry(BrushOf("345579"),null,Geometry.Parse("M0 643 L427 333 873 659 1261 416 1600 630 1600 900 0 900Z"));
                dc.DrawRectangle(new LinearGradientBrush(Hex("a2ced2"),Hex("124069"),90),null,new(0,664,1600,236));
                dc.DrawGeometry(BrushOf("0c3148"),null,Geometry.Parse("M0 532 L555 715 0 804Z M1600 585 L1212 731 1600 758Z"));
            }
        }
        dc.Pop();dc.Pop();
        using(var overlay=titles.RenderOpen()){
            captionArea=VisibleWords=Rect.Empty;
            if(design!=null&&stacked){
                var sky=Hex(Sky(design));
                var fade=new LinearGradientBrush(sky,Color.FromArgb(0,sky.R,sky.G,sky.B),90);
                overlay.DrawRectangle(fade,null,new Rect(0,r.Top-1,w,1+r.Height*.24));
            }
            if(design!=null&&prefs.Caption){
                if(stackedCaption!=stacked){stackedCaption=stacked;lettering=null;veilDrawing=null;words=Rect.Empty;}
                lettering??=Caption();
                var title=Matrix.Identity;
                if(stacked){
                    double k=Math.Min(w*.72/words.Width,Math.Min(r.Top*.76/words.Height,w/590));
                    title.Scale(k,k);
                    title.Translate((w-words.Width*k)*.5-words.X*k,(r.Top-words.Height*k)*.5-words.Y*k);
                }else{
                    double left=Math.Max(0,-r.X*1600/r.Width);
                    double shift=design.Reverse?(design.Motif is "ice" or "snow" or "lotus" or "bamboo" or "fan"?790:660)-Math.Max(0,left-40):Math.Max(0,left-150);
                    double k=Math.Min(1,Math.Min((w*.46)/(words.Width*r.Width/1600),h*.84/(words.Height*r.Height/900)));
                    title.ScaleAt(k,k,words.X+words.Width/2,words.Y+words.Height/2);
                    title.Translate(shift,0);
                    title.Append(layout.Matrix);
                    Rect area=new MatrixTransform(title).TransformBounds(words);
                    double margin=.035*w;
                    title.Translate(Math.Max(0,margin-area.Left)-Math.Max(0,area.Right-w+margin),
                        Math.Max(0,.05*h-area.Top)-Math.Max(0,area.Bottom-h*.95));
                }
                var transform=new MatrixTransform(title);
                VisibleWords=transform.TransformBounds(words);
                captionArea=layout.Inverse!.TransformBounds(VisibleWords);
                if(design.Reverse)captionArea=Flip.TransformBounds(captionArea);
                captionArea=plateTransform!.Inverse!.TransformBounds(captionArea);
                captionArea.Inflate(24,28);
                if(veilDrawing!=null){
                    dc.PushClip(new RectangleGeometry(r));dc.PushTransform(transform);
                    dc.DrawDrawing(veilDrawing);dc.Pop();dc.Pop();
                }
                overlay.PushClip(new RectangleGeometry(stacked?new Rect(0,0,w,h):r));
                overlay.PushTransform(transform);
                overlay.DrawDrawing(lettering);
                overlay.Pop();overlay.Pop();
            }
        }
        DrawMotion(t);
    }
}

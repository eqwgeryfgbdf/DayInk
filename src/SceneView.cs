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
    readonly bool thumbnail;
    readonly Action? failed;
    bool paused=true,disposed,ready;
    int minute=-1;
    DrawingGroup? lettering;
    BitmapSource? background;
    readonly DrawingVisual motion=new();
    protected override int VisualChildrenCount=>1;
    protected override Visual GetVisualChild(int index)=>index==0?motion:throw new ArgumentOutOfRangeException(nameof(index));
    MatrixTransform? layout;
    // Retain the expensive landscape on its own surface. The animated child
    // can be redrawn without rebuilding geometry or submitting thousands of paths.
    BitmapSource Bake(double hour,int width){
        var visual=new DrawingVisual();
        using(var dc=visual.RenderOpen()){
            dc.PushTransform(new ScaleTransform(width/1600d,width/1600d));
            dc.DrawDrawing(Landscape(hour));
            dc.Pop();
        }
        var surface=new RenderTargetBitmap(width,width*9/16,96,96,PixelFormats.Pbgra32);
        surface.Render(visual);surface.Freeze();return surface;
    }
    void Advance(){
        if(disposed||paused)return;
        if(layers.Length>0||minute!=(int)DateTime.Now.TimeOfDay.TotalMinutes){InvalidateVisual();return;}
        if(layout!=null)DrawMotion(clock.Elapsed.TotalSeconds);
    }
    void DrawMotion(double t){
        using var dc=motion.RenderOpen();
        dc.PushTransform(layout!);
        dc.PushClip(ClipArea);
        Effects(dc,t);
        dc.Pop();dc.Pop();
        Frames++;
    }
    static readonly RectangleGeometry ClipArea=CreateClip();
    static RectangleGeometry CreateClip(){var clip=new RectangleGeometry(new Rect(0,0,1600,900));clip.Freeze();return clip;}
    DrawingGroup Caption(){
        var content=new DrawingGroup();
        var lines=scene.Caption.Split('\n');
        using(var pen=content.Open()){
            var gradient=new LinearGradientBrush(Color.FromArgb(0,6,25,41),Color.FromArgb(209,6,25,41),90);
            pen.DrawRectangle(gradient,null,new Rect(0,570,1600,330));
            for(int i=0;i<lines.Length;i++){
                var text=new FormattedText(lines[i],CultureInfo.GetCultureInfo("zh-TW"),FlowDirection.LeftToRight,
                    new Typeface(new FontFamily("Microsoft JhengHei UI"),FontStyles.Normal,i==0?FontWeights.SemiBold:FontWeights.Normal,FontStretches.Normal),
                    i==0?33:20,Brushes.White,1.0);
                pen.DrawText(text,new Point(1500-text.Width,i==0?736:788));
            }
        }
        content.Freeze();return content;
    }
    static readonly Random Seed=new(113);
    static readonly (double x,double y,double speed)[] Dust=Enumerable.Range(0,165).Select(i=>(Seed.NextDouble()*1680,Seed.NextDouble()*966,.4+Seed.NextDouble())).ToArray();
    static readonly Rect Full=new(0,0,1600,900);
    public bool VideoReady=>ready;
    public int Frames{get;private set;}
    public SceneView(Scene item,Settings settings,bool thumb=false,Action? error=null){
        scene=item;prefs=settings;thumbnail=thumb;failed=error;
        AddVisualChild(motion);
        ClipToBounds=true;IsHitTestVisible=false;
        if(thumb&&item.Preview!="")photo=MediaFiles.Load(item.Preview,640);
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
        double step=1000.0/(settings.Economy?8:settings.Fps);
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
    static Color Hex(string hex)=>(Color)ColorConverter.ConvertFromString("#"+hex)!;
    static Color Mix(Color a,Color b,double f){
        f=Math.Clamp(f,0,1);
        return Color.FromRgb((byte)(a.R+(b.R-a.R)*f),(byte)(a.G+(b.G-a.G)*f),(byte)(a.B+(b.B-a.B)*f));
    }
    static SolidColorBrush Paint(Color c){var b=new SolidColorBrush(c);b.Freeze();return b;}
    static Brush BrushOf(string c)=>Paint(Hex(c));
    static LinearGradientBrush Fade(Color a,Color b)=>new(a,b,new Point(0,0),new Point(0,1));
    static double Night(double hour)=>Math.Clamp(Math.Max((hour-16.5)/3.5,(8-hour)/3),0,1);
    static void Shape(DrawingContext dc,Brush brush,params Point[] points){
        var shape=new StreamGeometry();
        using(var g=shape.Open()){g.BeginFigure(points[0],true,true);for(int i=1;i<points.Length;i++)g.LineTo(points[i],true,false);}
        shape.Freeze();dc.DrawGeometry(brush,null,shape);
    }
    static void Glow(DrawingContext dc,Point p,double r,Color hue,byte power){
        var brush=new RadialGradientBrush(Color.FromArgb(power,hue.R,hue.G,hue.B),Color.FromArgb(0,hue.R,hue.G,hue.B));
        dc.DrawEllipse(brush,null,p,r,r);
    }
    DrawingGroup Landscape(double hour){
        var group=new DrawingGroup();
        using(var dc=group.Open()){
            var (high,low,ridge,pine,orb)=scene.Id switch{
                "spring"=>("87badb","ffe1d8","ab7a93","462f55","fffbea"),
                "summer"=>("369ac9","fff4cf","248e94","083957","fff7cf"),
                "autumn"=>("d88679","ffe799","ae5541","502035","fff5b3"),
                "festival"=>("b84551","ffd19c","993347","48162e","ffe6a0"),
                "moon"=>("36569f","ffbd96","414585","121947","fff2be"),
                "mist"=>("a6b6bd","e7e9db","7b9296","233c48","f7f4dd"),
                "river"=>("77bfb9","d0f5d4","3b8e87","143b4c","eaffdb"),
                "dawn"=>("829dc7","ffd18a","846081","2b234f","fff2c3"),
                "blossom"=>("bb96cb","ffd7cf","a85693","53284e","fff1ea"),
                "violet"=>("6d4695","ff9d58","693879","24143b","ffba57"),
                "christmas"=>("4c99ae","ffd6b2","2d6873","073541","ffe4a9"),
                "safe"=>("217f9f","ffd19a","286387","112c4c","fff1bb"),
                _=>("639bc8","ffe1ca","527ba6","122748","fff9dd")
            };
            double night=scene.Id=="safe"?.25:Night(hour);
            if(scene.Id is "moon" or "violet" or "christmas")night=.52+.48*night;
            double dusk=Math.Max(0,1-Math.Abs(hour-17.8)/2.3);
            var top=Mix(Hex(high),Hex("081333"),night);
            var horizon=Mix(Mix(Hex(low),Hex("ffa474"),dusk),Mix(Hex(high),Hex("334571"),.48),night);
            var distant=Mix(Hex(ridge),Hex("23305b"),night*.69);
            var dark=Mix(Hex(pine),Hex("040e29"),night*.5);
            var sun=Hex(orb);
            var rand=new Random(scene.Id.Sum(c=>(int)c)+scene.Variant*997);
            double cx=scene.Id is "moon" or "festival"?975:1100;
            if(scene.Variant!=0)cx+=rand.Next(-215,108);
            double cy=278+Math.Sin(hour/24*Math.PI*2)*44;
            dc.DrawRectangle(Fade(top,horizon),null,new Rect(0,0,1600,590));
            dc.PushOpacity(night);
            foreach(var p in Dust)if(p.y<450)dc.DrawEllipse(Brushes.White,null,new(p.x,p.y),p.speed,p.speed);
            dc.Pop();
            Glow(dc,new(cx,cy),330,sun,95);
            double radius=scene.Id=="moon"?129:77;
            dc.DrawEllipse(Paint(sun),null,new(cx,cy),radius,radius);
            bool snow=scene.Id is "winter" or "christmas";
            for(int i=0;i<4;i++){
                var color=Mix(Mix(horizon,distant,.32+i*.18),dark,i*.15);
                List<Point> line=new();
                double phase=rand.NextDouble()*6,bump=0;
                for(int x=-8;x<=1610;x+=5){
                    bump=bump*.92+rand.NextDouble()*7-3.5;
                    double y=390+55*i+Math.Sin(x/148.0+phase)*50+Math.Cos(x/44.0+phase)*15
                        -Math.Pow(Math.Abs(x-954)/950.0,1.8)*(145+i*17)+bump;
                    y=Math.Min(y,558+i*6);
                    line.Add(new(x,y));
                }
                var fill=Fade(color,Mix(color,horizon,.32));
                Shape(dc,fill,[..line,new(1610,590),new(-8,590)]);
                if(snow&&i<2){
                    var cap=line.AsEnumerable().Reverse().Select(p=>new Point(p.X,p.Y+Math.Max(0,371+50*i-p.Y)*rand.NextDouble()*.62));
                    Shape(dc,Paint(Mix(horizon,Colors.White,.4)),[..line,..cap]);
                }
                if(i==3)foreach(var p in line.Where(p=>p.X<680||p.X>1280)){
                    double h=rand.Next(6,40);
                    Shape(dc,Paint(color),new(p.X-6,p.Y+4),new(p.X,p.Y-h),new(p.X+6,p.Y+4));
                }
            }
            dc.DrawRectangle(Fade(Mix(distant,horizon,.77),Mix(distant,dark,.6)),null,new Rect(0,590,1600,312));
            for(int i=0;i<460;i++){
                double y=592+rand.NextDouble()*304;
                bool light=i<175;
                double x=light?cx+(rand.NextDouble()-.5)*(70+(y-590)*.88):rand.NextDouble()*1600;
                dc.PushOpacity(rand.NextDouble()*(light?.65:.24));
                dc.DrawEllipse(Paint(light?sun:dark),null,new Point(x,y),rand.Next(3,57),rand.NextDouble()*2+.6);
                dc.Pop();
            }
            var land=Paint(Mix(distant,dark,.7));
            Shape(dc,land,new(0,480),new(230,512),new(537,605),new(765,636),new(0,639));
            Shape(dc,land,new(1600,487),new(1440,561),new(1260,598),new(1168,610),new(1600,614));
            var ink=Paint(dark);
            void Tree(double x,double y,double h){
                dc.DrawRectangle(ink,null,new(x-h*.018,y-h,h*.036,h));
                for(int k=0;k<7;k++){
                    double w=h*(.056+.021*k),a=y-h+k*h*.105;
                    Shape(dc,ink,new(x,a-h*.05),new(x-w,a+.23*h),new(x-w*.4,a+.208*h),new(x,a+.233*h),new(x+w,a+.23*h));
                    if(snow)Shape(dc,Paint(Mix(dark,horizon,.61)),new(x,a-h*.05),new(x-w,a+.23*h),new(x-w*.36,a+.147*h));
                }
            }
            for(int i=0;i<125;i++){
                double x=rand.NextDouble()*570;
                Tree(x,622-112*(1-x/570),rand.Next(22,119)*(1.5-x/550));
            }
            if(scene.Id!="mist"){
                // A small occupied cabin across the water.
                dc.DrawRectangle(ink,null,new(470,551,104,66));
                Shape(dc,ink,new(450,558),new(493,507),new(547,507),new(594,558));
                if(snow)Shape(dc,Paint(horizon),new(450,558),new(493,507),new(547,507),new(594,558),new(572,547),new(494,516));
                for(int x=481;x<570;x+=26){
                    dc.DrawRectangle(BrushOf("ffd38b"),null,new(x,570,11,17));
                    Glow(dc,new(x+5,578),39,Hex("ffbd4d"),125);
                }
            }
            Shape(dc,ink,new(0,684),new(180,748),new(392,811),new(680,900),new(0,900));
            Shape(dc,ink,new(1600,661),new(1380,757),new(1280,839),new(1050,900),new(1600,900));
            for(int i=0;i<65;i++){
                double x=rand.NextDouble()*480;
                Tree(x,745+x*.34,(490-x)*(.18+rand.NextDouble()*.62));
                Tree(1600-x*.8,726+x*.46,(490-x)*(.2+rand.NextDouble()*.7));
            }
            Tree(1480,810,531);Tree(116,800,410);
        }
        group.Freeze();return group;
    }
    Brush[]? inks;
    Pen? stroke;
    void Effects(DrawingContext dc,double t){
        string fx=scene.Local?scene.Particles:scene.Id switch{
            "winter" or "christmas"=>"snow","spring" or "blossom"=>"pink","autumn"=>"leaves","river"=>"rain",
            "festival" or "moon"=>"lantern","mist"=>"fog","safe"=>"none",_=>"firefly"};
        if(fx=="none")return;
        if(!scene.Local){
            var cloud=fx=="fog"?Mist:Cloud;
            for(int i=0;i<(prefs.Economy?3:7);i++)dc.DrawEllipse(cloud,null,new(140+i*251+Math.Sin(t*.07+i)*110,403+Math.Sin(i)*68),260,5+i*1.6);
        }
        if(fx=="fog")return;
        if(fx=="lantern"){
            for(int i=0;i<6;i++){
                double x=100+258*i+Math.Sin(t*.8+i)*7,y=68+Math.Sin(i*15)*41+26;
                dc.PushTransform(new RotateTransform(Math.Sin(t+i)*4,x,0));
                dc.DrawLine(new Pen(BrushOf("562233"),3),new(x,0),new(x,y+74));
                Glow(dc,new(x,y),107,Hex("ff8a39"),166);
                dc.DrawEllipse(BrushOf("eb5531"),null,new(x,y),28,39);
                dc.DrawEllipse(BrushOf("ffae54"),null,new(x,y),16,38);
                dc.Pop();
            }
            fx="firefly";
        }
        var tint=fx switch{"rain"=>"c0edff","leaves"=>"ff9a48","pink"=>"ffc4cf","snow"=>"ffffff",_=>"ffe79a"};
        inks??=Enumerable.Range(0,9).Select(i=>{var c=Hex(tint);c.A=(byte)(40+i*22);return (Brush)Paint(c);}).ToArray();
        if(stroke==null){stroke=new Pen(inks[5],1.5);stroke.Freeze();}
        int count=fx is "rain" or "snow"?115:48;
        if(prefs.Economy)count/=3;
        for(int i=0;i<count;i++){
            var (x,y,v)=Dust[i];
            double a=t*v+i;
            x+=Math.Sin(a*.56)*36;
            y=fx=="firefly"?y+Math.Sin(a)*16:(y+v*t*(fx=="rain"?365:26))%966-32;
            var brush=inks[(int)Math.Round(4+4*Math.Sin(a))];
            if(fx=="rain")dc.DrawLine(stroke,new(x,y),new(x-7,y+24));
            else if(fx is "leaves" or "pink"){
                dc.PushTransform(new RotateTransform(a*55,x,y));
                dc.DrawEllipse(brush,null,new(x,y),8*v,3.4*v);dc.Pop();
            }else dc.DrawEllipse(brush,null,new(x,y),2.7*v,2.7*v);
        }
    }
    static readonly Brush Mist=BrushOf("3dffffff"),Cloud=BrushOf("19ffffff");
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
        layout=new MatrixTransform(r.Width/1600,0,0,r.Height/900,r.X,r.Y);layout.Freeze();
        dc.PushTransform(layout);
        dc.PushClip(ClipArea);
        double t=clock.Elapsed.TotalSeconds;
        var now=DateTime.Now.TimeOfDay;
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
            if(background==null||minute!=(int)now.TotalMinutes||background.PixelWidth!=pixels){
                minute=(int)now.TotalMinutes;background=Bake(now.TotalHours,pixels);
            }
            dc.DrawImage(background,Full);
        }
        if(scene.Caption.Length>0&&w>=600&&h>=w*.50)dc.DrawDrawing(lettering??=Caption());
        dc.Pop();dc.Pop();
        DrawMotion(t);
    }
}

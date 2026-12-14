"""Generate the app mark and a seamless original aurora loop."""
from PIL import Image, ImageDraw, ImageFilter
from math import sin,cos,tau
import imageio_ffmpeg as ff, subprocess, random
im = Image.new("RGBA",(512,512))
g = ImageDraw.Draw(im)
g.rounded_rectangle((8,8,504,504),118,fill='#16334b')
g.ellipse((173,77,375,279),fill='#ffdb98')
g.polygon([(9,300),(144,169),(319,339),(504,218),(504,390),(9,390)],fill='#75d5c0')
g.polygon([(9,348),(135,268),(284,367),(405,272),(504,326),(504,390),(9,390)],fill='#319995')
g.rounded_rectangle((8,8,504,504),118,outline='#16334b',width=10)
g.rounded_rectangle((177,425,335,440),7,fill='#ffdb98')
im.save('assets/app.ico',sizes=[(n,n) for n in (16,24,32,48,64,128,256)])
W,H=1280,720
base=Image.new('RGB',(W,H))
g=ImageDraw.Draw(base)
for y in range(H):
    f=1-abs(y-472)/475
    g.line((0,y,W,y),fill=tuple(int(a+(b-a)*f**1.7) for a,b in zip((5,13,40),(97,164,193))))
random.seed(174)
for i in range(600):
    x,y=random.randrange(W),random.randrange(426)
    g.point((x,y),fill=random.choice(['#fdefcd','#b5dfe8','#7a969f']))
mask=Image.new('RGBA',(W,H))
g=ImageDraw.Draw(mask)
for k,col in enumerate(['#335574','#1e405d','#122e48','#081b34']):
    a=0
    pts=[]
    for x in range(W):
        a=a*.985+random.uniform(-2,2)
        y=440+17*k+sin(x/128-k*3)*20-(abs(x-700)/638)**2*(85-10*k)+sin(x/37+k)*10+a
        pts.append((x,y))
    g.polygon(pts+[(W,502),(0,502)],fill=col)
p=subprocess.Popen([ff.get_ffmpeg_exe(),'-hide_banner','-loglevel','error','-y','-f','rawvideo','-pix_fmt','rgb24','-s','1280x720','-r','30','-i','-','-c:v','libx264','-preset','veryfast','-crf','17','-pix_fmt','yuv420p','-movflags','+faststart','assets/Tide.mp4'],stdin=subprocess.PIPE)
for i in range(300):
    t=i*tau/300
    im=base.copy()
    for k,color in enumerate(('#42ebcd','#9373ed')):
        m=Image.new('L',(640,260))
        g=ImageDraw.Draw(m)
        for x in range(640):
            f=sin(x/133+t*1+k*3)
            y=119+32*f+16*sin(x/59-t)+8*sin(x/32+t)+k*22
            for j in range(20):
                g.line((x,y-j*5,x,y-j*5-5), fill=int((1-j/20)**2*(110+60*f+19*sin(x/5+t))))
        im.paste(color,(0,0,1280,520),m.filter(ImageFilter.GaussianBlur(5)).resize((1280,520)))
    im.paste(mask,mask=mask)
    refl=im.crop((0,69,W,503)).resize((W,217)).transpose(Image.Transpose.FLIP_TOP_BOTTOM)
    water=Image.new('RGB',refl.size,'#061830')
    water=Image.blend(water,refl,.52)
    for y in range(0,217,2):
        shift=int((3+y/17)*sin(y*1.5+t*2)*cos(y/12-t))
        im.paste(water.crop((20+shift,y,W-20+shift,y+2)).resize((W,2)),(0,503+y))
    if i==0: im.save('assets/Tide.jpg',quality=95)
    p.stdin.write(im.tobytes())
p.stdin.close()
assert p.wait()==0

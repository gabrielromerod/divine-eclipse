"""Type for the two masters. Always set after framing. No baked labels on the game pixels."""
from pathlib import Path
from functools import lru_cache
from PIL import Image, ImageFont, ImageDraw
from sky import *
import re
IVORY=(250,241,220)
SPARK=(218,180,113)
INK=(5,6,9)
GOLD=(249,207,132)
REALMS=('Olympus','The Nile','The Andes','Japan')
FLAGS=((193,224,255),(243,202,135),(255,201,104),(255,164,134))
@lru_cache(48)
def letterform(family,weight,size):
    return ImageFont.truetype(str(TMP/'type'/f'{family}{weight}.ttf'),size)
@lru_cache(184)
def cast(text,px,weight,tracking,display):
    # Pair kerning plus optical space for the narrow inscriptions.
    ss=2
    face=letterform('cinzel' if display else 'sourcesans3',weight,round(px*ss))
    gap=px*ss*tracking
    x=0
    if tracking:
        pairs=[]
        for i,c in enumerate(text):
            if i:
                b=text[i-1]
                x+=face.getlength(b+c)-face.getlength(c)+gap
            pairs.append((round(x),c))
        x+=face.getlength(text[-1])
    else:pairs=[(0,text)];x=face.getlength(text)
    canvas=Image.new('L',(int(x+px*ss*1.1),int(px*ss*2.0)))
    pen=ImageDraw.Draw(canvas)
    for k,word in pairs:pen.text((k+px*.4,px*ss*1.32),word,font=face,fill=255,anchor='ls')
    pad=canvas.getbbox()
    a=canvas.crop(pad)
    a=a.resize((max(1,round(a.width/ss)),max(1,round(a.height/ss))),Image.Resampling.LANCZOS)
    return np.asarray(a,dtype=np.float32)/255
@lru_cache(232)
def lettering(text,px,weight,tracking,display,limit):
    mask=cast(text,px,weight,tracking,display)
    if mask.shape[1]>limit:
        mask=cv.resize(mask,(limit,round(mask.shape[0]*limit/mask.shape[1])),interpolation=cv.INTER_AREA)
    return mask
@lru_cache(192)
def relief(text,px,weight,tracking,display,limit,shadow):
    mask=lettering(text,px,weight,tracking,display,limit)
    pad=max(4,round(px*(.38 if display else .29)))
    alpha=cv.copyMakeBorder(mask,pad,pad,pad,pad,cv.BORDER_CONSTANT)
    bg=np.zeros_like(alpha)
    if shadow:
        dense=cv.dilate(alpha,cv.getStructuringElement(cv.MORPH_ELLIPSE,(5,5)))
        bg=clip(.78*fs(dense,px*.052)+1.3*fs(dense,px*.15))
    return mask.shape,pad,alpha,bg
def say(img,text,x,y,px=42,weight=600,em=0,display=False,ink=IVORY,amount=1,anchor='c',span=.94,shadow=True,carved=False):
    h,w=img.shape[:2]
    (a,b),pad,alpha,shadeback=relief(text,round(px),weight,em,display,round(span*w),shadow)
    px0=round(x*w-(b if anchor=='r' else b/2 if anchor=='c' else 0))-pad
    py0=round(y*h-a/2)-pad
    H,W=alpha.shape
    box=(slice(py0,py0+H),slice(px0,px0+W))
    if px0<0 or py0<0 or px0+W>w or py0+H>h:raise ValueError((text,px0,py0,W,H,w,h))
    alpha=alpha[:,:,None]*amount
    tile=img[box].astype('f')
    if shadow:tile*=1-.936*amount*shadeback[:,:,None]
    color=rgb(ink)
    if carved:
        ramp=clip(np.arange(H,dtype=np.float32)/max(1,H-pad*2)-pad/max(1,H-pad*2))
        color=color[None,None,:]*(1.05-ramp[:,None,None]*rgb((.165,.237,.317)))
        color=color+12*np.sin(ramp[:,None,None]*PI)
    img[box]=sat(tile+alpha*(color-tile))
    return b,a
def grad(screen,luma,ink=INK):
    screen[:]=sat(screen+(rgb(ink)-screen)*luma[:,:,None])
def cartouche(im,idx,name,i,side):
    h,w=im.shape[:2]
    vertical=h>w
    u=i/104
    # Leave the downbeat clear when the spear or the hand crosses the inscription.
    fade=(.714,.826) if not vertical and name in ('Athena','Horus') else (.804,.969)
    v=float(smooth(.078,.228,u)*(1-smooth(*fade,u)))
    if v<.003:return
    x,y=grid(w,h)
    if vertical:
        grad(im,(.83*smooth(.504,.777,y))*.98*v)
        say(im,REALMS[idx//4].upper(),.5,.655,31,600,.26,False,FLAGS[idx//4],v)
        say(im,name.upper(),.5,.735,90,500,.067,True,IVORY,v,span=.87,carved=True)
    else:
        hx=x if side=='l' else 1-x
        top=.628 if name in ("Amaterasu","Tsukuyomi") else .516
        # Vignette only the line of type. Keep the signature effects visible above the name.
        foam=(1-smooth(.204,.46,hx))*np.exp(-((y-top)*4.92)**2)
        grad(im,foam*.75*v)
        left=.054 if side=='l' else .946
        say(im,REALMS[idx//4].upper(),left,top-.072,30,600,.24,False,FLAGS[idx//4],v,side)
        say(im,name.upper(),left,top+.011,87,500,.059,True,IVORY,v,side,.277 if name=='Viracocha' else .351,carved=True)
def wordmark(im,phase):
    h,w=im.shape[:2]
    narrow=h>w
    a=float(smooth(.028,.179,phase))
    b=float(smooth(.183,.384,phase))
    if a<.001:return
    if narrow:
        say(im,'DIVINE',.5,.432,138,500,.098,True,IVORY,a,span=.84,carved=True)
        say(im,'ECLIPSE',.5,.532,138,500,.098,True,IVORY,a,span=.84,carved=True)
    else:
        say(im,'DIVINE ECLIPSE',.5,.477,154,500,.093,True,IVORY,a,span=.804,carved=True)
    if b>.001:say(im,'WAR OF THE PANTHEONS',.5,.625 if narrow else .612,38,600,.276,False,GOLD,b,span=.86)
def frame(s):
    hh,mm,ss,ms=map(int,re.split('[:,]',s))
    return round((((hh*60+mm)*60+ss)*1000+ms)*.03)
@lru_cache(None)
def srt():
    lines=[]
    for part in (P/'video/the-pact.srt').read_text().strip().split('\n\n'):
        _,times,*words=part.splitlines()
        a,b=[frame(t.strip()) for t in times.split('-->')]
        assert b>a and (not lines or a>=lines[-1][1])
        lines.append((a,b,words))
    return lines
def subtitle(im,index,matte=False):
    cue=next((ln for a,b,ln in srt() if a<=index<b),None)
    if not cue:return
    h,w=im.shape[:2];narrow=h>w
    sound=cue[0].startswith('[')
    px=(51 if narrow else 47) if not sound else (43 if narrow else 37)
    leading=(63 if narrow else 52)
    if narrow:
        words=' '.join(cue).split(' ')
        def span(line):return cast(' '.join(line),px,600,0,False).shape[1]
        if span(words)>.894*w:
            k=min(range(1,len(words)),key=lambda i:max(span(words[:i]),span(words[i:])))
            cue=[' '.join(words[:k]),' '.join(words[k:])]
    cx=.5
    middle=(.886 if narrow else (.918 if matte else .901))
    if not matte:
        _,y=grid(w,h)
        grad(im,.74*smooth(.75 if len(cue)==2 else .79,.94,y))
    for j,line in enumerate(cue):
        y=middle+(j-(len(cue)-1)/2)*leading/h
        say(im,line,cx,y,px,500 if sound else 600,0,False,(240,209,156) if sound else (253,249,240),span=.91)

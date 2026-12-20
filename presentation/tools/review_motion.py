"""Build the review folio from the two actual Blender camera views and the imported Unity traces."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import csv, json, sys, shutil, math, itertools, subprocess
from functools import lru_cache
import numpy as np

ROOT=Path(__file__).resolve().parents[1]
M=ROOT/'.work/gait'
OUT=ROOT/'locomotion'
OUT.mkdir(exist_ok=True)
F=ROOT/'.work/type'
TONE='#FAF1DC'
GOLD='#DAB471'
FINE='#C6C1B5'
SLATE='#141619'
BLACK='#090A0D'
RULE='#4B4236'
SAND='#E4CC9D'
CAST='Zeus Poseidon Ares Athena Ra Horus Neith Anubis Inti Pachamama Viracocha Supay Amaterasu Susanoo Tsukuyomi Raijin'.split()
EXAMPLE={'Zeus':'Lightning bolt','Neith':'Bow','Anubis':'Staff'}
GAITS={'Run':18,'Walk':32}
@lru_cache(maxsize=60)
def font(h,weight=500,display=False):
    return ImageFont.truetype(str(F/(('cinzel' if display else 'sourcesans3')+str(weight)+'.ttf')),h)
def mark(page,xy,text,size,colour=TONE,weight=500,display=False,anchor='lm',spacing=0):
    d=ImageDraw.Draw(page)
    face=font(size,weight,display)
    if spacing:
        start=xy[0]
        widths=[face.getlength(l) for l in text]
        if anchor=='mm':start-=.5*(sum(widths)+(len(text)-1)*spacing)
        if anchor=='rm':start-=sum(widths)+(len(text)-1)*spacing
        for l,w in zip(text,widths):
            d.text((round(start),xy[1]),l,font=face,fill=colour,anchor='lm')
            start+=spacing+w
    else:d.text(xy,text,font=face,fill=colour,anchor=anchor)
def bar(page,x,y,xx,yy,colour=RULE):
    ImageDraw.Draw(page).line((x,y,xx,yy),colour,1)
def pair(god,status='after',angle=-52,idx=6,clip='Run',src='close'):
    p=M/src/god/status/clip/f'{angle}deg'/f'{idx:03d}.png'
    return Image.open(p).convert('RGBA'),json.loads(p.with_suffix('.json').read_text())
def inset(im,pt,w,h):
    x,y=pt
    x,y=round(x-w/2),round(y-h/2)
    return im.crop((x,y,x+w,y+h))
def place(page,photo,box,scale=None):
    x,y,w,h=box
    if scale==None:scale=min(w/photo.width,h/photo.height)
    if scale!=1:photo=photo.resize((round(photo.width*scale),round(photo.height*scale)),Image.Resampling.LANCZOS)
    page.paste(photo,(int(x+(w-photo.width)/2),int(y+(h-photo.height)/2)),photo)
@lru_cache(maxsize=16)
def ground(w,h,d=1):
    yy,xx=np.ogrid[0:h,0:w]
    v=np.exp(-((xx/w-.5)**2*4+(yy/h-.42)**2*4))
    return Image.fromarray(np.uint8(np.stack([14+v*16*d,17+v*19*d,21+v*23*d],-1)))
def detail(g,status,slot):
    a,pt=pair(g,status,-52)
    joint='GripL' if slot==0 else 'GripR'
    x,y=pt[joint]
    # Preserve the same scale. Include wrist and thumb as well as the handle.
    crop=inset(a,(x-(29 if slot==0 else 12),y-(10 if slot==0 else 0)),222,168)
    return crop
def comps():
    summary=Image.new('RGB',(1536,1472),BLACK)
    mark(summary,(48,60),'The running hand',58,TONE,500,True)
    bar(summary,859,123,859,1379)
    for c,key in enumerate(('Before','After')):
        x=238+634*c
        mark(summary,(x,142),key.upper(),25,GOLD if c else FINE,600,spacing=4)
        mark(summary,(x+592,142),'Arm swing       /       Free hand       /       Grip',21,FINE,400,anchor='rm')
    bar(summary,48,180,1488,180)
    for k,(g,weapon) in enumerate(EXAMPLE.items()):
        report=json.loads((M/'release'/f'{g}.json').read_text())
        report['before']=json.loads((M/'baseline'/f'{g}.json').read_text())
        y=190+405*k
        mark(summary,(44,y+168),g,41,TONE,500,True)
        mark(summary,(45,y+215),weapon,24,FINE,400)
        p=Image.new('RGB',(2080,1136),BLACK)
        mark(p,(56,68),g,68,TONE,500,True)
        mark(p,(2024,58),'RUN    /    FRAME 07 OF 19    /    30 FPS',26,FINE,500,anchor='rm',spacing=3)
        bar(p,56,125,2024,125)
        bar(p,1040,158,1040,1072)
        for c,label in enumerate(('before','after')):
            x=56+1010*c
            tint=GOLD if c else FINE
            mark(p,(x,177),label.upper(),30,tint,700,spacing=5)
            info=report[label]['Run']['hands']
            # Use trace ranges rather than falsely attributing them to a single frame.
            bends=(min(h['minElbowDeg'] for h in info.values()),max(h['maxElbowDeg'] for h in info.values()))
            mark(p,(x+958,177),f'Elbows over one stride    {bends[0]:.1f}° – {bends[1]:.1f}°',26,FINE,400,anchor='rm')
            plate,pts=pair(g,label,-52)
            body=plate.crop((260,0,1332,1576))
            p.paste(ground(564,790),(x,222))
            place(p,body,(x-4,222,572,790))
            side=238+634*c
            summary.paste(ground(319,373),(side,y+9))
            place(summary,body,(side,y+9,319,373))
            for j,key in enumerate(('Free hand',weapon+' grip')):
                z=260+j*400
                mark(p,(x+588,z-14),key,26,TONE,500)
                m=detail(g,label,j)
                p.paste(ground(370,280,1.6),(x+588,z+19))
                place(p,m,(x+588,z+19,370,280))
                small=inset(m,(111,84),222,168)
                summary.paste(ground(282,183,1.5),(side+328,y+9+190*j))
                place(summary,small,(side+328,y+9+190*j,282,183))
            if label=='after':
                mark(p,(x,1071),'Palm turned inward. Fingers curl around the handle.',29,SAND,500)
            else:
                mark(p,(x,1071),'Original stride and finger position.',29,FINE,400)
        bar(summary,48,y+398,1488,y+398)
        p.save(OUT/(g.lower()+'-comparison.png'),compress_level=6)
        p.resize((1040,568),Image.Resampling.LANCZOS).save(M/(g+'.jpg'),quality=96)
    mark(summary,(48,1438),'Run    /    Frame 07 of 19    /    Same camera, lighting and stride time',24,FINE,400)
    mark(summary,(1488,1438),'DIVINE ECLIPSE',21,GOLD,600,True,anchor='rm',spacing=3)
    summary.save(OUT/'before-after.png')
    summary.resize((1152,1104),Image.Resampling.LANCZOS).save(M/'combined.jpg',quality=96)

if __name__=='__main__' and 'comparisons' in sys.argv:comps()

def roll(god,clip):
    n=GAITS[clip]+1
    views=(-52,53)
    files=[M/'sheet'/god/'after'/clip/f'{yaw}deg'/f'{j:03d}.png' for j in range(n) for yaw in views]
    if any(not f.with_suffix('.json').exists() for f in files):return False
    rows=math.ceil(n/4)
    sheet=OUT/'frames'/(god+'-'+clip+'.jpg')
    short=M/'folio'/(god+'-'+clip+'.jpg')
    report=M/'folio'/(god+'-'+clip+'.json')
    if all(t.exists() and all(t.stat().st_mtime>s.stat().st_mtime for s in files+[Path(__file__)]) for t in (short,sheet,report)):return True
    for t in (short,sheet):t.parent.mkdir(exist_ok=True,parents=True)
    cellW,cellH=693,352
    W,H=cellW*4+80,cellH*rows+188
    a=Image.new('RGB',(W,H),BLACK)
    mark(a,(44,66),god+'    /    '+clip,62,TONE,500,True)
    mark(a,(W-46,49),f'{n} frames    /    30 fps    /    {(n-1)/30:.3f} seconds',32,GOLD,600,anchor='rm')
    mark(a,(W-46,93),'Two fixed cameras per frame. The last frame repeats the first.',27,FINE,400,anchor='rm')
    bar(a,43,130,W-43,130)
    crosses=[]
    traces={}
    edge=592
    for j in range(n):
        x=40+j%4*cellW
        y=155+j//4*cellH
        a.paste(ground(cellW-10,cellH-10),(x,y))
        for ix,yaw in enumerate(views):
            im,pts=pair(god,angle=yaw,idx=j,clip=clip,src='sheet')
            l,t,r,b=im.getbbox()
            edge=min(edge,l,t,592-r,592-b)
            if l<1 or t<1 or r>=592 or b>=592:crosses.append([j,yaw,l,t,r,b])
            for side in ('GripR','GripL','LeftFoot','RightFoot'):
                traces.setdefault(str(yaw)+' '+side,[]).append(pts[side])
            place(a,im,(x+ix*342,y+3,340,340))
        mark(a,(x+13,y+23),f'{j+1:02d}',24,GOLD if j in [0,n-1] else FINE,600)
    z=(n%4 or 4)
    if z<4:
        x=40+cellW*z+20
        mark(a,(x,y+104),'LOOP CHECK',24,GOLD,600,spacing=4)
        mark(a,(x,y+158),'Compare the final frame',30,FINE,400)
        mark(a,(x,y+194),'with frame 01 above.',30,FINE,400)
    data={'frames':n,'renders':n*2,'minEdgePx':edge,'clipped':crosses}
    for name,s in traces.items():
        seam=np.linalg.norm(np.array(s[0])-np.array(s[-1]))
        assert seam<.03,(god,clip,name,seam)
        data.setdefault('seamPx',{})[name]=round(float(seam),4)
    report.write_text(json.dumps(data,indent=2)+'\n')
    a.save(sheet,quality=94,subsampling=0,optimize=True)
    a.resize((1152,round(H*1152/W)),Image.Resampling.LANCZOS).save(short,quality=92)
    print(god,clip,'Cameras',n*2,'margin',edge,'clipped',crosses[:4],flush=True)
    return True

def rollcall(names):
    count=sum(roll(g,c) for g in names for c in GAITS)
    print('Prepared',count,'of',2*len(names),'cycle sheets')

if __name__=='__main__' and 'sheets' in sys.argv:rollcall([g for g in CAST if g in sys.argv] or CAST)

def historical():
    page=Image.new('RGB',(1940,1840),BLACK)
    mark(page,(44,67),"Running pose",68,TONE,500,True)
    mark(page,(1890,72),"07  /  19    ·    SAME STRIDE TIME",26,GOLD,600,anchor='rm',spacing=3)
    bar(page,44,125,1896,125)
    for col,(key,label,ref) in enumerate([('archive','Original','5aa754b4'),('before','Branch start','5b1a50da'),('after','Revised','2d46b4ad')]):
        x=42+622*col
        mark(page,(x+6,176),label.upper(),30,GOLD if col==2 else TONE,600,spacing=4)
        mark(page,(x+600,176),ref,24,FINE,400,anchor='rm')
        for j,g in enumerate(EXAMPLE):
            path=next((M/'close'/g/key/'Run').glob('-52*deg/006.png'))
            y=224+514*j
            plate=Image.open(path).convert('RGBA')
            box=(293,122 if j==0 else 55,1410,1047 if j==0 else 980)
            panel=ground(612,504,1.55).copy()
            place(panel,plate.crop(box),(0,0,612,504))
            mark(panel,(585,450),g,35,TONE,500,True,'rm')
            page.paste(panel,(x,y))
    mark(page,(42,1796),'Blender    /    Same lens, lighting and view for all three revisions',25,FINE,400)
    mark(page,(1896,1796),'DIVINE ECLIPSE',23,GOLD,500,True,'rm',3)
    page.save(OUT/'running-pose-history.png')
    page.resize((1096,1040),Image.Resampling.LANCZOS).save(M/'history.jpg',quality=94)

if __name__=='__main__' and 'history' in sys.argv:historical()

"""Composite each performance over its own animated sky. No retiming or puppet image warps."""
from powers import *
from water import breaker
import json,sys,argparse,time
SPECIAL={'Oath':'Athena','Blade':'Athena','Price':'Amaterasu','Weight':'Amaterasu'}
def plate(name,i,w,h):
    file=TMP/'film'/name/f'{i:03}'
    pt=json.loads(file.with_suffix('.json').read_text())['bones']
    frame=cv.imread(str(file.with_suffix('.png')),cv.IMREAD_UNCHANGED)
    if frame is None or frame.shape[2]!=4:raise ValueError(str(file))
    a=cv.resize(frame,(w,h),interpolation=cv.INTER_AREA) if frame.shape[:2]!=(h,w) else frame
    return a[:,:,2::-1].astype('f'),a[:,:,3].astype('f')/255,pt
def armor(model,mask,pt,i,t,boost=1,shadow=.81):
    h,w=model.shape[:2]
    hx,hy=pt['Head']
    x,y=grid(w,h)
    palette=PALETTE[i]
    # A low-key warm print with a cool toe. Bounce from the rim catches the model on one side.
    opening=.2+.8*smooth(.013,.363,t)
    z=float(1 if hx>.5 else -1)
    face=(.45+.52/(.98+((x-hx)*4.25)**2+((y-hy)*2.1)**2))
    directional=clip(.83+z*1.38*(hx-x)+.08*np.cos(15*y+t))
    light=(.26+.74*directional)*face*(1+.085*bell(t))*(1.1-.29*smooth(.61,1,y))
    body=rgb((.95,.91,.87))*model+rgb((4.,4.,6.))
    fine=cv.cvtColor(model,cv.COLOR_RGB2GRAY)
    brights=clip((fine-156)/102)
    chroma=(model-fine[:,:,None])
    body-=.12*chroma
    body*=np.maximum(.68,(.72+fine*.00168))[:,:,None]
    body*=((1-shadow*(1-light*opening))*boost)[:,:,None]
    body+=shade(brights**3*opening*face,rgb((49,41,33)))
    edge=np.maximum(0,mask-fs(mask,.0024*h))
    body+=shade(edge,rgb(palette[2])*(.42+.29*bell(t)))
    if i in [0,1,3,5,7,10,14,15]:body+=shade(1-brights,(.8,3.1,5.5))
    return body
def burn(img,model,alpha):return img+(model-img)*alpha[:,:,None]
def tile(name,i,w=1280,h=720,still=False,tall=False):
    original=SPECIAL.get(name,name)
    who=ROSTER.index(original)
    model,alpha,pt=plate(name,i,w,h);t=i/104
    hx,hy=pt['Head']
    pal=PALETTE[who]
    loc=(hx+(.024 if hx<.5 else -.024),.427)
    bg,g,f=aurora(w,h,who,t,pal,loc)
    fg=np.zeros_like(bg)
    x,y=grid(w,h)
    q=bell(t,width=.206)
    hot=.55+.46*bell(t,width=.26)
    if original in ('Zeus','Raijin'):lightning(bg,fg,original,t,pt)
    elif original=="Poseidon":breaker(bg,t,1)
    elif original=='Ares':blazes(bg,t,who)
    elif original=='Athena':
        if name=='Athena':owl(bg,t,(.381,.287) if tall else (.224,.37))
        shield=pt['GripL']
        flash=bell(t,width=.101)
        glow(fg,*shield,.061,(227,140,38),1,flash)
        glow(fg,*shield,.29,(175,105,35),25,flash)
        glow(fg,*shield,.012,(243,227,149),1,flash)
    elif original=='Ra':
        cx=.527+.05*t
        bg+=sun(w,h,cx,.34,.265+.105*t,t,theta=-2.8+.61*t,glint=.55+q*.8,occult=.54-.5*q,hue=(1,.59,.135),full=True)*.78
        hand=pt['RightHand']
        glow(fg,*hand,.06,(155,113,28),1,.77*q)
    elif original=='Horus':falcon(bg,t,.556 if tall else .703)
    elif original=='Neith':arrows(bg,t)
    elif original=='Anubis':sand(bg,fg,t,alpha,pt,.541 if tall else .665)
    elif original=='Inti':
        mountains(bg,t);dawn(bg,t,original)
    elif original=='Pachamama':green(bg,t)
    elif original=='Viracocha':
        crests(bg,t,2)
        glow(bg,.432,.435,.169,(166,226,224),1,q)
        glow(fg,.49,.44,.28,(115,162,152),24,q)
    elif original=='Supay':blazes(bg,t,who,.64)
    elif original=='Amaterasu':dawn(bg,t,original)
    elif original=='Susanoo':
        crests(bg,t*.82,2)
        wind(bg,t)
    elif original=='Tsukuyomi':moon(bg,t)
    bg*=.64+.28*hot+.08*q
    bg+=dust(w,h,t,who,pal[2],1.14 if name not in SPECIAL else .65,wind=.34 if hx<.5 else -.42,speed=1.07)
    if original in ('Ares','Supay'):bg+=shade(clip(f)*clip(g)*.16,(126,49,10))
    power=1.02 if name not in SPECIAL else .83
    sub=armor(model,alpha,pt,who,t if not still else max(.42,t),power,.88 if name not in SPECIAL else .945)
    frame=burn(bg,sub,alpha)
    frame+=fg
    if original=='Neith':arrows(frame,t,True)
    if original in ('Poseidon','Viracocha'):crests(frame,t,who,True)
    if original=='Supay':eyes(frame,t,pt)
    if original=='Susanoo':wind(frame,t+.13)
    # Depth mist softens the lower silhouette without erasing the weapon.
    veil=clip(.39+f*.256+g*.152)*smooth(.49,1.09,y)
    frame*=1-.6*veil[:,:,None]
    frame+=shade(veil,rgb(pal[1])*.464)
    if original=='Tsukuyomi':frame+=shade(clip(g*.23+.44)*smooth(.4,1,y),(51,61,94))
    if original in ('Ares','Supay','Pachamama'):
        frame+=dust(w,h,t,who+41,pal[2],.5,.69,1.29)
    # Edge-to-edge print. Name lives in the darker half. Keep the actor's eyes clear.
    apert=(.24+.76/(1+.87*((x-loc[0])*1.68)**2+1.05*((y-.4)*1.47)**2))*(1-.68*smooth(.68,1.08,y))
    frame*=apert[:,:,None]
    frame+=rgb((2.5,2.2,3.9))
    return tone(frame,.79,437+who*126+i,.23),pt
def save(p,image,quality=95):
    p=Path(p)
    p.parent.mkdir(exist_ok=True,parents=True)
    flag=[cv.IMWRITE_PNG_COMPRESSION,2] if p.suffix=='.png' else [cv.IMWRITE_JPEG_QUALITY,quality]
    if not cv.imwrite(str(p),image[:,:,::-1],flag):raise OSError(str(p))
def check(w,i):
    h=round(w*9/16)
    path=TMP/'tiles';path.mkdir(exist_ok=True)
    rows=[]
    for n in ROSTER+list(SPECIAL):
        start=time.monotonic()
        image,_=tile(n,i,w,h)
        save(path/f'{n}{i}.jpg',image)
        rows.append(scale(image,344,194))
        print(n,round(time.monotonic()-start,3),flush=True)
    a=np.vstack([np.hstack(rows[i:i+4]) for i in range(0,len(rows),4)])
    save(TMP/f'group{i}.jpg',a)
if __name__=='__main__':
    check(int(sys.argv[1]),int(sys.argv[2]))

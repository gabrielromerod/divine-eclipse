"""Procedural atmosphere and particle layers for the 3D render and trailer plates.

Colours are display-referred RGB values across the compositing stage, including headroom for glow.
Positions are normalised to frame width and height. Radial distances use height units.
"""
from pathlib import Path
from functools import lru_cache
import math
import cv2 as cv
import numpy as np
P=Path(__file__).resolve().parents[1]
TMP=P/'.work'
CACHE=TMP/'sky'
CACHE.mkdir(exist_ok=True,parents=True)
ART=P.parent/'client/Divine Eclipse/Assets/Art'
cv.setNumThreads(2)
PI=np.float32(np.pi)
def clip(x):return np.clip(x,0,1)
def smooth(a,b,v):
    s=clip((v-a)/(b-a));return s*s*(3-2*s)
def rgb(c):return np.asarray(c,dtype=np.float32)
def shade(v,c):return cv.merge([v*k for k in c])
def sat(x):return np.clip(x,0,255).astype('uint8')
def scale(a,w,h):return cv.resize(a,(int(w),int(h)),interpolation=cv.INTER_LINEAR)
def fs(a,size):
    if size<.5:return a
    if size<4:return cv.GaussianBlur(a,(0,0),size)
    if size>=15:
        s=max(2,int(size/3));h,w=a.shape[:2]
        return scale(cv.GaussianBlur(scale(a,max(2,w//s),max(2,h//s)),(0,0),size/s),w,h)
    return cv.GaussianBlur(a,(0,0),size)
def grid(w,h):
    return np.arange(w,dtype=np.float32)[None,:]/w,np.arange(h,dtype=np.float32)[:,None]/h
def fbm(w,h,seed,nx,ny,steps=7,rough=.62):
    rng=np.random.default_rng(seed)
    s=np.zeros((h,w),np.float32);wt=1
    for k in range(steps):
        small=rng.standard_normal((min(ny<<k,h),min(nx<<k,w)),dtype=np.float32)
        s+=wt*cv.resize(small,(w,h),interpolation=cv.INTER_CUBIC)
        wt*=rough
    return (s-s.mean())/s.std()
def remap(s,x,y,border=cv.BORDER_REFLECT_101):
    return cv.remap(s,x.astype(np.float32),y.astype(np.float32),cv.INTER_LINEAR,borderMode=border)
@lru_cache(6)
def field(seed):
    dest=CACHE/f'field{seed}-4.png'
    if not dest.exists():
        w,h=2600,1536
        x,y=grid(w,h)
        u=fbm(w,h,722+seed,7,5,8,.57)
        v=fbm(w,h,80+seed,6,5,8,.59)
        a=fbm(w,h,109+seed,8,7,9,.647)
        a=remap(a,(x+.046*u)*w,(y+.046*v)*h)
        b=fbm(w,h,277+seed,15,11,8,.64)
        b=remap(b,(x+.023*a)*w,(y+.034*u)*h)
        a=.72*a+.38*b+.18*v
        a=(a-a.mean())/a.std()
        cv.imwrite(str(dest),sat(126+a*39))
    return cv.imread(str(dest),cv.IMREAD_GRAYSCALE)
def clouds(seed,w,h,dx=0,dy=0,zoom=1):
    a=field(seed);H,W=a.shape
    mat=np.array([[W/w/zoom,0,(.5-.5/zoom+dx)*W],[0,H/h/zoom,(.5-.5/zoom+dy)*H]],np.float32)
    return (cv.warpAffine(a,mat,(w,h),flags=cv.WARP_INVERSE_MAP|cv.INTER_LINEAR,borderMode=cv.BORDER_REFLECT_101).astype('f')-126)/39
@lru_cache(1)
def fire():
    # Generate a seamless polar atmosphere. Columns are longitude, rows are solar altitude.
    f=CACHE/'sun-8.png'
    if not f.exists():
        w,h=5800,1200
        x,y=grid(w,h)
        broad=fbm(w,h,313,27,4,8,.68)
        mid=fbm(w,h,572,126,9,7,.65)
        warp=fbm(w,h,299,34,6,8,.605)
        rays=fbm(w,h,87,483,2,5,.52)
        path=(x+.006*warp*(.15+np.sqrt(y))+.004*np.sin(y*10+13*PI*x))*w
        height=y*h+mid*6
        rays=remap(rays,path,height)
        haze=remap(mid,path+5*mid,height+13*warp)
        dust=fbm(w,h,811,365,77,6,.72)
        noise=remap(dust,path+9*broad+4*mid,height+12*mid+12*broad)
        tendrils=np.exp(-np.abs(mid+.6*warp+.18*noise)*3.9)
        a=clip(.46+.145*rays+.11*mid+.091*broad)
        b=clip(.43+.19*broad+.10*haze+.056*noise)
        c=clip(.27+.08*broad+.094*haze+.075*noise+tendrils*.42+.12*warp)
        data=np.stack((a,b,c),axis=2)
        # Overlap the seam. Clamp radial samples below when reading back.
        feather=np.linspace(0,1,280)[None,:,None]
        data[:,:280]=data[:,-280:]*(1-feather)+data[:,:280]*feather
        cv.imwrite(str(f),sat(data[:,:-280]*255))
    return cv.imread(str(f))
def glow(layer,cx,cy,r,color,aspect=1,amount=1,kind=0):
    h,w=layer.shape[:2]
    x,y=grid(w,h);x=(x-cx)*(w/h);y=y-cy
    fall=1/(1+(x/r)**2+(y*aspect/r)**2)
    if kind==1:fall**=1.7
    layer+=shade(fall,rgb(color)*amount)
def sun(w,h,cx=.5,cy=.5,r=.32,t=.5,activity=1,glint=1,theta=-.50,occult=1,hue=(1,.69,.32),full=False):
    x,y=grid(w,h)
    x=(x-cx)*(w/h);y=y-cy
    xx=np.broadcast_to(x,(h,w)).copy();yy=np.broadcast_to(y,(h,w)).copy()
    dist,phi=cv.cartToPolar(xx,yy)
    d=dist/r-1
    source=fire()
    hm=np.minimum(np.maximum(d,0)*.74,.996)
    path=(phi/(PI*2)+.017*t+.003*np.sin(phi*7+t*3)*hm)*source.shape[1]
    flows=remap(source,path,(hm*source.shape[0]+5+5*np.sin(phi*8+3*t)),cv.BORDER_WRAP)
    rays,cloud,loops=[c.astype('f')/255 for c in cv.split(flows)]
    dx=np.cos(theta);dy=np.sin(theta)
    center=xx*dx+yy*dy
    sunward=(center/(dist+.0001)+1)*.5
    offset=.0032*loops+.0013*np.sin(10*phi+5*t)
    above=np.maximum(0,d-offset)
    outside=smooth(-.012,.003,d)
    strength=(.44+.84*sunward**3+.5*cloud**2)
    veil=((4+42*rays**2+18*cloud**2)/(1+above*3.9)**1.67)*activity*strength
    veil+=np.exp(-above*4.4)*((9+84*cloud**2.2+67*rays**4)*(.58+.9*sunward**3))*activity
    filaments=np.exp(-above*(8+19*(1-loops)))*((96*loops+65*cloud)*(.42+.89*sunward**4))
    core=(152+108*rays+120*cloud)*np.exp(-np.abs(d-offset)*(63+110*loops))*strength
    rim=np.exp(-np.abs(d+.002)*230)*(162+116*sunward)
    sky=(veil+filaments)*outside+core+rim
    sky*=np.minimum(1,activity*1.8)
    inner=np.maximum(0,-d)
    # Moving crescent for the opening, bright solar surface for Ra and the sun gods.
    if occult<.999:
        transit=(1-occult)*r*1.65
        moon=np.sqrt((xx+dx*transit)**2+(yy+dy*transit)**2)/r
        cres=(1-smooth(.998,1.006,dist/r))*smooth(.993,1.006,moon)
        sky+=cres*(195+145*sunward+96*cloud)*activity
    if full:sky+=(1-outside)*(132+65*cloud+44*sunward)*activity
    sky+=np.exp(-inner*20)*(1-outside)*27*strength
    sky+=np.maximum(0,1.3-dist)*5*(1-outside)
    color=rgb(hue)
    # Keep the inner edge white hot. Chromatic scatter deepens through the outer corona.
    image=shade(sky,color)+shade(np.maximum(0,sky-142),rgb((1,1,1))-color*.78)
    if glint>0:
        hotX=cx+r*dx*h/w;hotY=cy+r*dy
        glow(image,hotX,hotY,r*.19,color*119,1,glint)
        glow(image,hotX,hotY,r*.22,color*66,7,glint)
        glow(image,hotX,hotY,r*.09,(310,269,187),1.34,glint)
        glow(image,hotX,hotY,r*.27,(90,72,51),112,glint)
        glow(image,hotX,hotY,r*.009,(206,186,157),.36,glint)
    return image
def dust(w,h,t,seed,c=(252,186,97),density=1,wind=0,speed=1):
    rng=np.random.default_rng(9901+seed)
    n=int(density*670);layer=np.zeros((h,w,3),np.float32)
    v=rng.random((n,9))
    z=v[:,2]**3.3
    x=((v[:,0]*1.3+wind*t*(.1+z*.31)+.014*np.sin(v[:,6]*51+t*2*speed))%1.3-.15)*w
    y=((v[:,1]*1.4-t*(.029+z*.25)*speed+.05*np.sin(t+z*5))%1.4-.2)*h
    power=(.13+v[:,3]*.82)*(.62+.38*np.sin(v[:,4]*36+t*(1+v[:,6])*5))
    tint=rgb(c)
    for a,b,depth,strength,params in zip(x,y,z,power,v):
        if a<-9 or a>w+9 or b<-9 or b>h+9:continue
        delta=int(depth**2*h*.012*speed)
        col=tuple(map(float,tint*strength*(.54+depth)*(.46+params[7])))
        if depth>.973:
            cv.circle(layer,(int(a),int(b)),max(1,int((4+8*params[5])*h/1080)),tuple(ch*.22 for ch in col),-1)
        else:
            cv.line(layer,(int(a),int(b)),(int(a-delta*wind),int(b+delta)),col,1+int((.35+params[5])*depth**4*h/580))
    return fs(layer,.66*h/1080)+fs(layer,6*h/1080)*.54
def ornament(w,h,cx,cy,rrot,phase,angle=0):
    # A split solar calendar on the proportions of the actual sanctuary rings.
    layer=np.zeros((h,w),np.uint8);x,y=int(w*cx),int(h*cy);s=h*rrot
    for radius,weight in [(1,1),(1.011,1),(1.09,1),(1.122,1)]:
        cv.ellipse(layer,(x,y),(round(radius*s),round(radius*s)),0,angle+3,angle+343,70,weight,cv.LINE_AA)
    for i in range(240):
        a=i/120*np.pi+phase
        x1=x+s*1.022*np.cos(a);y1=y+s*1.022*np.sin(a)
        n=1.091 if i%10==0 else (1.062 if i%2==0 else 1.04)
        x2=x+s*n*np.cos(a);y2=y+s*n*np.sin(a)
        cv.line(layer,(round(x1),round(y1)),(round(x2),round(y2)),143 if i%10==0 else 87,1,cv.LINE_AA)
    return shade(layer.astype('f'),(.89,.69,.31))
def tone(scene,grain=0,seed=0,bloom=.25):
    h,w=scene.shape[:2]
    image=np.maximum(scene,0)
    hot=scale(np.maximum(scale(image,w//3,h//3)-137,0),w//4,h//4)
    shine=fs(hot,.0021*h)+fs(hot,.016*h)*.65
    image+=scale(shine,w,h)*bloom
    # Slightly soft shoulder, no crushed colour channels in the middle greys.
    over=np.maximum(0,image-187)
    image=np.minimum(image,187)+70*(over/(over+70))
    if grain:
        g=np.random.default_rng(seed).standard_normal((h,w),dtype=np.float32)*grain
        image+=g[:,:,None]
    return sat(image)
def penumbra(w,h,t,cx=.5,cy=.5,r=.315,**kw):
    layer=sun(w,h,cx,cy,r,t,**kw)
    x,y=grid(w,h)
    smoke=clouds(2,w,h,.012*t,.016*t,1.16)
    vapor=clouds(4,w,h,-.014*t,-.018*t,1.26)
    smoke=clip(.52+.21*smoke)
    along=smooth(.36,.99,y)
    layer*=np.maximum(.23,1-(.8*smoke+.19*vapor)*along)[:,:,None]
    layer+=shade(smoke*along*(.77+.3*vapor),(23,18,16))
    layer+=rgb((4,5,8))
    return layer
if __name__=='__main__':
    w=1440;h=810
    frame=penumbra(w,h,.58,cx=.57,cy=.437,r=.30,glint=.83,theta=-.42)
    frame+=dust(w,h,1,0,density=.58)
    cv.imwrite(str(TMP/'sun.jpg'),tone(frame,1.15)[:,:,::-1],[cv.IMWRITE_JPEG_QUALITY,96])

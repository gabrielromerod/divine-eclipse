"""Original dusk star chart. The stars, stepped peaks and instrument lines share the Eclipse palette."""
from pathlib import Path
import sys
sys.path.insert(0, str(Path(__file__).resolve().parent))
from form import np, rgb, png, UNITY, mark


def chart():
    w,h=2048,1024
    rng=np.random.default_rng(155)
    x,y=np.meshgrid(np.arange(w,dtype='f')/w,np.arange(h,dtype='f')/h)
    dx=(x-.908)*2; dy=y-.304
    r=np.hypot(dx,dy);theta=np.arctan2(dy,dx)
    blur=np.exp(-1.8*r)
    gauze=np.sin(y*21+2*x+np.sin(x*18))*np.cos(x*9-y*5)
    fleck=rng.normal(0,.67,size=(h,w))
    out=rgb("090f23")+(blur+gauze*.054+.23*(1-x))[...,None]*rgb("282455")
    out+=np.exp(-((y-.82+.19*x)/.167)**2)[...,None]*rgb("231224")
    out+=(np.exp(-((x-.06)**2+(y-.24)**2)/.067))[...,None]*rgb("0c1635")
    def glow(at,width,color,alpha=1):
        nonlocal out
        opacity=np.clip((1-np.abs(at)/width),0,1)**1.2*alpha
        out=out*(1-opacity[...,None])+rgb(color)*opacity[...,None]
    # Instrument limb with staggered marks, a partial occultation, and three crossing ellipses.
    for radius,weight in ((.061,.64),(.074,.27),(.082,.28),(.119,.35),(.125,.4),(.162,.22),
                          (.202,.21),(.212,.17),(.293,.095),(.301,.11),(.608,.09),(.623,.11)):
        glow(r-radius,.0016,'ffca85',weight)
    for k in (-.64,.53,1.16):
        along=dx*np.cos(k)-dy*np.sin(k)
        perp=dx*np.sin(k)+dy*np.cos(k)
        glow(np.hypot(along,perp*3.1)-.293,.0028,'ffdea1',.19)
    marks=(np.abs(np.sin(theta*28))<.068)&(r>.165)&(r<.183)
    out[marks]=out[marks]*.55+.45*rgb("f4c788")
    out+=((np.maximum(0,np.exp(-np.abs(r-.059)*45)*(.5+.42*np.sin(theta))))[...,None]*rgb("c99452"))
    out[r<.059]=rgb("121329")
    glow(r-.060,.002,'ffe397',.93)
    # Constellations are points of light with a limited diffraction cross.
    for i in range(920):
        a,b=rng.integers((0,0),(w,h))
        bright=rng.random()**2
        rr=9 if i%23==0 else 2
        sub=out[max(0,b-rr):b+rr+1,max(0,a-rr):a+rr+1]
        v,u=np.mgrid[:sub.shape[0],:sub.shape[1]]
        u-=min(a,rr);v-=min(b,rr)
        gain=np.exp(-(u*u+v*v)/(1.68 if rr==9 else .82))
        if rr==9:gain+=.75*np.exp(-np.abs(u*v)*3-(u*u+v*v)*.046)
        sub+=gain[...,None]*rgb("fea65a")*(bright*.72+.08)
    for k in range(5):
        ridge=.704+.065*k-.044*np.sin(x[0]*14+k*.8)
        for f in (7,16,32,64,132,285):
            ridge+=np.interp(x[0],np.linspace(0,1,f),rng.uniform(-1,1,f))*.42/f**.73
        hills=y>ridge
        out[hills]=rgb(("29233a","23203b","161931","10132b","080e22")[k])
        glow(y-ridge,.003,'ec9a5c',.10)
    for k in (0,1):
        border=(np.abs(x-k)<.022)
        glow((np.abs(x-k)-.011)*border+1-border.astype(float),.00075,'ffca85',.42)
    out+=fleck[...,None]
    dst=UNITY/'UI/DE_Eclipse_Chart.png'
    png(dst,np.clip(out,0,255).astype("uint8"))
    mark("Practice · Star chart","Original 2,048 × 1,024 sky",dst)


if __name__=="__main__":
    chart()

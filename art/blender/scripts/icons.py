"""Original signed-distance emblems, icon illumination and Particle System masks.
Coordinates span -1..1. Positive y points up. Each operation updates a distance field.
"""
from catalog import *
from form import rgb,TAU
import numpy as np
from math import pi,sin,cos
from studio import read,sheet
def clamp(a):return np.clip(a,0.,1.)
def field(size):
    y,x=np.indices((size,size),dtype='float32')
    return (x+.5)*2/size-1,1-(y+.5)*2/size
def polar(t,r=1,x=0,y=0):return x+r*cos(t),y+r*sin(t)
def point(a):return np.array(a,dtype='float32')
class Pen:
    def __init__(self,xy):
        self.x,self.y=xy
        self.s=np.ones_like(self.x)*3
    def add(self,d,cut=False):
        self.s=np.maximum(self.s,-d) if cut else np.minimum(self.s,d)
        return self
    def disc(self,x,y,r,cut=False):
        return self.add(np.hypot(self.x-x,self.y-y)-r,cut)
    def ring(self,x,y,r,w,cut=False):
        return self.add(abs(np.hypot(self.x-x,self.y-y)-r)-w/2,cut)
    def seg(self,a,b,r1,r2=None):
        x=self.x-a[0];y=self.y-a[1];dx=b[0]-a[0];dy=b[1]-a[1]
        t=clamp((x*dx+y*dy)/max(1e-8,dx*dx+dy*dy))
        return np.hypot(x-t*dx,y-t*dy)-r1-t*((r2 if r2!=None else r1)-r1)
    def line(self,pts,w=.06,cut=False):
        radii=[r*.5 for r in w] if type(w)==list else [w*.5]*len(pts)
        for i in range(len(pts)-1):self.add(self.seg(pts[i],pts[i+1],radii[i],radii[i+1]),cut)
        return self
    def poly(self,pts,cut=False):
        inside=np.zeros_like(self.x,dtype=bool)
        d=3.
        for a,b in zip(pts,pts[1:]+pts[:1]):
            d=np.minimum(d,self.seg(a,b,0))
            if a[1]==b[1]:continue
            inside^=((a[1]>self.y)!=(b[1]>self.y))&(self.x<(b[0]-a[0])*(self.y-a[1])/(b[1]-a[1])+a[0])
        return self.add(np.where(inside,-d,d),cut)
    def star(self,x,y,r,n=4,inner=.34,angle=0,cut=False):
        return self.poly([polar(angle+pi*i/n,r*(inner if i%2 else 1),x,y) for i in range(2*n)],cut)
    def rays(self,n,r0,r1,w=.08,x=0,y=0,angle=0):
        for i in range(n):
            t=i*TAU/n+angle
            self.line([polar(t,r0,x,y),polar(t,r1,x,y)],[w,.008])
        return self
    def arc(self,x,y,r,start,span,w=.05):
        v=np.arctan2(self.y-y,self.x-x)
        a=abs((v-start-span*.5+pi)%TAU-pi)
        return self.add(np.maximum(abs(np.hypot(self.x-x,self.y-y)-r)-w*.5,(a-span*.5)*r))
    def bolt(self,x,y,r,angle=0,cut=False):
        return self.poly([(x+r*(cos(angle)*a-sin(angle)*b),y+r*(sin(angle)*a+cos(angle)*b))
             for a,b in [(.38,1),(-.43,-.105),(-.055,-.08),(-.33,-1),(.51,.186),(.074,.133)]],cut)
def glyph(g,slot,xy):
    p=Pen(xy);q=Pen(xy)
    s=SLOTS.index(slot)
    if g=='Zeus':
        if s==0:
            p.bolt(0,0,.81,-.14)
            for x,y,r in [(-.48,.35,.155),(.46,-.4,.176),(.66,-.21,.076)]:q.star(x,y,r)
            q.arc(0,0,.57,.42,1.31).arc(0,0,.57,3.58,1.15)
        elif s==1:
            pts=[(-.52,-.37),(-.43,.45),(.45,.41),(.53,-.39)]
            for x,y in pts:q.ring(x,y,.145,.055).disc(x,y,.067)
            p.line([pts[0],(-.087,-.178),(-.26,.047),(.36,.22),(.18,-.04),pts[-1]],
                   [.052,.146,.147,.145,.15,.047])
            p.line([(-.21,.079),(-.36,.19),pts[1]],[.095,.068,.02])
            p.line([(.28,.185),pts[2]],[.086,.021])
        elif s==2:
            X,Y=xy
            q.add(abs(np.hypot(X,(Y+.291)*2.28)-.69)-.042)
            p.bolt(0,.173,.57)
            for d in (-1,1):p.bolt(.446*d,-.03,.31,d*.35)
            p.star(0,-.36,.177)
        else:
            for d in (-1,1):q.bolt(.49*d,-.25,.398,d*-.76)
            p.bolt(0,-.205,.635)
            q.poly([(-.67,.32),(-.6,.65),(-.28,.43),(0,.827),(.28,.43),(.6,.65),(.67,.32),(.36,.227),(0,.45),(-.36,.227)])
            p.star(0,.57,.102)
    else:other(g,s,p,q,xy)
    return p.s,q.s
def shade(g,slot):
    realm,role=ROSTER[g];dark,coat,gold,light=map(rgb,PALS[realm])
    x,y=field(512)
    rad=np.hypot(x,y);a=np.arctan2(y,x)
    rng=np.random.default_rng(list(NAMES).index((g,slot))+457)
    burst=(np.cos(14*a+rad*4)+.56*np.cos(33*a-2*rad)+.39*np.sin(49*a))*.065
    ray=clamp((1.12-rad)*.8+burst*(.34+rad))
    back=.42*dark+coat*ray[...,None]**1.38
    back+=np.array([2,6,22])+clamp(.7-rad[...,None])*light*.26
    back*=.85+(.16*y[...,None])
    back+=rng.normal(0,1.65,(*rad.shape,1))
    for i in range(28):
        f=rng.random()*TAU;k=rng.uniform(.3,.88)
        back+=light*.64*np.exp(-((np.hypot(x-cos(f)*k,y-sin(f)*k)/rng.uniform(.003,.013))**2))[...,None]
    d,e=glyph(g,slot,(x,y))
    def relief(d,c1,c2,lit):
        nonlocal back
        inside=clamp(-d*20)
        metal=c1+(c2-c1)*clamp(.58+.39*y-.2*x+.12*np.cos(7*y))[...,None]
        gy,gx=np.gradient(d)
        cut=clamp(1-abs(d)*20)
        tint=1+cut*((gx+gy)*110+lit*.18)
        body=metal*tint[...,None]+lit*inside[...,None]*14
        glow=np.exp(-abs(d)*11)
        back+=c2*glow[...,None]*.42
        stroke=clamp(.5+(-d+.024)*256)
        back=back*(1-stroke[...,None])+dark*.34*stroke[...,None]
        alpha=clamp(.5-d*256)[...,None]
        back=back*(1-alpha)+body*alpha
    relief(e,gold*.86,np.array([255,244,184]),.35)
    relief(d,light*.75+coat*.22,np.array([255,255,248]),1)
    # Engraved, stepped corner plates. Shapes and colors distinguish pantheons.
    ax=abs(x);ay=abs(y);side=np.maximum(ax,ay);c=np.minimum(ax,ay)
    border=np.maximum(side,(ax+ay+.168)*.5)
    frame=clamp((border-.86)*70)
    rim=rgb('F7C75F')*.62+gold*.42
    edge=clamp((.022-abs(border-.89))*250)+clamp((.014-abs(border-.969))*250)
    if realm=='Greek':geom=((c>.56)&(c<.635)&(side>.86))|((c>.688)&(side<.841)&(side>.787))
    elif realm=='Egyptian':geom=(c>.53)&(side>.865)&(np.cos(74*c)>.17)
    elif realm=='Japanese':geom=abs(np.hypot(ax-.856,ay-.856)-.123)<.021
    else:geom=(np.floor(c*18)%2<1)&(c>.49)&(side>.87)&(side<.945)
    edge=np.maximum(edge,geom)
    back=back*(1-frame[...,None])+(dark*.63)*frame[...,None]
    back=back*(1-edge[...,None])+edge[...,None]*rim*clamp(.8+.19*y-.19*x+.085*np.cos(c*12))[...,None]
    gem=abs(ax-.83)+abs(ay-.83)
    back[gem<.105]=rim
    back[gem<.064]=dark
    back[gem<.039]=light
    out=np.dstack([back,255*clamp((.99-border)*260)])
    return np.clip(out.reshape(256,2,256,2,4).mean(axis=(1,3)),0,255).astype('uint8')
def generate(g):
    names=[g] if g!='All' else [key for key in ROSTER if key not in CHAMPS]
    for key in names:
        for s in SLOTS:
            p=icon(key,s);png(p,shade(key,s))
            mark(f'{key} · {s} · Icon','Drawn',p)
        files=[icon(key,s) for s in SLOTS]
        sheet(files,4,OUT/'UI'/(key+'.png'))
        print('ICON',key,[NAMES[key,s] for s in SLOTS],flush=True)
    if all(icon(key,s).is_file() for key,s in NAMES):
        data=np.vstack([np.hstack([read(icon(key,s)) for s in SLOTS]) for key in ROSTER])
        data=data.reshape(2,8*256,1024,4)
        preview=np.hstack(list(data)).reshape(512,4,512,4,4).mean(axis=(1,3))
        png(OUT/'UI/Readability64.png',preview.astype('uint8'))

def sun(p,x=0,y=0,r=.282,n=10,scale=2.21):
    p.disc(x,y,r*.75).ring(x,y,r,.045)
    p.rays(n,r*1.32,r*scale,.087,x,y,pi*.5)
def wings(q,x=0,y=0,span=1):
    for d in (-1,1):
        for j in range(3):
            q.poly([(x+d*(.168+.052*j)*span,y+(.143-.14*j)*span),
                    (x+d*(.82-.09*j)*span,y+(.47-.215*j)*span),
                    (x+d*(.665-.081*j)*span,y+(.209-.16*j)*span),
                    (x+d*.193*span,y+(.036-.14*j)*span)])
def other(g,s,p,q,xy):
    if g=='Ra':
        if s==0:
            sun(q,-.29,.31,.184,9,2.12)
            p.poly([(-.233,.236),(.765,-.653),(.41,-.539)])
            p.line([(-.47,.006),(.203,-.624)],[.071,.011])
            p.line([(.042,.405),(.631,-.176)],[.078,.007])
            p.star(.485,-.389,.229)
        elif s==1:
            p.disc(0,0,.387).disc(.082,.112,.257,True)
            p.star(.07,.115,.242)
            for i in range(3):
                t=i*TAU/3
                q.arc(0,0,.56,t,1.68,.087)
                q.star(*polar(t,.56),.163,4,.5,t)
        elif s==2:
            p.line([(-.756,0),(-.406,.22),(0,.307),(.406,.22),(.756,0),
                    (.426,-.204),(0,-.301),(-.426,-.204),(-.756,0)],.077)
            p.star(0,0,.479,8,.285)
            for d in (-1,1):
                for i in range(3):
                    t=pi/2+(i-1)*.61
                    q.line([polar(t,.509*d),polar(t,.806*d)],[.092,.012])
        else:
            wings(q,0,-.171,1)
            p.disc(0,.29,.242).ring(0,.29,.332,.064)
            q.rays(7,.402,.525,.059,0,.29,pi/2)
            p.poly([(0,-.757),(-.184,-.126),(0,-.031),(.184,-.126)])
    elif g=='Amaterasu':
        if s==0:
            p.star(0,0,.79,4,.25,.666)
            q.star(0,0,.5,4,.28,-.118)
            q.ring(0,0,.406,.047)
            q.star(.502,-.445,.147)
            q.star(-.506,.432,.147)
        elif s==1:
            q.line([(-.036,-.588),(-.38,-.314),(-.7,.092),(-.626,-.436),(-.235,-.641)],[.087,.128,.03,.094,.036])
            q.line([(.036,-.588),(.38,-.314),(.7,.092),(.626,-.436),(.235,-.641)],[.087,.128,.03,.094,.036])
            p.line([(0,-.168),(0,.525)],.189).line([(-.332,.177),(.332,.177)],.189)
            for i in range(3):
                p.star(*polar(pi*.5+.81*(i-1),.562,0,.153),.106)
        elif s==2:
            q.ring(0,.129,.526,.09).ring(0,.129,.397,.033)
            q.line([(0,-.425),(0,-.744)],[.198,.102])
            p.line([(-.243,.041),(.079,.396)],.071).line([(-.048,-.103),(.184,.164)],.039)
            p.star(.41,.446,.243)
            p.star(-.411,-.194,.109)
        else:
            p.disc(0,-.16,.352)
            p.add(-xy[1]-.18,True)
            for i in range(9):
                t=pi*i/8
                q.line([polar(t,.461,0,-.157),polar(t,.847 if i%2==0 else .69,0,-.157)],[.094,.001])
            p.line([(-.7,-.265),(.7,-.265)],.075)
            for j in range(3):
                b=.497-j*.157
                q.line([(-b,-.395-.118*j),(b,-.395-.118*j)],.049)
    elif g=='Inti':
        if s==0:
            q.poly([(-.624,-.68),(-.624,-.533),(-.454,-.533),(-.454,-.373),(-.243,-.373),(-.243,-.237),
                  (.243,-.237),(.243,-.373),(.454,-.373),(.454,-.533),(.624,-.533),(.624,-.68)])
            p.poly([(-.049,.792),(.187,.29),(.296,.443),(.421,.121),(.217,-.144),(-.203,-.144),(-.393,.115),(-.287,.543),(-.158,.282)])
            p.poly([(0,.398),(.134,.048),(0,-.153),(-.13,.061)],True)
        elif s==1:
            p.star(0,0,.827,8,.364)
            p.disc(0,0,.203,True)
            q.disc(0,0,.126)
            q.rays(8,.478,.712,.053,angle=pi/8)
        elif s==2:
            p.ring(0,0,.577,.079)
            for i in range(4):q.star(*polar(i*pi/2,.589),.217,4,.52)
            q.ring(0,0,.232,.047)
            p.star(0,0,.17)
        else:
            for j in range(8):
                t=TAU*j/8
                q.line([polar(t,.445),polar(t,.657)],.094)
                q.star(*polar(t,.722),.117,4,.62,t)
            p.disc(0,0,.367).star(0,0,.307,4,.54,0,True)
            q.star(0,0,.161)
    else:roster_glyph(g,s,p,q,xy)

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
    if g=='Inti':light=rgb('FFE18E')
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
    names=[g] if g!='All' else [key for key in ROSTER if key not in MVP]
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
            # Flame above a single carved outcrop and its upright gnomon.
            q.poly([(-.725,-.543),(-.49,-.33),(-.23,-.28),(-.208,-.057),(.089,-.013),
                    (.16,-.314),(.592,-.388),(.73,-.582),(.06,-.697)])
            q.line([(-.43,-.497),(.034,-.42),(.376,-.48)],.049,True)
            q.line([(-.108,-.37),(-.116,-.083)],.042,True)
            p.poly([(-.086,.804),(.153,.469),(.256,.587),(.337,.309),(.171,.096),
                    (-.246,.072),(-.412,.236),(-.323,.561),(-.196,.357)])
            p.poly([(-.079,.427),(.065,.173),(-.033,.074),(-.165,.156)],True)
            for d in (-1,1):
                q.line([(.441*d,.274),(.708*d,.406)],[.093,.019])
                q.line([(.454*d,.09),(.668*d,.034)],[.075,.014])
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

# Small, distinct pictograms for the full glossary. Each stroke is authored at normalized scale.
def crest(p,x=0,y=0,r=1):
    p.poly([(x+r*a,y+r*b) for a,b in [(0,.73),(.63,.46),(.57,-.14),(.35,-.5),(0,-.782),
          (-.35,-.5),(-.57,-.14),(-.63,.46)]])
    p.poly([(x+r*a,y+r*b) for a,b in [(0,.53),(.478,.33),(.414,-.104),(.235,-.4),(0,-.566),
          (-.235,-.4),(-.414,-.104),(-.478,.33)]],True)
def crescent(p,x,y,r,f=1):
    p.disc(x,y,r).disc(x+.334*r*f,y+.22*r,r*.858,True)
def wave(p,x=0,y=0,w=1,f=1):
    pts=[(-.819,-.174),(-.592,-.061),(-.352,.211),(-.078,.337),(.243,.325),(.55,.15),
         (.215,.168),(.053,.078),(.031,-.047),(.176,-.105),(.401,-.091),
         (.762,.061),(.557,-.205),(.198,-.313),(-.309,-.24)]
    p.poly([(x+f*i*w,y+j*w) for i,j in pts])
def blade(p,x,y,a,s=1):
    def local(i,j):return (x+s*(i*cos(a)-j*sin(a)),y+s*(j*cos(a)+i*sin(a)))
    p.poly([local(*v) for v in [(0,.95),(-.14,.533),(-.075,-.29),(.075,-.29),(.14,.533)]])
    p.line([local(-.27,-.293),local(.27,-.293)],.108*s)
    p.line([local(0,-.248),local(0,-.717)],.083*s)
    p.disc(*local(0,-.718),.084*s)
def leaf(p,x,y,a,s=1):
    def l(i,j):return(x+s*(i*cos(a)-j*sin(a)),y+s*(j*cos(a)+i*sin(a)))
    p.poly([l(*v) for v in [(0,0),(-.165,.27),(-.143,.5),(0,.812),(.146,.5),(.161,.268)]])
    p.line([l(0,0),l(0,.568)],[.075*s,.002],True)
def roster_glyph(g,s,p,q,xy):
    x,y=xy
    if g=='Poseidon':
        if s==0:
            p.line([(0,-.78),(0,.562)],.104)
            p.line([(-.474,.346),(-.438,-.012),(0,-.205),(.438,-.012),(.474,.346)],.097)
            for i in [-1,0,1]:
                t=.458*i;h=.805-.213*abs(i)
                p.poly([(t,h),(t-.154,h-.33),(t,h-.25),(t+.154,h-.33)])
            q.ring(0,-.219,.134,.055)
            for j in [-1,1]:q.line([(.701*j,-.197),(.247*j,-.463)],[.02,.106])
        elif s==1:
            crest(q)
            wave(p,0,.063,.498)
            p.line([(-.247,.32),(0,.433),(.247,.32)],.044)
            p.star(0,-.252,.148)
        elif s==2:
            wave(p,0,.17)
            wave(q,0,-.353,.737,-1)
            for a,b,r in [(.39,.56,.075),(-.39,.674,.042),(-.62,.371,.087),(.674,.079,.048)]:p.disc(a,b,r)
        else:
            for i in range(3):
                a=i*TAU/3
                p.arc(*polar(a,.19),.48,a-.122,1.79,.138)
                q.poly([polar(a,.785),polar(a-.59,.56),polar(a-.356,.257)])
            p.star(0,0,.316,4,.45)
    elif g=='Ares':
        if s==0:
            blade(p,-.064,-.063,-pi/4,.967)
            q.arc(-.199,.227,.717,3.22,2.94,.098)
            q.line([(-.71,-.079),(.383,.751)],[.104,.007])
        elif s==1:
            for j in range(3):
                u=.237-j*.419
                (p if j==0 else q).poly([(u-.195,.515),(u+.517,0),(u-.195,-.515),
                     (u+.052,0)] if j==0 else [(u,.398),(u+.371,0),(u,-.398),(u+.167,0)])
            p.star(.604,0,.195)
        elif s==2:
            blade(p,0,.184,pi,.687)
            for i in (-1,1):
                q.line([(0,-.394),(.242*i,-.234),(.454*i,-.325),(.749*i,-.042)],[.155,.11,.11,.01])
                p.line([(.243*i,-.389),(.529*i,-.643)],[.117,.003])
            q.star(0,-.394,.31)
        else:
            q.arc(0,-.013,.659,.116,pi-.232,.228)
            p.disc(0,.062,.445).disc(0,-.195,.346,True)
            for i in (-1,1):
                p.poly([(.442*i,.078),(.417*i,-.647),(.194*i,-.461),(.305*i,-.121),(.154*i,-.064),(.11*i,.152)])
            p.poly([(-.133,.251),(.133,.251),(0,-.44)])
    elif g=='Athena':
        if s==0:
            p.line([(-.597,-.595),(.477,.478)],.096)
            p.poly([(.754,.758),(.552,.196),(.232,.242),(.196,.556)])
            q.arc(0,0,.417,1.25,2.254,.074)
            q.arc(0,0,.417,4.411,2.229,.074)
            q.star(-.224,.38,.214)
        elif s==1:
            q.ring(0,0,.691,.121).ring(0,0,.522,.043)
            p.star(0,0,.505,8,.554).disc(0,0,.136,True)
            q.disc(0,0,.074)
        elif s==2:
            for d in (-1,1):
                p.ring(d*.237,.079,.205,.09).disc(d*.237,.079,.077)
                q.poly([(.407*d,.238),(.714*d,.588),(.584*d,-.246),(.184*d,-.608),(.344*d,-.218),(.555*d,.069)])
            p.poly([(-.121,-.14),(.121,-.14),(0,-.415)])
            q.star(0,.495,.23)
        else:
            crest(p,0,-.2,.703)
            for i in range(3):q.arc(0,-.064,.574+.112*i,.28,pi-.56,.065)
            q.star(0,-.122,.293)
            p.star(0,.626,.141)
    elif g=='Horus':
        if s==0:
            p.line([(-.678,-.056),(-.305,.216),(.106,.26),(.651,.06),(.26,-.08),(-.16,-.144),(-.678,-.056)],.087)
            p.disc(-.108,.066,.156)
            q.line([(-.69,.285),(-.19,.508),(.198,.518),(.694,.394)],[.034,.097,.08,.024])
            q.line([(-.161,-.128),(-.239,-.684)],[.151,.029])
            p.arc(.322,-.283,.214,pi,4.424,.078)
        elif s==1:
            wings(q,0,.057,1);crest(p,0,-.036,.565)
            p.star(0,.021,.214)
            q.rays(5,.37,.619,.105,angle=pi/2)
        elif s==2:
            for d in (-1,1):
                for i in range(3):
                    a=.632-.131*i
                    (p if i==0 else q).line([(.713*d-i*.14*d,a),(.511*d-i*.125*d,-.065),(0,-.71)],[.022,.127,.014])
            p.poly([(0,.456),(.177,.21),(0,-.523),(-.177,.21)])
        else:
            wings(q,0,.332,.913)
            p.ring(0,.299,.21,.079).disc(0,.299,.103)
            for d in (-1,1):
                p.line([(.704*d,.119),(.503*d,-.269),(0,-.748)],[.031,.145,.04])
                q.line([(.414*d,-.042),(0,-.467)],[.085,.029])
    elif g=='Neith':
        if s==0:
            p.line([(-.614,-.611),(.546,.546)],.093)
            p.poly([(.743,.743),(.247,.611),(.475,.459),(.617,.235)])
            for i in range(3):
                u=-.608+.138*i
                q.line([(u-.11,u+.082),(u+.07,u+.07),(u+.082,u-.11)],.07)
            q.arc(-.37,-.37,.72,-.366,2.289,.065)
        elif s==1:
            for i in range(3):
                a=i*pi/3
                q.line([polar(a,.74),polar(a,-.74)],.049)
                for d in (-1,1):q.star(*polar(a,d*.717),.105)
            for h in [.29,.52]:
                p.line([polar(k*pi/3,h) for k in range(7)],.068)
            p.disc(0,0,.135)
        elif s==2:
            q.ring(0,0,.501,.099).ring(0,0,.283,.046)
            p.disc(0,0,.118)
            for i in range(4):
                p.line([polar(i*pi/2,.358),polar(i*pi/2,.813)],[.014,.151])
        else:
            for a in (-.485,0,.485):
                q.add(np.maximum(abs(x-a*np.cos(y*pi*1.266))-.042,abs(y)-.67))
            for i in (-1,1):
                for j in (-1,1):p.star(.504*i,.644*j,.151)
                p.star(0,.313*i,.245)
    elif g=='Anubis':
        if s==0:
            p.ring(.242,.217,.271,.119)
            p.line([(.012,-.013),(-.602,-.616)],.131).line([(-.296,.126),(.126,-.296)],.102)
            q.line([(-.73,-.071),(-.12,.61)],[.002,.101])
            q.line([(.03,-.724),(.642,-.041)],[.002,.106])
            q.star(.481,.481,.237)
        elif s==1:
            q.ring(0,0,.657,.07)
            p.poly([(-.471,.681),(-.143,.251),(.143,.251),(.471,.681),(.376,.082),(.187,-.223),
                    (0,-.513),(-.187,-.223),(-.377,.082)])
            for d in (-1,1):p.poly([(.278*d,.101),(.068*d,.037),(.116*d,-.071)],True)
            q.star(0,.448,.185)
        elif s==2:
            for i in [-1,1]:
                q.arc(.186*i,.158*i,.431,.334+(pi if i==-1 else 0),2.376,.097)
                p.disc(.435*i,-.368*i,.202).disc(.392*i,-.298*i,.144,True)
            p.star(0,0,.377,6,.36)
        else:
            p.line([(0,-.541),(0,.588)],.101).line([(-.652,.297),(.652,.297)],.097)
            p.line([(-.222,-.621),(.222,-.621)],.091)
            q.star(0,.554,.206)
            for d in (-1,1):
                x0=.498*d
                q.line([(x0-.243,-.161),(x0,.278),(x0+.243,-.161)],.052)
                p.poly([(x0-.273,-.158),(x0+.273,-.158),(x0+.115,-.341),(x0-.115,-.341)])
    else:east_south(g,s,p,q,xy)

def east_south(g,s,p,q,xy):
    if g=='Tsukuyomi':
        if s==0:
            crescent(p,-.062,.014,.577)
            q.star(.376,.237,.36,4,.29,.21)
            q.line([(-.559,-.53),(-.764,-.747)],[.099,.018])
            q.star(-.587,.497,.147)
        elif s==1:
            for i in range(3):
                crescent(p if i==0 else q,-.307+.362*i,.216-.258*i,.42-.059*i)
            p.star(.436,.361,.227)
            p.star(.203,.625,.093)
        elif s==2:
            q.ring(0,0,.53,.12)
            p.disc(-.066,.016,.426).disc(.057,.12,.421,True)
            p.star(-.299,.443,.254)
            for i in (-1,1):p.line([(.374*i,.4*i),(.612*i,.682*i)],[.097,.018])
        else:
            for j in range(3):
                b=.565+.066*j
                p.star((j-1)*.486,.267-.228*abs(j-1),.45-.266*abs(j-1))
                q.arc(0,.067,b,3.533+.162*j,2.36-.324*j,.049)
            for j in [-1,1]:
                q.disc(.412*j,.548,.05)
                q.line([(.528*j,-.139),(.688*j,-.304)],[.082,.012])
    elif g=='Raijin':
        if s==0:
            # Two bachi across the drumhead. The adjacent H1 uses a sounding drum.
            q.arc(0,.186,.51,-.26,pi+.52,.079)
            q.arc(0,.186,.414,.26,pi-.52,.036)
            for d in (-1,1):
                p.line([(.455*d,-.675),(-.32*d,.353)],[.087,.123])
                p.disc(-.32*d,.353,.071)
                q.bolt(.585*d,-.236,.247,-.33*d)
            p.star(0,.334,.194)
        elif s==1:
            p.ring(0,0,.418,.108)
            for i in range(3):
                a=TAU*i/3
                x,y=polar(a,.201)
                q.disc(x,y,.108)
                q.line([(x,y),polar(a+.827,.28)],[.175,.003])
            for j in (-1,1):
                for r in [.581,.729]:
                    p.arc(0,0,r,(-.701 if j==1 else pi-.701),1.402,.059)
        elif s==2:
            crest(q)
            p.bolt(0,.008,.49)
            for i in [-1,1]:p.bolt(.619*i,.104,.37,i*.744)
        else:
            p.ring(0,0,.257,.086)
            p.bolt(0,0,.177)
            for i in range(6):
                a=i*pi/3
                q.bolt(*polar(a,.566),.251,a-pi/2-.522)
    elif g=='Susanoo':
        if s==0:
            p.poly([(-.726,-.669),(-.245,-.056),(.218,.421),(.775,.726),(.386,.294),(.043,-.205)])
            for j in (-1,1):q.line([(-.526+.181*j,-.518-.117*j),(.027+.212*j,.203-.244*j),(.529+.159*j,.524-.211*j)],[.011,.092,.018])
        elif s==1:
            for j in range(3):
                a=j*.255
                q.line([(-.769+.091*j,.253-a),(-.322,.336-a),(.142,.257-a)],[.007,.096,.037])
            p.poly([(-.327,.585),(.72,.098),(-.29,-.678),(.083,-.031)])
            p.star(.612,.103,.181)
        elif s==2:
            for i in range(4):
                a=i*pi/2
                (q if i%2 else p).poly([polar(a,.31),polar(a+.396,.718),polar(a+1.211,.804),
                                         polar(a+.696,.511),polar(a+.581,.246)])
            p.star(0,0,.207)
        else:
            for j in range(5):
                w=.812-j*.142;u=.513-j*.283
                (q if j%2 else p).line([(-w,u+.128),(-w*.56,u-.056),(.34*w,u-.052),(w,u+.117)],
                                         [.088,.168-.027*j,.107,.01])
            q.star(.405,.004,.292)
            q.star(-.728,-.424,.145)
    elif g=='Viracocha':
        if s==0:
            p.line([(0,-.727),(0,.162)],.127)
            p.star(0,.333,.389,4,.609).star(0,.333,.183,4,.673,0,True)
            q.line([(-.547,.462),(-.547,.047),(-.278,.047),(-.278,-.163),(.278,-.163),(.278,.047),(.547,.047),(.547,.462)],.097)
            q.disc(0,.337,.086)
            q.line([(-.145,-.594),(.145,-.594)],.113)
        elif s==1:
            # A fitted wall with staggered polygonal joints.
            p.poly([(-.76,-.506),(-.684,-.132),(-.281,-.103),(-.125,-.325),(-.214,-.555)])
            q.poly([(-.145,-.552),(-.068,-.318),(-.196,-.097),(.152,.046),(.313,-.126),(.216,-.55)])
            p.poly([(.289,-.555),(.383,-.153),(.684,-.036),(.74,-.516)])
            q.poly([(-.667,-.058),(-.586,.251),(-.182,.305),(-.191,-.02),(-.304,-.034)])
            p.poly([(-.115,.003),(-.099,.309),(.283,.291),(.225,.072),(.171,.13)])
            q.poly([(.366,-.086),(.285,.028),(.348,.281),(.637,.241),(.676,.033)])
            p.star(0,.583,.198)
            for x in (-.45,.45):q.star(x,.506,.113)
        elif s==2:
            p.poly([(-.596,.612),(-.18,.612),(-.18,.768),(.178,.768),(.178,.612),(.596,.612),
                    (.596,.274),(.339,.274),(.339,.04),(0,-.287),(-.339,.04),(-.339,.274),(-.596,.274)])
            p.star(0,.298,.259,4,.603,0,True)
            for d in (-1,1):
                q.line([(0,-.467),(.384*d,-.205),(.589*d,-.186),(.784*d,.084)],[.132,.106,.076,.002])
                p.line([(.165*d,-.53),(.587*d,-.638)],[.115,.009])
        else:
            for i in range(4):
                a=i*pi/2
                q.line([polar(a,.814),polar(a,.513),polar(a+.412,.598),polar(a+.622,.402),polar(a+1.013,.415)],.084)
            p.star(0,0,.516,4,.408,pi/4)
            p.disc(0,0,.108,True)
    elif g=='Supay':
        if s==0:
            for i in range(3):
                u=i*.293
                (p if i!=1 else q).poly([(-.701+u,-.393-.161*i),(-.512+u,.188-.144*i),(.199+u,.73-.148*i),(-.292+u,.115-.141*i)])
        elif s==1:
            for d in (-1,1):
                q.line([(-.149*d,.657*d),(.614*d,.657*d),(.614*d,.273*d),(.297*d,.273*d)],.093)
            p.poly([(-.776,-.077),(.307,.506),(.017,.169),(.773,.055),(-.33,-.524),(-.016,-.169)])
            p.star(.047,.016,.134,4,.5,0,True)
        elif s==2:
            p.star(0,0,.738,4,.537).star(0,0,.488,4,.591,0,True)
            q.star(0,0,.296,4,.6)
            for i in range(4):
                a=i*pi*.5+.785
                q.line([polar(a-.237,.515),polar(a,.771),polar(a+.237,.515)],.071)
        else:
            for i in range(3):
                w=.707-.084*i;u=.628-.41*i
                (p if i==2 else q).line([(-w,u),(-w*.548,u),(-w*.548,u-.178),
                    (0,u-.527),(w*.548,u-.178),(w*.548,u),(w,u)],.103)
            p.star(0,.531,.24,4,.521)
    elif g=='Pachamama':
        if s==0:
            p.poly([(-.59,-.41),(-.501,-.012),(-.156,.229),(.304,.088),(.398,-.385),(-.031,-.637)])
            p.line([(-.501,-.012),(-.074,-.27),(.29,.048)],.068,True)
            p.line([(-.074,-.27),(-.031,-.637)],.061,True)
            leaf(q,.024,.186,-.87,.85)
            leaf(q,-.041,.205,.536,.594)
            q.star(.543,-.518,.185)
        elif s==1:
            p.line([(0,.109),(0,-.309),(.158,-.672)],[.234,.116,.013])
            for d in (-1,1):
                leaf(q,0,.106,-.796*d,.918)
                p.line([(0,.005),(.467*d,-.218),(.667*d,-.616)],[.133,.092,.013])
                p.line([(.353*d,-.182),(.262*d,-.493),(.348*d,-.713)],[.091,.071,.009])
                p.line([(.402*d,-.171),(.756*d,.049)],[.092,.018])
        elif s==2:
            for i in range(5):
                a=pi*(i-2)/5
                leaf(q,0,-.345,a,1.18 if i!=2 else 1.337)
            p.line([(-.669,-.273),(-.306,-.501),(0,-.619),(.306,-.501),(.669,-.273)],[.016,.113,.15,.113,.016])
            p.star(0,.091,.354)
        else:
            for i in range(8):
                a=i*pi/4
                leaf(p if i%2 else q,*polar(a,.227),a-pi/2+.254,.745 if i%2 else .667)
            p.ring(0,0,.214,.069).disc(0,0,.091)
    else:raise ValueError(g)

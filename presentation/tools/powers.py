"""Matte painting, projected particles and original motion effects for individual reveals."""
import math
import numpy as np
import cv2 as cv
from sky import *
RNG=np.random.default_rng
ROSTER='Zeus Poseidon Ares Athena Ra Horus Neith Anubis Inti Pachamama Viracocha Supay Amaterasu Susanoo Tsukuyomi Raijin'.split()
PANTHEONS=['Greek','Egyptian','Inca','Japanese']
PALETTE=[
 ((9,13,21),(51,86,140),(168,219,255)),((5,20,28),(9,100,145),(111,214,246)),
 ((22,9,13),(133,22,9),(255,100,41)),((12,18,28),(47,75,109),(255,179,74)),
 ((26,15,8),(172,82,22),(255,187,96)),((8,19,34),(19,51,124),(254,192,97)),
 ((25,13,20),(117,69,44),(247,184,89)),((5,11,13),(16,62,81),(209,151,76)),
 ((26,15,9),(159,61,19),(255,201,104)),((8,23,20),(48,98,57),(249,172,95)),
 ((7,15,24),(20,82,79),(155,238,219)),((20,10,10),(75,24,11),(251,132,43)),
 ((28,8,8),(167,41,25),(255,212,146)),((8,17,24),(39,74,111),(159,229,255)),
 ((13,17,34),(51,70,119),(195,209,255)),((17,11,28),(86,45,114),(207,151,255))]
def bell(t,center=.596,width=.097):return math.exp(-((t-center)/width)**2)
def point(layer,p):return (round(p[0]*layer.shape[1]),round(p[1]*layer.shape[0]))
def aurora(w,h,seed,t,pal,location):
    u,v=grid(w,h)
    # Wind through three depth planes. The light is behind the lead.
    x,y=location
    f=clouds(seed%6+1,w,h,.027*t,-.022*t,1.06+.08*t)
    g=clouds(5-seed%5,w,h,-.048*t,.022*t,1.28)
    dist=((u-x)*w/h)**2+((v-y)*.97)**2
    volume=1/(1+dist*2.45)
    bright=clip(.42+.143*f-.083*g)
    amt=(.06+.92*bright+.22*f*g*.21)*volume
    fog=shade(amt,rgb(pal[1]))+shade(clip(bright*1.5-.21)*volume**2.6,rgb(pal[2])*.61)
    facet=clouds((seed+3)%6,w,h,-.02*t,-.042*t,1.16)
    fall=clip(.48+.19*facet+.21*g)*smooth(.3,1.12,v)
    fog=fog*(1-.89*fall[:,:,None])+rgb(pal[0])
    return fog,g,f
def filament(mask,rng,p,q,width=1,rough=.09,orders=7,fork=True):
    p,q=np.array(p,float),np.array(q,float)
    w,h=mask.shape[1],mask.shape[0]
    start=p*np.array([w,h]);end=q*np.array([w,h])
    arr=np.vstack([start,end])
    for z in range(orders):
        deltas=np.diff(arr,axis=0)
        offsets=deltas[:,::-1]*np.array([1,-1])*rng.normal(0,rough*(.74+z*.07),(len(deltas),1))
        mid=arr[:-1]+deltas*rng.uniform(.35,.67,(len(deltas),1))+offsets
        new=np.empty((len(arr)+len(mid),2),float)
        new[::2]=arr;new[1::2]=mid;arr=new
    cv.polylines(mask,[np.round(arr).astype('i')],False,round(255*min(1,width)),max(1,round(width)),cv.LINE_AA)
    if fork:
        for k in range(11):
            j=rng.integers(4,len(arr)-4)
            pp=arr[j]/(w,h)
            target=pp+np.array([rng.normal(0,.099),rng.normal(0,.12)])+.13*(q-p)
            filament(mask,rng,pp,target,width*rng.uniform(.25,.55),.195,5,False)
def lightning(bg,fg,s,t,points,reach=1):
    h,w=bg.shape[:2]
    violet=s=='Raijin'
    pulses=[(.128,.078),(.605,.089)] if not violet else [(.134,.101),(.625,.104)]
    color=rgb((.69,.37,1) if violet else (.43,.74,1))
    for j,(a,b) in enumerate(pulses):
        k=bell(t,a,b)
        if k<.002:continue
        rng=RNG(365+j+87*violet)
        mask=np.zeros((h,w),np.uint8)
        hand=points['RightHand'] if not violet else [points['LeftHand'],points['RightHand']][j]
        hx,hy=points['Head']
        anchor=(hand[0],hand[1]-.05)
        if violet:
            anchor=(hx+(.146 if j==0 else -.145),hy+.009)
            ends=[(-.05,.07 if j else .86),(.8,-.06),(1.1,.38),(.54,1.11)]
        else:ends=[(.13,-.08),(.63,-.21),(-.04,.89),(.89,-.2)]
        for dest in ends:
            filament(mask,rng,anchor,dest,max(.84,h/508)*rng.uniform(.59,1.29),.139,7,True)
        power=mask.astype('f')
        aura=fs(power,h*.0037)*2.7+fs(power,h*.015)*2.6
        bg+=shade(power+fs(power,.82)*1.8,(1,.92,1))*k+shade(aura,color*2.18)*k
        glow(bg,*anchor,.205,color*90,1,k)
        glow(fg,*anchor,.041,color*159,1,k)
        glow(fg,*anchor,.009,(251,243,252),1,k)
        glow(fg,*anchor,.133,color*58,12,k)
def crests(layer,t,seed,foreground=False):
    # Breaking wave. Multiple projected crests with independent eddies and crest spray.
    h,w=layer.shape[:2];x,y=grid(w,h)
    pace=1 if seed==1 else -.83
    wave=clouds(4,w,h,.16*t*pace,.084*t,1.57)
    fine=clouds(3,w,h,.081*t*pace,-.035*t,2.0)
    exposed=bell(t,.65,.35)
    top=.64-.46*exposed if not foreground else 1.09-.28*exposed
    xx=x if seed==1 else 1-x
    center=.46+.27*(1-t)
    v=top+.45*(1-np.exp(-((xx-center)/.232)**2))+.033*np.sin(9*xx+7.3*t)
    yy=y-v+(.062*wave+.032*fine)*(.85 if not foreground else .6)
    foam=np.exp(-abs(yy)*10.36)*clip(.64+.21*wave-.34*fine)
    water=smooth(-.024,.055,yy)
    wgt=1.0 if not foreground else .82
    layer*=1-(water*wgt)[:,:,None]
    deep=clip(.4+.27*wave+.16*fine)
    layer+=shade(deep*water,(20,90,111))+shade(foam,(141,216,239))
    layer+=shade(foam**3,(210,223,243))
    rng=RNG(279+seed+foreground)
    mask=np.zeros((h,w),np.uint8)
    n=1450 if not foreground else 450
    u=rng.random((n,6))
    origin=(u[:,0]*.77+.08)
    age=(t*2.3+u[:,1])%1
    j=origin+age*(.03+u[:,2]*.088)
    inn=top+.45*(1-np.exp(-((origin-center)/.232)**2))+.033*np.sin(9*origin+7.3*t)
    py=inn-(u[:,3]**2+.13)*age+1.38*age**2-.06+u[:,2]*.12
    for a,b,c in zip(j if seed==1 else 1-j,py,u):
        if -0.01<b<1.012:
            p=(int(a*w),int(b*h))
            cv.circle(mask,p,round(h*.002*c[5]**2),int(c[4]*233),-1,cv.LINE_AA)
    layer+=shade(fs(mask.astype('f'),.00104*h),(.7,.93,1.05))
def blazes(layer,t,seed,heat=1):
    h,w=layer.shape[:2]
    x,y=grid(w,h)
    hot=clouds(2,w,h,.044*t,.224*t,1.22)
    smoke=clouds(5,w,h,-.019*t,.122*t,1.35)
    firetongue=clip((y-.64)*2+.28*hot+.17*smoke)
    layer+=shade(firetongue**2,(161,38,9))*heat
    layer+=shade(firetongue**4,(83,78,8))*heat
    layer+=dust(w,h,t,seed,(255,99,34),3.9,.41,2.9)
def hot_stamp(figure,c,it=1,sharp=1):
    src=figure.astype('f');h=src.shape[0]
    v=fs(src,h*.006)*.74+fs(src,h*.03)*.89
    return shade(src,rgb(c)*it)*sharp+shade(v,rgb(c)*it)
def owl(bg,t,center):
    h,w=bg.shape[:2]
    x,y=center
    k=smooth(.09,.32,t)*(1-smooth(.77,1.07,t))
    if k<.001:return
    # Symmetric raptor profile drawn as pinions, tail and head, on a separate plane behind the shield.
    unit=h*(.160+.061*t)
    mark=np.zeros((h,w),np.uint8)
    x=x+.034*t;y-=.062*t
    for side in [-1,1]:
        tilt=.23*math.sin(7.4*t+1.36)
        pts=[(0,-.082),(.18,-.21),(.42,-.31),(.67,-.43),(1.01,-.69),(.9,-.45),(1.07,-.55),(.89,-.34),(1.035,-.4),(.83,-.21),(.97,-.24),(.78,-.11),(.87,-.12),(.66,.02),(.75,.01),(.52,.08),(.59,.1),(.31,.15),(.32,.22),(.17,.21),(.12,.27),(.226,.52),(0,.47)]
        wing=np.array([(w*x+side*a*unit,h*y+unit*(b+a*tilt))for a,b in pts],np.int32)
        cv.fillPoly(mark,[wing],235,lineType=cv.LINE_AA)
    cv.ellipse(mark,point(bg,(x,y-.009)),(round(unit*.174),round(unit*.224)),0,0,360,249,-1,cv.LINE_AA)
    for i in [-1,1]:
        xx=x+i*.08*unit/w
        cv.circle(mark,point(bg,(xx,y-.014)),int(.026*unit),18,-1,cv.LINE_AA)
    glow(bg,x,y,.18,(192,130,51),1,.81*k)
    bg*=1-(fs(mark.astype('f'),h*.0019)*(k/262))[:,:,None]
def falcon(bg,t,center=.703):
    h,w=bg.shape[:2]
    eye=np.zeros((h,w),np.uint8)
    x=center-.029*t;y=.301+.023*t;sz=h*(.234+.023*t)*(.80 if center<.6 else 1)
    def stroke(pts,thickness):
        nodes=np.array([(x*w+sz*a,h*y+sz*b)for a,b in pts],np.int32)
        cv.polylines(eye,[nodes],False,198,max(1,int(thickness*sz)),cv.LINE_AA)
    z=np.linspace(-.94,.96,150)
    stroke(zip(z,-.2*np.sin((z+1)*1.825)-.15*z),.037)
    stroke(zip(z,-.27*np.sin((z+1)*1.76)-.17*z-.127),.018)
    stroke(zip(z,.22*np.sin((z+1)*1.68)-.15*z),.023)
    stroke([(-.22,.224),(-.20,.667),(-.097,.388),(-.118,.219)],.027)
    z=np.linspace(0,7,130)
    stroke([(.095,.2),(.185,.395)]+[(.42-(.257-.03*u)*np.cos(u),.44+(.218-.03*u)*np.sin(u))for u in z],.026)
    pos=point(bg,(x-.036*sz/w,y+.02*sz/h))
    cv.circle(eye,pos,max(2,int(sz*.204)),218,-1,cv.LINE_AA)
    cv.circle(eye,pos,max(2,int(sz*.102)),14,-1,cv.LINE_AA)
    k=smooth(.064,.35,t)*(.63+.38*bell(t))
    bg+=hot_stamp(eye,(1,.701,.34),k)
    glow(bg,x,y,.023,(149,99,31),1,k)
def arrows(layer,t,front=False):
    rng=RNG(602+front)
    h,w=layer.shape[:2];ink=np.zeros((h,w),np.uint8)
    for i in range(8 if front else 44):
        movement=rng.uniform(.22,.64)
        speed=rng.uniform(2.2,3.5)
        tilt=rng.uniform(.26,.44)
        nx=float((t-movement)*speed)
        cy=rng.uniform(-.35,.8)+nx*tilt
        x=.99-nx
        scale=rng.uniform(.067,.139)*h*(1.85 if front else 1)
        # Avoid moving the volley when one arrow reaches eye height.
        if front and .18<cy<.58:continue
        dx,dy=np.cos(tilt),np.sin(tilt)
        def pt(a,b):return int(w*x+scale*(a*dx+b*dy)),int(h*cy+scale*(-a*dy+b*dx))
        cv.line(ink,pt(0,0),pt(1,0),155,max(1,int(scale*.013)),cv.LINE_AA)
        for sign in (1,-1):
            for pts in [[(0,0),(.154,.045*sign),(.115,0)],[(.79,0),(.94,.044*sign),(1.05,.044*sign),(1,0)]]:
                cv.fillPoly(ink,[np.array([pt(a,b)for a,b in pts])],211,lineType=cv.LINE_AA)
    edges=fs(ink.astype('f'),h*(.002 if front else .0008))
    layer+=shade(edges,(1,.65,.27))+shade(fs(edges,.009*h),(.62,.43,.2))
def sand(bg,fg,t,mask,pts,center=.665):
    h,w=bg.shape[:2];hx,hy=pts['Head']
    # Actual animated jackal outline, projected as a shadow onto the dust behind him.
    f=1.66
    transform=np.float32([[f,0,w*(center-f*hx)],[0,f,h*(.391-f*hy)]])
    shadow=cv.warpAffine(mask,transform,(w,h))
    glow(bg,center+.021,.394,.236,(136,86,50),1,.89)
    bg*=1-.89*fs(shadow,h*.009)[:,:,None]
    inv=np.zeros((h,w),np.uint8)
    rng=RNG(4872)
    for _ in range(4):
        z=rng.random((970,5))
        a=z[:,0]*2*np.pi+5.1*t
        r=.53-.274*z[:,1]+.034*np.sin(3*a);x=.38+np.cos(a)*r*h/w
        y=.883-.88*((t*.66+z[:,2]*.17+.244*_)%1)+np.sin(a)*.17
        for ix,iy,p in zip(x,y,z):
            if 0<ix<1 and 0<iy<1:
                cv.circle(inv,(int(w*ix),int(h*iy)),max(1,int(p[4]**3*.0041*h)),int(96+p[3]*156),-1,cv.LINE_AA)
    b=fs(inv.astype('f'),h*.00097)
    bg*=1-.87*(b/255)[:,:,None]
    fg+=shade(b,(.13,.087,.042))*smooth(.5,1,grid(w,h)[1])[:,:,None]
def green(bg,t):
    h,w=bg.shape[:2]
    rng=RNG(910)
    marks=np.zeros((h,w),np.uint8)
    for x in [.17,.31,.69,.75]:
        filament(marks,rng,(x,1.03),(x+rng.uniform(-.24,.25),rng.uniform(.27,.61)),max(1,h/410),.17,7,True)
    bg+=hot_stamp(marks,(1,.62,.29),smooth(.12,.42,t)*.851)
    # Tendrils grow out of the split rather than appearing as completed branches.
    for i,root in enumerate([.25,.93,.181,.83,.12,.425,.042]):
        dx=rng.uniform(-.098,.11)
        k=min(1,max(.004,t*1.61-.07-i*.022));z=np.linspace(0,k,100)
        x=root+dx*z+.042*np.sin(6*z+i*8)+.016*np.sin(13*z+i)
        y=1.06-z*rng.uniform(.47,.93)
        pts=np.stack([x*w,y*h],axis=-1).astype(np.int32)
        cv.polylines(bg,[pts],False,(15.,45.,22.),int(2+h*.0045))
        cv.polylines(bg,[pts],False,(69.,140.,58.),int(1+h*.0017))
        for j in range(13):
            b=.065*(j+1)
            # Consume all draws before clipping and anchor leaves to
            # the analytic curve, so new growth never shifts existing vines.
            side=1 if (j+i)%2==0 else -1;alpha=-np.pi*.46+side*rng.uniform(.55,1.42)
            if k<=b:continue
            age=min(1,(k-b)/.062)
            base=((root+dx*b+.042*np.sin(6*b+i*8)+.016*np.sin(13*b+i))*w,(1.06-b*(1.06-y[-1])/k)*h)
            unit=h*age*.056*(.83+.4*np.sin(j*2.7))
            def xy(p,q):return (int(base[0]+unit*(p*np.cos(alpha)-q*np.sin(alpha))),int(base[1]+unit*(p*np.sin(alpha)+q*np.cos(alpha))))
            for a,c in [(1,(47,94,38)),(-1,(83,135,54))]:
                cv.fillPoly(bg,[np.array([xy(0,0),xy(.32,.17*a),xy(.6,.19*a),xy(1,0)])],c)
def mountains(bg,t):
    h,w=bg.shape[:2]
    # Use the game's mountain relief as a distant plane. The foreground is the actual Andean level.
    plate=range_plate(w,h)
    mm=cv.warpAffine(plate,np.float32([[1.11,0,-w*(.05+.015*t)],[0,1.11,-.062*h]]),(w,h),borderMode=cv.BORDER_REFLECT_101)
    fog=smooth(.13,.61,grid(w,h)[1])*smooth(1,.82,grid(w,h)[1])
    bg+=(mm-bg)*(.78*fog[:,:,None])
@lru_cache(3)
def range_plate(w,h):
    a=cv.VideoCapture(str(P/'locomotion/films/intro.mp4'))
    a.set(cv.CAP_PROP_POS_FRAMES,987);ok,v=a.read();a.release()
    if not ok:raise RuntimeError('Missing Inca environment shot')
    # Top left realm and bottom subtitle lie outside this camera aperture.
    v=v[48:900,402:1918,::-1].astype('f')
    v=scale(v,w,h)
    v=.46*v+shade(cv.cvtColor(v,cv.COLOR_RGB2GRAY),(.79,.43,.14))
    return v
def moon(bg,t):
    h,w=bg.shape[:2];x,y=grid(w,h)
    cx=.478+.032*t;cy=.387-.037*t;r=.249+.047*t
    d=np.sqrt(((x-cx)*w/h)**2+(y-cy)**2)/r
    v=clouds(4,w,h,.057*t,.01*t,1.45)
    maria=clouds(1,w,h,.057*t,.01*t,1.69)
    relief=clip(.806+v*.101+np.minimum(maria*.16,0)+.061*(x-.21))
    halo=np.exp(-np.abs(d-1)*3.62)
    k=smooth(.01,.31,t)
    bg+=shade(halo,(49,72,83))*k
    disk=shade(relief,(211,232,252))+shade(halo,(39,40,41))
    phase=(1-smooth(.995,1.006,d))*k
    bg+=(disk-bg)*phase[:,:,None]
def wind(layer,t):
    h,w=layer.shape[:2]
    ink=np.zeros((h,w),np.uint8);rng=RNG(413)
    z=np.linspace(0,1,80)
    for i in range(105):
        u=rng.uniform(-1,1)+t*rng.uniform(.81,1.4);q=rng.uniform(.04,.99)
        x=u+z*rng.uniform(.06,.34)
        y=q+.13*np.sin(6*x+4*t)+.04*np.sin(4*x+4*t)
        path=np.stack([x*w,y*h],axis=1).astype('i')
        cv.polylines(ink,[path],False,int(rng.uniform(24,137)),1,cv.LINE_AA)
    layer+=hot_stamp(ink,(.46,.66,.83),.72)
def eyes(fg,t,pts):
    h,w=fg.shape[:2]
    # Eye inlays track the head socket in the animated mask. The far eye is occluded initially.
    hx,hy=pts['Head']
    k=[0,.221,.596,.827,1]
    for xx,yy,f in [([-.064,-.0588,-.052,-.048,-.046],[-.001,-.014,-.013,-.009,-.005],smooth(.17,.43,t)),
                    ([-.03,-.023,.009,.029,.039],[-.018,-.019,-.014,-.014,-.009],1)]:
        x=hx+np.interp(t,k,xx);y=hy+np.interp(t,k,yy)
        a=float((.27+.81*smooth(.08,.47,t))*(.73+.27*bell(t))*f)
        if a<.03:continue
        glow(fg,x,y,.028,(218,45,2),1.86,a)
        glow(fg,x,y,.014,(254,119,7),2.1,a)
        glow(fg,x,y,.0045,(255,210,118),1.49,a)
        glow(fg,x,y,.074,(138,65,7),23,a*.77)
def dawn(bg,t,s):
    h,w=bg.shape[:2]
    x,y=grid(w,h)
    cx,cy=(.583,.367) if s=='Amaterasu' else (.405,.394)
    a=np.arctan2(y-cy,(x-cx)*w/h)
    r=((x-cx)*w/h)**2+(y-cy)**2
    sectors=clip(.46+.96*np.cos(a*28+t*.56))**2.4
    k=bell(t,width=.29)+.26
    bg+=shade((sectors*.41+.2)*np.exp(-r*3.8)*k,(208,132 if s=='Inti' else 88,40))
    bg+=sun(w,h,cx,cy,.162+.066*t,t,activity=k*.8,theta=-.57-.95*t,occult=.15,glint=k*.96,hue=(1,.64,.28))*.83

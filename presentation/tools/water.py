"""Curling wave, refracted highlights and depth-sorted spray."""
from sky import *
def breaker(bg,t,seed):
    h,w=bg.shape[:2];x,y=grid(w,h)
    growth=smooth(-.06,.611,t)
    height=.065+.768*growth-.213*smooth(.67,1,t)
    # Perspective tidal wall. As the crest moves towards the viewer the underside rolls down.
    wind=t*.123
    f=clouds(1,w,h,.06*t,.024*t,1.4)
    small=clouds(2,w,h,-.081*t,.08*t,1.83)
    grit=clouds(4,w,h,.02*t,.083*t,1.01)
    air=field(0).astype('f')/255
    un=(x-.5)*1.78
    peak=.42-.39*smooth(.2,1.07,t)
    lip=(1.017-height)+.115*(un-.39)**2+.058*np.sin(6*un+t)
    lip=lip+.019*f+.0125*small+.006*grit
    delta=un-peak
    # The charging face follows the high-curvature side of a rotating barrel.
    alpha=(y-lip)/height
    r=np.sqrt(((un-peak+.175)*1.22)**2+((alpha-.525)*.84)**2)
    q=np.arctan2(alpha-.515,un-peak+.175)
    ripple=.024*f+.014*small+.003*grit
    outer=alpha-.014*small
    tube=r-.375+.016*f
    above=smooth(-.061,.02,outer)
    edge=smooth(-.05,.023,delta+ripple+.071+smooth(.64,.84,alpha)*1.48)
    # At the lip the foam is thrown outward into a falling curtain.
    end=.27+.30*smooth(.31,.81,t)
    lipline=delta+.09+.047*f+.04*small
    fall=clip(1.0-(alpha-.02)/(end+.065*small+.10))
    nose=smooth(-.086,.06,lipline)*smooth(-.088,.023,fall-.16)
    skin=above*np.maximum(smooth(-.02,.082,tube)*edge,nose)
    ray=16.1*r+.045*small+.072*f
    a=remap(air,(ray*.113+q*.111)*1508,(q*.286-wind*2+ray*.026)*999)
    b=remap(air,(np.broadcast_to(un,(h,w))*3050+1344+355*alpha**2+3*f),(y+alpha+wind)*289+21*grit)
    cut=clip(.5+(a-.5)*2.6)
    shallow=clip(.38+.39*np.cos(1.05+4*alpha)+.44*(.62-tube)+.4*cut+.3*(b-.5))
    edgeblue=(.12+.67*shallow+.07*grit)
    caustic=clip(.38+2.71*(b-.45)+.16*np.sin(28*r)+.06*f)
    face=shade(edgeblue,(4,39,62))+shade(edgeblue**2*(.67+.4*caustic),(11,115,123))
    face+=shade(clip(.61-alpha)*clip(b*2-.45),(38,73,77))
    face+=shade(clip(.51+grit*.26-f*.17)*np.exp(-np.maximum(tube,0)*7)*.69,(14,72,101))
    crest=np.exp(-np.maximum(0,abs(outer))*9.41)*(.6+.58*small+.31*grit+.53*caustic)
    curl=clip(.14-tube)*4.1*clip(1.13-np.abs(q+.72)*.75)*(.5+.52*caustic)
    foam=clip(crest+.65*curl+.08*caustic+clip(.21-abs(lipline))*3.3*fall)
    bubble=clip(.26+.39*grit-.18*small+.24*f+.27*caustic)
    face+=shade(foam*(.5+.55*bubble),(180,185,191))
    face+=shade(np.exp(-abs(tube)*48)*(.25+.2*f+.3*grit),(94,130,143))
    behind=clip(.82*alpha-.014*small+.23*ripple)*smooth(-.32,.21,tube)
    bg+=(face-bg)*skin[:,:,None]
    foam2=clip(.88+small*.3+grit*.22)*np.exp(-abs(outer)*6.2)*smooth(-.45,.17,delta)
    bg+=shade(foam2,(55,77,96))+shade(behind*.29,(4,13,20))
    # The splash follows a ballistic arc. A fixed particle field makes births continuous.
    rng=np.random.default_rng(seed)
    n=4200;u=rng.random((n,7));age=(u[:,3]+t*2.4)%1.
    h0=1.017-height
    orig=peak-.135+u[:,0]*.852
    alt=h0+.115*(orig-.39)**2+.058*np.sin(6*orig+t)
    px=.5+(orig-(.09+u[:,1]*.30)*age)/1.78
    py=alt-.044*u[:,2]-age*(.14+.53*u[:,4]**2)+.915*age**2
    mask=np.zeros((h,w),np.uint8)
    for xx,yy,p,a0 in zip(px,py,u,age):
        if -.01<=yy<=1.01 and -.01<=xx<=1.01:
            cv.circle(mask,(int(xx*w),int(yy*h)),int(p[5]**4*h*.002),int((166+85*p[6])*(1-a0)), -1,cv.LINE_AA)
    mask=mask.astype('f')
    bg+=shade((fs(mask,.00073*h)+.54*fs(mask,.004*h)),(.72,1.0,1.1))

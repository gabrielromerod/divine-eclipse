"""Original 80-second orchestral loop and short game cues. No recordings or samples."""
from pathlib import Path
import numpy as np
import soundfile as sf

output=Path(__file__).resolve().parents[1]/'Divine Eclipse/Assets/Resources/Journey/Audio'
output.mkdir(exist_ok=True,parents=True)
rate=32000
beat=.625
rng=np.random.default_rng(48411)
pi=np.pi

def sound(seconds):
    return np.zeros((round(rate*seconds),2))

def put(dst,at,a,pan=0.):
    start=round(rate*at)
    wide=np.array([np.sqrt(.5-pan/2),np.sqrt(.5+pan/2)])
    data=a[:,None]*wide
    length=min(len(dst)-start,len(data))
    dst[start:start+length]+=data[:length]
    if len(data)>length: dst[:len(data)-length]+=data[length:]

def noise(t,cutoff):
    indices=np.arange(round(t[-1]*cutoff)+3)
    return np.interp(t*cutoff,indices,rng.standard_normal(len(indices)))

def tone(dst,at,note,seconds,level,voice,pan=0):
    t=np.arange(round(rate*seconds))/rate
    f=440*2**((note-69)/12)
    r=seconds-t
    if voice=='bell':
        # Inharmonic modes on a thin hammered bowl.
        s=sum(np.sin(2*pi*t*f*h)*v*np.exp(-t*(1+h*.65))
              for h,v in [(1,1),(2.006,.43),(2.79,.12),(4.2,.2),(6.32,.048)])
        a=.004
    elif voice=='harp':
        s=sum(np.sin(2*pi*t*f*h)*np.exp(-t*(3+h*2.3))/h for h in range(1,9))
        s+=.025*noise(t,3150)*np.exp(-70*t)
        a=.002
    elif voice=='reed':
        phi=2*pi*f*t-.42*np.exp(-7*t)+.13*np.sin(t*31)
        s=np.sin(phi)+.23*np.sin(2*phi)+.08*np.sin(3*phi)+.026*noise(t,2650)
        s*=np.minimum(r/.23,1)*(.83+.16*np.sin(t*6))
        a=.115
    elif voice=='horn':
        phi=2*pi*f*t+.08*np.sin(30*t+rng.uniform(0,pi))
        s=sum(np.sin(phi*h)*c for h,c in enumerate([0,1,.65,.54,.3,.17,.05,.04]))
        s*=np.minimum(r/.37,1)*(.8-.17*np.cos(t*pi*2/seconds))
        a=.215
    elif voice=='bow':
        s=0
        for c in (-.0035,.001,.004):
            phi=2*pi*f*t*(1+c)+.15*np.sin(t*28+rng.uniform(0,pi))
            s+=sum(np.sin(phi*h)/(h**1.46) for h in range(1,8))
        s*=.43*(.8+.16*noise(t,2))*np.minimum(r/.66,1)
        a=.65
    else:raise ValueError(voice)
    put(dst,at,s*np.minimum(t/a,1)*np.minimum(r/.08,1)*level,pan)

def drum(dst,at,f,level):
    t=np.arange(round(rate*1.8))/rate
    s=sum(np.sin(2*pi*(t*f*h-.68*np.exp(-44*t)))*v*np.exp(-(2.9+h)*t)
          for h,v in [(1,1),(1.42,.42),(2.28,.31),(3.41,.11)])
    s+=.34*noise(t,1950)*np.exp(-38*t)
    put(dst,at,s*np.minimum(t/.003,1)*level)

def wind(dst,at,seconds,level):
    t=np.arange(round(rate*seconds))/rate
    for direction in (-.8,.8):
        s=noise(t,1940)+noise(t,540)*2+noise(t,7500)*.33
        put(dst,at,s*level*np.sin(t*pi/seconds)**2,direction)

def publish(name,a,level=.82,echo=True,loop=False):
    if echo:
        dry=a.copy()
        for i in range(29):
            n=round(rate*(.048+i*.065+rng.random()*.042))
            if n>=len(a):break
            reply=dry[:,::-1] if i%2 else dry
            if loop:a+=np.roll(reply,n,axis=0)*.16*np.exp(-i/9)
            else:a[n:]+=reply[:-n]*.16*np.exp(-i/8)
    if not loop:
        a[-800:]*=np.linspace(1.,0,800)[:,None]
    a=np.tanh(1.65*a/np.max(abs(a)))*level
    sf.write(output/(name+'.wav'),a,rate,subtype='PCM_16')

def score():
    track=sound(80)
    # Each ten-second phrase takes one of four harmonic colors. A rising
    # fifth shared by the motifs returns with the complete ensemble.
    chords=[(38,45,53,57,64),(34,41,50,57,62),(36,43,52,55,62),(33,40,52,55,61),
            (31,38,46,53,57),(34,41,50,53,60),(38,45,53,57,62),(36,43,50,55,64)]
    root_order=[0,1,2,0,4,1,7,3,0,2,4,1,6,7,1,3,0,1,2,4,1,6,2,3,6,4,1,2,4,1,3,0]
    themes=[
       [(0,69,2.5),(3,76,1),(4,77,3),(9,74,2),(11,72,1),(12,69,3.5)],
       [(1,64,1.5),(3,67,1),(4,74,2),(7,72,1),(8,69,3),(11,65,1),(12,62,3)],
       [(0,62,3),(4,69,1),(6,70,1.5),(8,72,2.5),(11,74,.9),(12,73,3)],
       [(0,69,2),(2,74,1.5),(4,76,1.4),(6,74,1),(8,72,2),(10,69,1.5),(12,64,2.9)],
       [(0,74,1.6),(2,77,1.5),(4,81,2.5),(7,77,.8),(8,76,2),(10,72,2),(12,67,3)],
       [(0,65,2.7),(3,69,.9),(4,74,2.8),(7,72,1),(8,67,2),(11,64,.9),(12,61,3)],
       [(0,62,2),(2,69,1.5),(4,70,3),(8,74,2),(10,77,1.5),(12,79,3)],
       [(0,74,1.7),(2,77,2),(4,81,3),(8,76,2),(10,73,2),(12,74,3.2)]]
    for i,idx in enumerate(root_order):
        c=chords[idx]
        start=i*4*beat
        group=i//4
        pressure=[.34,.41,.47,.45,.55,.69,.93,1][group]
        for k,n in enumerate(c):
            tone(track,start,n,3.35,(.18 if k==0 else .09)*(.8+pressure*.37),'bow',[-.1,.36,-.44,.51,-.6][k])
        if group>=5:
            tone(track,start,c[0]+12,2.4,.15*pressure,'horn',-.28)
            tone(track,start,c[1]+12,2.3,.115*pressure,'horn',.28)
        for k,j in enumerate((1,2,3,4,3,2,3,2)):
            if i==31 or (group<3 and k%2==1):continue
            tone(track,start+beat*k/2,c[j]+12,.96,.115+.04*pressure,'harp',.5 if k%2 else -.37)
        if group!=0 or i==0:drum(track,start,64,.66*pressure)
        if i%4==0:tone(track,start,c[3]+12,3.2,.19,'bell',-.35)
        if group>=2 and i!=31:drum(track,start+beat*2.5,99,.24*pressure)
        if group>=5 and i!=31:
            drum(track,start+beat*1.5,132,.19*pressure)
            drum(track,start+beat*3,72,.36*pressure)
            if i%4==3:drum(track,start+beat*3.5,116,.24)
    for i,phrase in enumerate(themes):
        wind(track,10*i+8.25,2.8,.028 if i<5 else .055)
        for tap,n,d in phrase:
            t=i*10+tap*beat
            tone(track,t,n,beat*d,.19 if i in (0,4,6) else .14,'reed',.15)
            if i in (1,5,6,7):tone(track,t,n-12,beat*d,.15,'horn',-.24)
    publish('Score',track,loop=True)

def cues():
    for name,ns in [('Touch',(74,81)),('Chime',(76,81,86)),('Rise',(62,69,74,77))]:
        clip=sound(.46 if name=='Touch' else 2.45)
        for k,n in enumerate(ns):tone(clip,k*(.035 if name=='Touch' else .12),n,
            .35 if name=='Touch' else 1.8,.32,'harp' if name=='Touch' else 'bell')
        publish(name,clip,.42)
    clip=sound(2.35)
    wind(clip,0,.56,.22);drum(clip,.24,107,.6)
    tone(clip,.22,74,1.8,.18,'bell')
    publish('Cast',clip,.54)
    clip=sound(2.2)
    drum(clip,0,81,.81);drum(clip,.11,51,.52)
    publish('Impact',clip,.52)

if __name__=='__main__':
    cues();score()

"""Master the film from original WAVs. Only ffmpeg, numpy and scipy are used for audio DSP."""
from pathlib import Path
import math, json, re, subprocess, sys, textwrap
import numpy as np
import soundfile as sf
from scipy import signal, ndimage
from google_audio import LINES, SCRIPT, P
from readthrough import select
R=48000; length=165; N=R*length
SOURCE=P/'video/session'
D=P/'.work'/'mix'
D.mkdir(parents=True,exist_ok=True)
TAKES=SCRIPT.split('**Take list**')[1].split(chr(96))[1].split()
assert len(TAKES)==len(LINES)==37
VOLUME={'Zeus':-1.55,'Poseidon':-1.1,'Ares':-.65,'Athena':-.25,'Ra':-1.1,'Horus':-.4,'Neith':0,
 'Anubis':-.8,'Inti':-.7,'Viracocha':-1.0,'Pachamama':-.2,'Supay':-1.4,'Susanoo':-.4,
 'Amaterasu':.10,'Tsukuyomi':-.5,'Raijin':-1.5,'Narrator':-.26}
def db(db):return 10**(db/20)
def frames(s):return round(R*s)
def time(s):return np.arange(frames(s),dtype=np.float32)/R
def fade(x,head,tail):
    h=min(len(x),frames(head));t=min(len(x),frames(tail))
    shape=lambda n:(n,)*(1)+(1,)*(x.ndim-1)
    if h:x[:h]*=np.sin(np.linspace(0,np.pi/2,h)).reshape(shape(h))**2
    if t:x[-t:]*=np.sin(np.linspace(np.pi/2,0,t)).reshape(shape(t))**2
    return x
def biq(x,kind,f,n=2):return signal.sosfilt(signal.butter(n,f,btype=kind,fs=R,output='sos'),x,axis=0).astype('f')
def norm(x,dbv=-20):return x*(db(dbv)/(np.mean(x*x)+1e-15)**.5)
def balance(x,pan):
    if x.ndim==2:return x
    return x[:,None]*np.array([[np.sqrt(1-pan),np.sqrt(1+pan)]],dtype='f')
def add(bus,x,t,level=0,pan=0):
    i=frames(t);off=max(0,-i);i=max(0,i);n=min(len(x)-off,len(bus)-i)
    if n>0:bus[i:i+n]+=balance(x[off:off+n],pan)*db(level)
def bus():return np.zeros((N,2),dtype='f')
def master(curve,points):
    p=np.array(points)
    return np.interp(curve,p[:,0],p[:,1]).astype('f')
def stamp(t,sep=','):
    ms=round(t*1000)
    return f'00:{ms//60000:02}:{ms//1000%60:02}{sep}{ms%1000:03}'
def span(t0,t1,words):return [round(t0,3),round(t1,3),words]
def subtitles(cues):
    rows=[];vtt=[];compact=[]
    for a,b,idx,name,line in cues:
        if idx in ('31','32'):
            left,right=line.split('. ',1)
            mid=round(a+(2.47 if idx=='31' else 2.99),3)
            rows.extend([span(a,mid,left+'.'),span(mid,b,right)])
        else:rows.append(span(a,b,line))
    srt=[];vtt=['WEBVTT\n']
    noises={4.41:(5.07,'[Thunder]'),14.72:(15.47,'[Lightning]'),99.82:(100.43,'[Drums]'),154.03:(155.43,'[Steel rings out]'),155.9:(158.05,'[Choir rises]')}
    nonverbal=[(a,b,c) for a,(b,c) in noises.items() if all(a>=d or b<=c0 for c0,d,_ in rows)]
    for j,(a,b,t) in enumerate(sorted(rows+nonverbal,key=lambda f:f[0]),1):
        wrapped=t
        if len(t)>41:
            parts=t.split()
            options=[(' '.join(parts[:i]),' '.join(parts[i:])) for i in range(1,len(parts))]
            best=min(options,key=lambda p:abs(len(p[0])-len(p[1]))+10*(p[0].split()[-1].lower() in ('the','a','to','and','with','in','on','their','you','at','who','how')))
            wrapped='\n'.join(best)
        wrapped={
            'Hold an altar alone. Every fifteen seconds counts.':'Hold an altar alone.\nEvery fifteen seconds counts.',
            'Four tickets at two test USDC each fund the pot.':'Four tickets at two test USDC each\nfund the pot.',
            'Fall in combat, and you keep what you secured.':'Fall in combat,\nand you keep what you secured.',
        }.get(t,wrapped)
        srt.append(f'{j}\n{stamp(a)} --> {stamp(b)}\n{wrapped}\n')
        vtt.append(f'{stamp(a,".")} --> {stamp(b,".")}\n{wrapped}\n')
    (P/'video/the-pact.srt').write_text('\n'.join(srt))
    (P/'site/media/the-pact.vtt').write_text('\n'.join(vtt))
    (D/'captions.json').write_text(json.dumps(rows,indent=2))
    (D/'voices.json').write_text(json.dumps(cues,indent=2))
def room(god,side):
    rr=np.random.default_rng(88+11*god+side)
    t=time(2.45 if god else .72)
    noise=rr.normal(0,1,size=t.shape).astype('f')
    decay=np.exp(-t*(3.2 if god else 10.5))
    noise*=decay*np.clip((t-(.052 if god else .024))/.025,0,1)
    ir=biq(noise,'bandpass',(160,5400),2)
    ir/=np.sqrt(np.sum(ir*ir))
    for step in range(6):
        sample=int(R*(rr.uniform(.019,.062)+.008*step)*(1 if god else .6))
        ir[sample]+=rr.uniform(.10,.19)
    return ir
def accelerate(x,sr,semi,ratio):
    # Short time edits preserve formants as far as possible and keep the relative pitch shifts small.
    native=round(sr*2**(semi/12))
    tempo=ratio/(native/sr)
    filters=f'asetrate={native},aresample={R}:filter_size=64'
    if abs(tempo-1)>.007:filters+=f',atempo={tempo:.7f}'
    result=subprocess.run(['ffmpeg','-v','error','-f','f32le','-ac','1','-ar',str(sr),'-i','-',
        '-af',filters,'-ac','1','-ar',str(R),'-f','f32le','-'],input=np.asarray(x,dtype='<f4').tobytes(),stdout=subprocess.PIPE,check=True)
    return np.frombuffer(result.stdout,dtype='<f4').copy()
def speechtrack():
    dry=bus();veil=bus();invoices=[];ir={(g,i):room(g,i) for g in (True,False) for i in (0,1)}
    for j,(cue,meta) in enumerate(zip(TAKES,LINES)):
        idx,t0,t1,name,words,style=meta
        assert cue[:2]==idx
        a,b=float(t0),float(t1)
        x,sr=sf.read(SOURCE/(cue+'.wav'),dtype='float32');assert sr==24000 and x.ndim==1
        # Cut room clicks outside the spoken syllables, and close only the intentional long gaps.
        if cue=='13e':x=x[int(sr*.082):int(sr*2.15)]
        if cue=='02b':x=np.r_[x[int(.125*sr):int(1.24*sr)],x[int(1.70*sr):]]
        if cue=='18b':x=np.r_[x[:int(1.485*sr)],x[int(1.945*sr):]]
        if cue=='15b':x=np.r_[x[:int(1.128*sr)],x[int(1.45*sr):]]
        if cue=='22e':x=x[int(.195*sr):]
        if cue=='32g':x=np.r_[x[:int(3.210*sr)],x[int(3.645*sr):]]
        if cue=='36d':x=x[int(.305*sr):]
        x=select(x,sr)
        god=name!='Narrator';pitch=VOLUME[name]
        planned={1:1,5:1,7:.928,9:1.012,12:.96,14:1.10,20:1,27:.94,28:.94,30:.93,31:.932,32:.99,35:.92,36:.949,37:.964}
        rate=max(planned.get(j+1,.982),len(x)/sr/(b-a-.026))
        x=accelerate(x,sr,pitch,rate)
        if len(x)>frames(b-a)+850:raise ValueError((cue,len(x)/R,rate))
        x=biq(x,'highpass',66 if god else 80)
        x+=.15*biq(x,'bandpass',[1250,3400],1)
        # Mild de-essing based on the energy of consonants.
        high=biq(x,'highpass',5200)
        bright=np.sqrt(np.maximum(0,ndimage.uniform_filter1d(high*high,frames(.016))))
        x-=high*np.clip((bright-.03)*7,0,.36)
        x=norm(x,-19)
        if name in ['Anubis','Supay','Ares','Raijin']:
            x=.68*x+.32*np.tanh(x*3)/2.25
        rms=np.sqrt(np.maximum(0,ndimage.uniform_filter1d(x*x,frames(.065))))
        x*=np.power(np.maximum(1,rms/.118),-.46)
        x=norm(fade(x,.009,.028),-17.95 if god else -18.35)
        x=np.tanh(1.04*x)
        gain={1:-.4,3:.3,4:.5,13:.6,16:.65,19:1.0,25:.1,32:.6,35:-1,36:-.7,37:1.05}.get(j+1,0)
        add(dry,x,a,gain)
        reflections=np.column_stack([signal.fftconvolve(x,ir[(god,i)]) for i in (0,1)])
        add(veil,reflections,a,-17.8 if god else -26.6)
        if god and name not in ('Athena','Amaterasu'):
            add(veil,biq(x,'lowpass',1850),a+.22,-24,-.34)
        if name in ('Supay','Anubis','Viracocha','Zeus','Raijin','Poseidon'):
            double=accelerate(x,R,-6.75,1)
            add(veil,biq(double,'lowpass',990),a+.028,-17)
        visual=min(b,a+max(1.52,len(x)/R+.23,len(words)/16.45))
        invoices.append((a,round(visual,3),idx,name,words))
        print(cue,name,'%.2fs -> %.2fs (%+.2f st, %.2fx)'%(len(select(sf.read(SOURCE/(cue+'.wav'))[0],sr))/sr,len(x)/R,pitch,rate),flush=True)
    subtitles(invoices)
    sf.write(D/'dialogue.wav',dry+veil,R,subtype='FLOAT')
    contour=np.max(abs(dry),axis=1).reshape(-1,480).max(axis=1)
    hot=ndimage.maximum_filter1d(np.clip(contour/.095,0,1),38,origin=8)
    np.save(D/'duck.npy',ndimage.gaussian_filter1d(hot.astype('f'),11))

def duck():
    return np.repeat(np.load(D/'duck.npy'),480)[:,None]
def underscore():
    bed=bus()
    def score(name,start,dbv,curves,head=.2,tail=.5,cut=None):
        x,s=sf.read(SOURCE/(name+'.wav'),dtype='float32');assert s==R and x.shape[1]==2
        if cut:x=x[frames(cut[0]):frames(cut[1])]
        # Adjust overall cue gain against a long-term reference, keeping internal dynamics.
        rms=np.maximum(.001,np.mean(x*x)**.5)
        x*=db(dbv)/rms
        x*=db(master(np.arange(len(x))/R,curves))[:,None]
        add(bed,fade(x,head,tail),start)
    score('music1',.05,-20.6,[(0,2),(11,2),(14,-1),(27,1),(30,-2),(38,-.6),(49,-2),(53,1)],tail=.98)
    score('bronze',14.88,-31.3,[(0,1),(3,1),(6,-3),(9,-3),(11,0),(14,1)],head=.82,tail=1.45,cut=(.35,14.45))
    score('music2',54.62,-20.1,[(0,1),(5,.5),(13,0),(19,.2),(25,-1),(30,-5),(32,-11),(41,-11),(44,-6),(47,-.5),(51,-.5),(54,-2)],tail=1.87)
    score('thunder',84.6,-20.45,[(0,-2),(3,0),(6,1.7),(10,0),(15,-.5),(17,-2)],head=1.22,tail=1.4)
    score('music3',109.81,-20.25,[(0,1),(5,2),(6,.8),(9,-.7),(20,-1.0),(28,.75),(33,-1),(36,-4),(37,-10),(39,-17),(42,-14),(43,-4),(44,1),(46,0),(48,-1),(50,-1)],tail=1.52)
    # Leave air around consonants without flattening the low pedal.
    mask=duck()
    bed-=biq(bed,'bandpass',[750,5200],1)*(.24*mask)
    bed*=db(-4.45*mask)
    sf.write(D/'score.wav',bed,R,subtype='FLOAT')
rng=np.random.default_rng(1984)
def hiss(t,lo=48,hi=3600):
    x=rng.normal(0,1,len(t)).astype('f')
    return norm(biq(x,'bandpass',[lo,hi],3),0)
def foley():
    fx=bus()
    def pulse(a,base,lvl,pan=0,d=2.15):
        t=time(d)
        # A flexible-skin impact with a falling pitch and a noisy skin slap.
        x=np.sin(2*np.pi*(base*t+1.18*(1-np.exp(-76*t))+.84*(1-np.exp(-11*t))))*np.exp(-3.8*t)
        x+=.36*np.sin(2*np.pi*base*1.53*t)*np.exp(-5.9*t)+.18*hiss(t,64,260)*np.exp(-9*t)
        x+=.27*hiss(t,900,5700)*np.exp(-42*t)
        add(fx,fade(x,.002,.22),a,lvl,pan)
    def thunder(a,lvl,pan=0):
        t=time(4.8)
        rumble=hiss(t,33,130)*(.72+.22*np.sin(18*t)+.15*np.sin(31*t))*.51
        clap=hiss(t,85,1100)*np.exp(-3.2*t)*.59+hiss(t,2400,11000)*np.exp(-39*t)*.48
        x=fade((clap+rumble)*np.exp(-.85*t),.002,.65)
        add(fx,x,a,lvl,pan)
        add(fx,biq(x,'lowpass',680),a+.26,lvl-5,-.65*pan)
    def sweep(a,d,lo,hi,lvl,pan=0,ex=1.5):
        t=time(d);amp=abs(np.sin(np.pi*t/d))**ex
        x=hiss(t,lo,hi)*amp
        pos=np.clip(np.linspace(-pan,pan,len(t)),-1,1)
        add(fx,np.column_stack([x*(1-pos)**.5,x*(1+pos)**.5]),a,lvl)
    def steel(a,base,lvl,pan=0):
        t=time(3.5)
        x=np.zeros_like(t)
        for i,(partial,vol) in enumerate([(1,.50),(1.452,.63),(2.019,.41),(2.91,.23),(4.38,.12),(6.09,.13)]):
            x+=vol*np.exp(-(1.85+i*.63)*t)*np.sin(2*np.pi*t*base*partial)
        x+=.46*np.exp(-78*t)*hiss(t,2100,7400)
        add(fx,fade(x,.002,.5),a,lvl,pan)
    def grains(a,d,lvl,lo,hi,pan):
        t=time(d)
        carrier=hiss(t,lo,hi)
        amp=.25+np.interp(t,np.linspace(0,d,int(d*21)),rng.random(int(d*21))**1.7)
        add(fx,fade(norm(amp*carrier,lvl-3.1),d*.21,d*.39),a,0,pan)
    def drone(a,d,f,lvl):
        t=time(d)
        x=(np.sin(2*np.pi*f*t)+.41*np.sin(2*np.pi*f*2*t)+.19*np.sin(2*np.pi*f*3*t))
        x*=.79+.17*np.sin(1.7*t)+.1*hiss(t,1.5,3.5)
        add(fx,fade(x,min(d*.31,2.6),min(d*.37,3.8)),a,lvl)
    drone(0,14,36.71,-22)
    drone(8,21,55,-27)
    sweep(0,6.4,220,1350,-42,.76)
    pulse(.14,39,-16);pulse(.43,47,-23)
    pulse(2.97,40,-19);pulse(3.31,46,-26)
    thunder(4.47,-17,-.62);pulse(4.55,40,-12)
    sweep(5.2,5.8,58,730,-36,.66)
    sweep(9.3,5.4,660,5400,-40,-.75)
    steel(12.76,595,-29,-.64)
    sweep(13.33,1.96,66,660,-25,.55,2.7)
    # Power onset, a second movement, and the consequence of the strike.
    thunder(15.41,-15,-.77);pulse(15.42,37,-13)
    thunder(17.08,-17,.51)
    sweep(18.04,4.15,61,1050,-25,.7)
    grains(18.3,3.44,-34,730,9200,.61);pulse(20.54,51,-18)
    grains(21.6,3.72,-36,1700,8300,-.6)
    steel(23.84,541,-23,.67);sweep(23.29,.71,590,5850,-26,.79,3)
    pulse(25.62,38,-15);steel(27.49,725,-23,-.38)
    sweep(27.1,1.69,280,1400,-31,-.56)
    for i in [29.02,31.78,33.65,36.7]:pulse(i,56,-24)
    drone(29,9.28,55,-31)
    sweep(35.6,3.52,490,2250,-36,.55)
    pulse(37.53,40,-12);steel(39.6,619,-31,.4)
    sweep(40.88,1.25,460,6600,-31,-.81)
    steel(42.84,885,-28,-.46)
    for i in range(7):
        a=46.03+.174*i
        sweep(a,.41,1100,6300,-32,.86)
        pulse(a+.36,120,-29,-.46)
    grains(47.73,4.3,-30,940,5500,-.65)
    sweep(47.84,3.8,50,675,-29,-.7)
    drone(48,7.3,36.71,-23);pulse(51.48,42,-17)
    steel(56.41,579,-32,.62);pulse(57.25,52,-21)
    sweep(59.5,3.28,70,550,-28,-.45)
    # Mountain wind, stone and water.
    pulse(61.51,43,-15);steel(63.56,727,-28,.4)
    sweep(61.54,4.56,884,2130,-39,.72)
    for j in range(4):
        pulse(65.42+j*.22,45+j*16,-20+rng.uniform(-4,2),rng.uniform(-.6,.6))
    grains(65.39,2.57,-32,110,5100,.6)
    sweep(68.39,3.85,60,1150,-27,.85)
    grains(68.6,3.12,-37,2970,8400,-.34)
    sweep(71.22,3.84,34,440,-26,-.75)
    drone(70.87,5.1,36.71,-25);pulse(75.52,37,-16)
    steel(78.74,879,-34,-.6);steel(83.21,706,-35,.43)
    sweep(84.26,3.12,170,1100,-30,-.69)
    # Dawn, wind, moon, drums.
    pulse(86.06,41,-17);steel(87.99,811,-32,.52)
    grains(87.77,2.04,-38,1000,5000,-.58)
    sweep(89.21,3.89,180,3600,-28,.81)
    grains(89.85,2.68,-33,130,975,.66)
    sweep(92.72,4.22,1750,5290,-42,-.9)
    steel(93.49,653,-33,-.76);drone(93,7.22,55,-29)
    pulse(96.55,39,-12,.27);thunder(96.95,-20,-.73)
    pulse(98.64,48,-14,-.37);thunder(98.74,-17,.65)
    pulse(99.86,48,-13,.47);pulse(100.15,36,-15)
    for i in range(4):
        sweep(100.81+i,.68,350,4800,-35,.71,3.8)
    pulse(105.08,45,-16);drone(100,14.95,36.71,-28)
    sweep(107.4,4.8,140,950,-35,.51)
    steel(110.01,458,-31,.36)
    sweep(113.21,2.2,65,640,-28,.71,3)
    # Punch into the real login. No invented UI sounds implying a payment.
    pulse(115.01,35.4,-10);thunder(115.1,-22,-.6)
    steel(115.15,447,-26,.55);drone(115.05,6.9,36.71,-28)
    pulse(120,48,-21);pulse(125,51,-22)
    sweep(128.75,4.34,135,855,-38,.63)
    pulse(131.05,43,-20);drone(132.19,15.63,36.71,-29)
    pulse(138.18,48,-16);pulse(142.98,41,-17)
    sweep(145.19,2.34,72,620,-30,.44)
    # The breath between the two faces is the quietest part after the first shot.
    sweep(147.0,6.41,220,1050,-47,.49)
    pulse(149.76,37,-22);pulse(150.09,50,-30)
    sweep(153.34,1.04,690,7000,-28,.83,3)
    steel(154.03,698,-16,-.33);steel(154.08,365,-22,.58)
    pulse(154.02,49,-12)
    sweep(155.5,2.66,97,1400,-27,-.87)
    thunder(157.52,-16,-.4);pulse(157.75,36,-12)
    drone(153.56,11.07,36.71,-24)
    steel(160.04,587,-34,.22)
    # The rising shield rings on the cut. The sun hits the shield boss 67 frames later.
    contact=154+67/30
    sweep(contact-.255,.28,1250,6600,-37,.19,1.8)
    pulse(contact,55,-12.8,.036,1.19)
    steel(contact+.013,293.66,-19.1,.095)
    grains(contact+.035,.46,-40.6,2900,8100,-.34)
    fx=biq(fx,'highpass',27)
    fx*=db(-3.4*duck())
    sf.write(D/'effects.wav',fade(fx,.025,.88),R,subtype='FLOAT')
def final():
    mix=bus()
    for name,gain in [('score',0),('effects',0),('dialogue',0)]:
        x,s=sf.read(D/(name+'.wav'),dtype='float32');assert s==R and len(x)==N
        mix+=x*db(gain)
        print(name,'rms %.2f dBFS'%(20*np.log10(np.mean(x*x)**.5)))
    # Round only the loudest transients before the measured two-pass final limiter.
    mix=np.tanh(.95*mix)/.95
    sf.write(D/'premaster.wav',mix,R,subtype='FLOAT')
    cmd=['ffmpeg','-v','info','-y','-i',str(D/'premaster.wav')]
    def stats(report):
        return json.loads(report[report.rfind('{'):report.rfind('}')+1])
    basic='loudnorm=I=-14.0:TP=-1.85:LRA=12:print_format=json'
    one=subprocess.run(cmd+['-af',basic,'-f','null','-'],capture_output=True,text=True,check=True)
    v=stats(one.stderr)
    two=basic+':measured_I={input_i}:measured_LRA={input_lra}:measured_TP={input_tp}:measured_thresh={input_thresh}:offset={target_offset}:linear=true'.format(**v)
    rr=subprocess.run(cmd+['-af',two,'-ar',str(R),'-c:a','pcm_s24le',str(D/'master.wav')],capture_output=True,text=True,check=True)
    res=stats(rr.stderr);print(res)
    (D/'master.json').write_text(json.dumps(res,indent=2))
if __name__=='__main__':
    jobs=sys.argv[1:] or ['speech','score','fx','final']
    for j in jobs:
        print(j,flush=True)
        {'speech':speechtrack,'score':underscore,'fx':foley,'final':final}[j]()

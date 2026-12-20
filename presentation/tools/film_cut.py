"""The pact. Frame-locked edit and true 4:5 framing for the second master."""
from dataclasses import dataclass
from pathlib import Path
import math, re, subprocess
from posters import *
from inscriptions import *
fps=30
END=165*fps
BOARD=TMP/'board'
BOARD.mkdir(exist_ok=True)
SETTINGS=IMG
RUSHES=P.parent/'art/evidence/online/phone'
INTRO=P/'locomotion/films/intro.mp4'
@dataclass(frozen=True)
class Shot:
    pos:int
    key:str
    kind:str
    source:str
    info:str
    start:float
    detail:str
    @property
    def end(self):
        n=SHOTS.index(self)
        return SHOTS[n+1].pos if n+1<len(SHOTS) else END
    def __len__(self):return self.end-self.pos
SHOTS=[]
def at(t,key,kind='cinema',source='',info='',start=0,detail=''):
    SHOTS.append(Shot(round(t*fps),key,kind,source,info,start,detail))
def godblock(t,i):
    for k,name in enumerate(ROSTER[i*4:i*4+4]):at(t+3.5*k,name,'portrait')
def screen(t,key,what,source,mode,start=0,detail=''):
    at(t,key,'game',source,what+'|'+mode,start,detail)
# A single shot list governs both cuts. The 4:5 crop happens before type.
at(0,'Omen')
at(4.5,'Crossroads','story',start=5.32)
for j,n in enumerate(['Steps','River','Gates','Storm']):at(7.3+j*1.925,n,'story',start=60+j*2.5+.26667)
godblock(15,0)
screen(29,'Draft','Choose a champion','draft.mp4','Android   /   Simulated',2.4)
screen(31.1,'Roster','Choose a champion','take:draft-web.mp4','WebGL   /   Simulated',.77)
screen(35.33,'Sun','Choose a champion','draft.mp4','Android   /   Simulated',8.73)
godblock(37.5,1)
screen(51.5,'Offer','Divine Alliance','proof-terms.webp','WebGL   /   Simulated',detail='Half for each rival.')
screen(55.2,'Truce','An even split','proof-agreed.webp','WebGL   /   Simulated',detail='Both accept.')
screen(57.67,'Altar','At the same altar','proof-together.webp','WebGL   /   Simulated',detail='Each earns 0.40 test USDC.')
godblock(61.5,2)
screen(75.5,'Control','Altar of Faith','altar.mp4','WebGL   /   Guided demo',12.77)
screen(80.9,'Return','The Lost Relic','relic.mp4','WebGL   /   Guided demo',.08)
godblock(86,3)
screen(100,'Rivals','The circle closes','take:zone-web.mp4','WebGL   /   Simulated',.5,detail='One player and three bots.')
screen(105.1,'Final','The Final Eclipse','eclipse.mp4','WebGL   /   Guided demo',2.06)
screen(110.3,'Witness','A spectator watches','@../trio/Duel-Android.jpg','Android emulator   /   Simulated',detail='Inti watches Amaterasu.')
screen(112.1,'Duel','Rivals again','proof-duel.webp','WebGL   /   Simulated',detail='Amaterasu faces Athena.')
screen(115,'Link','Connect Phantom','proof-connect.webp','WebGL   /   Devnet sign-in')
screen(117,'Challenge','Sign the challenge','proof-connecting.webp','WebGL   /   Devnet sign-in')
screen(118.3,'Profile','Signed in','proof-session.webp','WebGL   /   Devnet sign-in')
screen(120,'Entry','Zeus enters','proof-w01-entry.webp','WebGL   /   Devnet W01',detail='Test USDC has no monetary value.')
screen(123.2,'FirstTick','First altar tick','proof-w01-tick.webp','WebGL   /   Devnet W01',detail='Zeus earns 0.05 test USDC.')
screen(125,'Partners','A second pact','proof-w01-agreed.webp','WebGL   /   Devnet W01',detail='Zeus and Ra agree to split the reward.')
screen(126.5,'Andes','An Andean altar','proof-w01-allies.webp','WebGL   /   Devnet W01',detail='Each earns 0.40 test USDC.')
screen(127.9,'Standings','Ra wins as a server bot','proof-w01-results.webp','WebGL   /   Devnet W01',detail='Ra, a server bot, wins 3.544997 test USDC.')
screen(131,'Journal','MagicBlock return','proof-w01-links.webp','WebGL   /   Devnet W01',detail='53 events. 14 checkpoint commits.')
screen(133.92,'Wallets','One settlement','proof-w01-settlement.webp','WebGL   /   Devnet W01',detail='Zeus receives 1.394999 test USDC.')
screen(136.35,'Account','Zeus after the ticket','proof-w01-balance.webp','Devnet   /   −0.605001 test USDC',detail='The ticket cost 2.00 test USDC.')
screen(138,'Defeat','Defeated in combat','@../trio/Finale-Web.jpg','WebGL   /   Simulated',detail='Amaterasu keeps her earnings.')
screen(140.32,'Result','Athena wins','proof-result.webp','WebGL   /   Simulated',detail='Amaterasu comes second.')
screen(143,'Leave','Leaving the fight','@m9/review.mp4','Android   /   Simulated',28.24)
at(147,'Oath','portrait')
at(150.5,'Price','portrait')
at(154,'Clash')
at(157.5,'Totality')
assert len({a.key for a in SHOTS})==len(SHOTS)
assert all(len(a)==105 if a.kind=='portrait' else len(a)>0 for a in SHOTS)
PLAN={q.key:q for q in SHOTS}
SIDE='l r r l l r l r r l r l l r l r'.split()
# The marks keep hands and eyes within the tall frame. They are camera offsets, not bone retiming.
CENTER=[.535,.307,.422,.52,.588,.454,.586,.421,.405,.577,.418,.599,.536,.431,.569,.39]
SIZES=[(1920,1080),(1080,1350)]
def both(im,cx=.5):
    h,w=im.shape[:2]
    wide=im if (w,h)==SIZES[0] else cv.resize(im,SIZES[0],interpolation=cv.INTER_AREA)
    rw=round(h*.8);x0=min(w-rw,max(0,round(w*cx-rw*.5)))
    vert=im[:,x0:x0+rw]
    if h!=1350:vert=cv.resize(vert,SIZES[1],interpolation=cv.INTER_LANCZOS4)
    return wide.copy(),vert.copy()
def media_file(shot):
    if shot.kind=='story':return INTRO
    if shot.source.startswith('take:'):return P/'video/sources'/shot.source[5:]
    return RUSHES/shot.source[1:] if shot.source.startswith('@') else SETTINGS/shot.source
def keys(shot):
    if shot.kind=='portrait':return [shot.key]
    return {'Clash':['Blade','Weight'],'Omen':['Oath']}.get(shot.key,[])
def check_plate(key,idx):
    folder=TMP/'film'/key
    obj=folder/f'{idx:03}'
    item=json.loads(obj.with_suffix('.json').read_text())
    path=obj.with_suffix('.png')
    assert item['shot']==key and item['frame']==idx and not item.get('raw',False) and item.get('samples',7)>=7
    assert path.stat().st_mtime >= (P.parent/'art/blender/source'/(item['hero']+'.blend')).stat().st_mtime, f'stale performance {obj}'
    if Image.open(path).size!=(2400,1350):raise ValueError(f'Plate resolution {key} {idx}')
def usable(shot):
    for name in keys(shot):
        for f in (range(46) if shot.key=='Omen' else range(105)):check_plate(name,f)
    if shot.source or shot.kind=='story':assert media_file(shot).stat().st_size>0
def divine(shot,f,w,h):
    n=shot.key
    frame,points=tile(n,f,w,h)
    if n in SPECIAL:
        if n=='Oath':
            # Open space at Athena's left at the end of the question.
            centre=.569
        else:centre=.497
        return both(frame,centre)
    idx=ROSTER.index(n)
    centre=CENTER[idx]
    # Follow the ankh into the frame, then track the jackal’s lowered scale.
    if n=='Ra':centre-=.068*(1-float(smooth(0,58,f)))
    if n=='Anubis':centre-=.076*float(smooth(24,58,f))
    a,b=both(frame,centre)
    if n in ('Athena','Horus','Anubis'):
        # Re-stage the three silhouette effects inside the narrower stage.
        portrait,_=tile(n,f,w,h,tall=True)
        b=both(portrait,centre)[1]
    for im in (a,b):cartouche(im,idx,n,f,SIDE[idx])
    return a,b
class Cinema:
    def __init__(self,shot):
        self.still=None;self.reader=None;self.now=-1
        if shot.kind not in ('story','game'):return
        fn=media_file(shot)
        if fn.suffix in ('.webp','.png','.jpg'):
            self.still=np.asarray(Image.open(fn).convert('RGB'))
        else:
            self.reader=cv.VideoCapture(str(fn))
            self.rate=self.reader.get(cv.CAP_PROP_FPS)
            self.start=round(shot.start*self.rate)
            if not self.rate:raise ValueError(fn)
    def get(self,f):
        if self.reader is None:return self.still
        k=self.start+round(f*self.rate/fps)
        if self.now!=k:
            if k-self.now>4 or k<self.now:
                self.reader.set(cv.CAP_PROP_POS_FRAMES,k)
            else:
                for _ in range(self.now+1,k):self.reader.grab()
            ok,im=self.reader.read()
            if not ok:raise ValueError(f'Capture ran out at {k}')
            self.now=k;self.still=im[:,:,::-1].copy()
        return self.still
    def close(self):
        if self.reader:self.reader.release()
def story(shot,f,src):
    # The 24 fps Unity prologue carries its own subtitles. Use only the clean camera region.
    # Only in-engine cinematic footage is graded. Capture plates below stay ungraded.
    u=f/max(1,len(shot)-1)
    q={'Crossroads':.5,'Steps':.493,'River':.489,'Gates':.503,'Storm':.505}[shot.key]
    im=src[12:930]
    pad=round(im.shape[0]*8/9)
    center=round(q*im.shape[1])
    orig=im[:,center-pad:center+pad]
    # Soft shoulder for the temple and costume highlights.
    base=orig.astype('f')/255
    grey=cv.cvtColor(base,cv.COLOR_RGB2GRAY)[:,:,None]
    grade=(base*.85+grey*.15)*rgb([1.075,1.026,.965])
    grade=clip((grade-.042)*1.156+rgb([.022,.027,.044]))
    if shot.key=='Crossroads':
        grade+=.26*np.exp(-u*18)*rgb((1,.83,.61))
    if shot.key=='Storm':grade*=1-.554*smooth(.873,1,u)
    x,y=grid(orig.shape[1],orig.shape[0])
    grade*=clip(1.08-.76*(x-.5)**2-.53*(y-.46)**2)[:,:,None]
    # The eclipse overtakes the moving runners. Roll off the direct light
    # before the fast patterns of the steps and marble fill the 4:5 frame.
    shoulder={'Steps':.325,'River':.219,'Gates':.295,'Storm':.435}.get(shot.key)
    if shoulder:
        grade=clip(grade)
        grade=grade*(1-shoulder*grade)+shoulder*rgb([.008,.018,.032])
    return both(sat(grade*255),.50)
@lru_cache(22)
def linen(name,w,h):
    shot=PLAN[name]
    top,mode=shot.info.split('|')
    portrait=h>w
    x,y=grid(w,h)
    cloth=clouds(4,w//2,h//2,.01,.07,1.16)
    cloth=scale(clip(.34+.23*cloth),w,h)
    gilt=clip(.61+cloth)*clip(.15+.86*np.exp(-((x-.74)**2+(y-.45)**2)*4.8))
    panel=sat(rgb(INK)+shade(gilt,(21,14,9)))
    if portrait:
        say(panel,mode.upper(),.5,.10,29,600,.181,False,SPARK,span=.90)
        say(panel,top.upper(),.5,.175,62,500,.037,True,IVORY,span=.92,carved=True)
        if shot.detail:say(panel,shot.detail,.50,.79,41,500,.002,False,IVORY,span=.91)
    else:
        say(panel,top.upper(),.055,.056,36,500,.09,True,IVORY,anchor='l',span=.49,carved=True)
        say(panel,mode.upper(),.945,.056,31,600,.173,False,SPARK,anchor='r',span=.41)
    return panel
def game(shot,f,src):
    views=[]
    # Full, unmasked and unretouched captures. Use this fixed window for each connected scene.
    H,W=src.shape[:2]
    u=f/max(1,len(shot)-1)
    for w,h in SIZES:
        portrait=h>w
        frame=linen(shot.key,w,h).copy()
        first=(.985 if portrait else .944)
        r=min(w*first/W,(.491 if portrait else .739)*h/H)
        bw,bh=round(W*r),round(H*r)
        x=round((w-bw)*.5)
        y=round((.495 if portrait else .475)*h-bh*.5)
        frame[y:y+bh,x:x+bw]=cv.resize(src,(bw,bh),interpolation=cv.INTER_AREA if r<1 else cv.INTER_LANCZOS4)
        views.append(frame)
    return views

def omen(f,w,h):
    # A human-scale eye interrupts an astronomical reveal on the second heartbeat.
    t=f/134
    if f<89:
        q=f/88
        radius=.357+.973*(1-q)**2.4
        edge=.296+.14*q
        cx=.5+.012*math.cos(math.pi*q)
        cy=.419+(radius-.357)*1.055
        a=-1.918+.971*q
        sun=penumbra(w,h,t,cx,cy,radius,activity=.81+.29*q,glint=.182+q*.89,
                     theta=a,occult=.971+.029*smooth(.09,.97,q))
        x,y=grid(w,h)
        sky=clip(clouds(2,w,h,.018*t,.007*t,1.5)*.3+.24)
        sun*=.31+.69*smooth(-.01,.14,q)
        sun+=shade((1-smooth(.41,.89,y))*sky,(38,24,17))
        sun+=dust(w,h,t,913,(243,161,82),.83,-.72,1.26)
        sun*=1-.298*smooth(.86,.99,q)
        return both(tone(sun,.877,300+f),.5)
    q=(f-89)/45
    x,y=grid(w,h)
    scope=1.291+.077*smooth(0,.96,q)
    epoch=backlit(w,h,.318,.453,.379,.27+t,.62,.26,0,-1.086)
    player,alpha=subject(w,h,'Oath',f-89,.626,.531,scope,.93,.925,.67,True)
    # Let only the eye and helmet catch the rim.
    flick=.43+.57*smooth(0,.48,q)
    key=np.exp(-((x-.505)/.19)**2-((y-.502)/.101)**2)
    player*=(.095+.721*key*flick)[:,:,None]
    light=burn(epoch*.67,player,alpha)
    light+=dust(w,h,t,671,(237,158,89),.53,.15,1.2)
    light*=1-.61*smooth(.76,.988,q)
    light+=rgb((3,4,7))
    return both(tone(light,.82,300+f),.469)
def impact(f,w,h,tall=False):
    # Shield faces mirror. The two layers come from separate animated 3D performances.
    u=f/104
    x,y=grid(w,h)
    swing=float(smooth(.057,.723,u))
    r=.34+.06*swing
    bg=backlit(w,h,.5,.436,r,.01+u*.6,.973,0,0,-1.61)
    sunedge=np.exp(-((x-.50)*w/h)**2*5.1)
    heat=math.exp(-((u-.648)/.095)**2)
    flare=math.exp(-((u-.028)/.068)**2)
    bg+=shade(sunedge*(.34+.49*heat),[164,87,27])
    bg+=ornament(w,h,.5,.431,r,.14*u)*.19
    ax,scale_a,bx,scale_b=(.664-.027*swing,.70,.338+.024*swing,.765) if tall else (.754-.036*swing,.888,.255+.021*swing,1.091)
    right=subject(w,h,'Blade',f,ax,.377,scale_a,.866,.66,1.25)
    left=subject(w,h,'Weight',f,bx,.435,scale_b,.676,.683,1.18)
    bg=burn(bg,*left);bg=burn(bg,*right)
    # Ringing fragments and spray sit at the real shield projection.
    origin=plate('Blade',f,260,146)[2]
    hx,hy=origin['Head'];gx,gy=origin['GripL']
    x0=ax+(gx-hx)*scale_a
    y0=.377+(gy-hy)*scale_a
    flash=.28*flare+.98*heat
    glow(bg,x0,y0,.215,(237,136,37),1,flash)
    glow(bg,x0,y0,.063,(234,195,77),1,flash)
    glow(bg,x0,y0,.307,(248,164,69),46,flash)
    sand=np.zeros((h,w,3),np.float32)
    rand=RNG(50463)
    for speed,angle,start,yell in rand.random((123,4)):
        age=u-(.565+start*.135)
        if age<0:continue
        a=angle*2*np.pi
        v=.3+speed*1.61
        xd=math.cos(a)*v
        yd=math.sin(a)*v-.32
        dx=h*xd*age;dy=h*(yd*age+age**2*2.34)
        at=(round(w*x0+dx),round(h*y0+dy))
        tip=(round(at[0]+xd*h*.013),round(at[1]+(yd+4.68*age)*h*.013))
        cv.line(sand,at,tip,tuple(map(float,rgb((382,201+83*yell,88))*math.exp(-age*4))),max(1,round(h/711*speed)),cv.LINE_AA)
    bg+=sand+fs(sand,h*.006)*1.93
    bg+=dust(w,h,u,615,(251,142,58),1.88,.46,1.13)
    gradlight=1-.732*smooth(.59,.98,y)
    bg*=gradlight[:,:,None]
    bg+=shade(sunedge*clip(.021+.25*clouds(4,w,h,u*.11,.1,1.47))*smooth(.1,.87,y),(84,59,28))
    bg*=1-.88*smooth(.827,.995,u)
    return both(tone(bg+rgb((4,4,7)),1,521+f),.502)
def totality(f,w,h):
    a=f/224
    r=.251+.096*(1-smooth(0,.883,a))
    sky=penumbra(w,h,.28+a,.5,.441,r,theta=-2.43+.851*smooth(-.10,.783,a),
          glint=.338+1.02*math.exp(-((a-.313)/.118)**2),occult=.947+.053*smooth(.01,.41,a))
    x,y=grid(w,h)
    panel=1-.968*smooth(.182,.486,y)
    sky*=panel[:,:,None]
    sky+=dust(w,h,a,325,(230,142,65),.78,-.24,.776)
    sky+=rgb((5,6,9))
    im=tone(sky,.56,842+f)
    out=both(im)
    for view in out:
        wordmark(view,a)
        if a>.786:view[:]=sat(view*(1-smooth(.799,.989,a)))
    return out
def develop(shot,f,reader,preview=0):
    w,h=(2400,1350) if not preview else (round(preview*16/9),preview)
    if shot.kind=='portrait':views=divine(shot,f,w,h)
    elif shot.kind=='story':views=story(shot,f,reader.get(f))
    elif shot.kind=='game':views=game(shot,f,reader.get(f))
    elif shot.key=='Omen':views=omen(f,w,h)
    elif shot.key=='Clash':views=(impact(f,w,h)[0],impact(f,w,h,True)[1])
    elif shot.key=='Totality':views=totality(f,w,h)
    else:raise KeyError(shot)
    for im in views:subtitle(im,shot.pos+f,shot.kind=='game')
    return views
def sheet(selection=None,frames=None,quick=450,stem='previs',columns=2):
    # Published reels and editor quality checks never use stand-ins.
    cells=[]
    for shot in SHOTS:
        if selection and shot.key not in selection:continue
        reader=Cinema(shot)
        for f in frames or [62 if len(shot)==105 else round(.53*len(shot))]:
            f=min(f,len(shot)-1)
            a,b=develop(shot,f,reader,quick)
            sample=np.hstack([scale(a,480,270),scale(b,216,270)])
            cells.append(sample)
            save(BOARD/f'{shot.key}-{f}.jpg',sample,94)
        reader.close()
        print('View',shot.key,flush=True)
    while len(cells)%columns:cells.append(np.zeros_like(cells[0]))
    save(BOARD/(stem+'.jpg'),np.vstack([np.hstack(cells[i:i+columns])for i in range(0,len(cells),columns)]),94)
if __name__=='__main__':
    sheet(sys.argv[1:] or None)

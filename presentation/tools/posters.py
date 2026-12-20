"""Key art from final raw character plates. No game UI appears in this artwork."""
from portrait import *
from PIL import Image,ImageFont,ImageDraw
from pathlib import Path
from functools import lru_cache
from string import ascii_lowercase
SITE=P/'site';IMG=SITE/'media'
STILLS=TMP/'posters'
STILLS.mkdir(exist_ok=True,parents=True)
@lru_cache(8)
def chart():
    return cv.imread(str(ART/'UI/DE_Eclipse_Chart.png'))[:,:,::-1].copy()
def ridge(w,h):
    src=chart()
    rh,rw=src.shape[:2]
    rock=scale(src[round(.49*rh):,0:int(rw*.784)],w,h)
    grey=cv.cvtColor(rock,cv.COLOR_RGB2GRAY).astype('f')
    return smooth(16.6,50,grey)
def backlit(w,h,cx=.681,cy=.407,r=.32,at=.5,pulse=.8,top=0,left=.6,hot=-.48):
    u,v=grid(w,h)
    cloud=clouds(4,w,h,.043*at,-.01,1.02)
    vapor=clouds(3,w,h,-.02*at,.01,1.07)
    smoke=clouds(2,w,h,-.021*at,.01,1.09)
    heat=np.exp(-(((u-cx)*w/h)**2*2.25+(v-cy)**2*4.4))
    bg=shade(clip(.31+.16*cloud+.09*vapor+.13*smoke)*heat,(114,68,38))+rgb((5,6,9))
    bg+=shade(clip(.28+vapor*.189+smoke*.1)*heat,(67,65,61))
    shock=penumbra(w,h,at,cx,cy,r,activity=1.3,glint=pulse,theta=hot)
    slit=smooth(r*.95,r*1.03,np.sqrt(((u-cx)*w/h)**2+(v-cy)**2))
    bg*=slit[:,:,None]
    bg+=shock
    light=np.exp(-((v-.738)**2)*36)
    mx=shade(light*heat*clip(.51+vapor*.19),(138,78,38))
    bg+=mx
    base=round(h*.585)
    mtn=ridge(w,h-base)
    fade=smooth(.585,.703,v[:,0])[base:,None]
    bg[base:]*=(1-.84*(1-mtn)*fade)[:,:,None]
    bg+=shade(clip(.31+.25*smoke)*heat*smooth(.7,1,v),(32,21,16))
    if left>0:bg*=1-left*(1-smooth(.16,cx,u))[:,:,None]
    if top>0:bg*=1-top*(1-smooth(.04,.34,v))[:,:,None]
    return bg
def subject(w,h,name,f,hx,hy,scaleFactor,dramatic=.68,dim=.57,gold=1,filter_piece=False):
    src,mask,pt=plate(name,f,w,h)
    k=ROSTER.index(SPECIAL.get(name,name))
    actor=armor(src,mask,pt,k,.64,1,.83)
    x,y=grid(w,h)
    cx,cy=pt['Head']
    if filter_piece:
        # The frame contains a pole at frame left. Keep only the profile for the two-shot.
        mask*=smooth(.321,.35,x)
    mat=np.float32([[scaleFactor,0,(hx-cx*scaleFactor)*w],[0,scaleFactor,(hy-cy*scaleFactor)*h]])
    actor=cv.warpAffine(actor,mat,(w,h),flags=cv.INTER_LINEAR)
    alpha=cv.warpAffine(mask,mat,(w,h))
    edge=alpha-cv.erode(alpha,np.ones((3,3),np.uint8))
    soft=np.maximum(alpha-fs(alpha,h*.011),0)
    face=np.exp(-((x-hx)*w/h)**2*36-(y-hy)**2*26)
    side=smooth(.13,-.07,((1 if name in ['Oath','Zeus','Athena'] else -1)*(x-hx)*w/h))
    fall=(1-.9*smooth(.67,1.1,y))*(.33+.67*clip(face+side*.74+.19))
    grey=cv.cvtColor(actor,cv.COLOR_RGB2GRAY)
    actor=.71*actor+.29*grey[:,:,None]
    actor*=rgb([1.035,.97,.875])
    value=.48+smooth(.24,.81,grey/255)*.69
    actor*=((1-dramatic)+dramatic*value)[:,:,None]
    actor*=((1-dim)+dim*fall)[:,:,None]
    actor+=shade(edge*(.3+side*.42)+soft*side,(191*gold,112*gold,43*gold))
    actor+=rgb((3,5,8))
    return actor,alpha
def image_pact(w,h,cx,style=0,t=.54,f=62):
    x,y=grid(w,h)
    q=h/w
    height=.514
    scaleFactor=.897
    r=.316;cy=.404
    if style==1:height=.568;scaleFactor=1.031;r=.347;cy=.432
    if style==2:height=.583;scaleFactor=1.21;r=.407;cy=.466
    if style==3:height=.643;scaleFactor=.915;r=.339;cy=.420
    left=.269*scaleFactor;right=.287*scaleFactor
    bg=backlit(w,h,cx,cy,r,t,1.22,.05,1,-1.37)
    bg+=ornament(w,h,cx,cy,r*1.037,.033*t)*.317
    b,bb=subject(w,h,'Oath',f,cx+right*q,height+.004,scaleFactor,1,.91,.78,True)
    a,aa=subject(w,h,'Price',f,cx-left*q,height+.001,scaleFactor*1.028,1,.93,1)
    # Layers meet below eyeline. The two bodies need equal dramatic weight.
    bg=burn(bg,b,bb)
    bg=burn(bg,a,aa)
    rim=np.exp(-((y-.72)**2)*26)*np.exp(-((x-cx)*w/h)**2*7)
    smoke=clouds(4,w,h,.0,.0,1.13)
    bg+=shade(rim*clip(.47+.16*smoke),(99,48,19))
    bg+=dust(w,h,t,764,(229,140,62),1.61,.7,.88)
    haze=clouds(2,w,h,.014,0,1.6)
    bg+=shade(clip(.34+.25*haze)*smooth(.51,.945,y),(41,27,21))
    bg*=1-.98*smooth(.72,.986,y)[:,:,None]
    bg*=1-.94*(1-smooth(cx-.68*q,cx-.25*q,x))[:,:,None]
    bg*=1-.63*smooth(.42,.79,(x-cx)*w/h)[:,:,None]
    return tone(bg+rgb((4,5,7)),.94,2,.286)
def image_solo(w,h,name='Zeus',cx=.691,f=62,mode=0):
    hx=cx+.044;hy=.49;cy=.444
    strength=1.24
    if name=='Anubis':hx=cx-.027;hy=.546;strength=1.205
    if name=='Athena':hx=cx+.056;hy=.465;strength=1.08
    if name=='Raijin':hx=cx;hy=.45;strength=1.04
    if name=='Ra':hx=cx+.06;hy=.498;strength=1.32
    if name=='Inti':hx=cx-.025;hy=.513;strength=1.35
    if name=='Amaterasu':hx=cx-.004;hy=.461;strength=1.16
    bg=backlit(w,h,cx,cy,.33,.39,1.24,.19,.91,-.654 if name!='Anubis' else -1.7)
    x,y=grid(w,h)
    actor,alpha=subject(w,h,name,f,hx,hy,strength,.88,.931,1)
    bg+=ornament(w,h,cx,cy,.347,.1)*.296
    if name=='Zeus':
        mask=np.zeros((h,w),np.uint8)
        hand=plate(name,f,320,180)[2]
        a0,b0=hand['Head'];aa,bb=hand['RightHand']
        bolt=(hx+(aa-a0)*strength,hy+(bb-b0)*strength)
        for i,p in enumerate([(.488,-.05),(.97,.175),(.305,.61)]):
            filament(mask,RNG(152+i),bolt,p,h/895,.143,7,True)
        bg+=hot_stamp(mask,(.52,.71,1),.83)
    bg=burn(bg,actor,alpha)
    vest=clip(.23+.22*clouds(4,w,h,0,0,1.4))
    bg+=shade(vest*smooth(.56,.9,y),(49,32,25))
    bg+=dust(w,h,.4,42,(245,143,63),1.37,-.79,1.07)
    bg*=1-.95*smooth(.69,1,y)[:,:,None]
    bg*=1-.958*(1-smooth(cx-.887*h/w,cx-.251*h/w,x))[:,:,None]
    return tone(bg+rgb((3,3,5)),1.04,53,.24)
def study():
    out=[]
    for i in range(4):
        a=image_pact(928,522,.653,style=i,f=[62,86,62,62][i])
        save(STILLS/f'pact{i}.jpg',a)
        out.append(scale(a,504,284))
    for n in ['Zeus','Anubis','Athena','Raijin']:
        a=image_solo(928,522,n)
        save(STILLS/(n+'.jpg'),a)
        out.append(scale(a,504,284))
    save(STILLS/'sheet.jpg',np.vstack([np.hstack(out[i:i+2])for i in range(0,8,2)]))
if __name__=='__main__' and sys.argv[-1]=='study':study()

def stages(image,name,variants,quality=84):
    h,w=image.shape[:2]
    for wide in variants:
        frame=cv.resize(image,(wide,round(h*wide/w)),interpolation=cv.INTER_AREA) if wide!=w else image
        im=Image.fromarray(frame)
        f=IMG/f'{name}-{wide}'
        im.save(f.with_suffix('.webp'),quality=quality,method=5)
def pack_cast():
    for god in ROSTER:
        idx=86 if god in ('Ares','Athena','Pachamama','Supay') else 62
        art,_=tile(god,idx,1920,1080,True)
        save(STILLS/(god.lower()+'-full.png'),art)
        stages(art,god.lower(),[192,640,1120,1760],89)
        if god=='Amaterasu':closing_print(art)
        print('reveal',god,flush=True)
def closing_print(art):
    # Leave the left page unlit for Amaterasu's answer on the final slide.
    h,w=art.shape[:2]
    x,y=grid(w,h)
    z=1.176
    dx=.708-.57*z
    affine=np.float32([[z,0,w*dx],[0,z,-h*.044]])
    still=cv.warpAffine(art,affine,(w,h),flags=cv.INTER_CUBIC,borderMode=cv.BORDER_REFLECT_101)
    fade=smooth(.14,.53,x)*.98
    fade*=.984
    shadow=rgb((6,7,10))+shade(clip(.18+.1*clouds(4,w,h)) * np.exp(-7*(y-.23)**2),(22,9,3))
    frame=shadow+(still-shadow)*fade[:,:,None]
    save(STILLS/'dawn.png',sat(frame))
def pack_key():
    for god in ['Anubis','Athena','Raijin','Inti','Zeus']:
        path='poster-'+god.lower()
        sky=image_solo(2400,1350,god,.718)
        save(STILLS/f'{path}.png',sky)
        stages(sky,path,[960,1440,1920,2400],87)
        if god=='Anubis':
            # Separate portrait-safe art direction with a full halo above the face.
            narrow=sky[:1350,1056:2386]
            stages(narrow,'anubis-square',[480,820,1170],87)
        print('portrait',god,flush=True)
    pact=image_pact(2400,1350,.65,0,f=62)
    save(STILLS/'pact.png',pact);stages(pact,'pact',[720,1200,1920],87)
    sky=tone(penumbra(2400,1350,.49,.694,.469,.302,glint=1.11,theta=-.42)+dust(2400,1350,.65,2,density=.45),1.08)
    save(STILLS/'eclipse.png',sky)
    stages(sky,'halo',[800,1600],83)
    pack_realms()
def pack_realms():
    for i,f in enumerate([260,504,750,984,1152,1700,1772,165]):
        a=cv.VideoCapture(str(P/'locomotion/films/intro.mp4'));a.set(cv.CAP_PROP_POS_FRAMES,f);ok,im=a.read();a.release()
        if not ok:raise RuntimeError('No level plate')
        im=im[238:907,194:1726,::-1]
        save(STILLS/f'realm{i}.png',im)
        stages(im,f'realm{i}',[768,1532])
    print('finished key art',flush=True)
SOURCES={'connect':'web/PhantomLogin','session':'web/PhantomProfile','connecting':'web/PhantomConnecting',
         'ticket':'trio/Ticket-Web','settle':'phone/m5/Settled-Web','fight':'phone/m5/Melee-Web',
         'terms':'trio/AllianceTerms-Web','agreed':'trio/Agreed-Web','together':'trio/JoinedAltar-Web',
         'result':'trio/FinalResults-Web','duel':'trio/Duel-Web','draft':'trio/Draft-Web','results5':'phone/m5/Results'}
BROWSER = {'connect':'Login','connecting':'Connecting','session':'Profile',
           'request':'W01Request','signing':'W01Signing','close':'M2Closed','wallet':'WalletReady',
           'declined':'M1Declined','empty':'M1Settled'}
def pack_evidence(release=None):
    # The release worktree can supply browser screenshots before the branch is merged.
    # A standalone checkout keeps the reviewed captures, never replacing them with older login UI.
    captures=Path(release or P.parent)/'art/evidence/online/blitz/browser'
    for key,img in BROWSER.items():
        src=captures/(img+'.jpg')
        dst=IMG/f'proof-{key}.webp'
        if not src.is_file():
            if dst.exists() and not release:continue
            raise FileNotFoundError(src)
        im=Image.open(src).convert("RGB")
        assert im.size==(1280,720),im.size
        im.save(dst,quality=95,method=5)
    for n,src in SOURCES.items():
        if n in BROWSER:continue
        folder=P.parent/'art/evidence/online';f=folder/(src+'.jpg')
        im=Image.open(f).convert('RGB')
        # Preserve the complete screenshot and its aspect ratio.
        im.save(IMG/f'proof-{n}.webp',quality=94,method=5)
    for i,god in enumerate(ROSTER):
        pantheon=PANTHEONS[i//4]
        f=ART/'VFX'/pantheon/god/('DE_'+god+'_Ultimate_Seal.png')
        mark=Image.open(f).convert('RGBA')
        mark.save(IMG/f'seal-{god.lower()}.webp',lossless=True,method=6)
    print('reviewed player files',flush=True)
if __name__=='__main__':
    if 'cast' in sys.argv:pack_cast()
    if 'key' in sys.argv:pack_key()
    if 'realms' in sys.argv:pack_realms()
    if 'evidence' in sys.argv:pack_evidence(sys.argv[sys.argv.index('--release')+1] if '--release' in sys.argv else None)

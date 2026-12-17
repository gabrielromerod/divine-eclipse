"""Settlement and wilderness kits. Coordinates in a region point north, away from its gates."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import math, random
from routes import *
from arena import Kit
import andes
from form import *
from motion import rot

# stone, bright stone, shadow stone, wood, leaf, leaf light, blossom, reed
HUES=[
'ADA9A6 FFF5D9 6F8296 805044 41604D 86A453 A59BD5 B8CA72',
'586275 FFF3DA 394459 733A27 23514F 5A9257 FFA2BA ADD45E',
'8B918A D3C39F 515865 885138 155549 478D55 C7414D C4C254',
'D69251 FFD889 965035 694633 296954 7BAC46 E16828 C4D454',
'726998 E7DAB7 413C6F 614277 3F557A 819ECB B3B1FF 87C4DA']
def palette(i):
    return dict(zip('skin ivory hair leather shadow lips copper edge'.split(),HUES[i].split()),black='CB984F' if i==2 else 'D39A54',gem='83C768')
def rock(m,p,rx,ry,h,seed=12,n=8):
    x,y,z=p;g=random.Random(seed)
    pts=[g.uniform(.83,1.02) for _ in range(n)]
    rings=[]
    for height,scale in [(-.45,.94),(.22,1),(.72,.82),(1,.42)]:
        def shape(v,t,j,a=height):
            v=V((x,y,v.z))+(v-V((x,y,v.z)))*pts[j]
            v.z+=h*g.uniform(-.085,.085)
            return v
        rings.append(((x+rx*.19*height,y,z+h*height),scale*rx*X,scale*ry*Y,None,shape))
    m.loft(rings,['hair','skin','skin'],n,False)
def taper(m,x,y,z,w,d,h,w2,d2,k):
    rings=[]
    for a,b,t in ((w,d,z),(w2,d2,z+h)):
        def corners(v,u,j,a=a,b=b):
            return V((x+(-a,a,a,-a)[j]/2,y+(-b,-b,b,b)[j]/2,v.z))
        rings.append(((x,y,t),X,Y,None,corners))
    m.loft(rings,k,4,False)
def frond(m,p,q,w,k,arch=.25):
    p=V(p);q=V(q);a=(q-p).cross(Z).normalized()*w
    c=(p+q)*.5+Z*arch
    for pts in [(p,c+a,c+Z*w*.47),(p,c+Z*w*.47,c-a),(c+a,q,c+Z*w*.47),(c+Z*w*.47,q,c-a)]:
        m.face([m.vertex(v,None) for v in pts],k)
def crown(m,p,r,k,n=6):
    # Two irregular rings and a peak give a faceted, broken canopy line.
    x,y,z=p;w,d,h=r
    m.stack([(z-h*.84,w*.49,d*.44,y,x),(z-h*.11,w,d,y,x),(z+h*.69,w*.74,d*.67,y+.09*d,x+.14*w),
             (z+h,w*.21,d*.16,y,x-.15*w)],k,None,n,False)
def flag(m,w,h,k='trim'):
    for j in range(5):
        z=h*j*.2
        a=.06*math.sin(j*2.2)
        b=.06*math.sin((j+1)*2.2)
        m.face([m.vertex(pt,None) for pt in [(-w/2,a,z),(w/2,a,z),(w/2,b,z+h*.2),(-w/2,b,z+h*.2)]],
               k if j in (0,4) else 'cloth',[(0,0),(1,0),(1,1),(0,1)])
    m.panel([(0,.08,h*.28),(.27*w,.08,h*.5),(0,.08,h*.72),(-.27*w,.08,h*.5)],'gold',None,.01)
def pennant_rig(m,name):
    # The crossbar is 20 cm above the woven panel. Two sewn loops remain
    # fixed while three overlapping bands flex down the warp.
    top=1.45
    for x in (-.387,.387):
        m.sweep([(x,0,top-.028),(x,-.07,top+.149),(x,-.11,top+.207)],
                [.024,.021,.021],'gold',None,5)
    data=bpy.data.armatures.new(name+' loom')
    rig=bpy.data.objects.new('Loom',data)
    bpy.context.collection.objects.link(rig)
    bpy.context.view_layer.objects.active=rig
    rig.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    for j in range(3):
        bone=data.edit_bones.new('Weft'+str(j))
        bone.head=Z*top*(1-j/3)
        bone.tail=Z*top*(1-(j+1)/3)
        if j:bone.parent=data.edit_bones['Weft'+str(j-1)]
        bone.align_roll(Y)
    bpy.ops.object.mode_set(mode='OBJECT')
    for i,(_,_,z) in enumerate(m.v):
        phase=max(0,min(2,3*(top-z)/top-.5))
        j=int(phase)
        a=phase-j
        key='Weft'+str(j)
        m.w[i]={key:1-a,'Weft'+str(j+1):a} if a>.001 else key
    return rig

def plant(m,g,p,count=10,l=.65,w=.088):
    for j in range(count):
        t=j*2.4+g.random()*.31
        r=g.uniform(.25,.96)*l
        d=V((cos(t),sin(t),0))
        frond(m,p,V(p)+d*r+Z*l*g.uniform(.42,1.06),w,g.choice(['lips','edge','lips']),l*.24)

class Region:
    def __init__(self,i,only=None):
        self.only=only
        self.i=i;self.name=REALMS[i];self.seed=random.Random(1013+60*i)
        self.prefix='DE_'+self.name+'_'
        self.map=Map()
        self.lines=list(self.map.lines(i))
        self.key=[]
        for j,s in enumerate(self.map.sites):
            x,z=self.map.xy(i,j)
            self.key.append((x,z,s['radius'] if s['kind']!='Gate' else 4.4,s['kind']))
        self.solids=[]
        self.spots=[]
        self.assets={}
        self.active={}
        self.footprint={}
        self.gaps=[]
        self.tex=ROOT_ASSETS/'Textures'/(self.prefix+'Countryside.png')
        self.mat=atlas(self.name,self.name,self.tex,palette(i))[0]
        mark(self.tex.stem+' · Texture','1024 px',self.tex)
    def asset(self,k,m,style='Stone',body=None,r=0):
        assert k not in self.assets,k
        if body:
            w,h,d=body
            deep=2.83 if w>=2.5 else .3
            m.block(0,(h-deep)*.5,0,w,h+deep,d)
            r=r or hypot(w,d)/2
        assert not m.boxes or r>0,k
        self.footprint[k]=r
        name=self.prefix+k
        old=json.loads((UA/'Editor/Art/ArenaKit.json').read_text())
        assert name not in {item['id'] for item in old['parts']},name
        rig=pennant_rig(m,name) if k=="Pennant" else None
        m.mi=[0]*len(m.f)
        ob=m.object(name,[self.mat],rig)
        if style=='Grass' or hasattr(m,'gust'):
            # Alpha remains linear on the FBX round trip. Roots follow the
            # local ground, including the stepped southern elevation profile.
            flex=ob.data.color_attributes.new(name='Gust',type='FLOAT_COLOR',domain='POINT')
            if style=='Grass':
                fixed=getattr(m,'fixed',set())
                values=[(1,1,1,0 if j in fixed else ease(.122,.809,z-height(self.i,-x,-y)))
                        for j,(x,y,z) in enumerate(m.v)]
            else:values=m.gust
            assert len(values)==len(m.v)
            flex.data.foreach_set('color',np.array(values,dtype=np.float32).ravel())
        file=ROOT_ASSETS/'Models'/(name+'.fbx')
        if not self.only or k in self.only or style in (self.only or ()) or not file.exists():
            fbx([rig,ob] if rig else [ob],file,rigged=bool(rig))
        (rig or ob).location=(len(self.assets)%6*17,len(self.assets)//6*20,0)
        tri=len(ob.data.loop_triangles)
        mark(name+' · Model',str(tri)+' triangles',file)
        self.assets[k]=dict(id=name,style=style,boxes=m.boxes,triangles=tri)
        self.active[k]=0
    def road(self,x,z):
        return min(dist((x,z),p,q)-r for p,q,r in self.lines)
    def clear(self,x,z,r=0,space=1.85,road=.36):
        if self.i!=4 and not (z<77.2-r and z>20.5+r and abs(x)+r+1.5<z):return False
        if self.i==4 and max(abs(x),abs(z))+r>17.2:return False
        if self.road(x,z)<r+road:return False
        if any(hypot(x-a,z-b)<d+r+.68 for a,b,d,_ in self.key):return False
        return all(hypot(x-a,z-b)>d+r+space for a,b,d in self.solids)
    def put(self,k,x,z,yaw=0,scale=1,dy=0):
        a,b=world(self.i,x,z)
        self.active[k]+=1
        self.spots.append(dict(id=self.prefix+k,x=a,y=round(height(self.i,x,z)+dy,4),z=b,
            yaw=round(self.i*90+yaw,3),size=round(scale,4)))
        if self.footprint[k]:
            self.solids.append((x,z,self.footprint[k]*scale))
        return len(self.spots)-1
    def town(self,kinds,center,amount,radius):
        g=self.seed
        x0,z0=center
        count=0
        for j in range(1400):
            angle=g.random()*TAU
            k=g.choice(kinds)
            size=g.uniform(.73,1.0)
            r=g.uniform(4,radius)
            x,z=x0+cos(angle)*r,z0+sin(angle)*r
            span=self.footprint[k]*size
            if not self.clear(x,z,span,1.85,.09) or self.road(x,z)>span+4:continue
            slope=max(abs(height(self.i,x+a*span,z+b*span)-height(self.i,x,z)) for a,b in [(0,1),(0,-1),(1,0),(-1,0)])
            if slope>1.04:continue
            yaw=math.degrees(atan2(x-x0,z-z0))
            self.put(k,x,z,round(yaw/15)*15,size)
            if count%3==0:self.put('Hearth',x,z,0,size,3.32*size)
            count+=1
            if count>=amount:break
        print('TOWN',self.name,count,'of',amount,flush=True)
        assert count>=min(4,amount)
    def scatter(self,kinds,number,box=None,exclude=lambda x,z:False,sc=(.64,1.26),space=2.1):
        g=self.seed;count=0
        for j in range(number*48):
            k=g.choice(kinds)
            scale=g.uniform(*sc)
            x1,z1,x2,z2=box or (-74,21,74,77)
            x,z=g.uniform(x1,x2),g.uniform(z1,z2)
            r=self.footprint[k]*scale
            if self.clear(x,z,r,space,.51) and not exclude(x,z):
                self.put(k,x,z,g.random()*360,scale)
                count+=1
                if count==number:break
        print('CLUSTER',kinds[0],count,flush=True)
    def common(self):
        m=Kit()
        rock(m,(0,0,0),1.21,.92,1.18,self.i+11)
        # Convex hull tracks the rock itself including the slanted top.
        self.asset('Outcrop',m,'Rock',r=1.26)
        m=Kit()
        for j in range(4):
            crown(m,(.21*cos(j*1.9),.23*sin(j*1.9),.54*j),(.27+.11*j,.31+.10*j,.4+.12*j),'ivory',5)
        self.asset('Hearth',m,'Smoke')
        m=Kit()
        for a in (-1,1):
            m.panel([(0,-.18,0),(a*.43,-.1,.15),(a*.8,-.23,.09),(a*.37,.07,.05),(0,.1,0)],'ivory',None,.018,Z)
        m.bar((0,-.38,0),(0,.37,.06),.096,'hair',None,5,.035)
        self.asset('Swallow',m,'Flight')
        m=Kit()
        if self.i==2:andes.standard(m)
        else:flag(m,.93,1.45)
        self.asset('Pennant',m,'Banner')
        m=Kit()
        m.disc(-.19,.29,.42,'hair',6,.22)
        m.disc(.19,.092,3.5,'leather',7,.065)
        m.bar((-.57,0,3.54),(.57,0,3.54),.071,'gold',None,6)
        m.orb((0,0,3.76),.147,'gold',None,6,3,smooth=False)
        self.asset('Standard',m,body=(.21,3.62,.21),r=.29)
    def flags(self,locations):
        for x,z,angle in locations:
            self.put('Standard',x,z,angle)
            rad=math.radians(angle)
            self.put('Pennant',x-.11*sin(rad),z-.11*cos(rad),angle,1,3.44-.1-1.45)
    def wildlife(self,centers):
        for x,z in centers:
            for j in range(3):
                self.put('Swallow',x+j*.85,z+j*1.45,23+j*3,.58+j*.1,6.5+j*.23)
    def save(self):
        dest=UA/'Editor/Art'/(self.prefix+'Scenery.json')
        write_json(dest,dict(parts=list(self.assets.values()),spots=self.spots,gaps=self.gaps))
        mark(self.name+' · Scenery',str(len(self.spots))+' placements',dest)
        stage=SRC/(self.prefix+'Countryside.blend')
        bpy.ops.wm.save_as_mainfile(filepath=str(stage),compress=True)
        mark(stage.stem+' · Master','Generated',stage)
        print('FINISHED',self.name,len(self.spots),len(self.solids),'solids. Not used:',[k for k,v in self.active.items() if not v])

def water(reg,kind,sample,start,stop):
    # Terrain-following ribbon with a shallow ford where a road crosses the current.
    m=Kit();rows=[];walk=Kit();bank=Kit();rng=random.Random(reg.i+12)
    steps=int((stop-start)*2)
    for j in range(steps+1):
        z=start+j*.5
        x,r=sample(z)
        r*=min(1,.04+math.sqrt(min(j,steps-j)/3))
        row=[]
        for k in range(15):
            u=(k-7)/7
            a=x+r*u
            y=height(reg.i,a,z)+.086-.014*abs(u)
            row.append(m.vertex((-a,-z,y),None))
            if j and k:
                m.face([rows[-1][k-1],rows[-1][k],row[k],row[k-1]],'light',smooth=True)
                m.uv[-4:]=[((k-1)/14,(z-.5)/4),(k/14,(z-.5)/4),(k/14,z/4),((k-1)/14,z/4)]
        rows.append(row)
        for side in (-1,1):
            a=x+side*(r+rng.uniform(-.17,.41))
            if reg.road(a,z)<.05:continue
            p=V((-a,-z,height(reg.i,a,z)))
            if rng.random()<.53:
                rock_start=len(bank.v)
                rock(bank,p,rng.uniform(.21,.54),.29,.18,j,5)
                if not hasattr(bank,'fixed'):bank.fixed=set()
                bank.fixed.update(range(rock_start,len(bank.v)))
            else:plant(bank,rng,p,7,.74,.112)
    # Stepping stones trace each actual crossing, leaving open water between trails.
    used=[]
    for (ax,az),(bx,bz),width in reg.lines:
        count=max(1,round(hypot(bx-ax,bz-az)/1.28))
        for j in range(count+1):
            t=j/count
            x=ax+(bx-ax)*t;z=az+(bz-az)*t
            if not start+.56<z<stop-.56:continue
            a,r=sample(z)
            if abs(x-a)>r+.32:continue
            if any(hypot(x-p,z-q)<.97 for p,q in used):continue
            used.append((x,z))
            x+=rng.uniform(-.103,.103);z+=rng.uniform(-.099,.099)
            h=height(reg.i,x,z)
            rad=rng.uniform(.47,.64)
            walk.disc(h-.24,rad,.432,'ivory' if j%4==2 else 'skin',5+j%3,rad*.93,-x,-z)
            if rng.random()<.37:
                a=x+.62;b=z-.37
                walk.disc(height(reg.i,a,b)-.139,rad*.40,.271,'hair',5,rad*.37,-a,-b)
    for tag,kit,style in [('Ford',walk,'Horizon'),('Bank',bank,'Grass')]:
        if kit.f:reg.asset(kind+tag,kit,style);reg.put(kind+tag,0,0)
    reg.asset(kind,m,'Water')
    reg.put(kind,0,0)

def quilt(reg,kind,gen,n,allow=lambda x,z:True,style='Grass'):
    # Cull by quadrant instead of baking every single blade into the world scene.
    g=reg.seed
    for j in range(4):
        m=Kit();count=0
        for t in range(n*28):
            x=(1 if j%2 else -1)*g.uniform(.1,74)
            z=g.uniform(49.5,78) if j>1 else g.uniform(21,49.5)
            if abs(x)+1>z or not allow(x,z) or not reg.clear(x,z,.13,.14,.17):continue
            gen(m,g,V((-x,-z,height(reg.i,x,z)-.042)))
            count+=1
            if count==n:break
        if count:
            key=kind+str(j)
            reg.asset(key,m,style)
            reg.put(key,0,0)

def terraces(reg):
    # Low relieved treads on the same continuous grade used by the capsule.
    stone=Kit()
    for j in range(16):
        t=(j+.5)/16
        split=.33*sin(2.83*j)
        for a,b in [(-1.81,split),(split,1.81)]:
            stone.slab((a+b)/2,-RUN*t,t*RISE-.163,b-a-.011,RUN/16-.004,.225,
                       'skin' if j%3 else 'ivory',.018)
        for s in (-1,1):
            stone.slab(s*1.92,-RUN*t,t*RISE-.175,.21,RUN/16-.009,.287,'hair',.021)
    reg.asset('AndenesStair',stone)
    for l,r,z in FLIGHTS:
        for x in (l,r):reg.put('AndenesStair',x,z)

    # Follow the contours with continuous low retaining lips and alternating crops.
    # Keep the two stair shoulders, landings, turns and alternate trails open.
    bands=Kit();crops=Kit();rng=random.Random(457)
    for l,r,z in FLIGHTS:
        for j in range(6):
            for a,b in [(-23,l-2.45),(l+2.45,r-2.45),(r+2.45,23)]:
                n=max(2,round(b-a))
                for i in range(n):
                    x=a+(b-a)*i/n
                    x1=x+(b-a)/n
                    def ridge(u):
                        return z+j-.68*sin(u*.25+z*.13)*sin((u-a)*pi/(b-a))*sin((j+.5)*pi/6)
                    y=ridge(x);y1=ridge(x1)
                    if any(reg.road(u,v+t)<.19 for u,v in [(x,y),(x1,y1)] for t in (0,.85)):continue
                    if any(hypot(x-u,y-v)<r+.75 for u,v,r in reg.solids):continue
                    left=height(2,x,y+.46)+.078;right=height(2,x1,y1+.46)+.078
                    p=V((-x,-y,left));q=V((-x1,-y1,right))
                    def plate(v,k):
                        bands.face([bands.vertex(u,None) for u in v],k)
                    plate([p-Z*.49,q-Z*.49,q,p],rng.choice(['skin','skin','hair','ivory']))
                    plate([p,q,q-Y*.17,p-Y*.17],'skin')
                    plate([p-Y*.17,q-Y*.17,q-Y,p-Y],['lips','shadow','lips','lips','shadow','gem'][j])
                    for stride in (.26,.71):
                        point=p.lerp(q,stride)-Y*rng.uniform(.42,.8)
                        plant(crops,rng,point,5,.357 if j%2 else .49,.093)
    for k,m,style in [('FarmTerrace',bands,'Stone'),('Quinoa',crops,'Grass')]:
        reg.asset(k,m,style)
        reg.put(k,0,0)

def inca(reg):
    reg.common()
    for k in ['AylluHouse','Kallanka','Tambo']:
        m=Kit()
        reg.asset(k,m,body=andes.house(m,k))

    # The carved stone emerges asymmetrically from the parent rock. A narrow
    # off-axis upright, facet and shelf replace the old stacked square plinth.
    m=Kit()
    rock(m,(0,0,0),1.95,1.58,1.3,193,9)
    # Chisel the ledge and offset upright from one asymmetric mass. The shelf
    # turns into a pitched facet on the west rather than a stack of plinths.
    cut=[(-1.46,-.54),(-.85,-1.15),(.76,-1.03),(1.46,-.28),(1.26,.85),
         (.52,1.13),(-.99,.93),(-1.51,.48)]
    rings=[]
    for size,z,offset in [(1.026,.33,0),(1,1.14,0),(.94,1.29,.03)]:
        pts=[V((u*size+offset,v*size,z+.13*u-.055*v)) for u,v in cut]
        rings.append((Z*z,X,Y,None,lambda v,a,i,pts=pts:pts[i]))
    m.loft(rings,['skin','ivory'],len(cut),False)
    m.panel([(-1.29,-.69,1.05),(-1.01,-.69,1.73),(.15,-.69,2.31),
             (.24,-.69,1.83),(.77,-.69,1.5),(.63,-.69,.98)],'skin',None,1.46,Y)
    taper(m,.41,-.084,1.28,1.063,1.138,1.83,.756,.799,'skin')
    m.block(0,.46,0,2.92,1.83,2.23)
    m.block(-.41,2.18,.084,1.06,1.842,1.14)
    m.block(.63,1.559,0,1.09,.66,1.387)
    reg.asset('SunStone',m,r=2.04)
    m=Kit()
    andes.ashlar(m,(0,0),4.86,1.04,-1.51,1.47,13)
    andes.paving(m,(0,0),4.74,.95,1.488,87)
    reg.asset('FittedWall',m,body=(4.86,1.47,1.04))
    from horizons import cordillera
    cordillera(reg)
    # Place the principal groups on firm shelves. Offsets are local coordinates.
    reg.put('SunStone',-9.85,74.55,23,1.08)
    reg.put('Kallanka',-16.8,71.56,13,.88)
    reg.put('Kallanka',5.92,69.28,-16,.84)
    reg.put('Tambo',-19.52,35.3,13,.83)
    reg.put('FittedWall',-4.1,72.08,-17,.87)
    reg.put('FittedWall',13.7,72,9,.82)
    reg.flags([(-11.81,71.15,15),(-.24,72.1,-10),(11.1,54,0),(-15.05,35.45,-35)])
    # Doorways face the nearest branch of the village road. Set foundations on
    # both sides of the path and leave a turning court between the two groups.
    for j,(x,z,yaw,size) in enumerate([(-23,65.5,32,.74),(-19.25,57,-17,.78),
        (-29.5,51.5,-78,.79),(-20.5,50,90,.73),(-24.5,73.35,67,.81),(-35.5,52,-11,.75)]):
        assert reg.clear(x,z,reg.footprint['AylluHouse']*size,1.51,.015),(x,z,reg.road(x,z))
        reg.put('AylluHouse',x,z,yaw,size)
        if j in (0,3,5):reg.put('Hearth',x,z,0,size,4.06*size)
    terraces(reg)
    m=Kit()
    m.sweep([(0,0,-.43),(0,0,.85),(.11,0,1.76),(.15,-.06,3.18)],[.43,.31,.32,.17],'leather',None,7,False)
    for j in range(6):
        t=j*2.4
        top=V((cos(t)*1.34,sin(t)*1.36,3.13+.74*cos(t*2)+j*.11))
        m.bar((0,0,1.85+j*.11),top,.17,'leather',None,5,.077,False)
        crown(m,top,(1.34,1.33,1.07),('shadow','lips','lips')[j%3])
    reg.asset('Quenua',m,'Leaves',(.61,2.7,.59),.4)
    m=Kit()
    m.disc(-.3,.23,2.81,'leather',7,.14)
    # Shorter, arching leaflets and a broken trunk separate these rosettes
    # from the tall date palms at the other side of the ford.
    for j in range(5):
        a=j*2.4
        origin=V((.17*cos(a),.17*sin(a),.14))
        for k in range(3):
            b=a+k*.61
            frond(m,origin,origin+V((cos(b)*.78,sin(b)*.78,.39+.09*k)),.138,'lips',.31)
    for j in range(15):
        t=2.4*j
        tip=V((1.86*cos(t),1.86*sin(t),1.71+j*.093))
        frond(m,(0,0,2.43),tip,.29,'gem' if j%4==0 else 'lips',.76)
        for k in (1,2,3):
            u=k*.216
            a=V((0,0,2.43)).lerp(tip,u)+Z*(.379*sin(u*pi))
            for sign in (-1,1):
                v=V((cos(t+.91*sign),sin(t+.91*sign),-.08))*(.75-.103*k)
                frond(m,a,a+v,.077,'shadow' if j%4 else 'lips',.141)
    reg.asset('TreeFern',m,'Leaves',(.4,2.5,.4),.24)
    def stream(z):return 30+math.sin(z*.19)*3.12+(z-41)*.244,1.43+.45*math.sin(z*.46)
    def reserved(x,z):return (abs(x-stream(z)[0])<stream(z)[1]+.24 and z>38) or (abs(x)<24 and 25<z<58) or z>74
    water(reg,'Urubamba',stream,38,78)
    reg.scatter(['Quenua','TreeFern','TreeFern'],56,(-64,46,-22,77),reserved,(.79,1.31),1.86)
    reg.scatter(['Quenua','TreeFern'],38,exclude=reserved)
    reg.scatter(['Outcrop'],31,exclude=reserved,sc=(.43,1.11))
    # Keep the climbing sightline from the southwest pickup clear at the
    # fixed camera yaw. Retain the full spacing of the older canopy.
    for spot in reg.spots:
        if spot['id']!=reg.prefix+'Quenua':continue
        x,z=local(reg.i,spot['x'],spot['z'])
        if z>69 and abs(x+z-(41+66))<1.4:spot['size']=min(spot['size'],.81)
    reg.wildlife([(-48,64),(-13,63),(34,51)])
    def ichu(m,g,p):
        if p.x>22 and p.y<-44:plant(m,g,p,7,g.uniform(.73,1.36),.19)
        else:
            for j in range(8):
                v=p+V((g.uniform(-.53,.53),g.uniform(-.33,.33),0))
                a=g.uniform(-.16,.16);b=g.uniform(-.16,.16)
                m.face([m.vertex(w,None) for w in [v+X*a+Y*b,v-X*a-Y*b,v+Z*g.uniform(.33,.89)+X*.24]],'edge' if j%3 else 'lips')
    quilt(reg,'Ichu',ichu,114,lambda x,z:not reserved(x,z))
    # The southern edge climbs with the ridge. Reuse the inclined section on
    # the opposite slope, turned 180 degrees. Sample each collider in metres.
    m=Kit()
    for x in (-15,-5,5,15):
        andes.ashlar(m,(x,0),10,.97,-.24,1.57,seed=129+x,ends=False)
    m.v=[(x,y,h+height(2,40-x,79.5)) for x,y,h in m.v]
    for x in range(20,60):
        y=height(2,x+.5,79.5)
        m.block(x-39.5,y+.66,0,1,1.81,.97)
    reg.asset('Incline',m,r=20)
    for sign in (-1,1):
        reg.put('Incline',40*sign,79.5,0 if sign>0 else 180,dy=-height(2,40*sign,79.5))

def airborne(reg):
    """One atlas mesh per region. Every group travels around an existing plant or orrery."""
    g=random.Random(19373+reg.i)
    key=['LaurelTree','Sakura','TreeFern','DatePalm','Armillary'][reg.i]
    sites=[spot for spot in reg.spots if spot['id']==reg.prefix+key]
    if not sites:return
    m=Kit()
    m.gust=[]
    for j,spot in enumerate(sites):
        if reg.i!=4 and j%2!=0:continue
        x,z=local(reg.i,spot['x'],spot['z'])
        for i in range(9 if reg.i==1 else 5 if reg.i==4 else 3):
            phase=g.random()
            a=(i*2.4+j)*1.521
            wide=g.uniform(.83,1.99) if reg.i!=4 else .62
            h=2.82 if reg.i==1 else 2.78 if reg.i==4 else g.uniform(.81,1.74)
            p=V((-x+cos(a)*wide,-z+sin(a)*wide,spot['y']+h))
            length=g.uniform(.068,.116) if reg.i==1 else g.uniform(.1,.174)
            u=V((cos(a),sin(a),0))*length
            v=Z.cross(u)
            def facet(vertices,k,weights):
                m.face([m.vertex(q,None) for q in vertices],k)
                m.gust.extend((w,0,0,phase) for w in weights)
            if reg.i==1:
                # Two folded, notched blossom lobes.
                for s in (-1,1):
                    facet([p-u*.73,p+v*s*.49+Z*.031,p+u*.72+v*.21*s,p+u*.46],
                          'copper' if i%4 else 'ivory',[0,1,1,0])
            else:
                # Short forewings over a narrow tapered abdomen.
                tones=['edge',None,'copper','light','ivory']
                for s in (-1,1):
                    facet([p-v*.27,p+u*s*.74-v*.55+Z*.021,p+u*s+v*.31+Z*.039,p+v*.24],
                          tones[reg.i],[0,1,1,0])
                    facet([p,p+u*s*.61+v*.36+Z*.032,p+u*s*.41+v*.61+Z*.024],
                          'gold' if reg.i in (0,2,4) else 'gem',[0,1,1])
                facet([p-u*.11-v*.38,p+v*.95,p+u*.11-v*.38],'gold',[0,0,0])
    name=['MeadowWings','CherryDrift','ForestWings','RiverWings','VesperWings'][reg.i]
    style='Blossom' if reg.i==1 else 'Orbit' if reg.i==4 else 'Wings'
    reg.asset(name,m,style)
    reg.put(name,0,0)

if __name__=='__main__':
    from villages import greek, japanese, egyptian, eclipse
    args=sys.argv[sys.argv.index('--')+1:]
    split=args.index('--only') if '--only' in args else len(args)
    for realm in args[:split]:
        init();reg=Region(REALMS.index(realm),set(args[split+1:]))
        globals()[realm.lower()](reg)
        airborne(reg)
        reg.save()

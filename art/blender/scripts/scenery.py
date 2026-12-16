"""Settlement and wilderness kits. Coordinates in a region point north, away from its gates."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import math, random
from routes import *
from arena import Kit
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
    return dict(zip('skin ivory hair leather shadow lips copper edge'.split(),HUES[i].split()),black='D39A54',gem='83C768')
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
        m.mi=[0]*len(m.f)
        ob=m.object(name,[self.mat])
        file=ROOT_ASSETS/'Models'/(name+'.fbx')
        if not self.only or k in self.only or not file.exists():fbx([ob],file)
        ob.location=(len(self.assets)%6*17,len(self.assets)//6*20,0)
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
            if self.i==2 and abs(x)<22 and z<54 and abs(x)<7.1:continue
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
        flag(m,.93,1.45)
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
                rock(bank,p,rng.uniform(.21,.54),.29,.18,j,5)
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
    m=Kit()
    for j in range(10):
        m.slab(0,-j*.5-.25,j*.15-.092,3.7,.525,.248,'skin' if j%4 else 'ivory',.019)
        for sign in [-1,1]:
            m.slab(1.69*sign,-j*.5-.25,j*.15+.14,.26,.493,.038,'gold' if j in (0,4,9) else 'hair',0)
    reg.asset('AndenesStair',m)
    for z in (28,38,48):
        for x in [-9,9]:reg.put('AndenesStair',x,z)
    m=Kit()
    # Crop beds follow the three ascending grades. The short stone lips are below step height.
    for j in range(5):
        for b in range(5):
            m.slab(-2.4+b*1.2,-j-.12,.30*j-.088,1.191,.27,.35,('skin','hair','skin','ivory')[(j+b)%4],.02)
        m.slab(0,-j-.57,j*.3+.052,6.02,.86,.205,'lips',.018)
    reg.asset('FarmTerrace',m,'Stone')
    m=Kit()
    for j in range(5):
        for b in range(9):plant(m,reg.seed,(-2.64+b*.66,-j-.57,.3*j+.212),5,.33,.083)
    reg.asset('Quinoa',m,'Grass')
    for z in (28,38,48):
        for x in (-19.3,-13,0,13,19.3):
            if any(reg.road(x+a,z+b)<-.08 for a in (-2.9,0,2.9) for b in (.4,2.5,4.7)):continue
            reg.put('FarmTerrace',x,z);reg.put('Quinoa',x,z)

def inca_home(m,citadel):
    # Dry masonry in broken courses and sloped lintels. Doors are solid, recessed panels.
    w,d= (6,4.8) if citadel else (4.36,3.4)
    h=3.3 if citadel else 2.5
    m.slab(0,0,-3.06,w+.17,d+.17,3.29,'hair')
    # Exposed foundations show the courses where they meet a slope.
    for row in range(4):
        for j in range(3):
            m.slab((j-1)*(w+.24)/3,0,-.38-row*.59,(w+.24)/3-.024,d+.25,.572,
                   'hair' if (row+j)%3 else 'skin',.026)
    taper(m,0,0,.2,w,d,h,w-.32,d-.27,'skin')
    for row in range(5):
        n=4+row%2
        u=(w-.055*row)/n
        for l in range(n):
            x=(l-(n-1)*.5)*u
            m.slab(x,0,row*h/5+.22,u-.012,d+.09-.048*row,h/5-.015,('ivory','skin','skin','skin','hair')[(row*2+l)%5],.027)
    for sign in (-1,1):
        # Trapezoidal window recesses and a wool band.
        for x in (-w*.332,w*.332):
            taper(m,x,sign*d*.5,h*.47,.66,.19,h*.36,.48,.19,'ink')
            m.slab(x,sign*d*.51,h*.84,.84,.25,.14,'ivory')
        taper(m,0,sign*(d*.5+.05),.2,1.23,.2,h*.76,.85,.2,'leather')
        m.slab(0,sign*(d*.5+.08),h*.76+.19,1.5,.33,.27,'hair')
        for s in (-1,1):
            m.box((s*.56,sign*(d*.5+.105),.22+h*.38),(.136,.18,h*.76),'gold',None,rot(0,-5.8*s,0))
        if sign==1:m.slab(0,0,h+.08,w+.13,d+.23,.22,'trim',0)
    for a in (-1,1):
        m.panel([(a*(w/2-.12),-d/2,h+.23),(a*(w/2-.12),d/2,h+.23),
                 (a*(w/2-.12),0,h+1.85)],'skin',None,.1,X)
    for s in (-1,1):
        for j in range(4):
            dep=(d+.95)*.5
            y=s*dep*(j+.5)/4
            z=h+2.016-1.97*(j+.5)/4
            m.box((0,y,z),(w+.64,.5+dep*.22,.216),'black',None,rot(-s*math.degrees(math.atan2(1.97,dep)),0,0),.032)
        for b in range(13):
            x=(w+.42)*(b/12-.5)
            m.bar((x,0,h+2.144),(x,s*(d/2+.48),h+.14),.061,'leather' if b%4==0 else 'black',None,5)
    m.bar((-.55*w,0,h+2.13),(.55*w,0,h+2.13),.136,'copper' if citadel else 'leather',None,7)
    return w+.18,h+.49,d+.18

def inca(reg):
    reg.common()
    for high,k in [(False,'AylluHouse'),(True,'Kallanka')]:
        m=Kit()
        reg.asset(k,m,body=inca_home(m,high))
    m=Kit()
    for h,w,d,x in [(-.42,3.5,2.9,0),(.39,3.05,2.36,.05),(.92,2.66,1.99,-.12),(1.39,1.9,1.64,.23)]:
        taper(m,x,0,h,w,d,.53 if h>0 else .86,w-.18,d-.19,'skin' if h<1 else 'ivory')
    taper(m,.48,-.16,1.92,1,.86,1.62,.78,.69,'ivory')
    m.slab(.48,-.16,3.47,.86,.75,.086,'gold',.012)
    m.slab(0,0,.31,3.52,2.94,.11,'gold',.012)
    m.slab(0,0,-2.43,3.45,2.85,2.09,'hair')
    m.block(0,-.72,0,3.4,3.67,2.78)
    m.block(-.25,1.56,0,2.03,.87,1.76)
    m.block(-.48,2.73,.16,.88,1.62,.81)
    reg.asset('SunStone',m,r=2.17)
    m=Kit()
    for j in range(4):
        n=4+j%2
        for b in range(n):
            m.slab((b-(n-1)*.5)*5.1/n,0,j*.49-.33,5.1/n-.016,1-j*.069,.487,('skin','ivory','skin','hair')[(b+j)%4],.042)
    reg.asset('FittedWall',m,body=(5.1,1.57,.92))
    from horizons import cordillera
    cordillera(reg)
    # Preserve the layout sequence that placed the calibrated village and forests.
    for _ in range(18*(3+5*9*3)+33):reg.seed.random()
    reg.put('SunStone',-8,72,14,1.05,.83)
    reg.put('Kallanka',-15.98,70.53,42,1.01,.34)
    reg.put('Kallanka',-.29,73.8,-32,1.03,1.41)
    reg.put('Kallanka',8.68,68,-58,.83)
    reg.put('FittedWall',-2.7,69.7,8,.68)
    reg.put('FittedWall',-10,60.32, -43,.82)
    reg.put('FittedWall',-20.55,64.64,-65,.82)
    reg.flags([(-10.45,68.75,15),(-6.1,76.17,-10),(12,54,0),(22,65,-35)])
    reg.town(['AylluHouse','AylluHouse','Kallanka'],(-22,55),7,18.8)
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
    for j in range(15):
        t=2.4*j
        frond(m,(0,0,2.43),(1.79*cos(t),1.79*sin(t),1.8+j*.097),.29,'edge' if j%4==0 else 'lips',.76)
    reg.asset('TreeFern',m,'Leaves',(.4,2.5,.4),.24)
    def stream(z):return 30+math.sin(z*.19)*3.12+(z-41)*.244,1.43+.45*math.sin(z*.46)
    def reserved(x,z):return (abs(x-stream(z)[0])<stream(z)[1]+.24 and z>38) or (abs(x)<23 and 25<z<54)
    water(reg,'Urubamba',stream,38,78)
    reg.scatter(['Quenua','TreeFern','TreeFern'],67,(-64,46,-22,77),reserved,(.79,1.31),1.86)
    reg.scatter(['Quenua','TreeFern'],49,exclude=reserved)
    reg.scatter(['Outcrop'],41,exclude=reserved,sc=(.43,1.11))
    # Leave a full stride clear at the desert crossing, including the navmesh inset.
    for spot in reg.spots:
        if spot['id'].endswith('_Outcrop') and hypot(spot['x']+25.509,spot['z']+28.3611)<.1:
            spot.update(x=-24.96,z=-28.76,y=round(height(2,24.96,28.76),4))
    reg.wildlife([(-48,64),(-13,63),(34,51)])
    def ichu(m,g,p):
        if p.x>22 and p.y<-44:plant(m,g,p,7,g.uniform(.73,1.36),.19)
        else:
            for j in range(8):
                v=p+V((g.uniform(-.53,.53),g.uniform(-.33,.33),0))
                a=g.uniform(-.16,.16);b=g.uniform(-.16,.16)
                m.face([m.vertex(w,None) for w in [v+X*a+Y*b,v-X*a-Y*b,v+Z*g.uniform(.33,.89)+X*.24]],'edge' if j%3 else 'lips')
    quilt(reg,'Ichu',ichu,114,lambda x,z:not reserved(x,z))

if __name__=='__main__':
    from villages import greek, japanese, egyptian, eclipse
    args=sys.argv[sys.argv.index('--')+1:]
    split=args.index('--only') if '--only' in args else len(args)
    for realm in args[:split]:
        init();reg=Region(REALMS.index(realm),set(args[split+1:]))
        globals()[realm.lower()](reg)
        reg.save()

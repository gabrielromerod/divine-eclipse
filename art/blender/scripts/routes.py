"""Terrain, paths, placements and objective coordinates in meters. +z leads out of each region."""
import math
from math import sin,cos,hypot
from collections import Counter
from catalog import *

REALMS=['Greek','Japanese','Inca','Egyptian','Eclipse']
CENTER=18
ROOT_ASSETS=UNITY/'Environment/Arena'
PLAN=ROOT_ASSETS/'DE_Eclipse_Layout.json'
def world(i,x,z):
    for _ in range(i%4): x,z=z,-x
    return round(x,4),round(z,4)
def local(i,x,z):return world(-i,x,z)
def sat(v):return max(0,min(v,1))
def ease(a,b,v):
    k=sat((v-a)/(b-a))
    return k*k*(3-2*k)
def height(i,x,z):
    if i==4:return 0
    h=grade(i,x,z)
    # Keep the compass rose and coin stands horizontal and flush on a slope.
    # Two full grid samples support each 0.95 m disk. Feather the shoulder.
    for kind in ('discovery','gold1','gold2'):
        a,b=DATA[i][0][kind]
        d=hypot(x-a,z-b)
        if d<4.5:
            base=grade(i,a,b)
            return base+(h-base)*ease(1.45,4.5,d)
    return h

def grade(i,x,z):
    edge=sat((z-abs(x))/10)*sat((z-18)/9)*sat((79-z)/9)
    if i==2:
        # Broad risers with level landings. Continuous grades meet the paths at both ends.
        top=1.5*sum(sat((z-start)/5) for start in (28,38,48))
        # The entire temple platform is level. The rear grade starts past its rim.
        return top*sat((43-abs(x))/19)*sat((79-z)/9)*sat((z-abs(x))/10)
    if i==0:
        shelf=max(3.54*ease(24,14,hypot(x+1,z-59)),3.12*ease(16,8,hypot(x+1,z-70)))
        return shelf*sat((79-z)/6.25)
    if i==1:
        return 1.52*ease(19,11,hypot(x-11,z-58))*edge
    # Dunes merge into the river bed. Keep the sanctuary and landmarks level.
    exclude=min(ease(8,14,hypot(x-a,z-b)) for a,b in [(-6,32),(8,57),(-13,61),(30,62)])
    return edge*exclude*(.8+.54*sin(x*.37+z*.11)+.42*cos(z*.36-x*.08))

def dist(p,a,b):
    x,y=b[0]-a[0],b[1]-a[1]
    k=sat(((p[0]-a[0])*x+(p[1]-a[1])*y)/max(.0001,x*x+y*y))
    return hypot(p[0]-a[0]-x*k,p[1]-a[1]-y*k)

# First two sites are the entry gates. Shared seam nodes connect adjacent regions.
DATA=[
(dict(altar=(0,31),town=(-17,41),shrine=(-1,59),boss=(19,59),temple=(-1,67),
      m1=(-41,56),m2=(-21,65),buff=(-39,70),lookout=(47,65),cross=(21,42),
      hill=(0,46),discovery=(-8,25),gold1=(-23,49),gold2=(29,52)),
 ['L discovery altar R','discovery town gold1 m1 W','town W','gold1 m2 buff m1','buff NW','m2 shrine temple',
  'altar hill shrine boss gold2 cross R','cross E','gold2 lookout NE','hill town','hill cross','lookout boss','m2 gold1']),
(dict(altar=(6,30),town=(23,44),shrine=(-21,55),boss=(-12,65),temple=(11,58),
      m1=(42,57),m2=(28,67),buff=(48,69),spine=(-13,39),pond=(-34,48),north=(2,68),
      discovery=(-10,26),gold1=(22,54),gold2=(-37,65)),
 ['L discovery spine shrine boss north temple gold1 town altar R','discovery altar','town E','spine pond W','pond gold2 NW',
  'gold2 shrine','gold1 m1 buff NE','m1 E','m2 buff','north m2 gold1','spine altar','temple m2','pond shrine']),
(dict(altar=(0,24),town=(-22,55),shrine=(0,64),boss=(17,60),temple=(-8,68),
      m1=(-44,54),m2=(-27,68),buff=(-48,68),a=(-9,26),b=(9,26),c=(-9,35),d=(9,35),
      e=(-9,55),f=(9,55),pass1=(-9,45),pass2=(9,45),terrace=(-22,44),river=(32,47),
      discovery=(0,35),gold1=(0,45),gold2=(39,65)),
 ['L a altar b R','a c pass1 e shrine f pass2 d b','c discovery d','a discovery b','pass1 gold1 pass2',
  'pass1 terrace W','terrace town m1 W','e town m2 buff NW','buff m1','town temple shrine','f boss gold2 NE',
  'river E','river gold2','river boss','pass2 river','c terrace','d river','m1 m2']),
(dict(altar=(-6,32),town=(16,35),shrine=(8,57),boss=(-13,61),temple=(12,66),
      m1=(41,54),m2=(28,66),buff=(49,65),market=(-30,49),bend=(3,45),bank=(31,45),
      discovery=(4,25),gold1=(-35,63),gold2=(23,53)),
 ['L altar discovery R','discovery town bank E','bank m1 buff NE','m1 gold2 shrine temple m2 buff','m2 gold2 town',
  'altar market W','market gold1 NW','gold1 boss shrine','market boss','bend shrine','altar bend town','market bend'])
]
KINDS={'altar':('Altar',3.53),'shrine':('Sanctuary',5.6),'temple':('Landmark',3),
       'm1':('Minor',3),'m2':('Minor',3),'buff':('Buff',3.6),'boss':('Boss',6.9),
       'discovery':('Explorer',1.6),'gold1':('Gold10G',1),'gold2':('Gold10G',1),
       'town':('Village',3),'L':('Gate',2),'R':('Gate',2),'pass1':('Pass',1.7),'pass2':('Pass',1.7)}
class Map:
    def __init__(self):
        self.sites=[];self.index={};self.roads=[];self.props=[];self.zones=[]
        self.ids=set()
        self.site(4,'Relic',0,0,2.7)
        self.site(4,'Sanctuary',0,0,8.3)
        for i,(layout,lines) in enumerate(DATA):
            allpoints={**layout,'L':(-9,18),'R':(9,18),'W':(-42,42),'E':(42,42),'NW':(-66,66),'NE':(66,66)}
            refs={}
            for key,(x,z) in allpoints.items():
                kind,r=KINDS.get(key,('Junction',0))
                point=world(i,x,z)
                if point not in self.index:self.index[point]=self.site(i,kind,x,z,r,key)
                refs[key]=self.index[point]
            for line in lines:
                names=line.split()
                for n,m in zip(names,names[1:]):self.path(refs[n],refs[m],(4.3,3.65,4,4.7)[i])
            # Two gates per region join the inner ring, with spokes through clear arcs.
            def inner(x,z):
                p=world(i,x,z)
                if p not in self.index:self.index[p]=self.site(4,'Junction',*p)
                return self.index[p]
            a=inner(0,11);b=inner(0,7.3)
            self.path(a,b,3.6)
            self.path(b,0,3.6)
            for sign in [-1,1]:
                c=inner(sign*8.5,11.8);d=inner(sign*11.8,11.8)
                self.path(a,c,3.6);self.path(c,d,3.6);self.path(c,refs['L' if sign<0 else 'R'],4)
                ang=sign*math.pi/10
                self.site(4,'Spawn',*world(i,12.4*sin(ang),12.4*cos(ang)),.5,f'{i}_{sign}')
            self.site(4,'Spawn',*world(i,0,12.4),.5,f'{i}_0')
            self.site(4,'StartingCache',*world(i,0,15.55),.7)
        self.site(4,'Guardian',-13.6,-4.2,.7)
        self.site(4,'LostRelic',13.6,4.2,.7)
        for i,points in enumerate([[(-23,34),(12,34),(-32,61),(35,60)],
                                  [(-23,31),(12,42),(34,57),(-44,63)],[],
                                  [(1,35),(-22,42),(-35,54),(40,63)]]):
            for x,z in points:self.site(i,['Lightning','Fog','','Sandstorm'][i],x,z,4.15)
        for x,z,r in [(-23,31,4.1),(12,42,4.1),(34,57,4.1),(-44,63,4.1),(6,49,4.1),(32,37,3.9)]:
            self.site(1,'Cover',x,z,r)
        for x,z in [(38,60),(29,57),(-17,39),(4,67)]:self.site(3,'Cover',x,z,3.85)
        self.check()
    def site(self,i,kind,x,z,r=0,key=''):
        a,b=world(i,x,z)
        label=f'{REALMS[i]}.{kind}.{key or len(self.sites)}'
        self.sites.append(dict(id=label,kind=kind,region=i,point=dict(x=a,z=b),y=round(height(i,x,z),4),radius=r))
        return len(self.sites)-1
    def path(self,a,b,w):
        k=tuple(sorted([a,b]))
        if k in self.ids:return
        self.ids.add(k)
        self.roads.append(dict(start=a,end=b,width=w))
    def check(self):
        count=Counter(k for t in self.ids for k in t)
        assert all(n>1 or self.sites[k]['kind']!='Junction' for k,n in count.items())
        seen={0}
        for _ in range(len(self.sites)):
            for a,b in self.ids:
                if a in seen or b in seen:seen.update([a,b])
        assert seen==set(count),(seen,set(count)-seen)
        for n,site in enumerate(self.sites):
            if site['kind'] not in ('Sanctuary','Altar'):continue
            i=site['region']
            x,z=self.xy(i,n)
            for step in range(72):
                t=math.pi*step/36
                h=height(i,x+site['radius']*cos(t),z+site['radius']*sin(t))
                assert abs(h-site['y'])<.01,(site['id'],step,h,site['y'])
    def xy(self,i,n):
        p=self.sites[n]['point']
        return local(i,p['x'],p['z'])
    def lines(self,i):
        for r in self.roads:
            a,b=(self.xy(i,r[k]) for k in ('start','end'))
            if i==4:
                if min(max(map(abs,a)),max(map(abs,b)))>18:continue
            elif all(z<15 or abs(x)>z+8 for x,z in [a,b]):continue
            yield a,b,r['width']*.5
    def save(self):
        write_json(PLAN,dict(halfSize=80,center=CENTER,sites=self.sites,roads=self.roads,props=self.props))
        mark('Practice · Trail network','Exported',PLAN)
        print('GRAPH',len(self.roads),'edges',len(self.sites),'sites',len(self.props),'placements')
if __name__=='__main__':Map().check()

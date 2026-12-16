"""Non-traversable scenery beyond the gilded edge of each territory."""
from math import sin, cos
from random import Random
from arena import Kit

def apron(mesh, columns, distances, profile, tint, seed):
    """Triangulate a ridge as a continuous strip. The long axis follows the map edge."""
    rng=Random(seed)
    prev=[]
    for j,d in enumerate(distances):
        row=[]
        for k in range(columns+1):
            u=k*2/columns-1
            x=80*u
            if abs(u)<1 and j>0:x+=rng.uniform(-.57,.57)
            # Each corner meets its neighbour along the same 13 m diagonal.
            # The waterline and the last row beneath it are common to all four.
            edge=abs(u)**6
            end=13*d/distances[-1]
            v=(d if j==0 else d+rng.uniform(-.45,.45))*(1-edge)+end*edge
            x+=u**5*end
            y=profile(x,v,j,rng)*(1-edge)+(-8 if j==len(distances)-1 else -1.75)*edge
            row.append(mesh.vertex((-x,-v,y),None))
            if prev and k:
                a,b,c,e=prev[k-1],prev[k],row[k],row[k-1]
                for tri in (((a,b,c),(c,e,a)) if (k+j)%2 else ((a,b,e),(e,b,c))):
                    h=sum(mesh.v[idx][2] for idx in tri)/3
                    mesh.face(tri,tint(h,j,x),smooth=False)
        prev=row

def cordillera(reg):
    # Vary the distance of the ridgeline, and let secondary slopes overlap it.
    # Peaks have individual aspects rather than a stack of circular cross sections.
    m=Kit()
    peaks=[(-79,22,17,17),(-68,25,23,15),(-44,20,13,19),(-34,26,19,16),
           (-6,24,29,24),(4,21,17,22),(24,25,9,20),(46,22,22,18),(65,24,15,24)]
    def spine(x,d,j,rng):
        if j==0:return -1.8
        if j==10:return -9.2-2.6*cos(x*.44)
        roof=max(h*(1-((abs(x-a+.42*(d-b))/w)**1.18+(abs(d-b)/18)**1.19)**.79)
                 for a,b,h,w in peaks)
        crags=sin(x*.69+d*.25)*1.83+sin(x*.24-d*.67)*1.31
        return max(-.4,roof*1.34)+crags*1.28+rng.uniform(-1.7,1.7)+2.1
    def color(y,j,x):
        if j==10:return 'hair'
        if y>15.7+sin(x*.75)*2.6:return 'ivory'
        if y>9+cos(x*1.27)*2.3:return 'skin'
        return 'hair' if y>4 else 'shadow'
    apron(m,106,[0,9,12,15,18,21,24,27,31,34,34],spine,color,867)
    reg.asset('Cordillera',m,'Horizon');reg.put('Cordillera',0,80,dy=-7.2)
    m=Kit()
    def ledge(x,d,j,rng):
        if j==0:return -.52+7.2*min(1,max(0,(51-abs(x))/22))
        if j==5:return -5
        return min(1,d/9)*(4.5+sin(x*.16+d*.29)*3.6+cos(x*.36)*2.5+rng.uniform(-.8,1.8))
    def green(y,j,x):
        if j==5:return 'hair'
        if y>6:return 'skin'
        return 'lips' if sin(x*.39+j*.36)>.047 and j in (1,3,4) else 'shadow'
    apron(m,56,[0,2.1,5.5,9.8,13.5,15],ledge,green,554)
    reg.asset('Foothills',m,'Horizon');reg.put('Foothills',0,80,dy=-7.2)

def dunes(reg):
    m=Kit()
    def wind(x,d,j,rng):
        if j==0:return -.38
        if j==11:return -8
        t=d*.45+x*.092+1.27*cos(x*.125+d*.06)
        ridge=(.5+.5*sin(t))**1.66
        return max(.2,.95+.57*cos(x*.19)+ridge*(3.64+1.24*sin(x*.19))+rng.uniform(-.26,.21))
    def gold(y,j,x):
        if j==11:return 'hair'
        return 'ivory' if y>4.12 else 'skin'
    apron(m,45,[0,3,7,11,15,20,24,29,34,41,49,49],wind,gold,154)
    reg.asset('DuneSea',m,'Horizon');reg.put('DuneSea',0,80)

def cliffs(reg):
    m=Kit()
    def cliff(x,d,j,rng):
        if j==0:return -.6
        if j==6:return -8
        return [0,-.18,.1,.87,1,.71][j]*max(1,5.9+3*sin(x*.26+d*.32)+4.1*cos(x*.14)+rng.uniform(-2,3))
    def marble(y,j,x):
        if j in (1,6):return 'hair'
        return 'skin' if j in (2,3) else 'ivory'
    apron(m,58,[0,1,3.3,5.1,9.5,13,14],cliff,marble,353)
    reg.asset('MarbleCliffs',m,'Horizon');reg.put('MarbleCliffs',0,80)

def islands(reg):
    # A quiet inland sea and a string of windswept pines off the eastern coast.
    m=Kit()
    def tide(x,d,j,rng):return -1.75 if j<3 else -6
    apron(m,36,[0,4,13,13],tide,lambda y,j,x:'hair',816)
    for i,face in enumerate(m.f):
        m.uv[i*3:i*3+3]=[(.22+(m.v[v][1]+13)*.042,m.v[v][0]*.37) for v in face]
    reg.asset('InlandSea',m,'Water');reg.put('InlandSea',0,80)
    from scenery import rock,crown
    m=Kit();g=Random(878)
    for j in range(15):
        x=11*(j-7)+g.uniform(-3,3);y=-g.uniform(6,10)
        h=g.uniform(2.47,5.14)
        rock(m,(x,y,-3.14),g.uniform(3,6.5),g.uniform(2.9,4.6),h,j+4,7)
        if j%3==1:continue
        for k in range(1+j%2):
            a=x+g.uniform(-1,1)
            b=y+g.uniform(-.71,.71)
            t=h+g.uniform(-1,1.3)
            m.bar((a,b,-2.4),(a-.88,b,t),.237,'leather',None,5,.073)
            for l in range(3):
                r=1.8-.36*l
                crown(m,(a-.75+.51*sin(l*4),b,t-.96+.62*l),(r,r,.62),'shadow' if l!=1 else 'lips',6)
    reg.asset('PineIslands',m,'Horizon');reg.put('PineIslands',0,80)

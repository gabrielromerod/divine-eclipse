"""Architecture uses the shared Kit primitives. No reference meshes, images or copied plans."""
from scenery import *

def canopy(m,n,k1,k2,bloom=False):
    m.sweep([(0,0,-.48),(-.08,.11,.6),(.08,.05,1.39),(.04,.09,2.33)],
            [.414,.295,.325,.17],'leather',None,7,False)
    for j in range(n):
        t=2.395*j+.2
        q=V((1.14*cos(t),1.24*sin(t),2.85+j*.201+.57*sin(t*2)))
        m.bar((0,0,1.41+j*.18),q,.185,'leather',None,5,.062,False)
        crown(m,q,(1.25,1.18,.88 if bloom else .82),k1 if j%3 else k2)
        if bloom:crown(m,q+V((.2,.21,.55)),(.77,.73,.49),'ivory',5)
def cottage(m):
    m.slab(0,0,-1.18,4.28,3.6,1.35,'skin')
    m.slab(0,0,.09,4.23,3.51,2.49,'ivory',.081)
    m.slab(0,0,2.49,4.44,3.73,.19,'trim',.018)
    for a in (-1,1):
        m.slab(0,1.79*a,.135,.86,.177,1.65,'cloth')
        m.bar((0,1.78*a,1.77),(0,1.9*a,1.77),.43,'cloth',None,12)
        for x in (-1.35,1.35):
            m.slab(x,1.775*a,.99,.72,.15,.8,'cloth')
            m.slab(x,1.8*a,.97,.83,.26,.099,'skin')
            m.slab(x,1.859*a,1,.062,.055,.814,'ivory',0)
            m.slab(x,1.859*a,1.31,.73,.055,.062,'ivory',0)
        m.slab(2.11*a,0,.09,.16,3.65,2.53,'ivory')
        m.slab(2.18*a,0,.88,.125,.88,.84,'cloth')
        m.box((1.104*a,0,3.067),(2.48,3.98,.19),'copper',None,rot(0,23*a,0),.043)
        for i in range(12):
            y=1.84-i*.334
            m.bar((0,y,3.64),(a*2.27,y,2.68),.068,'black',None,5)
    m.slab(-1.32,-.74,2.84,.55,.54,1.1,'ivory')
    m.slab(-1.32,-.74,3.88,.67,.69,.17,'skin')
def column(m,x,y,h=4.4):
    m.slab(x,y,-3.62,1.24,1.24,3.79,'skin',.046)
    m.disc(.16,.67,.23,'ivory',12,.55,x,y)
    m.disc(.38,.51,h-.67,'ivory',12,.404,x,y)
    for n in range(12):
        t=TAU*n/12
        m.bar((x+.46*cos(t),y+.46*sin(t),.49),(x+.38*cos(t),y+.38*sin(t),h-.36),
              .087,'ivory',None,5,.063,False)
    m.disc(h-.36,.48,.12,'gold',12,.51,x,y)
    m.disc(h-.24,.49,.21,'ivory',12,.69,x,y)
    m.slab(x,y,h-.05,1.37,1.37,.26,'ivory')
    m.block(-x,.08,-y,1.02,7.68,1.02)
def greek(reg):
    reg.common()
    m=Kit()
    for x in [-5.95,-2.92,2.92,5.95]:
        for y in [-5.25,-1.75,1.75,5.25]:
            if max(abs(x),abs(y))>5:column(m,x,y)
    reg.asset('Peristyle',m,r=8.04)
    reg.put('Peristyle',-1,71.26,0,1,.04)
    m=Kit()
    for z,w,k in [(4.57,12,'ivory'),(4.87,12.18,'trim'),(5.21,12.47,'ivory')]:m.slab(0,0,z,w,w,.37,k,.043)
    for s in (-1,1):
        m.panel([(-6.09,6.12*s,5.55),(6.09,6.12*s,5.55),(0,6.12*s,7.59)],'cloth',None,.28,Y)
        m.panel([(-5.18,6.47*s,5.66),(5.18,6.47*s,5.66),(0,6.47*s,7.29)],'trim2',None,.04,Y)
        m.bar((0,6.68*s,6.39),(0,6.42*s,6.39),.607,'gold',None,16)
        m.box((3.14*s,0,6.65),(6.91,13.2,.32),'hair',None,rot(0,18.85*s,0))
        for j in range(20):
            y=(j-9.5)*.681
            m.bar((0,y,7.92),(6.42*s,y,5.73),.104,'ivory' if j in (0,19) else 'skin',None,5)
        for t in (-1,1):
            m.disc(5.64,.25,.92,'gold',6,.066,6.14*s,6.22*t)
        m.slab(0,6.42*s,5.48,13,.32,.184,'gold')
    m.bar((0,-6.71,7.89),(0,6.71,7.89),.164,'gold',None,6)
    reg.asset('Acropolis',m)
    reg.put('Acropolis',-1,71.26,0,1,.04)
    m=Kit();cottage(m)
    reg.asset('WhiteHouse',m,body=(4.27,2.59,3.66))
    m=Kit();column(m,0,0,2.7)
    reg.asset('RuinedShaft',m,r=.69)
    reg.flags([(-8.6,64,15),(6.86,64,-17),(13.35,64,27),(19,51,-38)])
    reg.town(['WhiteHouse'],(-17,41),7,16.5)
    m=Kit();canopy(m,5,'lips','shadow')
    reg.asset('OliveTree',m,'Leaves',(.63,2.27,.63),.39)
    m=Kit()
    m.disc(-.36,.31,3.69,'leather',7,.099)
    for j in range(6):
        t=2.4*j
        crown(m,(.39*cos(t),.39*sin(t),2+j*.52),(.87-j*.04,.76,1.21),'shadow' if j%3 else 'lips',6)
    reg.asset('LaurelTree',m,'Leaves',(.46,2.65,.46),.31)
    reg.scatter(['LaurelTree','OliveTree'],55,(-58,47,-14,77),space=1.91)
    reg.scatter(['RuinedShaft'],14)
    reg.scatter(['OliveTree','OliveTree','LaurelTree'],52)
    reg.scatter(['Outcrop'],48,sc=(.57,1.23))
    from horizons import cliffs
    cliffs(reg)
    for _ in range(28):reg.seed.random()
    m=Kit()
    for j in range(7):crown(m,(j*2-6,sin(2*j),1.32*cos(2*j)),(4.36,4.51,1.9),'ivory',7)
    reg.asset('CloudBank',m,'Cloud')
    for x in range(-71,75,17):
        reg.put('CloudBank',x,86+4*sin(x*.32),34*sin(x*.35),reg.seed.uniform(.51,1.11),reg.seed.uniform(3.42,9.55))
    m=Kit()
    for x,z,r,k in reg.key:
        if k!='Lightning':continue
        # The catalog keeps its original identifier. These are scorched chips
        # embedded in the turf, below step height and clear of the safe roads.
        ash=random.Random(1920+int(x*31+z*87))
        for j in range(14):
            angle=(j+ash.uniform(-.21,.21))*TAU/14
            for n in range(3):
                t=angle+.072*n
                scale=ash.uniform(.113,.223)*(1.4-.27*n)
                radius=r-scale*.45-ash.uniform(.02,.31)
                a=x+radius*cos(t)
                b=z+radius*sin(t)
                if reg.road(a,b)<scale+.037:continue
                h=height(0,a,b)-.038
                m.orb((-a,-b,h),(scale*1.27,scale*.91,scale*.58),
                    'ink' if n!=1 else 'hair',None,5,3,rot(0,11,67-j*26),False)
                if n==0:
                    m.bar((-a-scale*.51,-b,h+scale*.52),(-a,-b+.037,h+scale*.582),.022,'copper',None,4,.008,False)
    reg.asset('StormMark',m,'Cinder');reg.put('StormMark',0,0)
    reg.wildlife([(-34,55),(7,64),(41,61)])
    quilt(reg,'Thyme',lambda m,g,p:plant(m,g,p,5,g.uniform(.31,.82),.12),73)

def eaves(m,z,w,d,h,k='hair'):
    # Hipped roof panels sweep upwards at every corner. Raised ridges continue to the cap.
    for axis in [0,1]:
        for sign in (-1,1):
            def pt(t,r):
                a=(w/2 if not axis else d/2)*sign
                b=d/2 if not axis else w/2
                x=a*(1-.79*r)
                y=t*b*(1-(.76 if axis else .79)*r)
                return V((x if not axis else y,y if not axis else x,
                          z+h*(r*r*.78+.22*r+.27*t**6*(1-r))))
            for i in range(8):
                t=i*.25-1
                for j in range(3):
                    r=j/3
                    pts=[pt(t,r),pt(t+.25,r),pt(t+.25,r+1/3),pt(t,r+1/3)]
                    if (pts[1]-pts[0]).cross(pts[-1]-pts[0]).z<0:pts.reverse()
                    m.face([m.vertex(p,None) for p in pts],k)
                m.bar(pt(t,0),pt(t+.25,0),.072,'skin',None,5)
                m.bar(pt(t,0)-Z*.14,pt(t+.25,0)-Z*.14,.073,'cloth',None,5)
                if i%2==0:
                    for j in range(3):
                        m.bar(pt(t,j/3),pt(t,(j+1)/3),.048,'gold' if i==0 else 'skin',None,5)
    m.slab(0,0,z-.22,w*.95,d*.95,.133,'leather',0)
    m.slab(0,0,z+h-.13,w*.25,d*.25,.21,k)
def lantern(m,p,s):
    x,y,z=p
    for a,r,l,k in [(0,.31,.1,'ink'),(.1,.28,.53,'copper'),(.63,.31,.095,'ink')]:
        m.disc(z+a*s,r*s,l*s,k,9,None,x,y)
    m.disc(z+.27*s,.291*s,.114*s,'ivory',9,None,x,y)
def keep(m,tower=True):
    if tower:
        taper(m,0,0,-1.53,8.35,7.11,3.51,7.41,6.41,'skin')
        for i in range(4):
            w=7.99-i*.18;d=6.89-i*.147
            for a in (-1,1):
                for j in range(6):
                    m.slab((j-2.5)*w/6,a*d/2,.5*i,w/6-.026,.28,.484,'skin' if (i+j)%3 else 'hair')
                    m.slab(a*w/2,(j-2.5)*d/6,.5*i,.28,d/6-.026,.484,'hair' if (i+j)%4==0 else 'skin')
    else:m.slab(0,0,-1.17,4.52,3.76,1.44,'skin')
    for j in range(3 if tower else 1):
        z=2.03+j*2.5 if tower else .23
        w=6.65-1.32*j if tower else 4.07
        d=w*.81
        m.slab(0,0,z,w,d,2.18,'ivory' if tower else 'leather')
        for s in (-1,1):
            for k in range(-2,3):
                x=w*k/5
                m.slab(x,s*d*.505,z+.72,w*.145,.13,1.04,'hair' if tower else 'light',0)
                m.slab(s*w*.505,x*.81,z+.72,.13,d*.145,1.04,'hair' if tower else 'ivory',0)
                m.slab(x,s*d*.528,z+.65,.077,.098,1.22,'leather',0)
                if not tower:m.slab(x+w*.09,s*d*.525,z,.143,.15,2.24,'leather')
            for a in (-1,1):
                m.slab(a*w/2,s*d/2,z,.22,.22,2.26,'cloth')
                if tower:lantern(m,(a*w*.46,s*(d*.5+.44),z+1.4),.91)
            m.slab(0,s*d*.533,z+.64,w+.37,.25,.128,'cloth')
        m.slab(0,0,z+2.03,w+.96,d+.89,.29,'trim2')
        eaves(m,z+2.37,w+2,d+2,1.34)
    if tower:
        m.disc(10.78,.33,1.14,'gold',7,.04)
        m.orb((0,0,11.19),.278,'gold',None,7,4)
        m.block(0,.34,0,8.02,3.55,6.94)
        m.block(0,3.25,0,6.77,2.69,5.57)
def grove(reg):
    # Flexible leaves are traversable. Stout bamboo stems occupy distinct spots at the perimeter.
    g=reg.seed
    japan=reg.i==1
    if japan:
        m=Kit()
        for j in range(5):
            m.disc(j*.78-.21,.138,.803,'lips',6,.11)
            m.disc(j*.78+.51,.15,.07,'edge',6,.143)
        for j in range(12):
            t=j*2.4;v=V((cos(t),sin(t),0))
            frond(m,(0,0,1.9+j*.138),v*g.uniform(.61,.96)+Z*(2.15+j*.17),.18,'lips' if j%2 else 'edge',.33)
        reg.asset('Madake',m,'Leaves',(.22,3.6,.22),.14)
    idx=0
    for x,z,r,k in reg.key:
        if k!='Cover':continue
        # The adjacent wedge may list a site. Use only the region that owns it.
        if z<18 or abs(x)>z:continue
        bamboo=japan and idx%2==0
        m=Kit()
        for j in range(96):
            t=2.4*j;d=math.sqrt((j+.15)/96)*r
            a,b=x+cos(t)*d,z+sin(t)*d
            h=height(reg.i,a,b)
            p=V((-a,-b,h-.08))
            if reg.road(a,b)<-.63:continue
            if bamboo and j>59:
                u=x+cos(t)*(r+1);v=z+sin(t)*(r+1)
                if reg.clear(u,v,.14,1.88,.32):
                    reg.put('Madake',u,v,t*90,g.uniform(.62,1.05))
            for v in range(5 if japan else 4):
                w=V((cos(2.39*v),sin(2.39*v),0))
                l=g.uniform(.87,1.58)
                frond(m,p,p+w*.44+Z*l,.132,'edge' if v%3==0 else 'lips',.21)
            if not japan:
                m.bar(p,p+Z*1.74,.046,'lips',None,4)
                for v in range(5):
                    w=V((cos(2.4*v),sin(2.4*v),0))
                    frond(m,p+Z*1.68,p+w*.45+Z*1.78,.14,'edge',.18)
        # Small arcs identify the edge of cover even across a path.
        for j in range(32):
            angle=TAU*j/32
            ids=[]
            for length,dt in [(r-.095,0),(r,0),(r,.144),(r-.095,.144)]:
                a=x+length*cos(angle+dt);b=z+length*sin(angle+dt)
                ids.append(m.vertex((-a,-b,height(reg.i,a,b)+.10),None))
            m.face(ids,'light')
        name=('BambooBrush' if bamboo else 'SilverGrass' if japan else 'ReedBed')+str(idx)
        reg.asset(name,m,'Grass');reg.put(name,0,0);idx+=1
    assert idx==(6 if japan else 4),idx
def japanese(reg):
    reg.common()
    m=Kit();keep(m)
    reg.asset('Tenshu',m,r=5.36)
    reg.put('Tenshu',1.72,56.79,0)
    m=Kit();keep(m,False)
    reg.asset('Machiya',m,body=(4.41,2.37,3.65))
    m=Kit()
    for s in (-1,1):
        x=s*2.65
        m.disc(-.4,.38,.93,'hair',9,.37,x)
        m.disc(.45,.24,3.74,'cloth',10,.205,x)
        m.disc(3.93,.29,.3,'ink',9,.29,x)
        m.block(-x,1.83,0,.486,4.61,.49)
        m.box((s*3.39,0,4.48),(1.94,.62,.25),'hair',None,rot(0,-s*11,0),.045)
        lantern(m,(s*2,0,2.52),.72)
    m.slab(0,0,3.06,6.72,.38,.33,'cloth')
    m.slab(0,0,4.04,7.62,.5,.31,'cloth')
    m.slab(0,0,4.26,5.16,.62,.28,'hair')
    m.slab(0,0,3.23,.61,.44,.86,'gold')
    reg.asset('VermilionTorii',m,r=3.13)
    reg.put('VermilionTorii',-16,45,-26.565)
    reg.put('VermilionTorii',-17.55,48.1,-26.565)
    m=Kit();canopy(m,6,'copper','ivory',True)
    reg.asset('Sakura',m,'Leaves',(.63,2.3,.66),.39)
    m=Kit()
    m.sweep([(0,0,-.31),(0,0,1.4),(.08,.32,2.51),(.24,.34,4.11)],[.364,.29,.205,.12],'leather',None,7,False)
    for j in range(7):
        t=j*2.4
        top=V((cos(t)*(1.27-j*.17),sin(t)*(1.26-j*.15),2.4+.38*j))
        m.bar((0,0,1.71+j*.29),top,.11,'leather',None,6,.079,False)
        crown(m,top,(1.46-.115*j,1.24-.084*j,.62),'lips' if j%3==0 else 'shadow',7)
    reg.asset('RedPine',m,'Leaves',(.59,2.8,.59),.393)
    a=reg.put('RedPine',39.53,49)
    b=reg.put('Sakura',44.47,49)
    reg.gaps.append(dict(name='Southern path toward Inca',left=a,right=b,x1=45,z1=-42,x2=53,z2=-42))
    reg.flags([(-18,69,-16),(-5,61,-42)])
    grove(reg)
    reg.town(['Machiya'],(23,44),7,16)
    def pond(z):
        return -31+cos(.47*z)*1.24,1.68+2.66*sin((z-44)*.223)**2
    water(reg,'KoiPond',pond,44,61)
    m=Kit()
    for j in range(14):
        z=reg.seed.uniform(45,60)
        x=pond(z)[0]+reg.seed.uniform(-.75,.75)
        if reg.road(x,z)<.7:continue
        m.orb((-x,-z,.146),(.173,.46,.063),'copper' if j%2 else 'ivory',None,7,3)
        m.orb((-x,-z-.14,.187),(.119,.118,.041),'cloth',None,6,3)
        m.relief([(-x,-z+.28),(-x+.173,-z+.65),(-x-.173,-z+.65)],.16,'ivory')
    reg.asset('Koi',m,'Koi');reg.put('Koi',0,0)
    m=Kit()
    m.disc(-.2,.32,2.31,'hair',7,.12)
    lantern(m,(0,0,2.1),1.4)
    m.disc(3,.57,.36,'hair',6,.09)
    reg.asset('Toro',m,'Pulse',(.4,2.65,.4),.32)
    def reserved(x,z):return abs(x-pond(z)[0])<pond(z)[1]+.53 and 44<z<61
    reg.scatter(['Toro'],13,(-43,34,14,74),
                lambda x,z:reserved(x,z) or (x<-12 and z<39),( .8,1))
    reg.scatter(['RedPine','RedPine','Sakura'],48,(22,51,63,77),reserved,space=1.87)
    reg.scatter(['RedPine','Sakura'],74,exclude=reserved)
    reg.scatter(['Outcrop'],39,exclude=reserved,sc=(.52,1.03))
    # Keep the diagonal approach between the cherry trees clear of the pine's nav margin.
    for spot in reg.spots:
        if spot["id"].endswith("_RedPine") and hypot(spot["x"]-57.97,spot["z"]+53.98)<.25:
            spot.update(x=58.81,z=-54.08)
        # The southeast-facing crown previously overlapped the Explorer marker.
        if spot['id'].endswith('_Sakura') and hypot(spot['x']-31.4227,spot['z']-5.6331)<.1:
            spot.update(x=33,z=8.36,y=round(height(1,-8.36,33),4))
    reg.wildlife([(-35,51),(5,67),(39,65)])
    from horizons import islands
    islands(reg)
    quilt(reg,'Sedge',lambda m,g,p:plant(m,g,p,5,g.uniform(.27,.63),.085),72)

def egyptian(reg):
    reg.common()
    m=Kit()
    for s in [-1,1]:
        x=s*5.12
        # Tall paired pylons, flared cavetto cornice and a winged disc across the aperture.
        taper(m,x,0,-1.85,5.55,4.26,8.85,4.47,3.19,'skin')
        m.slab(x,0,.18,5.39,3.98,.35,'hair')
        m.slab(x,0,6.68,4.71,3.4,.51,'trim')
        taper(m,x,0,7.18,4.73,3.43,.62,5.23,4.11,'ivory')
        m.slab(x,0,7.8,5.34,4.23,.2,'gold')
        for a in (-1,1):
            m.box((x,a*1.862,3.62),(3.72,.223,4.78),'cloth',None,rot(a*3.4,0,0),.074)
            for j in (-1,1):
                m.box((x+j*1.65,a*1.979,3.62),(.137,.178,4.77),'gold',None,rot(a*3.4,0,0))
            m.bar((x,a*2.03,4.48),(x,a*1.92,4.48),.846,'gold',None,20)
            for j in range(9):
                t=(j-4)*.283
                m.bar((x+.84*sin(t),a*2.06,4.48-.84*cos(t)),(x+1.53*sin(t),a*2.158,4.48-1.95*cos(t)),
                      .055,'ivory',None,6,.098)
        m.block(-x,2.64,0,5.24,8.4,3.96)
    m.slab(0,0,4.91,6.45,2.78,.78,'trim2')
    m.slab(0,0,5.63,6.45,2.98,.29,'gold')
    for a in (-1,1):
        m.bar((0,a*1.23,5.32),(0,a*1.62,5.32),.71,'copper',None,16)
        for j in range(7):
            for s in (-1,1):
                m.box((s*(j*.21+.76),a*1.44,5.26+.055*j),(.178,.19,.87-j*.088),'gold' if j%2 else 'light',None,rot(0,21*s,0))
    reg.asset('PylonCourt',m,r=8.21)
    reg.put('PylonCourt',12,73)
    m=Kit()
    m.slab(0,0,-1.4,1.93,1.93,2.18,'hair')
    m.slab(0,0,.77,2.13,2.13,.224,'gold')
    taper(m,0,0,1,1.45,1.45,8,.86,.86,'ivory')
    taper(m,0,0,9,.86,.86,1.49,.028,.028,'gold')
    for j in range(6):
        for s in [-1,1]:
            r=.732-j*.039
            m.box((0,s*r,1.68+j*1.11),(.242,.099,.242),'cloth',None,rot(0,45,0))
            m.slab(0,r*s,1.25+j*1.11,.521,.086,.119,'copper',0)
    m.block(0,-.17,0,1.93,2.25,1.93)
    m.block(0,4.2,0,1.28,7.31,1.28)
    reg.asset('SolarObelisk',m,r=1.39)
    reg.put('SolarObelisk',-.7,64.75,0,.87)
    reg.put('SolarObelisk',18.5,60.28,0,.68)
    m=Kit()
    for j in range(24):
        w=39-1.61*j
        taper(m,0,0,j*.96,w,w,.96,w-1.41,w-1.41,'skin' if j<21 else 'gold')
    reg.asset('HorizonPyramid',m,'Horizon')
    reg.put('HorizonPyramid',-4,104,5,.89)
    reg.put('HorizonPyramid',-35,102,-8,.53)
    from horizons import dunes
    dunes(reg)
    for _ in range(27):reg.seed.random()
    m=Kit()
    m.slab(0,0,-1.32,4.23,3.71,1.55,'hair')
    taper(m,0,0,.18,4.24,3.61,2.71,3.96,3.28,'ivory')
    m.slab(0,0,2.8,4.41,3.72,.29,'trim')
    m.slab(0,0,3.13,4.12,3.55,.13,'skin')
    for a in (-1,1):
        m.slab(0,a*1.757,0,1.08,.24,2.29,'ink')
        m.slab(0,a*1.84,2.13,1.56,.44,.34,'cloth')
        m.slab(a*2.04,0,1.37,.27,1.22,.73,'hair')
        for j in range(-2,3):
            m.bar((j*.78,a*1.32,2.64),(j*.78,a*2.13,2.64),.117,'leather',None,6)
        m.slab(a*1.89,0,3.19,.24,3.26,.43,'ivory')
    m.orb((0,-.24,3.23),(1.27,1.3,1.08),'cloth',None,10,4,smooth=False)
    m.disc(4.17,.31,.45,'gold',8,.04)
    reg.asset('RiverHouse',m,body=(4.17,2.91,3.6))
    m=Kit()
    m.sweep([(0,0,-.44),(0,.011,.85),(.16,.01,2.54),(.48,.1,4.15)],[.4,.31,.237,.159],'leather',None,7,False)
    for j in range(9):
        m.disc(.32*j,.338-.013*j,.08,'black',7,.316-.013*j,.012,.021*j)
    for j in range(17):
        d=V((cos(j*2.4),sin(j*2.4),0));q=V((.48,.1,4.07));u=d.cross(Z)
        end=q+d*(2.63-j*.074)+Z*(-1.02+j*.124)
        frond(m,q,end,.412,'lips' if j%3 else 'edge',1.04)
        for a in (-1,1):
            for k in range(3):
                t=.28+k*.204
                c=q.lerp(end,t)+Z*t*(1-t)*3.24
                frond(m,c,c+u*a*(.43-.06*k)+d*.41-Z*.24,.136,'lips',.096)
    for a in (-1,1):m.orb((.48+a*.31,.1,3.83),(.242,.31,.36),'black',None,6,3,smooth=False)
    reg.asset('DatePalm',m,'Leaves',(.61,3.25,.59),.45)
    reg.flags([(-6.8,65,10),(-19.2,65,-10)])
    grove(reg)
    def river(z):return 34.7+cos(z*.239)*2.37+(z-46)*.18,2.16+2.68*math.exp(-((z-61)/6)**2)
    water(reg,'Oasis',river,36,78)
    reg.town(['RiverHouse'],(16,35),7,14.3)
    reg.town(['RiverHouse'],(-30,49),4,21)
    def banks(x,z):return abs(x-river(z)[0])<river(z)[1]+.37 and z>=36
    reg.scatter(['DatePalm'],52,(22,39,55,76),banks,(.71,1.13),1.88)
    reg.scatter(['DatePalm'],31,exclude=banks)
    reg.scatter(['Outcrop'],52,exclude=banks,sc=(.45,1.12))
    for spot in reg.spots:
        if spot['id'].endswith('_DatePalm') and hypot(spot['x']+59.6432,spot['z']+38.4768)<.1:
            spot.update(x=-59.64,z=-43.88,y=round(height(3,-43.88,59.64),4))
    reg.wildlife([(33,55),(12,63),(-27,52)])
    quilt(reg,'OasisGrass',lambda m,g,p:plant(m,g,p,6,g.uniform(.24,.73),.141),56,
          lambda x,z:(22<x<51 and z>36) or reg.seed.random()<.08)

def eclipse(reg):
    # Physical decks contain no overhead structure, so a ground ray never hits a roof.
    for kind,radius in [('AltarDeck',3.52),('TempleDeck',5.56),('CentralDeck',8.3)]:
        m=Kit()
        m.disc(.005,radius,.164,'ink',32 if radius>4 else 20,radius-.12)
        reg.asset(kind,m,'Walk')
        reg.active[kind]=1
    # An open orrery. Keep the four-meter closing circle free and all spokes connected.
    m=Kit()
    m.disc(-.14,.84,.43,'hair',8,.73)
    m.disc(.28,.71,.105,'gold',8,.67)
    m.disc(.37,.56,1.58,'ink',8,.26)
    m.disc(1.93,.39,.19,'gold',8,.46)
    m.hoop((0,0,2.97),.96,.071,'gold',None,24,6)
    m.hoop((0,0,2.97),.77,.042,'light',None,24,6,normal=unit((1,1,.36)))
    m.orb((0,0,2.97),.41,'ink',None,10,6)
    reg.asset('Armillary',m,'Orrery',(.88,2,.88),.83)
    for j in range(4):reg.put('Armillary',*world(j,15.89,15.89),45+90*j)
    m=Kit()
    for j in range(24):
        t=TAU*j/24
        v=V((cos(t),sin(t),0));u=v.cross(Z)
        c=v*9.31+Z*.053
        m.face([m.vertex(p,None) for p in (c+v*.26,c-u*.099,c-v*.26,c+u*.099)],'gold' if j%3 else 'light')
    reg.asset('Meridian',m,'Pulse');reg.put('Meridian',0,0)

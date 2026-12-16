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
    reg.put('Peristyle',-1,71.26,0,1,1.3)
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
    reg.put('Acropolis',-1,71.26,0,1,1.3)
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
    m=Kit()
    for j in range(28):
        rock(m,((j-13.5)*6,-6,-5),5.83,5.6,reg.seed.uniform(8,18),j+7,7)
    reg.asset('MarbleCliffs',m,'Horizon');reg.put('MarbleCliffs',0,81)
    m=Kit()
    for j in range(7):crown(m,(j*2-6,sin(2*j),1.32*cos(2*j)),(4.36,4.51,1.9),'ivory',7)
    reg.asset('CloudBank',m,'Cloud')
    for x in range(-71,75,17):reg.put('CloudBank',x,85,0,reg.seed.uniform(.76,1.23),reg.seed.uniform(4.32,8.9))
    m=Kit()
    for x,z,r,k in reg.key:
        if k!='Lightning':continue
        def point(u,v):return m.vertex((-(x+u),-(z+v),height(0,x+u,z+v)+.11),None)
        for j in range(60):
            t=j*TAU/60
            if reg.road(x+r*cos(t),z+r*sin(t))<-.06:continue
            rr=r-(.23 if j%5==0 else .085)
            b=t+TAU/60
            m.face([point(d*cos(a),d*sin(a)) for d,a in [(rr,t),(r,t),(r,b),(rr,b)]],'light')
        # Lightning sigil and four radial charges are visible before the event.
        for j in range(5):
            t=j*TAU/4
            u,v=(0,0) if j==4 else (cos(t)*3.23,sin(t)*3.23)
            sc=1.05 if j==4 else .32
            if reg.road(x+u,z+v)<0:continue
            for pts in [[(-.1,1.63),(-.83,-.19),(.25,-.19),(.71,1.64)],
                        [(-.41,.28),(.86,.28),(-.5,-1.75)]]:
                m.face([point(u+a*sc,v+b*sc) for a,b in pts],'gold')
    reg.asset('StormMark',m,'Pulse');reg.put('StormMark',0,0)
    reg.wildlife([(-34,55),(7,64),(41,61)])
    quilt(reg,'Thyme',lambda m,g,p:plant(m,g,p,5,g.uniform(.31,.82),.12),73)

"""Extended hero fittings on the shared mesh and armature. Dimensions are in meters."""
from motion import *

H='Head';C='Chest';U='UpperChest';S='Sign';L='LeftHand';R='RightHand'
def wardrobe(g):
    return {
        'Poseidon':dict(skin='CC865A',hair='1B3451',cloth='2254AA',ink='0C2448',gem='2AEAC9',shadow='487C9D',light='B7FAFF',lips='913D34'),
    }.get(g)
def jewel(m,x,y,z,r,w,core='gem',metal='gold',sides=8):
    m.orb((x,y,z),(r,r*.48,r),metal,w,sides,4,smooth=False)
    m.orb((x,y-.018,z),(r*.68,r*.38,r*.68),core,w,sides,4,smooth=False)
def stripe(m,pts,colors,w=U,width=.024):
    for i,k in enumerate(colors):
        m.sweep([(x,y-.004*i,z-i*width*1.68) for x,y,z in pts],[(width,width*.7)]*len(pts),k,w,7,True,Z)
def cuirass(m,wide=False,k='cloth'):
    a=.036 if wide else 0
    m.stack([(1.151,.204,.149,-.004,0,'Spine'),(1.188,.213,.153,-.005,0,'Spine'),
        (1.221,.201,.157,-.012,0,'Spine'),(1.335,.241+a,.182,-.008,0,C),
        (1.37,.248+a,.187,-.011,0,C),(1.415,.27+a,.205,-.006,0,C),
        (1.533,.31+a,.224,-.011,0,duo(C,U,.7)),(1.632,.295+a,.18,-.006,0,U),
        (1.701,.172,.124,-.001,0,U)],['edge','ink',k,'gold','ink',k,k,'trim'],U,16,False)
    for s in (-1,1):
        for j in range(3):
            z=1.211+j*.049
            m.sweep([(0,-.186-j*.01,z-.028),(s*.09,-.171-j*.009,z),
                (s*(.2+j*.009),-.082-j*.009,z+.019)],[.012,.016,.009],
                'gold' if j==0 else 'ink',C,6)
        stripe(m,[(0,-.249,1.525),(s*.138,-.222,1.611),(s*.243,-.116,1.684)],['gold','edge'],U,.018)
def shoulders(m,s,l,size=1,k='cloth'):
    a=l+'UpperArm';w=duo(a,U,.35)
    x=s*.347
    m.stack([(1.49,.136*size,.153,0,x,a),(1.54,.194*size,.195,0,x,a),
        (1.576,.213*size,.21,0,x,w),(1.626,.219*size,.212,0,x,w),
        (1.715,.192*size,.183,0,x,w),(1.79,.123*size,.138,0,s*.319,U),
        (1.815,.067*size,.079,0,s*.312,U)],['ink','gold','trim2',k,'gold','edge'],w,12,False)
def handle(m,start,end,x=-1.045,y=-.049,r=.026,b=S):
    m.bar((x,y,1.64+start),(x,y,1.64+end),r,'ink',b,10)
    for h,k in [(start+.04,'gold'),(-.119,'gold'),(.112,'gold'),(end-.068,'gold')]:
        m.bar((x,y,1.64+h-.023),(x,y,1.64+h+.023),r+.008,k,b,10)
    m.orb((x,y,1.64+start),(r*1.49,r*1.49,r*2.17),'edge',b,8,4,smooth=False)
def hair_back(m,length=.29,bulk=.044,curly=False):
    for i in range(-4,5):
        x=i*.035
        z=2.061-length+.016*abs(i)
        m.sweep([(x*.61,.014,2.122),(x,.117-abs(x)*.32,2.071),(x*1.12,.16-abs(x)*.39,1.91),
              (x*1.14,.171-abs(x)*.42,z+.05),(x*1.21,.155-abs(x)*.45,z)],
              [.031,bulk,bulk*1.15,bulk*.81,.006],'hair',H,7,True,X)
    for s in (-1,1):
        for j in range(3):
            m.sweep([(s*.106,-.075+.032*j,2.094),(s*(.146+.011*j),-.103+j*.055,2.004),
                (s*(.16+.012*j),-.081+.06*j,1.936),(s*(.144+.018*j),.021+.038*j,2.094-length),
                (s*(.202 if curly else .144),.043+j*.035,2.042-length+.021*j)],
                [.032,bulk,bulk*.78,bulk*.83,.004],'hair',H,7,True,Z)
def beard(m,long=.172,k='hair'):
    for s in (-1,1):
        for i in range(4):
            x=s*(.019+.031*i);z=1.784+.031*i
            m.sweep([(x,-.103+.009*i,z+.047),(x,-.147+.012*i,z),
                  (x*1.18,-.161+.014*i,z-.053),(x*.8,-.192+.006*i,z-.72*long),
                  (x*.98,-.217+.009*i,z-long+.005*i)],
                  [.034,.048,.045,.031,.006],k if i%3 else 'shadow',H,7,True,X)
        m.sweep([(s*.002,-.172,1.868),(s*.041,-.181,1.869),(s*.071,-.173,1.841),
             (s*.095,-.161,1.834),(s*.127,-.143,1.873)],[.009,.021,.026,.015,.003],k,H,7)
def regalia_extra(m,g):
    if g=='Poseidon':
        cuirass(m,True)
        jewel(m,0,-.252,1.526,.074,U,'gem','edge')
        for s,l in SIDES:
            shoulders(m,s,l,1.086)
            w=duo(l+'UpperArm',U,.44)
            # Scalloped pauldrons with a convex lip and nacre ribs.
            for j in range(5):
                x=s*(.229+.057*j)
                z=1.766+.046*sin(pi*j/4)-.027*j
                m.sweep([(s*.337,-.205,1.554),(x,-.193,1.667),(x,-.109,z),(x+.038*s,.037,z+.033)],
                    [(.023,.018),(.043,.028),(.044,.037),(.011,.007)],'gem' if j%2 else 'edge',w,7,True,X)
            jewel(m,s*.333,-.218,1.58,.056,w,'light')
            for i in range(3):
                m.sweep([(s*.02,-.247,1.444+.037*i),(s*.16,-.202,1.471+.045*i),
                    (s*.263,-.16,1.513+.049*i)],[.008,.016,.005],'gem' if i==1 else 'gold',C,6)
        # A dark spine gives the luminous tips room against the sky.
        x=-1.045
        handle(m,-.215,.682)
        m.bar((x,-.049,2.199),(x,-.049,2.492),.043,'gold',S,10,.033)
        for i in range(3):
            m.hoop((x,-.049,2.189+.043*i),.043,.011,'edge',S,12,5,Z)
        for s in (-1,1):
            m.sweep([(x,-.049,2.253),(x+s*.149,-.049,2.322),(x+s*.207,-.049,2.397),
                 (x+s*.206,-.049,2.512)],[.041,.037,.028,.018],'gold',S,8,False)
            m.sweep([(x,-.079,2.283),(x+s*.125,-.077,2.343),(x+s*.174,-.073,2.391)],
                [.015,.014,.004],'gem',S,6)
        for j in (-1,0,1):
            u=x+.206*j;v=2.481-.018*abs(j);tip=2.845-.158*abs(j)
            m.panel([(u-.073,-.074,v-.048),(u-.041,-.074,v+.096),(u+.03*j,-.074,tip),
                    (u+.041,-.074,v+.096),(u+.073,-.074,v-.048),(u,-.074,v+.014)],'edge',S,.05)
            m.sweep([(u,-.09,v-.008),(u,-.089,v+.081),(u+.03*j,-.078,tip)],
                [.027,.025,.002],'gem',S,6,False)
        jewel(m,x,-.085,2.329,.065,S,'light')
    else:extra_body(m,g)
def head_extra(m,g):
    if g=='Poseidon':
        hair_back(m,.306,.05,True)
        beard(m)
        for j in range(-3,4):
            x=.038*j
            m.sweep([(x*.77,-.081,2.04),(x,-.118,2.113),(x*1.2,-.022,2.19-.02*abs(j)),
                (x*1.25,.112,2.151),(x*1.34,.159,2.202-.013*abs(j))],
                [.034,.052,.059,.033,.003],'hair' if j%2 else 'shadow',H,8,True,X)
        m.stack([(1.991,.161,.171,-.005),(2.011,.176,.186,-.005),(2.058,.162,.178,-.005)],['edge','gold'],H,16,False)
        for j in range(-3,4):
            t=j*.46;x=.17*sin(t);y=-.176*cos(t)-.012
            h=.213 if j==0 else .12 if abs(j)==1 else .162 if abs(j)==2 else .232
            m.sweep([(x,y,2.014),(x*1.12,y,2.079),(x*1.43,y+.06,2.049+h)],
                    [(.046,.022),(.034,.019),(.002,.002)],'gold',H,7,False,X)
        jewel(m,0,-.209,2.034,.038,H,'gem','edge')
    else:extra_head(m,g)

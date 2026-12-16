"""Extended hero fittings on the shared mesh and armature. Dimensions are in meters."""
from motion import *

H='Head';C='Chest';U='UpperChest';S='Sign';L='LeftHand';R='RightHand'
def wardrobe(g):
    return {
        'Poseidon':dict(skin='CC865A',hair='1B3451',cloth='2254AA',ink='0C2448',gem='2AEAC9',shadow='487C9D',light='B7FAFF',lips='913D34'),
        'Ares':dict(skin='B86840',hair='581C1B',shadow='B93026',ink='192344',cloth='26499E',gem='F56235',copper='C26734'),
        'Athena':dict(skin='E89C68',hair='532A23',shadow='813923',cloth='325FD2',gem='67E8FE',light='E7FBFF',lips='AC4540'),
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

def greek_helm(m,ares):
    # A raised crest has a stronger vertical read. The open cheeks on Athena
    # leave the face lit. Ares has a dark inset visor under a short brow guard.
    m.stack([(1.989,.164,.178,-.003),(2.017,.183,.191,-.003),(2.046,.182,.19),
        (2.11,.158,.166),(2.154,.11,.122),(2.176,.051,.072)],['edge','trim2','gold','gold','edge'],H,18,False)
    for s in (-1,1):
        m.panel([(s*.155,-.069,2.058),(s*.18,.033,2.031),(s*.159,.086,1.858),
                 (s*.135,-.039,1.756),(s*.119,-.155,1.803),(s*.1,-.162,1.912)],'gold',H,.034)
        m.sweep([(s*.128,-.157,1.805),(s*.122,-.173,1.915),(s*.142,-.119,2.027)],
            [.009,.017,.011],'edge',H,6)
        jewel(m,s*.154,-.11,1.998,.035,H,'gem')
        if ares:
            m.panel([(s*.009,-.183,1.959),(s*.065,-.172,1.993),(s*.149,-.105,2.001),
                (s*.13,-.104,1.875),(s*.058,-.155,1.861),(s*.03,-.161,1.912),(s*.102,-.151,1.957),
                (s*.068,-.182,1.966)],'ink',H,.014)
            m.sweep([(0,-.191,1.969),(s*.072,-.187,1.99),(s*.156,-.128,2.01)],
                [.021,.024,.031],'gold',H,6,False)
        else:
            for j in range(3):
                p=(s*(.19+j*.032),.08+j*.053,2.256-j*.09)
                m.sweep([(s*.154,-.084,1.981),(s*(.187+j*.014),.006,2.069-.034*j),p],
                    [(.024,.013),(.052,.021),(.004,.003)],'ivory' if j%2==0 else 'gold',H,6,False,Y)
    if ares:
        m.panel([(0,-.225,1.846),(-.035,-.198,1.976),(0,-.191,2.051),(.035,-.198,1.976)],'gold',H,.048)
        jewel(m,0,-.199,2.044,.03,H,'gem')
    else:jewel(m,0,-.207,2.024,.05,H,'gem','gold')
    start=-.81;length=3.34
    def crest(t,r):return (0,.187*sin(t)*r,2.024+.159*cos(t)*r)
    m.orb((0,.025,2.152),(.048,.125,.075),'gold',H,10,4,smooth=False)
    pts=[crest(start+length*j/15,1.06) for j in range(16)]
    m.sweep(pts,[(.046,.039)]*16,'ink' if ares else 'gold',H,8,True,X)
    for j in range(16):
        t=start+length*j/16
        r=1.94-.17*sin(t) if ares else 1.354
        m.sweep([crest(t,1.05),crest(t+.049,1.24),crest(t+.103,r)],
            [(.029,.027),(.042,.039),(.053 if ares else .044,.042)],
            ('shadow' if j%4 else 'hair') if ares else ('cloth' if j%2 else 'ink'),H,6,False,X)
    for side in (-1,1):
        m.sweep([(side*.041,y,z) for _,y,z in pts],.01,'edge',H,5)
def sword(m,storm=False):
    x=-1.045
    handle(m,-.173,.228)
    y=-.049
    m.sweep([(x-.183,y,1.856),(x-.122,y,1.792),(x,y,1.789),(x+.09,y,1.81),(x+.168,y,1.88)],
        [.006,.023,.034,.024,.007],'gold',S,8)
    jewel(m,x,-.078,1.795,.046,S)
    rows=[(1.802,.056,0),(1.982,.044,.008),(2.228,.07,.017),(2.382,.078,.019),
        (2.544,.001,-.055)] if not storm else [(1.802,.044,.0),(2.008,.042,0),(2.27,.038,.022),
        (2.538,.032,.069),(2.661,.001,.125)]
    m.stack([(z,a,.021 if a>.01 else .002,y,x+e) for z,a,e in rows],'ivory',S,4,False)
    m.sweep([(x+e,y-.019,z) for z,a,e in rows],
        [.018,.018,.016,.014,.001],'cloth' if not storm else 'ink',S,5,False)
    for s in (-1,1):
        m.sweep([(x+a*s+e,y,z) for z,a,e in rows],
            [.008,.007,.008,.008,.001],'edge' if s==1 else 'light',S,5)
def spear(m):
    handle(m,-.202,.858,r=.022)
    x=-1.045
    m.sweep([(x,-.049,2.373),(x,-.049,2.449),(x,-.049,2.482)],
        [.025,.055,.039],'gold',S,8,False)
    m.stack([(2.464,.031,.026,-.049,x),(2.546,.09,.048,-.049,x),(2.795,.003,.003,-.049,x)],'light',S,4,False)
    for s in (-1,1):
        m.sweep([(x,-.056,2.437),(x+.103*s,-.056,2.54),(x+.043*s,-.056,2.635)],
            [.016,.014,.003],'gold',S,6)
    jewel(m,x,-.088,2.515,.028,S,'gem')
def extra_body(m,g):
    if g=='Ares':
        cuirass(m,False,'ink')
        for s,l in SIDES:
            arm=l+'UpperArm'
            for j in range(3):
                x=s*(.316+.047*j);z=1.651-.046*j
                m.stack([(z-.096,.121,.137,.01,x),(z-.062,.128,.167,0,x),
                  (z+.045,.144,.164,.003,x),(z+.095,.061,.119,.02,x)],
                   ['edge','gold' if j==0 else 'cloth','copper'],arm,10,False)
            for i in range(4):
                b=l+'UpperLeg'
                x=s*(.178+i*.043)
                m.sweep([(x,-.119+.031*i,.996),(x+s*.019,-.124+.026*i,.895),
                       (x+s*.026,-.149+.029*i,.766+.009*i)],
                       [(.023,.016),(.024,.018),(.014,.015)],'shadow' if i%2 else 'gold',b,6,False)
            m.sweep([(0,-.249,1.413),(s*.153,-.217,1.455),(s*.251,-.142,1.534)],
                [.01,.027,.01],'copper',C,6)
        stripe(m,[(-.229,-.14,1.66),(-.117,-.234,1.557),(.021,-.266,1.475),(.14,-.175,1.363),(.2,-.105,1.305)],
            ['shadow','hair'],C,.029)
        jewel(m,0,-.278,1.491,.061,U,'gem')
        sword(m)
    elif g=='Athena':
        spear(m)
        for s,l in SIDES:
            a=l+'UpperArm'
            m.stack([(1.506,.123,.138,0,.349*s,a),(1.538,.151,.166,0,.338*s,a),
                (1.602,.168,.182,0,.331*s,a),(1.714,.129,.133,0,.294*s,duo(a,U,.665)),
                (1.741,.071,.106,0,.26*s,U)],['gold','trim','ivory','gold'],U,11,False)
            stripe(m,[(0,-.231,1.408),(s*.114,-.196,1.515),(s*.204,-.139,1.621),(s*.256,-.039,1.732)],
                ['gold','cloth','ivory'],U,.034)
            for i in range(4):
                m.sweep([(s*.166,-.132,1.599+i*.017),(s*.294,-.167,1.614+i*.028),
                         (s*.476,-.048,1.556+i*.071)],
                        [(.019,.019),(.026,.021),(.006,.004)],'edge' if i==0 else 'ivory',U,6,False,Z)
        jewel(m,0,-.249,1.421,.081,C,'ink')
        for s in (-1,1):m.orb((s*.026,-.279,1.422),(.014,.009,.014),'light',C,6,3)
        # A round aegis on the outside of the forward bracer.
        center=V((.842,-.201,1.643))
        for i in (-1,1):
            pt=center+X*(i*.07)
            m.bar(pt+Y*.148,pt,.037,'leather','LeftLowerArm',8,.025)
            m.bar(pt+Y*.065,pt,.033,'gold','LeftLowerArm',7,.043)
        m.bar(center-Y*.039,center+Y*.021,.237,'cloth','LeftLowerArm',24,smooth=False)
        for r,k in [(.231,'edge'),(.185,'gold'),(.078,'light')]:
            m.hoop(center-Y*.044,r,.013,k,'LeftLowerArm',20,5)
        for j in range(8):
            t=TAU*j/8
            m.bar(center-Y*.047+(X*sin(t)+Z*cos(t))*.084,center-Y*.047+(X*sin(t)+Z*cos(t))*.165,
                .017,'gold','LeftLowerArm',5,.004)
        jewel(m,.842,-.261,1.643,.061,'LeftLowerArm','gem')
    else:realm_body(m,g)
def extra_head(m,g):
    if g in ('Athena','Ares'):
        hair_back(m,.173 if g=='Ares' else .326,.037)
        greek_helm(m,g=='Ares')
        if g=='Athena':
            for s in (-1,1):
                m.sweep([(s*.134,.043,1.9),(s*.129,-.054,1.794),(s*.137,-.119,1.715),
                      (s*.173,-.148,1.638)],[.035,.039,.028,.006],'hair',H,8)
    else:realm_head(m,g)

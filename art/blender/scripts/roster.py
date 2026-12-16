"""Extended hero fittings on the shared mesh and armature. Dimensions are in meters."""
from motion import *

H='Head';C='Chest';U='UpperChest';S='Sign';L='LeftHand';R='RightHand'
def wardrobe(g):
    return {
        'Inti':dict(ink='704117',cloth='EFA727',light='FFF0A1',skin='F1BB45',shadow='6F360F',
                    hair='8D4C16',ivory='FFE597',copper='A65715',leather='895017',gem='FFDE73',
                    edge='FFF4B0',lips='C36A16',gold='FBC44A',black='4A260D',trim='C07413',trim2='7F4211'),
        'Poseidon':dict(skin='CC865A',hair='1B3451',cloth='2254AA',ink='0C2448',gem='2AEAC9',shadow='487C9D',light='B7FAFF',lips='913D34'),
        'Ares':dict(skin='B86840',hair='581C1B',shadow='B93026',ink='192344',cloth='26499E',gem='F56235',copper='C26734'),
        'Athena':dict(skin='E89C68',hair='532A23',shadow='813923',cloth='325FD2',gem='67E8FE',light='E7FBFF',lips='AC4540'),
        'Horus':dict(skin='9B613D',ink='0B3453',shadow='B92D2A',cloth='137F90',gem='EC6819',light='FFF5AB',copper='BE4732'),
        'Anubis':dict(skin='1B1B2A',hair='242539',ink='11182B',cloth='067879',shadow='343449',gem='2CE8BF',light='FFCD64',lips='302034'),
        'Neith':dict(skin='9D593C',hair='101327',ink='0C283C',cloth='057F88',shadow='C02B2E',gem='E87025',light='FFE899',lips='99312D'),
        'Raijin':dict(skin='AA392A',hair='FFEBCB',ink='3B1533',shadow='9C1C29',cloth='B32132',gem='39CEEB',light='C6F7FF',lips='6C231F'),
        'Susanoo':dict(skin='DA8754',hair='182238',ink='221942',shadow='205B80',cloth='B8223E',gem='49CADD',light='EDFAFF',lips='78291F'),
        'Tsukuyomi':dict(skin='F6C29E',hair='251733',shadow='615380',ink='361337',cloth='8E294B',gem='DDC4FE',light='FAF8FF',gold='CCD4FC',edge='FFF2CE',lips='9C4441'),
        'Viracocha':dict(skin='A9633D',hair='B6A58F',ink='433225',shadow='58453B',cloth='A22415',gem='389970',light='FFE49D',ivory='DFD3B9',lips='733C27'),
        'Supay':dict(skin='914A32',hair='221D1A',ink='192723',cloth='87261B',gem='3EBD7F',light='FCE789',copper='B14D22',shadow='504630',lips='76372D'),
        'Pachamama':dict(skin='AD613F',hair='261B14',ink='422A1D',shadow='376746',cloth='2D7957',gem='78BC55',light='E5F5AE',gold='EFAA31',edge='FFDE93',lips='883021',ivory='DFC598'),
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
def walking_staff(m,end,x=-1.045,y=-.049,r=.026,b=S):
    # Length is measured from the socket to the bottom of the ferrule.
    handle(m,-1.077,end,x,y,r,b)
    m.bar((x,y,.49),(x,y,.649),r*.85,'gold',b,9,r*1.32,False)
    for z in (.525,.783,1.093,1.275):
        m.bar((x,y,z),(x,y,z+.044),r*1.18,'edge' if z<.7 else 'gold',b,9)
    m.bar((x,y,.993),(x,y,1.242),r*1.06,'trim',b,9)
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
        walking_staff(m,.682)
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
    rows=[(1.802+(z-1.802)*1.23,a,e) for z,a,e in rows]
    m.stack([(z,a,.021 if a>.01 else .002,y,x+e) for z,a,e in rows],'ivory',S,4,False)
    if storm:
        # Twin blue waterlines climb the blade recovered from the river serpent.
        # Cloud curls around the guard keep the silhouette readable when raised.
        for s in (-1,1):
            pts=[(x+e+s*a*.51*sin(j*2.16+.38),y-.024,z) for j,(z,a,e) in enumerate(rows)]
            m.sweep(pts,[.008,.013,.009,.009,.001],'gem',S,6,False)
            m.sweep([(x+.06*s,y,1.792),(x+.162*s,y,1.807),(x+.205*s,y,1.865),
                     (x+.202*s,y,1.933),(x+.146*s,y,1.919),(x+.134*s,y,1.884)],
                    [.025,.032,.027,.019,.012,.002],'light',S,7,True,Y)
        m.hoop((x,y,1.831),.078,.016,'ink',S,15,5,Z)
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
        # LeftSign carries the shield across the bracer. Humanoid splits
        # wrist twist over the forearm and would turn its face away on impact.
        center=V((1.045,-.211,1.64))
        handle=V((1.045,-.049,1.64))
        m.bar(handle-Z*.102,handle+Z*.102,.021,'leather','LeftSign',9)
        for i in (-1,1):
            pt=center+Z*(i*.101)
            m.bar(pt+Y*.162,pt,.019,'leather','LeftSign',8,.025)
            m.bar(pt+Y*.061,pt,.031,'gold','LeftSign',7,.041)
        m.bar(center-Y*.039,center+Y*.021,.237,'cloth','LeftSign',24,smooth=False)
        for r,k in [(.231,'edge'),(.185,'gold'),(.078,'light')]:
            m.hoop(center-Y*.044,r,.013,k,'LeftSign',20,5)
        for j in range(8):
            t=TAU*j/8
            m.bar(center-Y*.047+(X*sin(t)+Z*cos(t))*.084,center-Y*.047+(X*sin(t)+Z*cos(t))*.165,
                .017,'gold','LeftSign',5,.004)
        jewel(m,1.045,-.271,1.64,.061,'LeftSign','gem')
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

def broad_collar(m,anubis=False):
    # Concentric faience bars descend around the throat. Follow the cuirass in profile.
    for i,k in enumerate(['gold','cloth','light','gold','ink','edge']):
        a=.162+.0235*i;h=1.655-.043*i
        rows=[(a*sin(j*.245),-(.172+.012*i)*cos(j*.245)-.029+.009*abs(j),h+(.002+.00117*i)*j*j) for j in range(-6,7)]
        m.sweep(rows,[(.026,.016)]*len(rows),k,U,6,True,Z)
    for j in range(-4,5):
        z=1.413+.009*j*j
        m.sweep([(.067*j,-.262+.008*j*j,z+.047),(.067*j,-.25+.008*j*j,z-.01),
                (.056*j,-.183+.006*j*j,z-.106)],
                [.012,.031,.003],'gem' if j%2 else 'gold',C,6,False)
    jewel(m,0,-.275,1.468,.064,C,'gem')
def balance(m):
    x=-1.045;y=-.049
    walking_staff(m,.548)
    m.hoop((x,y,2.259),.089,.021,'gold',S,18,6)
    m.orb((x,y,2.258),.054,'gem',S,8,4,smooth=False)
    m.bar((x-.245,y,2.148),(x+.245,y,2.148),.022,'gold',S,8)
    for s in [-1,1]:
        u=x+s*.196
        for j in (-1,1):
            m.bar((u,y,2.141),(u+.069*j,y,1.962),.007,'edge',S,5)
        m.stack([(1.908,.019,.019,y,u),(1.94,.071,.071,y,u),(1.97,.087,.087,y,u)],['gold','edge'],S,10,False)
        m.orb((u,y,1.975),.027,'gem',S,7,4)
def realm_body(m,g):
    if g=='Horus':
        cuirass(m,True,'ink')
        for s,l in SIDES:
            shoulders(m,s,l,1.03)
            # Lifted winglets extend the pauldron. A darker second rank separates each tip.
            w=U
            for j in range(5):
                x0=.239+j*.033
                m.sweep([(s*x0,.082,1.706-j*.013),(s*(.334+.023*j),.139,1.793-j*.018),
                    (s*(.501+.029*j),.185,1.903-j*.04),(s*(.595+.024*j),.233,2.11-j*.067)],
                    [(.032,.021),(.059,.035),(.049,.028),(.002,.002)],
                    ['ivory','edge','cloth','gold','ivory'][j],w,7,False,Z)
            for j in range(3):
                m.orb((s*(.266+j*.064),-.208,1.673-j*.043),(.039,.024,.069-.009*j),
                    'edge' if j!=1 else 'gem',duo(l+'UpperArm',U,.48),7,4,rot(0,s*-19,0),False)
        broad_collar(m)
        # Long straight falcon blade, raised central rib and gilded shoulders.
        handle(m,-.194,.217)
        x=-1.045;y=-.049
        m.stack([(z,w,.024 if w>.01 else .003,y,x) for z,w in
              [(1.811,.066),(1.886,.082),(2.362,.065),(2.621,.058),(2.84,.001)]],'ivory',S,4,False)
        for side in (-1,1):
            m.sweep([(x,y+side*.023,z) for z in (1.813,1.898,2.42,2.63,2.825)],
                   [.018,.024,.013,.009,.001],'gold',S,5,False)
            m.sweep([(x,y,1.791),(x+.094*side,y,1.823),(x+side*.171,y,1.888),(x+side*.203,y,1.956)],
                    [(.03,.037),(.042,.026),(.027,.02),(.002,.001)],'gold',S,8,False,Y)
            for j in range(3):
                r=.062+.035*j
                m.sweep([(x+side*r,y-.015,1.803+j*.02),(x+side*(r+.053),y-.012,1.812+j*.018),
                         (x+side*(r+.083),y-.013,1.841+j*.018)],
                        [.024,.022,.002],'ink' if j==1 else 'cloth',S,5,False)
        jewel(m,x,y-.038,1.814,.052,S,'gem')
    elif g=='Anubis':
        # Votive apron and striped stole, set against ink-black sleeves.
        for s,l in SIDES:
            arm=l+'UpperArm'
            for j in range(3):
                m.stack([(1.525+j*.055,.141,.164,.001,s*(.384-j*.034)),
                         (1.548+j*.055,.15,.17,.005,s*(.387-j*.034)),
                         (1.624+j*.059,.101,.147,.008,s*(.358-j*.029))],
                    ['edge','ink' if j%2 else 'cloth'],duo(arm,U,.36),12,False)
            pts=[(s*.211,-.126,1.539),(s*.136,-.163,1.281),(s*.081,-.168,1.146)]
            m.sweep(pts,[(.068,.019),(.049,.027),(.034,.021)],'trim',U,8,False,X,[U,'Spine','Hips'])
            m.sweep([(s*.266,-.09,1.64),(s*.291,.046,1.812),(s*.443,.155,1.97)],
                     [.042,.063,.003],'edge',U,7,False,X)
            for j in range(3):
                m.sweep([(s*(.078+.066*j),.106,1.6),(s*(.113+.055*j),.153,1.49),
                      (s*(.131+.052*j),.203,1.142+.072*j)],
                      [.048,.073,.004],'gold' if j==1 else 'cloth',C,7,False)
        broad_collar(m,True);balance(m)
    elif g=='Neith':
        for s,l in SIDES:
            a=l+'UpperArm'
            m.stack([(1.523,.105,.153,0,s*.347,a),(1.557,.135,.163,0,s*.336,a),
                     (1.677,.14,.139,0,s*.303,duo(a,U,.64)),(1.727,.087,.123,.013,s*.303,U)],
                    ['gold','trim','ink'],a,12,False)
            stripe(m,[(s*.238,-.101,1.681),(s*.119,-.21,1.573),(0,-.239,1.481),
                       (-s*.078,-.192,1.393),(-s*.172,-.119,1.254)],
                   ['gold','shadow','cloth'],C,.017)
            for j in range(3):
                m.sweep([(s*.201,-.106,1.01),(s*.24,-.089,.943),(s*(.269+.024*j),-.062+j*.054,.71-.033*j)],
                     [(.023,.027),(.031,.046),(.013,.003)],'gold' if j==1 else 'cloth',l+'UpperLeg',6,False)
        jewel(m,0,-.244,1.469,.065,C,'gem')
        bow(m)
    else:pacific_body(m,g)
def realm_head(m,g):
    if g=='Horus':
        # Two crowns rise above the bright falcon. No solar disc on this version.
        m.stack([(2.069,.135,.13),(2.166,.158,.157,.009),(2.202,.16,.168,.015)],
            ['shadow','gold'],H,14,False)
        m.stack([(2.178,.116,.114),(2.285,.114,.112),(2.372,.077,.084,-.022),
            (2.406,.05,.056,-.038),(2.438,.032,.038,-.044)],'ivory',H,14)
        m.orb((0,-.043,2.431),.046,'edge',H,10,4)
        m.panel([(-.111,.099,2.104),(-.098,.112,2.397),(0,.104,2.427),
              (.098,.112,2.397),(.111,.099,2.104)],'shadow',H,.048)
        m.sweep([(0,-.163,2.049),(0,-.147,2.163),(0,-.166,2.232),(0,-.203,2.22)],
                [.012,.043,.033,.011],'gold',H,7)
        jewel(m,0,-.193,2.146,.026,H)
    elif g=='Anubis':
        m.stack([(1.754,.069,.079,-.04),(1.801,.124,.131,-.026),
            (1.921,.154,.166,-.032),(2.024,.143,.147,-.004),(2.105,.08,.081,0)],'skin',H,14)
        # Long, gently tapered muzzle. Eyes set on the side planes.
        m.sweep([(0,-.095,1.906),(0,-.206,1.906),(0,-.297,1.89),(0,-.357,1.893)],
               [(.117,.086),(.083,.059),(.056,.047),(.043,.038)],'ink',H,9,False,X)
        m.sweep([(0,-.069,1.812),(0,-.236,1.819),(0,-.325,1.845)],[.072,.039,.021],'hair',H,8,False,X)
        m.orb((0,-.356,1.903),(.047,.027,.033),'black',H,9,4,smooth=False)
        for s in (-1,1):
            m.sweep([(s*.081,.032,2.002),(s*.102,.042,2.124),(s*.129,.058,2.29),(s*.147,.064,2.428)],
                [(.062,.063),(.069,.055),(.049,.031),(.008,.007)],'ink',H,9,False,X)
            m.panel([(s*.065,-.016,2.105),(s*.14,-.011,2.149),(s*.145,.044,2.383),(s*.101,.002,2.258)],'gold',H,.015)
            m.sweep([(s*.065,-.041,2.025),(s*.109,.008,2.134),(s*.141,.049,2.391)],
                [.014,.021,.003],'copper',H,6)
            q=rot(0,s*-19,s*31)
            m.orb((s*.086,-.172,1.96),(.06,.019,.028),'gold',H,10,5,q)
            m.orb((s*.081,-.187,1.96),(.042,.019,.018),'light',H,9,4,q)
            m.orb((s*.078,-.209,1.96),(.009,.009,.018),'black',H,6,4,q)
            m.sweep([(s*.027,-.196,1.978),(s*.089,-.174,1.988),(s*.171,-.088,2.033)],
                [.009,.019,.003],'edge',H,7)
            m.sweep([(s*.132,-.074,1.959),(s*.081,-.167,1.916),(s*.118,-.118,1.835)],
                [.014,.013,.005],'gold',H,6)
            m.hoop((s*.157,-.022,1.842),.057,.012,'gold',H,18,5)
            for j in range(5):
                m.sweep([(s*.131,.045*j,2.014-j*.018),(s*.161,.047*j,1.843),(s*.211,.03+j*.039,1.683)],
                       [(.042,.026),(.049,.041),(.047,.035)],'cloth' if j%2 else 'gold',H,6,False,Y)
        m.stack([(2.012,.142,.143,-.006),(2.041,.144,.143,-.007),(2.071,.111,.109)],
            ['gold','trim'],H,14,False)
        jewel(m,0,-.158,2.037,.034,H,'gem')
    elif g=='Neith':
        for s in (-1,1):
            for j in range(7):
                x=s*(.131+.009*cos(j))
                m.sweep([(s*.082,-.046+j*.019,2.078),(x,-.084+.036*j,1.976),(x*1.19,-.079+.036*j,1.827),
                    (x*1.29,-.062+.033*j,1.686+.014*j),(x*1.27,-.059+.034*j,1.657+.014*j)],
                    [.029,.033,.032,.029,.026],['hair','hair','hair','gold'],H,7,False)
            m.hoop((s*.166,-.079,1.82),.044,.01,'gold',H,14,5)
            m.orb((s*.169,-.098,1.772),(.022,.019,.035),'gem',H,7,4,smooth=False)
        m.stack([(1.991,.159,.162,-.005),(2.017,.17,.183,-.004),(2.056,.182,.18),
                (2.118,.153,.155),(2.194,.158,.146),(2.213,.16,.148)],['edge','trim2','shadow','shadow','gold'],H,14,False)
        m.panel([(-.118,.058,2.156),(-.098,.091,2.421),(.098,.091,2.421),(.118,.058,2.156)],'shadow',H,.065)
        m.sweep([(0,-.174,2.034),(0,-.156,2.139),(0,-.201,2.265),(0,-.269,2.306),
           (0,-.288,2.25),(0,-.255,2.244)],[.019,.015,.013,.018,.015,.006],'gold',H,7)
        jewel(m,0,-.185,2.032,.043,H,'gem')
    else:pacific_head(m,g)

def bow(m):
    x=-1.045;y=-.045;z=1.64
    handle(m,-.212,.217,r=.024)
    for s in (-1,1):
        m.sweep([(x,y,z+s*.091),(x,y-.061,z+s*.205),(x,y-.071,z+s*.302),
            (x,y-.012,z+s*.455),(x,y+.131,z+s*.59),(x,y+.153,z+s*.655)],
            [(.024,.027),(.034,.047),(.026,.064),(.021,.051),(.016,.028),(.011,.009)],
            ['gold','shadow','ink','trim','edge'],S,9,False,X)
        for j in (-1,1):
            m.sweep([(x+j*.034,y-.016,z+s*.147),(x+j*.041,y-.083,z+s*.274),
                 (x+j*.031,y-.066,z+s*.383),(x+j*.018,y+.112,z+s*.605)],
                 [.011,.015,.013,.006],'gold',S,6)
        m.sweep([(x,y-.084,z+s*.171),(x,y-.169,z+s*.248),(x,y-.193,z+s*.372)],
                 [.022,.031,.003],'edge',S,7)
        m.orb((x,y-.123,z+s*.259),(.038,.036,.047),'gem',S,7,4,smooth=False)
    # The resting string is always present, including the frame after release.
    # Thread carries the knot and arrow so a spring can deflect the centre
    # without moving the two tied tips. Nock reveals only the arrow.
    start=len(m.v)
    knot=V((x+.047,y+.153,z+.104))
    m.sweep([(x,y+.153,z-.648),knot,(x,y+.153,z+.648)],
            [.008,.009,.008],'light',S,7,True,X,[S,'Thread',S])
    m.pull=list(range(start+7,start+14))
    start=len(m.v)
    m.orb(knot,.016,'light','Thread',7,4)
    m.pull.extend(range(start,len(m.v)))
    start=len(m.v)
    point=knot-Y*.909
    m.bar(knot,point,.009,'edge','Thread',7)
    m.bar(point,point-Y*.122,.039,'gold','Thread',6,.001,False)
    for s in (-1,1):
        m.panel([knot-Y*.049,knot-Y*.024+Z*(s*.037),
                 knot-Y*.137+Z*(s*.024),knot-Y*.176],'cloth','Thread',.007,X)
    m.arrow=range(start,len(m.v))
    m.knot=knot

def expression(obj,m,rig,g):
    if g!='Neith':return
    data=obj.data
    arrow={i:data.vertices[i].co.copy() for i in m.arrow}
    for i,p in arrow.items():data.vertices[i].co=m.knot+(p-m.knot)*.0004
    obj.shape_key_add(name='Basis')
    key=obj.shape_key_add(name='Draw')
    for i in [*m.pull,*m.arrow]:key.data[i].co+=Y*.385
    nock=obj.shape_key_add(name='Nock',from_mix=False)
    for i,p in arrow.items():nock.data[i].co=p
    for shape,prop in [(key,'draw'),(nock,'nock')]:
        rig[prop]=0.0
        curve=shape.driver_add('value')
        driver=curve.driver;driver.type='AVERAGE'
        variable=driver.variables.new();variable.name=prop;variable.type='SINGLE_PROP'
        variable.targets[0].id=rig;variable.targets[0].data_path='["'+prop+'"]'

def drum(m,p,r):
    # A lacquered taiko shell. Paint the whorls into shallow front relief.
    p=V(p)
    m.bar(p-Y*.065,p+Y*.065,r,'cloth',U,12,smooth=False)
    for s in (-1,1):
        a=p+Y*(s*.066)
        m.bar(a,a+Y*(s*.021),r*1.02,'gold',U,12,smooth=False)
        m.bar(a+Y*(s*.019),a+Y*(s*.024),r*.878,'ivory' if s<0 else 'ink',U,12,smooth=False)
        for j in range(3):
            t=TAU*j/3
            pts=[a+Y*(s*.026)+r*b*(cos(t+v)*X+sin(t+v)*Z) for v,b in
                 [(-.33,.31),(-.33,.586),(.09,.691),(.81,.666),(1.49,.467),(.54,.46),(.31,.238)]]
            m.face([m.vertex(x,U) for x in (pts if s<0 else pts[::-1])],'ink' if s<0 else 'gem')
    for j in range(6):
        v=V((cos(j*pi/3),0,sin(j*pi/3)))*r
        m.bar(p+v-Y*.062,p+v+Y*.062,.009,'gold',U,4,smooth=False)

def bachi(m,s):
    b=S if s<0 else 'LeftSign'
    x=1.045*s;y=-.049
    handle(m,-.137,.459,x,y,.021,b)
    m.bar((x,y,1.754),(x,y,2.114),.025,'ivory',b,9,.032)
    m.bar((x,y,2.036),(x,y,2.089),.033,'cloth',b,9)
    m.orb((x,y,2.122),(.041,.041,.043),'gold',b,9,4)
def folded(m,l,heights,colors):
    # Flared sleeve sections in the rest orientation of the shared arms.
    s=1 if l=='Left' else -1
    w=l+'UpperArm'
    m.loft([((s*t,0,1.64),Y*a,Z*s*b,w) for t,a,b in heights],colors,12,False)
def moon(m,center,r,w,material='gold',rise=0):
    c=V(center)
    for s in (-1,1):
        m.sweep([c+r*V((s*x,0,z)) for x,z in [(0,-.92),(.467,-.814),(.803,-.466),(.911,.039),(.79,.438),(.5,.805)]],
            [(.131*r,.152*r),(.135*r,.157*r),(.102*r,.141*r),(.088*r,.121*r),(.059*r,.079*r),(.01*r,.007*r)],
            material,w,8,True,Y)
def ribbon(m,s,top,col,wide=.036):
    m.sweep([(s*.074,-.205,top),(s*.134,-.182,1.36),(s*.189,-.084,1.241),(s*.214,-.04,1.125)],
        [(wide,.019),(wide,.021),(wide,.024),(.027,.014)],col,U,7,False,X,[U,C,'Spine','Hips'])
def pacific_body(m,g):
    if g=='Raijin':
        cuirass(m,True,'ink')
        # Carry an entire ring behind the shoulders. The playing surfaces on
        # both sides sit within reach. A hollow centre preserves the profile.
        frame_start=len(m.v)
        m.hoop((0,.255,1.755),.696,.024,'gold',U,32,5,Y)
        for i in range(8):
            t=TAU*i/8
            drum(m,(.696*cos(t),.242,1.755+.696*sin(t)),.164 if i%2==0 else .139)
        # The lower arc sweeps away from the elbows, leaving room to run.
        for j in range(frame_start,len(m.v)):
            x,y,z=m.v[j]
            m.v[j]=(x,y+.225*soft((1.563-z)/.24),z+.116)
        for s in (-1,1):
            bachi(m,s)
            m.sweep([(s*.188,.155,1.562),(s*.362,.391,1.536),(s*.495,.476,1.374)],
                    [.048,.041,.034],'leather',U,7)
        for s,l in SIDES:
            shoulders(m,s,l,1.011,'shadow')
            for j in range(5):
                t=j*.336
                m.orb((s*(.048+.057*j),-.25+.155*(1-cos(t)),1.498+.149*(1-cos(t))),
                      .049,'gem' if j%3==0 else 'edge',U,8,4)
            for j in range(3):
                z=1.718-j*.049
                m.sweep([(s*.184,-.131,z+.02),(s*.333,-.199,z),(s*.532,-.081,z+.063)],
                    [.016,.032,.009],'edge' if j==0 else 'ink',l+'UpperArm',6)
            m.stack([(.201,.095,.09,.003,s*.142),(.239,.098,.099,0,s*.142),(.419,.105,.123,-.022,s*.142),
                (.477,.102,.116,-.026,s*.142)],['gold','shadow','trim'],l+'LowerLeg',9,False)
    elif g=='Susanoo':
        sword(m,True)
        for s,l in SIDES:
            arm=l+'UpperArm'
            n=5 if s==1 else 2
            for j in range(n):
                h=1.693-j*.048;x=s*(.288+j*.033)
                m.stack([(h-.09,.134,.155,-.021,x),(h-.064,.147,.17,-.025,x),
                    (h-.017,.135,.162,-.018,x),(h+.031,.093,.142,0,x)],
                   ['light' if j==0 else 'gold','cloth' if j%2 else 'shadow','ink'],arm,11,False)
            for j in range(3):
                ribbon(m,s,1.49+j*.049,'ink' if j==1 else 'shadow',.041)
            # Break the dark shoulder line with a wind-blown vermilion sash.
            stripe(m,[(0,-.24,1.441),(s*.094,-.226,1.546),(s*.237,-.131,1.676),(s*.244,.01,1.741)],
                ['gold','cloth','ink'],U,.029)
            for i in range(3):
                x=s*(.113+i*.038)
                m.sweep([(x,.148,1.591),(x,.207,1.48),(x+s*.064,.232,1.265),
                   (x+s*(.041+i*.015),.254,1.042+i*.047)],
                   [.028,.039,.044,.003],'shadow' if i%2 else 'ink',C,7,False)
        jewel(m,0,-.23,1.414,.063,C,'gem')
        m.stack([(1.633,.145,.164),(1.666,.183,.171),(1.718,.166,.146),(1.773,.138,.123)],
            ['ink','cloth','trim'],U,14,False)
    elif g=='Tsukuyomi':
        m.stack([(1.095,.223,.163),(1.111,.219,.164),(1.184,.21,.161),(1.201,.209,.163)],
            ['edge','shadow','gold'],'Hips',16,False)
        for s,l in SIDES:
            folded(m,l,[(.307,.138,.146),(.414,.163,.181),(.517,.177,.204),(.552,.184,.21),
                (.606,.195,.211),(.623,.197,.217)],['ink','shadow','ivory','trim2','gold'])
            stripe(m,[(s*.196,-.104,1.69),(s*.111,-.192,1.598),(0,-.218,1.471),
                   (-s*.144,-.138,1.306)],['gold','ink','cloth'],C,.024)
            m.sweep([(s*.213,-.103,1.658),(s*.281,-.08,1.735),(s*.398,.044,1.839),
                     (s*.482,.141,1.882)],[.031,.062,.034,.002],'gold',U,8)
            for j in range(4):
                z=1.573+j*.027
                m.orb((s*(.091+j*.043),-.209+.019*j,z),.025,'edge' if j%2 else 'gem',U,7,4)
            m.sweep([(s*.147,.146,1.663),(s*.179,.231,1.424),(s*.193,.252,1.054),
                (s*.168,.267,.692)],[(.072,.029),(.112,.03),(.124,.036),(.059,.039)],'ink',U,8,False,X,[U,C,'Hips','Hips'])
        jewel(m,0,-.237,1.548,.06,U,'gem','gold')
        # Lunar focus. The outer crescent frames a dark new moon, a silver
        # full moon and two slender orbit bands in different planes.
        handle(m,-.189,.401,r=.024)
        center=V((-1.045,-.049,2.213))
        moon(m,center,.26,S,'edge')
        m.orb(center,(.114,.036,.114),'light',S,13,6)
        m.orb(center+V((.044,-.024,.021)),(.102,.031,.102),'ink',S,13,6)
        m.hoop(center,.149,.013,'gem',S,24,5)
        m.hoop(center,.202,.01,'gold',S,22,4,unit((-.46,1,-.45)))
        for j in range(7):
            t=pi*(.67+.278*j)
            p=center+V((.197*sin(t),-.047,.197*cos(t)))
            m.orb(p,.019 if j%3 else .032,'ivory',S,7,4, smooth=False)
        for s in (-1,1):
            m.sweep([(-1.045,-.049,1.91),(-1.045+s*.086,-.049,1.964),
                     (-1.045+s*.116,-.049,2.012)],[.024,.029,.01],'gold',S,6)
    else:andean_body(m,g)

def pacific_head(m,g):
    if g=='Raijin':
        # Broad storm hair forms a pale break between the two sides of the drum rack.
        hair_back(m,.283,.057,True)
        for j in range(-4,5):
            x=.04*j
            m.sweep([(.77*x,-.122,2.021),(x,-.16+.018*abs(j),2.091),
                  (1.17*x,-.087,2.183-.017*abs(j)),(x*1.32,.001,2.207-.011*abs(j)),
                  (x*1.52,.059,2.17+.031*cos(j))],
                  [.028,.045,.057,.035,.002],'hair' if j%3 else 'ivory',H,7,True,X)
        for s in (-1,1):
            for j in range(3):
                m.sweep([(s*.126,-.064,2.086-j*.05),(s*.194,-.07,2.012-.043*j),
                       (s*.243,.009,2.043-j*.046),(s*.251,.048,2.09-.042*j)],
                       [.016,.041,.026,.003],'ivory',H,6)
            m.sweep([(s*.017,-.164,1.917),(s*.089,-.124,1.895),(s*.131,-.083,1.925)],[.003,.012,.005],
                 'shadow',H,6)
        m.stack([(1.991,.155,.159,-.016),(2.013,.17,.174,-.017),(2.046,.161,.161,-.01)],
               ['edge','shadow'],H,16,False)
        jewel(m,0,-.202,2.021,.041,H,'gem')
    elif g=='Susanoo':
        hair_back(m,.25,.056,True)
        m.orb((0,-.026,2.054),(.149,.143,.115),'hair',H,14,6)
        for j in range(-2,3):
            x=.045*j
            m.sweep([(x,-.113,2.049),(x+.04,-.132,2.116),(x+.079,-.067,2.159),(x+.124,.061,2.179)],
                     [.028,.041,.034,.003],'hair' if j%2 else 'shadow',H,7,True,X)
        # High knot and swept loose ends. The profile remains open in front.
        m.sweep([(0,.046,2.089),(-.012,.066,2.191),(.003,.039,2.252),(.066,.046,2.281)],
             [.062,.069,.083,.028],['hair','cloth','hair'],H,9,True)
        for i in range(8):
            x=i*.024-.086
            m.sweep([(x,.026,2.231),(x+.06,.05,2.309),(.146+x,.048,2.341),
                 (.22+x,.09,2.311-i*.009),(.305+x,.121,2.357-i*.013+.021*cos(3*i))],
                 [.026,.036,.041,.027,.002],'hair' if i%3 else 'shadow',H,7,True,X)
        for s in (-1,1):
            for j in range(3):
                m.sweep([(s*.042,-.045,2.102+.023*j),(s*.117,-.121,2.05+.027*j),
                    (s*(.178+.019*j),-.089,1.988+.035*j),(s*(.165+.028*j),-.04,1.884+.075*j)],
                    [.033,.042,.029,.002],'hair' if j!=1 else 'ink',H,7,True,X)
            m.sweep([(s*.088,-.085,1.821),(s*.047,-.144,1.804),(0,-.153,1.801),(0,-.163,1.765)],
                     [.009,.027,.039,.005],'hair',H,7)
        m.stack([(1.994,.157,.163,-.012),(2.021,.159,.165,-.011),(2.063,.151,.148,-.014)],
               ['gold','cloth'],H,18,False)
        jewel(m,0,-.18,2.019,.03,H,'gem')
    elif g=='Tsukuyomi':
        hair_back(m,.34,.046)
        for s in (-1,1):
            for j in range(4):
                m.sweep([(s*.091,.022*j,2.113),(s*.149,-.055+.04*j,1.968),(s*.17,-.04+.051*j,1.822),
                      (s*.193,.042+.039*j,1.707),(s*.219,.109+j*.03,1.652+.016*j)],
                      [.032,.033,.028,.025,.004],'hair' if j!=1 else 'shadow',H,7,True,X)
            m.sweep([(s*.001,-.008,2.139),(s*.062,-.109,2.117),(s*.121,-.132,2.021),(s*.139,-.113,1.86)],
              [.018,.048,.028,.005],'hair',H,7)
            m.hoop((s*.151,-.074,1.841),.036,.007,'edge',H,12,5)
            m.orb((s*.15,-.074,1.786),(.018,.017,.043),'gem',H,7,4)
        m.stack([(1.999,.167,.181,-.007),(2.04,.168,.179,-.006),(2.098,.146,.133)],
                ['trim2','gold'],H,16,False)
        # Narrow formal cap and a crescent, open to the night sky.
        m.stack([(2.083,.135,.143),(2.175,.122,.117),(2.307,.085,.107,.038),(2.376,.063,.079,.062),
               (2.392,.041,.059,.075)],['ink','shadow','ink','gold'],H,13,False)
        moon(m,(0,-.162,2.212),.216,H,'gold')
        jewel(m,0,-.206,2.084,.042,H,'gem')
    else:andean_head(m,g)

def terrace(m,p,w,span,step,k='gold',other='gem',fall=1):
    # A relief with three terraces, broadest at the base. Leave both edges free.
    x,y,z=p
    for i in range(3):
        width=span*(1-.297*i)
        m.box((x,y,z+fall*i*step),(width,.055,step+.002),k,w)
        m.box((x,y-.03,z+fall*i*step),(width*.765,.009,step*.55),other,w)

def staff(m,s):
    w=S if s<0 else 'LeftSign'
    x=s*1.045;y=-.049
    h=2.248 if s<0 else 2.048
    walking_staff(m,h-1.64,x,y,.026,w)
    for t in (h-.173,h-.117,h-.067):
        m.bar((x,y,t),(x,y,t+.032),.035,'edge',w,8,smooth=False)
    terrace(m,(x,y,h-.02),w,.292,.049,'edge','ink',-1)
    m.box((x,y,h+.055),(.144,.117,.106),'gold',w)
    for j in (-1,1):
        m.bar((x+j*.108,y,h-.015),(x+j*.108,y,h+.176),.028,'gold',w,6,.042,False)
        m.orb((x+j*.108,y,h+.191),(.047,.046,.046),'gem',w,6,3,smooth=False)
    terrace(m,(x,y,h+.122),w,.312,.058,'gold','gem')
    jewel(m,x,y-.058,h+.051,.069,w,'light')

def andean_body(m,g):
    if g=='Viracocha':
        cuirass(m,True,'ivory')
        for s,l in SIDES:
            staff(m,s)
            shoulders(m,s,l,1.1,'ivory')
            a=l+'UpperArm'
            # Pale masonry, repeated rain drops and gold-edged textile joints.
            for i in range(3):
                x=s*(.317+.077*i);z=1.733-i*.024
                m.stack([(z-.132,.094,.221,-.003,x),(z-.019,.098,.202,0,x),
                    (z,.096,.199,0,x),(z+.044,.076,.171,0,x)],['ink','gold','ivory'],a,8,False)
                m.sweep([(x,-.212,z-.017),(x,-.231,z-.126),(x,-.228,z-.18)],
                      [.008,.026,.005],'gem',a,6,False)
            for i in range(3):
                x=s*(.069+.047*i);y=-.243+.018*i;z=1.541+.025*i
                m.sweep([(x,y,z),(x,y,z-.088),(x,y+.007,z-.153)], [.011,.024,.004],'ink',U,7,False)
                m.sweep([(x,y-.009,z-.02),(x,y-.021,z-.091),(x,y+.006,z-.153)],[.007,.014,.003],'gem',U,6)
            a=l+'LowerLeg'
            m.stack([(.228,.104,.1,0,s*.142),(.249,.106,.105,-.007,s*.142),
                    (.43,.106,.124,-.023,s*.142),(.476,.106,.122,-.025,s*.142)],
                ['gold','ivory','trim'],a,10,False)
        terrace(m,(0,-.227,1.403),C,.239,.045,'ink','gold',-1)
        jewel(m,0,-.275,1.551,.091,U,'gem','gold')
    elif g=='Supay':
        # A narrow articulated vest. Dark stone split by luminous mineral seams.
        for s,l in SIDES:
            a=l+'UpperArm'
            for j in range(3):
                x=s*(.306+.036*j);z=1.702-.05*j
                m.stack([(z-.081,.121,.145,0,x),(z-.071,.133,.161,-.003,x),
                      (z-.038,.146,.163,-.005,x),(z+.053,.135,.152,0,x)],
                    ['gem' if j==0 else 'gold','cloth','shadow'],a,9,False)
            for j in range(4):
                z=1.621-j*.096
                m.sweep([(0,-.215+j*.016,z-.086),(s*.093,-.205+j*.016,z-.056),
                            (s*(.242-j*.014),-.135+j*.014,z)],
                     [(.053,.034),(.056,.037),(.04,.028)],'hair' if j%2 else 'ink',U,6,False,Z)
                m.sweep([(0,-.244+j*.016,z-.115),(s*.107,-.225+j*.016,z-.08),
                         (s*(.241-j*.018),-.158+j*.014,z-.019)],[.008,.011,.005],
                           'gem' if j in (0,3) else 'gold',U,6,False)
            for j in range(3):
                x=s*(.125+.026*j)
                m.sweep([(x,.089,1.751),(x*1.28,.147,1.611),(x*1.65,.21,1.423),
                   (x*1.76,.219,1.287-.07*j)],[.031,.059,.047,.004],'cloth' if j==0 else 'ink',C,6,False)
            # Paired claw-like stone shards, slightly swept and bound to a single grip.
            w=S if s<0 else 'LeftSign'
            x=s*1.045
            m.bar((x,-.049,1.516),(x,-.049,1.867),.026,'ink',w,7)
            m.box((x,-.049,1.864),(.226,.086,.049),'gold',w)
            for j in (-1,0,1):
                u=x+.079*j
                h=(2.263 if s<0 else 2.154)-.052*abs(j)
                pts=[(u,-.049,1.869),(u+.031*j,-.069,1.941),(u+.045*j,-.146,h-.071),(u+.026*j,-.246,h)]
                m.sweep(pts,[.044,.058,.038,.003],'ink',w,6,False,X)
                m.sweep([(p[0],p[1]-.041,p[2]+.018) for p in pts],[.022,.026,.017,.003],'gem',w,6,False,X)
            jewel(m,x,-.108,1.863,.052,w,'light')
        terrace(m,(0,-.219,1.638),U,.311,.046,'gold','ink',-1)
        jewel(m,0,-.272,1.569,.047,U)
    else:harvest_body(m)

def andean_head(m,g):
    if g=='Viracocha':
        hair_back(m,.255,.042)
        beard(m,.128)
        m.stack([(1.998,.181,.172,-.021),(2.03,.187,.179,-.021),(2.138,.206,.176,-.012),
                 (2.166,.218,.183,-.012),(2.198,.206,.173,-.012)],
                 ['gold','trim2','gold','ivory'],H,12,False)
        for s in (-1,1):
            for j in range(3):
                x=s*(.157+.062*j);z=2.121-j*.042
                m.box((x,-.018,z),(.061,.14,.183),'gold' if j%2 else 'ivory',H)
                m.box((x,-.094,z),(.031,.024,.122),'ink',H)
            m.bar((s*.169,-.008,1.966),(s*.169,-.008,1.814),.045,'gold',H,8,.063,False)
            jewel(m,s*.169,-.059,1.831,.047,H,'light')
            m.sweep([(s*.065,-.157,1.923),(s*.072,-.148,1.87),(s*.083,-.139,1.839)],
                    [.009,.014,.006],'gem',H,6,False)
        terrace(m,(0,-.046,2.214),H,.384,.058,'edge','ink')
        terrace(m,(0,-.193,2.15),H,.304,.043,'ivory','ink')
        jewel(m,0,-.219,2.072,.071,H,'gem','gold')
    elif g=='Supay':
        hair_back(m,.24,.039)
        # Faceted dark mask. The square crown descends to the brow and the jaw.
        m.stack([(1.773,.062,.084,-.095),(1.826,.114,.121,-.076),
                 (1.904,.152,.162,-.052),(1.985,.162,.165,-.053),
                 (2.055,.182,.162,-.033),(2.127,.172,.137,-.012),(2.157,.102,.116,0)],
                ['gold','ink','shadow','ink','cloth','hair'],H,10,False)
        for s in (-1,1):
            # Two angular open eyes with a cut of green-gold ore.
            pts=[(s*.016,-.231,1.937),(s*.093,-.202,1.972),(s*.14,-.145,1.977),
                 (s*.107,-.193,1.93),(s*.052,-.222,1.92)]
            m.panel(pts,'light',H,.014)
            m.sweep([(s*.018,-.25,1.968),(s*.094,-.201,1.999),(s*.144,-.147,2.018)],
                    [.013,.024,.011],'gold',H,6,False)
            for j in range(3):
                x=s*(.066+.03*j)
                m.sweep([(x,-.213+.023*j,1.906),(x*.87,-.21+.02*j,1.871),
                        (x*.63,-.195+.018*j,1.824+j*.011)],
                        [.006,.011,.004],'gem' if j!=1 else 'gold',H,5,False)
            for i in range(4):
                x=s*(.136+.027*i)
                m.sweep([(x*.88,-.02,2.116-i*.023),(x*1.16,.043,2.128-i*.043),
                      (x*1.21,.088,1.95-i*.069),(x*1.56,.103,1.886-i*.038)],
                      [.041,.055,.041,.002],'cloth' if i==1 else 'ink',H,6,False)
            m.hoop((s*.168,-.05,1.861),.063,.014,'gold',H,12,5)
        m.panel([(0,-.252,1.976),(.035,-.213,1.868),(0,-.249,1.846),(-.035,-.213,1.868)],'gold',H,.027)
        m.stack([(2.075,.171,.163,-.012),(2.163,.181,.161,-.012),(2.204,.187,.134,-.008),
             (2.216,.132,.111,0),(2.258,.132,.106,.01),(2.273,.088,.084,.022)],
             ['ink','trim2','gold','ink','gem'],H,8,False)
        terrace(m,(0,-.161,2.135),H,.398,.057,'gold','ink',-1)
        jewel(m,0,-.218,2.129,.044,H,'gem','ink')
        terrace(m,(0,-.207,1.842),H,.123,.021,'hair','gem',-1)
    else:harvest_head(m)

def sprout(m,base,s,r,w,k='gem'):
    # The convex leaf wraps a lighter midrib.
    x,y,z=base
    pts=[(x+s*r*u,y-v*r,z+h*r) for u,v,h in [(0,0,0),(.18,.083,.356),(.603,.087,.524),(.992,0,.643)]]
    m.sweep(pts,[r*.047,(r*.217,r*.106),(r*.192,r*.089),r*.011],k,w,7,False,X-Z)
    m.sweep([(x,y-u*r,z) for (x,y,z),u in zip(pts,[.036,.088,.101,.01])],[r*.028,r*.033,r*.02,.002],
        'edge' if k=='gold' else 'light',w,5)

def harvest_body(m):
    walking_staff(m,.5,r=.024)
    x=-1.045
    for j in (-1,1):
        m.sweep([(x,-.049,1.781),(x+.052*j,-.069,1.884),(x+.124*j,-.051,2.038),
                 (x+.166*j,-.045,2.111)], [.024,.042,.029,.005],'gold',S,7)
        sprout(m,(x+j*.008,-.08,1.932),j,.212,S)
        sprout(m,(x+j*.011,-.087,2.027),j,.156,S)
    m.orb((x,-.049,2.181),(.081,.069,.158),'edge',S,10,6,smooth=False)
    for i in range(5):
        h=2.085+i*.047
        for j in range(6):
            a=TAU*(j+i*.5)/6
            r=.075-.008*abs(i-2)
            m.orb((x+r*cos(a),-.049+r*sin(a),h),(.038,.037,.039),
                'gold' if (i+j)%7!=0 else 'edge',S,6,3,smooth=False)
    m.stack([(1.446,.244,.188,-.021,0,C),(1.487,.268,.204,-.019,0,C),
        (1.585,.307,.214,-.011,0,U),(1.679,.232,.154,0,0,U),(1.72,.125,.127)],
        ['trim','cloth','ink','gold'],U,16,False)
    for s,l in SIDES:
        folded(m,l,[(.207,.144,.12),(.312,.201,.161),(.383,.218,.165),
              (.456,.213,.151),(.478,.201,.148),(.55,.185,.142),(.563,.185,.139)],
              ['ink','cloth','cloth','gold','trim2','edge'])
        for i in range(3):
            x=s*(.166+i*.052)
            m.sweep([(x,.121,1.691),(x*1.02,.174,1.592),(x*1.11,.24,1.41),
                 (x*.963,.245,1.249+i*.052)],
                [.035,.049,.042,.021],['cloth','ink','gold'],U,6,False)
        stripe(m,[(s*.005,-.239,1.514),(s*.153,-.23,1.599),(s*.244,-.164,1.666),
              (s*.299,-.069,1.753),(s*.301,.053,1.772)],['edge','gem','gold'],U,.023)
        ribbon(m,s,1.501,'cloth',.049)
        for i in range(4):
            x=s*(.07+.046*i)
            m.orb((x,-.224+.009*i*i,1.434+.022*i),(.021,.014,.032),'gold',C,7,3)
        sprout(m,(0,-.246,1.509),s,.133,U)
    jewel(m,0,-.271,1.486,.076,U,'light','gold')

def harvest_head(m):
    hair_back(m,.246,.036)
    for s in (-1,1):
        # The two braids split into three woven strands under a stepped band.
        for j in range(3):
            pts=[]
            for i in range(12):
                t=i/11
                u=TAU*(t*2.6+j/3)
                pts.append((s*(.143+.067*t+.018*cos(u)),-.061-.074*t+.015*sin(u),2.068-.454*t))
            m.sweep(pts,.021,'hair' if j!=1 else 'black',H,6,True,X)
        m.bar((s*.207,-.133,1.63),(s*.211,-.139,1.579),.041,'gold',H,8)
        m.sweep([(s*.211,-.139,1.589),(s*.222,-.166,1.538),(s*.23,-.17,1.509)],
            [.028,.047,.012],'hair',H,8,True)
        m.hoop((s*.16,-.147,1.85),.041,.011,'gold',H,10,5)
        jewel(m,s*.16,-.165,1.801,.029,H)
    m.stack([(2.009,.174,.159,-.018),(2.043,.179,.174,-.018),
        (2.093,.198,.172,-.016),(2.128,.212,.182,-.016),(2.152,.235,.199,-.021),
        (2.179,.223,.206,-.01),(2.197,.165,.148,.006),(2.216,.103,.078,.014)],
        ['gold','trim','ink','gold','cloth','trim2','gold'],H,16,False)
    for j in (-1,1):
        sprout(m,(0,-.18,2.125),j,.204,H)
        sprout(m,(0,-.168,2.176),j,.135,H,'gold')
    m.orb((0,-.161,2.239),(.047,.039,.102),'edge',H,8,4,smooth=False)
    jewel(m,0,-.218,2.093,.068,H,'gem')

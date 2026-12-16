"""Plant communities and ruined landmarks for the five-region arena kit."""
from arena import Kit,radial,pillar
from form import *
from motion import rot
import random

def vec(t): return V((cos(t),sin(t),0))

def facet(m,points,k):
    m.face([m.vertex(p,None) for p in points],k)

def leaf(m,p,t,length,width,rise,k,fall=0):
    # A folded, tapering blade with two visible sides at grazing angles.
    p=V(p)
    axis=vec(t)
    side=Z.cross(axis)*width
    mid=p+axis*length*.47+Z*(rise*.5+fall)
    center=mid+Z*width*.48
    a,b=mid+side,mid-side
    end=p+axis*length+Z*rise
    for tri in [(p,b,center),(b,end,center),(end,a,center),(a,p,center)]:
        facet(m,tri,k)
        facet(m,tri[::-1],k)

def clump(m,p,size,rng,k='lips',highlight='skin',count=8):
    x,y,z=p
    for j in range(count):
        t=TAU*j/count+rng.uniform(-.193,.193)
        r=rng.uniform(.18,.69)
        root=V(p)+vec(t)*size*.074
        leaf(m,root,t,r*size,.064*size,rng.uniform(.74,1.37)*(1.2-r)*size,
             k if j%3==0 else highlight,.203*size)

def stones(m,rng,count=9,r=1.498,z=.016):
    for i in range(count):
        t=TAU*i/count
        p=vec(t)*r*rng.uniform(.719,1.021)+Z*z
        h=rng.uniform(.121,.421)
        m.orb(p,(h*1.563,h*1.256,h),'hair' if i%3 else 'copper',None,6,2,rot(i*5,35,3*i),False)

def crown(m,p,r,k,rng,high):
    m.orb(p,(1.19*r,1.08*r,.658*r),k,None,7,3,rot(rng.uniform(-12,12),5,47),False)
    q=p+Z*r*.304+Y*r*.118
    m.orb(q,(.908*r,.969*r,.61*r),high,None,6,3,rot(13,2,74),False)
    for j in range(6):
        t=TAU*j/6
        leaf(m,p+vec(t)*r*.71+Z*r*.241,t+.19,r*.574,r*.142,r*rng.uniform(-.326,.221),high if j%2 else k,.049)

def olive(m,rng):
    # Bent silver-green crowns with gnarled trunks and a split leader.
    for j in range(5):
        t=TAU*j/5
        m.sweep([vec(t)*1.26+Z*.062,vec(t)*.495+Z*.356,(-.185,.023,1.23)],
            [.033,.214,.118],'leather',None,5,False)
    m.sweep([(0,0,0),(-.229,.164,.984),(.145,-.117,1.967),(.026,.17,2.753),(-.354,.06,3.415)],
        [.452,.337,.274,.207,.08],'leather',None,8,False)
    for j in range(5):
        t=1.2+TAU*j/5
        p=vec(t)*rng.uniform(1.02,1.66)+Z*rng.uniform(2.595,3.57)
        m.sweep([(-.106,.036,1.356),vec(t)*.564+Z*1.805,p*.793+Z*.053,p],
            [.172,.195,.118,.059],'leather',None,6,False)
        crown(m,p,rng.uniform(.953,1.291),'lips',rng,'skin')
    crown(m,V((-.476,-.048,3.84)),1.232,'lips',rng,'skin')
    for j in (-1,1):clump(m,(j*1.042,.36,.037),.695,rng)

def laurel(m,rng):
    # Waxy laurel clusters, berries and a broken Greek amphora.
    pottery(m,(-.376,-.353,.015),1.35,'ink','trim')
    for i in range(5):
        t=TAU*i/5
        anchor=vec(t)*1.047
        height=rng.uniform(1.03,2.142)
        tip=anchor+vec(t)*.236+Z*height
        m.bar(anchor,tip,.072,'leather',None,5,.037,False)
        for j in range(5):
            a=t+j*2.36
            mid=anchor.lerp(tip,.155+.169*j)
            leaf(m,mid,a,.844,.238,.791-j*.043,'lips' if j%2 else 'skin',.122)
            leaf(m,mid,a+2.864,.672,.162,.69,'skin' if j%2 else 'lips',.043)
        for k in range(3):m.orb(tip+vec(t+2*k)*.132,.123,'gem',None,5,2,smooth=False)

def blossom(m,rng):
    m.sweep([(0,0,0),(-.451,.123,1.576),(.147,-.204,2.565),(.353,.116,3.597)],
            [.527,.386,.237,.108],'leather',None,8,False)
    for j in range(5):
        t=j*TAU/5;v=vec(t)
        end=v*rng.uniform(1.136,1.919)+Z*rng.uniform(2.959,4)
        m.sweep([(0,0,1.734),v*1.111+Z*2.319,end],[.222,.123,.063],'leather',None,6,False)
        crown(m,end,1.149,'skin',rng,'gem')
    crown(m,V((.292,.059,4.127)),1.457,'gem',rng,'ivory')
    for i in range(20):
        t=i*TAU/20
        p=vec(t)*rng.uniform(1.33,2.83)
        m.diamond(p.x,p.y,.027,.101,.199,'ivory' if i%3 else 'skin')

def pine(m,rng):
    m.sweep([(0,0,0),(.287,.11,1.164),(-.31,.341,2.517),(-.059,0,3.748),(.336,.312,4.96)],
          [.473,.348,.275,.212,.068],'leather',None,7,False)
    for j in range(7):
        t=j*2.414
        v=vec(t);z=2.106+.478*j
        top=v*(2.179-j*.294)+Z*z
        m.sweep([Z*(z-.8),v*1.031+Z*(z-.371),top],[.145,.102,.054],'leather',None,6,False)
        for i in (0,1):
            p=top+vec(t+1.518)*(.643*i)+Z*.283*i
            a=1.419-.063*j-.115*i
            m.stack([(p.z-.178,a*.73,a*.58,p.y,p.x),(p.z,a,a*.767,p.y,p.x),
               (p.z+.38,.672*a,.454*a,p.y-.109,p.x+.046),(p.z+.602,.234*a,.274*a,p.y,p.x+.123)],
               ['ink','lips','lips'],None,7,False)
            leaf(m,p+Z*.217,t,a+.321,.243,.267,'lips',.139)

def bamboo(m,rng):
    for j in range(6):
        t=j*2.417
        p=vec(t)*rng.uniform(.412,1.12)
        v=(Z+vec(t)*rng.uniform(.034,.206))*.924
        for i in range(3+j%3):
            root=p+v*i
            m.bar(root,root+.98*v,.106,'lips',None,5,.082,False)
            m.bar(root+.96*v,root+v,.107,'hair',None,5,smooth=False)
            if i==0:continue
            for a in (-1,1):
                leaf(m,root+v*.74,t+1.36*a,.804,.081,.346,'lips',.242)
                leaf(m,root+v*.767,t+1.821*a,.546,.071,.128,'lips',.121)
    for s in [-1,1]:clump(m,(s*1.166,.592,.053),1.2,rng,'ink','lips')

def ichu(m,rng):
    # Tufted pale heads above straw blades. No individually transparent cards.
    for i in range(6):
        t=TAU*i/6
        foot=vec(t)*rng.uniform(.64,1.411)
        clump(m,foot,rng.uniform(.925,1.42),rng,count=10)
        for j in range(2):
            tip=foot+vec(t+.482*j)*.227+Z*rng.uniform(1.19,1.77)
            m.bar(foot,tip,.026,'lips',None,4,.017,False)
            m.sweep([tip-Z*.384,tip,tip+vec(t)*.131+Z*.246],
                [.026,.096,.006],'ivory' if j%2 else 'skin',None,4,False)
    m.orb((0,0,.32),(1.397,1.144,.91),'copper',None,7,3,rot(4,33,16),False)

def stonewall(m,rng):
    for j in range(3):
        row=4-j%2
        for k in range(row):
            w=3.88/row
            m.slab((k-(row-1)*.5)*w,.06*j,.61*j,w-.014,1.22-j*.107,.61,
                'hair' if (k+j)%3 else 'copper',.112)
    for s in (-1,1):
        clump(m,(s*1.226,-.721,.02),.993,rng)
        clump(m,(s*.599,.089,1.812),.771,rng)
        m.slab(s*1.278,.172,1.815,1.318,.918,.324,'ink')
        m.slab(s*1.278,.172,2.113,1.213,.773,.13,'gold')

def palm(m,rng):
    m.sweep([(-.544,.144,0),(-.194,.211,1.51),(.134,0,2.666),(.115,0,4.027)],
        [.355,.267,.204,.276],'leather',None,7,False,X)
    for i in range(7):
        x=min(.126,-.494+.132*i)
        m.disc(.316+i*.517,.31-i*.011,.116,'copper',7,.332-i*.014,x,.132 if i<4 else .047)
    for j in range(11):
        t=j*TAU/11
        u=vec(t);v=Z.cross(u)
        p=Z*4.032+X*.113
        q=p+u*2.692+Z*(-.543+.628*sin(t*4))
        mid=p+u*1.354+Z*(.557+.159*cos(t*4))
        m.sweep([p,mid,q],[.089,.069,.004],'lips',None,5,False)
        for s in (-1,1):
            for i in range(4):
                a=.162+.211*i
                root=(p.lerp(mid,a*2) if a<.5 else mid.lerp(q,a*2-1))
                end=root+u*(.629-.07*i)+v*(.492-.058*i)*s-Z*(.187+.082*i)
                mid2=(root+end)*.5+u*.263+Z*.061
                k='lips' if (i+j)%3 else 'skin'
                facet(m,(root,mid2,end),k);facet(m,(end,mid2,root),k)
    for j in range(4):m.orb(Z*3.727+vec(j*1.58)*.328,(.23,.206,.353),'copper',None,6,3)

def pottery(m,loc,h,body,trim):
    x,y,z=loc
    m.stack([(z+h*a,h*b,h*b,y,x) for a,b in [(0,.271),(.126,.238),(.512,.43),(.682,.421),(.767,.294),(.868,.15),(.944,.18),(1,.224)]],
          ['gold',body,trim,body,body,'gold','ink'],None,10,False)
    for s in (-1,1):
        m.sweep([(x+h*u*s,y,z+h*v) for u,v in [(.327,.583),(.55,.737),(.455,.909),(.172,.88)]],
                .043*h,'gold',None,5,False)

def obelisk(m,rng):
    m.slab(0,0,.009,2.92,2.376,.419,'copper',.096)
    m.slab(0,0,.43,2.154,1.951,.374,'ink',.094)
    m.slab(0,0,.798,1.981,1.681,.149,'gold')
    m.stack([(.94,1.031,1.031),(1.241,.99,.99),(4.113,.63,.63),
             (4.236,.63,.63),(4.389,.68,.68),(5.151,.012,.012)],
            ['cloth','hair','ink','gem','gold'],None,4,False)
    for j in range(4):
        t=pi*.25+pi*.5*j;v=vec(t)
        # Invented sun rays and bars without borrowed writing.
        p=v*.517+Z*3.707
        m.bar(p,p+v*.066,.212,'ink',None,10,smooth=False)
        m.bar(p+v*.06,p+v*.085,.145,'gold',None,10,smooth=False)
        for i in range(4):
            q=v*(.574+.047*i)+Z*(3.141-i*.445)
            m.box(q,(.062,.287+.084*i,.092),'cloth' if i%2 else 'copper',None,rot(0,-9,t*180/pi))
    for s in (-1,1):clump(m,(1.363*s,.913,.109),.861,rng)

def lantern(m,x,y,z,r=1.):
    for i,(h,w,d,k) in enumerate([(0,1.02,.235,'ink'),(.23,.42,.91,'copper'),(1.1,.89,.133,'ink'),
                                   (1.23,.606,.667,'light'),(1.88,.764,.104,'gold')]):
        m.slab(x,y,z+h*r,w*r,w*r,d*r,k)
    for s in (-1,1):
        for t in (-1,1):
            m.slab(x+s*.303*r,y+t*.303*r,z+1.211*r,.088*r,.088*r,.711*r,'cloth')
    m.stack([(z+r*1.991,r*.957,r*.957,y,x),(z+r*2.084,r*.914,r*.914,y,x),
             (z+r*2.444,.167*r,.167*r,y,x)],['cloth','ink'],None,4,False)
    m.orb((x,y,z+r*2.526),(.149*r,.149*r,.181*r),'gold',None,6,3,smooth=False)

def ruin(realm,mats,rng):
    m=Kit()
    stones(m,rng,13,2.449)
    if realm=='Greek':
        # Fallen drum, open colonnade, lip of a shattered blue pediment.
        m.slab(-.716,.43,.005,4.971,2.043,.36,'copper',.107)
        for j,h in enumerate([4.49,3.078,1.437]):
            x=-2.277+1.658*j
            m.disc(.373,.732,.213,'ivory',10,.64,x,.433)
            m.disc(.576,.646,.139,'gold',10,.617,x,.433)
            m.disc(.715,.537,h,'ivory',12,.423,x,.433)
            for i in range(8):
                t=TAU*i/8
                m.bar((x+.481*cos(t),.433+.481*sin(t),.715),(x+.391*cos(t),.433+.391*sin(t),.71+h),
                    .069,'ivory',None,5,.048,False)
        m.slab(-2.28,.427,5.149,1.349,1.374,.239,'gold')
        m.slab(-2.28,.427,5.388,1.583,1.556,.312,'ivory')
        m.bar((.398,-.998,.619),(2.911,-.714,.616),.562,'ivory',None,10,.52,False)
        for j in range(3):clump(m,(j*1.496-2.69,-.685,.039),.897,rng)
        pottery(m,(2.33,.576,.086),1.588,'cloth','trim2')
    elif realm=='Japanese':
        # Weathered shrine plinth, leaning beam, lanterns and prayer-coloured streamers.
        for j in range(3):
            m.slab(-.31,.085,.248*j,5.992-j*.525,3.103-j*.418,.253,'copper' if j%2 else 'ink',.077)
        for s in (-1,1):
            x=s*1.96-.324
            m.disc(.737,.422,2.96,'cloth',8,.339,x,.116)
            m.disc(.744,.529,.523,'ink',8,.519,x,.116)
            m.disc(3.485,.409,.16,'gold',8,.414,x,.116)
            m.sweep([(0,.11,4.064),(s*1.781,.124,4.043),(s*3.017,.111,4.621)],
                [(.588,.197),(.645,.223),(.434,.091)],'ink',None,6,False,Y)
            lantern(m,s*2.418,-1.127,.1,.829)
        m.slab(0,.105,3.613,5.746,.816,.321,'cloth')
        m.slab(0,.105,2.887,5.12,.281,.192,'cloth')
        m.sweep([(-2,.147,2.59),(0,.147,2.207),(2,.147,2.593)],.055,'gold',None,6,False)
        for j in range(-2,3):
            h=2.22+.073*abs(j)
            m.slab(j*.609,.147,h-.661,.198,.072,.634,'ivory')
            m.slab(j*.609,.139,h-.669,.207,.099,.121,'gem')
        for s in (-1,1):clump(m,(s*1.397,-1.503,.061),.779,rng,'ink','lips')
    elif realm=='Inca':
        # A survivor of the upper wall with two inward-tapering niches.
        m.slab(0,0,.004,6.581,3.023,.359,'hair',.117)
        for j in range(3):
            m.slab(0,.184*j,.363+j*.52,5.971-j*.313,2.489-.336*j,.508,
                   'copper' if j%2==1 else 'hair',.104)
        for s in (-1,1):
            x=1.46*s
            m.box((x+s*.837,.44,2.844),(.609,1.269,2.097),'hair',None,rot(0,-s*8,0),.091)
            m.slab(x,.443,3.813,2.037,1.456,.469,'copper',.075)
            m.slab(x,.452,4.266,2.027,1.395,.099,'gold')
            clump(m,(x,-.033,1.899),1.132,rng)
            clump(m,(2.63*s,-1.247,.262),1.427,rng)
        m.slab(0,.439,1.815,1.366,1.379,2.539,'ink',.091)
        for i in range(3):
            m.slab(0,-.289,3.156+.26*i,.389+i*.375,.098,.255,'gold' if i%2==0 else 'gem')
            m.slab(0,.951,4.241+.236*i,1.673-i*.535,1.036,.245,'hair' if i==0 else 'gold')
        for i in range(4):
            m.slab(0,-1.561+i*.361,.467*i,1.761,.386,.475,'copper',.034)
    else:
        # Staggered blocks, a sun carving and lotus capitals in drifted sand.
        for i in range(4):
            for j in range(4-i//2):
                m.slab(-2.49+j*1.471+.43*(i%2),.281+.122*i,.725*i,1.445,2.342-.21*i,.729,
                    'hair' if (i+j)%2 else 'copper',.066)
        for s in (-1,1):
            x=s*1.36-.67
            m.stack([(2.899,.749,.749,.316,x),(4.068,.678,.678,.312,x),(4.219,.776,.776,.31,x),
                (4.583,.943,.943,.309,x),(4.77,.956,.956,.309,x)],['hair','gold','cloth','gold'],None,10,False)
            m.slab(x,.32,4.77,2.007,1.913,.315,'hair',.036)
        m.bar((-.68,-.941,2.098),(-.68,-1.317,2.098),.714,'ink',None,16,smooth=False)
        m.bar((-.68,-1.317,2.098),(-.68,-1.372,2.098),.528,'gold',None,16,smooth=False)
        for s in (-1,1):
            for j in range(3):
                m.slab(-.68+1.351*s,-.973,2.361-.236*j,1.67-.28*j,.472,.18,'cloth' if j==1 else 'gold')
        pottery(m,(2.477,-.984,.042),1.476,'cloth','trim')
        clump(m,(-2.023,-1.164,.035),.924,rng)
    m.block(0,1.61,0,6.431,3.22,3.48)
    m.export(realm,'Ruin',mats)

def garden(realm,mats,rng):
    # Low edging. Never extends beyond the path bevel, never contributes a blocker.
    m=Kit()
    for j in range(5):
        x=rng.uniform(-.17,.166);y=-2.49+j*1.24
        h=rng.uniform(.163,.376)
        m.orb((x,y,.018),(h*.795,h*1.68,h*.86),'copper' if j%3 else 'hair',None,5,2,rot(12,34,16),False)
        clump(m,(x+.118,y+.463,.015),rng.uniform(.441,.726),rng,
            'lips','skin' if realm!='Japanese' else 'lips',5)
        for i in range(4):
            u=x+rng.uniform(-.412,.412)
            v=y+rng.uniform(-.515,.596)
            m.diamond(u,v,.025,.039,.113,'skin' if i%2 else 'ivory')
    m.export(realm,'Verge',mats)

def dress(realm,mats):
    rng=random.Random('Twilight '+realm)
    types={'Greek':[('Grove',olive),('Laurel',laurel)],
           'Japanese':[('Grove',blossom),('Pine',pine),('Bamboo',bamboo)],
           'Egyptian':[('Grove',palm),('Obelisk',obelisk)],
           'Inca':[('Grove',ichu),('StoneWall',stonewall)]}[realm]
    for name,build in types:
        m=Kit()
        stones(m,rng)
        build(m,rng)
        m.block(0,1.31,0,3.68,2.62,3.26)
        m.export(realm,name,mats)
    ruin(realm,mats,rng)
    garden(realm,mats,rng)

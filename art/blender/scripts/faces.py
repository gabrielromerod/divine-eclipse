"""Original face construction. Local -Y points toward the viewer."""
from motion import *
H='Head'

def thunder(m):
    # A broad storm brow, flattened bridge, squared chin and rising lower
    # canines, framed by opposing locks of cloud-white hair.
    m.stack([(1.751,.081,.074,-.083),(1.777,.122,.101,-.064),
             (1.827,.153,.124,-.043),(1.881,.167,.149,-.026),
             (1.945,.164,.148,-.021),(2.018,.159,.146,-.019),
             (2.086,.119,.115,-.008),(2.111,.062,.092)],'skin',H,16)
    for s in (-1,1):
        q=rot(0,-18*s,29*s)
        m.orb((s*.073,-.154,1.944),(.068,.025,.045),'ink',H,10,4,q)
        m.orb((s*.073,-.168,1.941),(.048,.022,.019),'light',H,10,4,q)
        m.orb((s*.076,-.188,1.941),(.017,.008,.016),'gold',H,7,4,q)
        m.orb((s*.075,-.194,1.942),(.01,.005,.012),'ink',H,6,3,q)
        m.sweep([(s*.014,-.189,1.973),(s*.076,-.182,1.998),(s*.141,-.132,2.032),
                 (s*.176,-.061,2.081)],[.014,.025,.018,.002],'hair',H,7,True,Z)
        m.sweep([(s*.049,-.167,1.902),(s*.119,-.135,1.92),(s*.161,-.066,1.966)],
                [.013,.037,.011],'skin',H,8)
        m.sweep([(s*.065,-.174,1.895),(s*.115,-.142,1.884),(s*.14,-.11,1.899)],
                [.006,.011,.003],'lips',H,6)
        m.sweep([(s*.142,-.021,1.838),(s*.178,-.027,1.899),(s*.218,-.019,1.958)],
                [.038,.039,.003],'skin',H,7)
        m.hoop((s*.185,-.06,1.832),.053,.009,'gold',H,12,4,Y)
        m.sweep([(s*.119,-.064,2.062),(s*.145,-.091,2.144),(s*.161,-.124,2.206),
                 (s*.145,-.177,2.278)],[.052,.039,.025,.002],['gold','edge','ivory'],H,8,True,Y)
    m.stack([(1.865,.022,.015,-.163),(1.882,.055,.031,-.175),(1.906,.044,.035,-.184),
             (1.929,.021,.02,-.173),(1.996,.036,.017,-.158)],'skin',H,9,False)
    m.orb((0,-.165,1.832),(.099,.021,.022),'ink',H,10,4)
    for s in (-1,1):
        m.sweep([(0,-.188,1.867),(s*.053,-.183,1.864),(s*.099,-.147,1.828)],
                [.009,.011,.006],'lips',H,6)
        m.sweep([(s*.065,-.162,1.798),(s*.079,-.187,1.833),(s*.093,-.186,1.871),(s*.089,-.173,1.906)],
                [.019,.02,.014,.002],'ivory',H,9)
        m.orb((s*.032,-.203,1.88),(.012,.009,.006),'lips',H,6,3)
        m.sweep([(s*.012,-.191,1.863),(s*.062,-.186,1.849),(s*.108,-.143,1.856),
                 (s*.129,-.126,1.883)],[.009,.012,.009,.001],'hair',H,6)
        m.sweep([(s*.007,-.179,1.795),(s*.035,-.177,1.77),(s*.047,-.164,1.734)],
                [.026,.022,.002],'hair',H,7)
    m.sweep([(-.068,-.163,1.816),(0,-.186,1.81),(.068,-.163,1.816)],
            [.006,.012,.006],'lips',H,7)

# Measurements in millimetres. Each row defines the cross sections of the
# jaw, the orbit and the nose as well as resting expression and age lines.
# Jaw, chin, cheek, mouth z, spacing, width, opening, canthus roll, brow
# angle, nose width and projection, lip width, lip corner rise, age folds.
PROFILES={
    'Zeus':      (127,69,152,841,58,41,10, 5, 20,32,57,52,-6,3),
    'Poseidon':  (104,53,142,849,64,39,12, 7, 14,26,53,44,-2,2),
    'Ares':      (129,76,146,836,51,35, 9,11, 23,32,44,48,-8,1),
    'Athena':    ( 95,51,132,844,55,37,11, 7, 12,21,35,44,-2,0),
    'Neith':     ( 89,44,137,853,62,41,12,13,  8,28,34,50,-3,1),
    'Amaterasu': ( 86,39,130,851,54,35, 9, 2,  4,19,25,35, 3,0),
    'Susanoo':   (119,60,143,841,53,40,12,10, 17,28,46,49,-4,1),
    'Tsukuyomi': ( 84,47,128,845,55,40, 8, 9, -1,22,39,38, 0,0),
    'Inti':      (119,58,149,845,61,45,13, 0,  3,28,46,44, 2,0),
    'Viracocha': (124,72,158,838,65,39, 9, 4,  7,37,55,53,-3,3),
    'Pachamama': (108,58,150,849,62,42,11, 6,  7,33,38,49, 5,2),
}

def human(m,g):
    jaw,chin,cheek,mouth,space,width,aperture,slope,brow,nose,projection,lip,rise,age=PROFILES[g]
    female=g in ('Amaterasu','Athena','Neith','Pachamama')
    solar=g=='Inti'
    skin='gold' if solar else 'skin'
    browColor='copper' if solar else 'black' if female else 'hair'
    iris={'Zeus':'light','Poseidon':'gem','Athena':'gem','Susanoo':'light',
          'Viracocha':'light','Tsukuyomi':'light','Inti':'edge'}.get(g,'gold')
    # Front planes use a flatter arc across the eyes than the round back
    # of the skull. Shell and features share this exact surface function.
    prominence=5 if age>1 else 2 if not female else 0
    contour=[(769,chin*.73,129,-70),(784,chin,148,-43),(806,jaw*.87,147,-30),
             (835,jaw,149,-24),(863,(jaw+cheek)*.5,151,-20),
             (888,cheek*.95,153,-15),(915,cheek,157,-13),
             (937,cheek*.987,150,-12),(964,cheek*.98,164+prominence,-10),
             (990,cheek*.975,161,-7),(1034,127,139,-1),(1084,105,109,0),(1121,55,52,-5)]
    exponent=.81 if g in ('Ares','Zeus','Inti','Viracocha') else .9 if g!='Tsukuyomi' else .985
    def side(x):return math.copysign(abs(x)**exponent,x)
    def point(x,z,d=0):
        left,right=next(((a,b) for a,b in zip(contour,contour[1:]) if a[0]<=z<=b[0]),contour[-2:])
        f=(z-left[0])/(right[0]-left[0])
        w,b,y=[l+(r-l)*f for l,r in zip(left[1:],right[1:])]
        a=min(abs(x/w)**(1/exponent),.999)
        front=(1-a*a)**(exponent*.5)
        return V((x,y-(b+y)*front-d,z+1000))*.001
    rings=[]
    for z,w,front,y in contour:
        def section(v,t,j,w=w,y=y,z=z,front=front):
            x=w*side(sin(t))
            return point(x,z) if cos(t)>=0 else V((x,y-front*cos(t),1000+z))*.001
        rings.append((Z*(1+.001*z),X,Y,H,section))
    m.loft(rings,skin,20 if not solar else 16,not solar)
    m.orb((0,.036,2.032),(.153,.149,.125),'hair',H,14,7)
    for s in (-1,1):
        m.orb((s*cheek*.00099,-.015,1.897),(.024,.029,.046),skin,H,7,4)
        # Separate the upper lid, lower fold and brow. Keep highlights and
        # pupils in the same plane as the lid even on a very narrow eye.
        cx=space*s
        h=937+(.7 if g=='Amaterasu' else 1.7 if age==0 else -1.8)
        eye=point(cx,h,6)
        q=rot(0,-s*slope,s*22)
        w=width*.00091;ht=aperture*.00096
        m.orb(eye,(w+.004,.012,ht+.004),'copper' if solar else 'lips',H,10,4,q)
        m.orb(eye+q@V((0,-.004,0)),(w,.011,ht+.001),'light' if solar else 'ivory',H,10,4,q)
        center=eye+q@V((-.005*s,-.015,.001))
        m.orb(center,(ht*1.218,.004,ht*1.097),'black',H,8,4,q)
        m.orb(center-q@Y*.003,(ht*1.008,.003,ht*.846),iris,H,8,4,q)
        m.orb(center-q@Y*.005,(ht*.69,.003,ht*.758),'black',H,7,4,q)
        m.orb(center+V((-.002,-.008,.004)),.0022,'ivory',H,5,3)
        # Weighted brow folds move from the bridge toward the temple.
        a=space-width-4
        b=space+width+5
        lift=8 if g in ('Pachamama','Amaterasu') else 0
        m.sweep([point(s*x,z,9) for x,z in [(a,958+lift),(space*.84,963+brow*.56+lift),
                 (b*.93,965+brow+lift),(b+16,958+brow*.71)]],
                 [.005,.009,.008,.001] if female else [.01,.016,.011,.003],browColor,H,7,True,Z)
        m.sweep([point(s*x,z,11) for x,z in [(a+7,h-1),(space-3,h+aperture+1),
                 (b-6,h+slope+2),(b+7,h+slope+8)]],
                 [.003,.005,.004,.001],'copper' if solar else 'black',H,6,True,Z)
        if age:
            for j in range(age):
                m.sweep([point(s*x,z,1.7) for x,z in [(space*.62,917-j*6),(space,912-j*5),
                         (b-7,920-j*4),(b+11,927-j*8)]],
                         [.0006,.0018,.0016,.0003],'lips',H,5)
        if g=='Neith':
            m.sweep([point(s*x,z,6) for x,z in [(space+3,923),(b,942),(b+16,952),(b+22,973)]],
                    [.001,.007,.006,.001],'black',H,6)
        if g=='Amaterasu':
            m.sweep([point(s*x,z,3) for x,z in [(b-16,917),(b+2,922),(b+13,932)]],
                    [.001,.0035,.0006],'lips',H,6)
        if g=='Pachamama':
            for j in range(3):m.orb(point(s*(74+j*10),891+j*6,3),.003,'gold',H,6,3)
        if solar:
            m.sweep([point(s*x,z,5) for x,z in [(b,921),(space+8,904),(space+3,863)]],
                    [.008,.008,.002],'edge',H,5,False)
    # The nose joins the glabella with a bridge, a tip and two alae.
    tip=151+projection
    root=881 if age>=2 else 886 if not female else 889
    m.stack([(1+root*.001-.012,.013,.011,-.153),
             (1+root*.001,.001*nose,.014,-.001*(tip-19)),
             (1+root*.001+.012,.00083*nose,.023,-.001*(tip-23)),
             (1.925,.00054*nose,.019,-.155-.00033*projection),
             (1.965,.00059*nose,.018,-.153),(1.98,.00076*nose,.012,-.15)],skin,H,9,not solar)
    for s in (-1,1):
        a=V((s*.00083*nose,-.156-.00025*projection,1+root*.001))
        m.orb(a,(.009,.012,.008),skin,H,7,3)
        m.orb(a+V((0,-.009,-.0035)),(.005,.002,.0028),'copper' if solar else 'lips',H,6,3)
    # Two arcs give a different resting expression even at portrait scale.
    color='copper' if solar else 'lips'
    m.sweep([point(i*lip,mouth+rise*i*i+(2.3 if abs(i)==.37 else 0),6)
             for i in (-1,-.69,-.37,0,.37,.69,1)],[.001,.005,.006,.005,.006,.005,.001],color,H,6)
    m.sweep([point(i*lip,mouth-8+rise*i*i,5) for i in (-.86,-.53,0,.53,.86)],
             [.001,.005,.006,.005,.001],color,H,6)
    if g=='Susanoo':
        m.sweep([point(x,z,3.2) for x,z in [(-103,994),(-87,970),(-75,957)]],
                [.001,.004,.001],'lips',H,5)

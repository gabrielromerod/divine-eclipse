"""Finger contact, segmented cloth and ornamental cords on the shared rig."""
from form import *

# Centre line is the attachment socket. Finger centres wrap the outside of
# the shaft instead of burying it in a solid fist. Slight taper on the pinky.
def hand(m,g,s,l):
    parent=l+'Hand'
    side='L' if s>0 else 'R'
    w='Grip'+side
    holds=s<0 or g in ('Raijin','Viracocha','Supay','Athena')
    radius={'Amaterasu':.022,'Zeus':.033,'Raijin':.021,'Athena':.022,'Pachamama':.024,'Inti':.028,
            'Tsukuyomi':.024,'Ra':.029}.get(g,.026)
    r=radius if holds else .019
    base=V((s*1.045,-.049,1.64))
    def p(x,y,z):return base+V((s*x,y,z))
    # The heel of the palm narrows near the handle. The inboard row is
    # weighted to the anatomical wrist. The knuckle row follows the socket.
    rows=[(-.112,.049,.044,.044,parent),(-.084,.050,.058,.048,duo(parent,w,.36)),
          (-.059,.050,.066,.047,w),(-.030,r+.036,.070,.031,w),
          (.013,r+.034,.066,.025,w),(.031,r+.024,.057,.019,w)]
    m.loft([(p(x,y,0),Y*depth,s*Z*width,b) for x,y,width,depth,b in rows],'skin',9)
    for i in range(4):
        z=(1.5-i)*.032
        thick=(.0166,.017,.0164,.0142)[i]
        v=r+thick+.009
        if holds:
            angles=(80,32,-17,-66,-106,-139-i*3)
            pts=[p(v*cos(math.radians(a)),v*sin(math.radians(a)),z-.002*j*.32) for j,a in enumerate(angles)]
            pts[0]+=Y*.009
        else:
            # A relaxed free hand flexes from the little finger up.
            curl=(.15,.32,.56,.72)[i] if g not in ('Ares','Horus','Athena') else .94
            pts=[p(.012,.047,z),p(.039,.029-.005*i,z),
                 p(.073-.024*curl,.01-.026*curl,z),
                 p(.093-.067*curl,-.003-.046*curl,z+.003),
                 p(.105-.114*curl,-.014-.031*curl,z+.005)]
        m.sweep(pts,[thick*(1.064-.31*(j/(len(pts)-1))**3) for j in range(len(pts))],
                'skin',w,6,True,Z)
    # Opposed thumb follows the outside of the index finger and the handle.
    pts=[p(-.07,.039,.036),p(-r-.024,.008,.061),p(-r-.018,-.023,.052),
         p(-.022,-r-.034,.039),p(.009,-r-.037,.027)]
    if not holds:pts[-1]+=V((s*.015,-.025,.011))
    m.sweep(pts,[.022,.022,.019,.017,.012],'skin',w,7,True,Z)

def pendant(m,s,l,g):
    """Paired back cords and a loose lock or headdress tassel."""
    side='L' if s>0 else 'R'
    x=.23*s
    w='Cord'+side
    cord='gold' if g in ('Inti','Horus','Ra','Anubis','Athena') else 'trim'
    m.sweep([(x,.261,1.067),(x,.316,.956),(x+s*.026,.341,.834),(x+s*.029,.36,.764)],
            [.013,.012,.015,.009],cord,w,5,True,X,['Cape'+side,w,w,w])
    m.bar((x+s*.03,.36,.78),(x+s*.03,.382,.694),.025,'gold',w,6,.011,False)
    m.bar((x+s*.03,.382,.702),(x+s*.04,.396,.65),.014,'gem',w,5,.009)
    # Place behind the skull, well clear of the jaw and weapon arcs.
    hair=g in ('Zeus','Poseidon','Raijin','Pachamama','Viracocha','Susanoo','Tsukuyomi','Amaterasu','Neith','Athena')
    k='hair' if hair else 'cloth'
    w='Lock'+side
    x=.112*s
    m.sweep([(x,.151,1.988),(x*1.15,.197,1.835),(x*1.05,.233,1.712),
             (x*.89,.281,1.623),(x*.54,.298,1.553)],[.034,.04,.034,.028,.006],
            [k,'gold',k,k],w,6,True,X,['Head',w,w,w,w])
    m.bar((x*1.15,.208,1.825),(x*1.12,.212,1.789),.04,'gold',w,6,.038)

"""Arena kit at one meter per unit. Export each local pivot before arranging the source gallery."""
from form import *
import andes
import random
from motion import rot
BASE=UNITY/'Environment/Arena'
MANIFEST=UA/'Editor/Art/ArenaKit.json'
ENTRIES=[]
ONLY=set()
STATIC_EXPORT=False
COMPOSITES={}

def stone_mask():
    # Nonmetallic finish, alpha one. URP multiplies the alpha by the
    # material's original smoothness when sharing the mapped Lit variant.
    pixels=np.zeros((4,4,4),dtype=np.uint8)
    pixels[:,:,3]=255
    path=BASE/'Textures'/'DE_Eclipse_StoneFinish.png'
    png(path,pixels)
    mark(path.stem,'Linear finish',path)

def patina_mask():
    # Reuse the exact 4 x 4 UV islands in form.py. PNG red is metallic, alpha is smoothness.
    a=np.zeros((128,128,4),dtype=np.uint8)
    for i,key in enumerate(CELLS):
        metal=key in ('gold','edge','light','copper','gem')
        y=32*(3-i//4);x=32*(i%4)
        a[y:y+32,x:x+32,:]=(97,0,0,125) if metal else (4,0,0,56)
    path=BASE/'Textures'/'DE_Eclipse_Surface.png'
    png(path,a)
    mark(path.stem,'Generated',path)
    mask=bpy.data.images.load(str(path))
    mask.colorspace_settings.name='Non-Color'
    mask.alpha_mode='CHANNEL_PACKED'
    mask.pack()
    return mask

def combined_surface(realm,base,mask):
    material=base.copy()
    material.name=f'DE_{realm}_Patina'
    tree=material.node_tree
    shader=tree.nodes.get('Principled BSDF')
    tex=tree.nodes.new('ShaderNodeTexImage')
    tex.image=mask;tex.location=(-783,-285)
    split=tree.nodes.new('ShaderNodeSeparateColor')
    split.location=(-421,-244)
    invert=tree.nodes.new('ShaderNodeMath')
    invert.operation='SUBTRACT'
    invert.inputs[0].default_value=1.
    invert.location=(-422,-436)
    tree.links.new(tex.outputs['Color'],split.inputs[0])
    tree.links.new(split.outputs[0],shader.inputs['Metallic'])
    tree.links.new(tex.outputs['Alpha'],invert.inputs[1])
    tree.links.new(invert.outputs[0],shader.inputs['Roughness'])
    return material
TILES={
    'Eclipse':('353750','423F63','E5D6F7','8575A7','675789'),
    'Greek':('687F9B','AFBDD2','F8F2DC','A0B870','496F66'),
    'Japanese':('684959','966465','FFDDD6','E74768','426659'),
    'Egyptian':('B87548','D9A066','FFE5AC','B2B75B','50856A'),
    'Inca':('AA7848','5B5549','D3C39F','9A9688','668143')}
def noise(rng,n=1024):
    t=np.zeros((n,n),dtype='float32')
    for d,w in [(8,.44),(25,.29),(62,.185),(141,.125),(512,.079)]:
        a=rng.normal(0,1,(d,d));u=np.arange(n)/n*d;i=u.astype(int);j=(i+1)%d
        k=u-i;k=k*k*(3-2*k)
        row=a[:,i]*(1-k)+a[:,j]*k
        t+=w*(row[i,:]*(1-k[:,None])+row[j,:]*k[:,None])
    return t
def pavement(realm):
    # Chiselled flagstones, hand-cut joints, hairline veins and worn edges.
    lo,hi,*_=map(rgb,TILES[realm])
    rng=np.random.default_rng(102+list(TILES).index(realm))
    f=noise(rng);b=noise(rng)
    y,x=np.indices((1024,1024),dtype=float)/1024
    u=x+.0025*f;v=y+.0025*b
    nx,nz={'Eclipse':(4,4),'Greek':(5,6),'Japanese':(4,8),'Egyptian':(3,4),'Inca':(5,6)}[realm]
    a=u*nx+np.floor(v*nz)%2*(0 if realm=='Eclipse' else .5)
    c=v*nz
    ix=np.floor(a).astype(int)%nx;iz=np.floor(c).astype(int)%nz
    fx=a%1;fy=c%1
    e=np.minimum(np.minimum(fx,1-fx)/nx,np.minimum(fy,1-fy)/nz)
    t=.47+.21*f+.14*b+rng.uniform(-.23,.23,(nx,nz))[ix,iz]
    if realm=='Egyptian':
        t+=.12*np.sin(60*x+f*2+8*y);t+=.25*f
    if realm in ('Eclipse','Greek'):
        t+=.25*np.exp(-np.abs(b+f*.6)*23)
    color=lo+(hi-lo)*t[...,None]
    edge=(1-.43*np.exp(-e*610)+.127*np.exp(-abs(e-.0045)*440)*(2*(fx+fy<1)-1))
    grain=rng.normal(0,1,(1024,1024))
    color*=edge[...,None]*(1+.033*grain+.033*f)[...,None]
    p=BASE/'Textures'/f'DE_{realm}_Paving.png'
    png(p,np.clip(color,0,255).astype('uint8'));mark(p.stem,'Generated',p)
    mat=bpy.data.materials.new(f'DE_{realm}_Paving')
    mat.use_nodes=True
    node=mat.node_tree.nodes.new('ShaderNodeTexImage')
    node.image=bpy.data.images.load(str(p));node.image.pack();node.location=(-610,180)
    bs=mat.node_tree.nodes.get('Principled BSDF')
    bs.inputs['Roughness'].default_value=.91
    mat.node_tree.links.new(node.outputs['Color'],bs.inputs['Base Color'])
    return mat
class Kit(Mesh):
    def __init__(self):
        super().__init__();self.boxes=[];self.traversal='Detail'
    def block(self,x,y,z,w,h,d):
        # Geometry uses Blender space. Collider offsets are already in Unity space.
        self.boxes.append(dict(x=x,y=y,z=z,w=w,h=h,d=d))
    def slab(self,x,y,z,w,d,h,k,bev=.04):
        self.box((x,y,z+h/2),(w,d,h),k,None,bevel=bev)
    def disc(self,z,r,h,k,n=16,top=None,x=0,y=0):
        top=r if top==None else top
        self.stack([(z,r,r,y,x),(z+h,top,top,y,x)],k,None,n,False)
    def edge(self,r,z,w,k,n=32):
        # Flat circular inlay.
        self.loft([((0,0,z),(r+w*.5)*X,(r+w*.5)*Y,None),((0,0,z),(r-w*.5)*X,(r-w*.5)*Y,None)],k,n,False,False)
    def relief(self,pts,z,k):
        self.face([self.vertex((x,y,z),None) for x,y in pts],k)
    def diamond(self,x,y,z,a,b,k):
        self.relief([(x-a,y),(x,y-b),(x+a,y),(x,y+b)],z,k)
    def export(self,realm,kind,mats):
        name='DE_'+realm+'_'+kind
        shared=self.traversal not in ('Pickup','Floor','Relic') and kind!='Landslide'
        if shared:
            self.mi=[0]*len(self.f)
            mats=[COMPOSITES[realm]]
        ob=self.object(name,mats);p=BASE/'Models'/(name+'.fbx')
        if (not ONLY and not STATIC_EXPORT) or (STATIC_EXPORT and shared) or name in ONLY or kind in ONLY or not p.exists():fbx([ob],p)
        mark(name+' · Model','Exported',p)
        ENTRIES.append(dict(id=name,realm=realm,kind=kind,triangles=len(ob.data.loop_triangles),
           materials=len(ob.data.materials),textureSize=1024,role=self.traversal,boxes=self.boxes))
        # Spatial separation in the authoring file does not affect meters or pivots in FBX.
        i=len(ENTRIES)-1;ob.location=((i%7)*31,(i//7)*31,0)
def tile(realm,kind,mat):
    m=Kit()
    p=[(-5,-5),(5,-5),(5,5),(-5,5)]
    if kind=='CornerR':p=[(-5,-5),(5,5),(-5,5)]
    if kind=='CornerL':p=[(5,-5),(5,5),(-5,5)]
    m.face([m.vertex((-x,-z,0),None) for x,z in p],'ink')
    m.uv=[(x*.1+.5,z*.1+.5) for x,z in p]
    m.traversal='Floor'
    m.export(realm,kind,[mat])
def radial(m,r,z,k,count,w,h,phase=0):
    for i in range(count):
        t=TAU*i/count+phase
        c=V((cos(t),sin(t),0))*r;v=unit(c);u=Z.cross(v)
        p=c+Z*z
        m.face([m.vertex(j,None) for j in [p+v*h,p+u*w,p-v*h,p-u*w]],k)
def dais(m,r,typ):
    count=32 if r>4 else 20
    m.disc(.006,r,.069,'shadow',count,r-.08)
    m.disc(.075,r-.08,.052,'hair',count,r-.155)
    m.disc(.127,r-.155,.032,'ink',count)
    m.edge(r-.23,.161,.084,'gold',count)
    m.edge(r-.57,.162,.042,'edge',count)
    radial(m,r-.398,.166,'gem',count,.129,.122,TAU/count*.5)
    m.edge(r*.55,.163,.064,'cloth',count)
    if typ=='altar':
        radial(m,1.36,.176,'gold',8,.155,.47)
        m.disc(.163,.77,.047,'cloth',12,.69)
        m.edge(.65,.218,.068,'light',20)
        m.diamond(0,0,.226,.38,.49,'gold')
    m.traversal='Low'
def pillar(m,realm,x,y,scale=1,h=3.1,block=True):
    r=.392*scale
    if block:m.block(-x,h*.5,-y,r*2.32,h,r*2.32)
    if realm=='Greek':
        m.slab(x,y,0,r*2.7,r*2.7,h*.1,'hair')
        m.disc(h*.095,1.28*r,.21,'ivory',12,r,x,y)
        m.disc(h*.095+.2,1.08*r,.104,'gold',12,None,x,y)
        m.disc(h*.095+.301,r,h*.754-.245,'ivory',12,.816*r,x,y)
        m.disc(h*.86,.94*r,.104,'gold',12,None,x,y)
        m.disc(h*.86+.104,.95*r,h*.107,'ivory',12,1.327*r,x,y)
        m.slab(x,y,h*.985,2.8*r,2.8*r,.14,'ivory')
    elif realm=='Japanese':
        m.slab(x,y,0,2.7*r,2.7*r,.433,'ink')
        m.disc(.415,r,h-.415,'cloth',10,.94*r,x,y)
        m.disc(.428,1.06*r,.095,'gold',10,None,x,y)
        m.disc(h-.225,1.07*r,.17,'ink',10,None,x,y)
        m.slab(x,y,h-.072,2.6*r,2.6*r,.126,'gold')
    elif realm=='Egyptian':
        m.slab(x,y,0,2.65*r,2.65*r,.322,'leather')
        m.disc(.312,1.17*r,.19,'gold',10,1.05*r,x,y)
        m.disc(.497,1.06*r,h*.685,'hair',10,.85*r,x,y)
        m.disc(h*.686+.49,.86*r,.28,'trim',10,1.44*r,x,y)
        m.disc(h*.686+.766,1.44*r,h*.314-.749,'gold',10,None,x,y)
    else:
        andes.ashlar(m,(x,y),2.32*r,2.32*r,0,h,seed=abs(int(x*117)))
        for s in (-1,1):
            andes.panel(m,V((x,y+s*r*1.16,0)),s*Y,1.61*r,h*.56,h*.29,'trim',.032,1)
def wall(realm,mats):
    m=Kit()
    if realm=='Inca':
        andes.ashlar(m,(0,0),10,.97,-.21,1.57,ends=False)
        m.block(0,.785,0,10,1.57,.97)
        m.export(realm,'Wall',mats)
        return
    m.slab(0,0,0,10,.95,.39,'leather' if realm=='Egyptian' else 'ink',.07)
    for i in range(5):
        x=i*2-4
        m.slab(x,0,.39,1.994,.82,.85,'cloth' if realm=='Japanese' else 'hair',.073)
    m.slab(0,0,1.24,10,.987,.168,'ink')
    m.slab(0,0,1.405,9.98,.72,.045,'gold',.01)
    for s in (-1,1):
        m.slab(s*4.594,0,.22,.752,.992,1.48,'ink',.055)
        m.slab(s*4.594,0,1.68,.767,.998,.127,'gold')
    m.block(0,.845,0,10,1.69,1)
    m.export(realm,'Wall',mats)
def lintel(m,realm,y,h,half,deep):
    w=2*half
    if realm=='Greek':
        m.slab(0,y,h,w+.95,deep,.304,'ivory')
        m.slab(0,y,h+.30,w+1.21,deep+.275,.122,'gold')
        m.panel([(-half-.53,y-deep*.5,h+.418),(half+.53,y-deep*.5,h+.418),(0,y-deep*.5,h+1.54)],'cloth',None,deep)
        for s in (-1,1):
            m.bar((0,y,h+1.53),(s*(half+.685),y,h+.422),(.14,deep*.57+.08),'ivory',None,4, smooth=False)
        for s in (-1,1):m.orb((0,y+s*(deep*.5+.02),h+.853),(.31,.092,.31),'edge',None,10,4)
    elif realm=='Japanese':
        m.slab(0,y,h-.47,w+1.21,deep*.47,.196,'cloth')
        m.slab(0,y,h,w+1.61,deep,.287,'cloth')
        m.slab(0,y,h-.572,.47,deep*.79,.693,'ink')
        m.slab(0,y,h-.477,.24,deep*.814,.408,'gold')
        for s in (-1,1):
            m.sweep([(0,y,h+.397),(s*half*.72,y,h+.401),(s*half,y,h+.513),(s*(half+1.275),y,h+.879)],
              [(.94*deep,.254),(.94*deep,.25),(.94*deep,.222),(.855*deep,.094)],'ink',None,6,False,Y)
            m.orb((s*(half+1.24),y,h+.888),(.12,.12,.17),'gold',None,6,4)
    elif realm=='Egyptian':
        m.slab(0,y,h-.07,w+1.218,deep,.45,'ink')
        m.slab(0,y,h+.291,w+1.62,deep+.16,.323,'hair')
        m.slab(0,y,h+.613,w+1.741,deep+.22,.101,'gold')
        for s in (-1,1):
            m.orb((0,y+s*deep*.59,h+.212),(.471,.14,.471),'gold',None,16,5)
            m.orb((0,y+s*deep*.68,h+.212),(.336,.122,.336),'gem',None,16,5)
            for j in range(3):
                m.slab(0,y+s*deep*.525,h+.36-j*.144,w-.46-j*.91,.11,.097,'gold' if j!=1 else 'cloth')
    else:
        # A single battered lintel between inclined shoulders.
        for side in (-1,1):
            a=side*(half-.5)
            b=side*(half-1.21)
            m.panel([(a,y-deep*.4,h-1.92),(b,y-deep*.4,h),
                     (side*(half+.14),y-deep*.4,h)],'skin',None,deep*.8,Y)
        andes.ashlar(m,(0,y),w+1.18,deep,h-.06,h+.754,seed=53)
        for s in (-1,1):
            # Recesses across the top of the portal face the approach.
            for x in (-1.84,0,1.84):
                andes.portal(m,(x,y+s*deep*.5),s*Y,.63,h+.091,.422)
        # The woven band ties the middle five stones and drapes over the outer edges.
        for j in range(-2,3):
            x=j*.62
            q=[(x-.31,y-deep*.5),(x+.31,y-deep*.5),(x+.31,y+deep*.5),(x-.31,y+deep*.5)]
            m.relief(q,h+.79,'cloth' if j%2 else 'trim')
            m.relief([(u*.998,y+(v-y)*.79) for u,v in q],h+.804,'trim' if j%2 else 'trim2')
def gate(realm,mats):
    m=Kit()
    for s in (-1,1):pillar(m,realm,s*2.88,0,.98,3.884)
    lintel(m,realm,0,3.94,2.88,1.08)
    m.block(0,4.25,0,7.64,1.41,1)
    m.export(realm,'Gate',mats)
def andean_floor(m,r):
    # Keep the medium-grey stone inlay flush with the physical deck at 169 mm.
    count=32 if r>4 else 20
    m.disc(.005,r,.155,'hair',count,r-.12)
    andes.paving(m,(0,0),2*(r-.12),2*(r-.12),.169,85,count)
    m.edge(r-.28,.175,.073,'gold',count)
    m.traversal='Low'

def sanctuary(realm,mats):
    m=Kit()
    if realm=='Inca':andean_floor(m,5.56)
    else:dais(m,5.56,'shrine')
    for s in (-1,1):
        for y in (-2.16,2.16):pillar(m,realm,s*3.16,y,1.42,4.87)
        lintel(m,realm,s*2.16,4.91,3.16,1.45)
        if realm!='Inca':m.slab(s*3.16,0,4.895,1.19,5.24,.33,'ink')
        m.block(0,5.43,s*2.16,8.52,1.98,1.56)
    if realm=='Japanese':
        # Open center, curved eaves above the paired torii.
        for s in (-1,1):
            y=2.169*s
            for j in range(2):
                m.slab(0,y,5.56+j*.57,7.98-j*1.71,2.089-j*.334,.55,'ink',.17)
                m.slab(0,y,5.981+j*.57,7.59-j*1.74,2.059-j*.343,.151,'cloth')
            m.slab(0,y,6.66,6.14,.556,.277,'gold')
            for i in range(7):
                x=(i-3)*1.06
                m.bar((x,y-1.233,5.976),(x*.773,y,6.769),.08,'hair',None,5,smooth=False)
                m.bar((x,y+1.233,5.976),(x*.773,y,6.769),.08,'hair',None,5,smooth=False)
            for x in (-2.41,2.41):
                m.bar((x,y,4.06),(x,y,4.689),.05,'gold',None,5,smooth=False)
                m.orb((x,y,3.862),(.278,.278,.472),'gem',None,8,5,smooth=False)
                m.disc(3.399,.197,.083,'gold',8,None,x,y)
    elif realm=='Greek':
        for s in (-1,1):
            for j in range(5):
                x=s*3.168;y=-1.672+j*.841
                m.slab(x,y,5.213,1.217,.7,.277,'ivory',.036)
                m.slab(x,y,5.492,1.224,.182,.102,'gold',.024)
            for j in range(-4,5):
                m.slab(.763*j,2.16*s,5.166,.313,1.571,.183,'copper',.012)
            for a in (-1,1):
                x=a*3.161;y=s*2.16
                for k in range(8):
                    v=V((cos(k*pi/4),sin(k*pi/4),0))
                    m.sweep([V((x,y,.862))+.541*v,V((x,y,4.134))+.448*v],[.057,.043],'ivory',None,5,False)
    elif realm=='Inca':
        # Keep the open court visible from overhead. Cloth ties join the two portals.
        for s in (-1,1):
            andes.ashlar(m,(s*3.16,0),1.22,3.04,4.81,5.456)
            for j in (-1,1):
                x=3.16*j;y=2.16*s+s*.68
                # Weave a broad oxide-red banner with square inlays on both approaches.
                andes.panel(m,V((x,y,0)),s*Y,1.06,1.61,3.27,'cloth',.084,1)
                for row in range(4):
                    andes.panel(m,V((x,y,0)),s*Y,.966,1.78+row*.774,.331,'trim',.095,1)
                for col in range(6):
                    a=V((x+col*.18-.45,y+s*.081,1.65))
                    m.bar(a,a-Z*(.27+.081*(col%2)),.046,'gold',None,4,.018,False)
            # A sheltered, tapered opening cut along either side of the court.
            for j in (-1,1):
                x=s*3.16
                m.panel([(x-.51,1.59*j,2.32),(x-.51,1.16*j,4.83),
                         (x-.51,1.82*j,4.83)],'ivory',None,1.02,X)
    else:
        for s in (-1,1):
            y=2.16*s
            m.bar((0,y-.308,6.423),(0,y+.308,6.423),.911,'ink',None,20,smooth=False)
            m.bar((0,y-.322,6.423),(0,y+.322,6.423),.792,'gem',None,16,smooth=False)
            for a in (-1,1):
                x=3.16*a
                for j in range(5):
                    m.box((a*(.96+.435*j),y,6.063+.04*j),(.411,.655,.593+.172*j),
                       'gold' if j%2 else 'cloth',None,rot(0,-a*25,0),.059)
                for j in range(4):
                    m.disc(.668+.356*j,.595-.016*j,.152,'cloth' if j%2 else 'gold',10,None,x,y)
    if realm!='Inca':
        m.edge(2.1,.17,.149,'gold')
        radial(m,1.487,.177,'light',8,.179,.425)
    m.export(realm,'Sanctuary',mats)
def altar(realm,mats):
    m=Kit()
    if realm=='Inca':andean_floor(m,3.52)
    else:dais(m,3.52,'altar')
    for s in (-1,1):
        pillar(m,realm,s*2.208,-1.453,.94,2.951)
        x=s*2.208;y=-1.453
        m.disc(3.061,.398,.156,'gold',8,.547,x,y)
        m.disc(3.214,.44,.766,'light',7,.034,x,y)
    m.export(realm,'Altar',mats)

def relief(realm,mats):
    m=Kit();rng=random.Random(realm)
    if realm=='Egyptian':
        for x,y,r,h in [(-1.292,.27,3.16,2.233),(1.456,-.24,2.939,1.941),(.83,1.02,2.919,1.267)]:
            m.orb((x,y,-.39),(r,r*.79,h),'copper' if x>1 else 'hair',None,11,5,rot(0,x*6,16),False)
    else:
        for i in range(6):
            m.orb((rng.uniform(-2.4,2.4),rng.uniform(-1,1),.375),
                  (rng.uniform(1.12,2.1),rng.uniform(1,2.1),rng.uniform(.962,2.489)),
                  'copper' if i%2 else 'hair',None,7,3,rot(21,i*18,47*i),False)
        for j in range(12):
            a=TAU*j/12
            x=3.015*sin(a);y=1.92*cos(a)
            m.orb((x,y,.12),(.826,.57,.584),'lips' if j%3 else 'skin',None,7,3,rot(5,7,j*30),False)
    m.block(0,1,0,6.971,2,4.754)
    m.export(realm,'Terrain',mats)
def pathwork(realm,mats):
    m=Kit()
    m.slab(0,0,.005,6.041,10,.059,'ink',.021)
    for x in (-1.21,1.21):
        for j in range(4):
            m.slab(x,-3.75+2.5*j,.064,2.396,2.471,.042,'hair',.019)
    for s in (-1,1):
        m.slab(2.493*s,0,.064,.114,10,.047,'gold')
        m.slab(2.68*s,0,.064,.251,10,.043,'cloth')
        for i in range(5):
            m.diamond(s*2.68,2*i-4,.114,.115,.285,'light')
            x=s*2.093;y=2*i-4
            if realm=='Greek':
                for k in range(3):
                    u=x-.21*s*k
                    m.diamond(u,y+.14*k,.113,.099,.114,'copper')
            elif realm=='Egyptian':
                m.diamond(x,y,.113,.156,.477,'copper')
                m.diamond(x,y,.116,.072,.263,'ivory')
            elif realm=='Japanese':
                for a in (-1,1):
                    m.diamond(x-.077*a,y+.071*a,.113,.094,.189,'copper')
                m.diamond(x-.246,y-.064,.114,.094,.163,'copper')
            else:
                m.diamond(x,y,.113,.199,.31,'copper' if realm=='Inca' else 'cloth')
                m.diamond(x,y,.116,.101,.138,'hair')
            m.diamond(0,y,.116,.081,.105,'copper')
        m.slab(s*2.317,0,.106,.028,9.959,.007,'copper',0)
    m.traversal='Low'
    m.export(realm,'Way',mats)
def thunderhead(m):
    # A high, broken cloud shelf. Leave a window between the two banks to see
    # the hazard beneath them from the fixed isometric camera.
    rng=random.Random(1989)
    for j,(x,y,h,w,d) in enumerate([
        (-1.69,-.32,4.96,1.78,1.41),(.64,-1.42,5.25,1.97,1.25),(-.14,-.71,5.81,1.45,1.49),
        (-2.61,.6,5.27,1.19,1.04),(1.88,-.77,4.84,1.25,1.18),(-.37,1.05,4.69,1.6,.86),
        (2.84,.095,5.04,.91,.83),(-1.83,1.79,4.65,1.12,.65),(.05,-2.61,5.01,.91,.72)]):
        m.orb((x,y,h),(w,d,.48+.37*rng.random()),'hair',None,8,4,rot(j*5,0,31*j),True)
    m.orb((0,-.38,5.28),(3.55,1.72,.98),'ink',None,12,5,rot(2,-6,10),True)
    for j in range(14):
        t=TAU*j/14
        r=rng.uniform(.43,.93)
        m.orb((cos(t)*2.37,sin(t)*1.74-.19,5.26+.38*sin(5*t)),(r*1.42,r,1.08*r),
              'hair',None,7,4,rot(0,0,14*j),True)
    # Tapered gusts lift in broken arcs above the windward stones.
    for j in range(7):
        for i in range(9):
            t=(i/9)*.77+j*TAU/7
            def gust(a,side):
                span=.002+.066*sin(pi*a/9)
                u=t+(a-i)*.77/9
                r=4.025-.24*sin(2*u+j)-.31*(a/9)
                return m.vertex((r*cos(u),r*sin(u),.51+.33*(j%3)+.136*a+side*span+.22*sin(u*5)),None)
            m.face([gust(i,-1),gust(i+1,-1),gust(i+1,1),gust(i,1)],'ivory')

def zone(realm,mats):
    m=Kit();k={'Greek':'Lightning','Japanese':'Fog','Egyptian':'Sandstorm','Inca':'Landslide'}[realm]
    if k=='Landslide':
        for i in range(5):
            m.orb((i*1.171-2.32,0,.428),(.921,1.017,1.247-.147*(i%3)),'copper' if i%2 else 'hair',None,7,4,rot(i*17,i*14,42),False)
        m.block(0,.92,0,6.32,1.84,1.94)
    elif k=='Lightning':
        thunderhead(m)
    else:
        m.edge(4.15,.027,.107,'cloth',36)
        m.edge(4.04,.035,.071,'gem',36)
        radial(m,3.73,.045,'gold',12,.147,.249)
        if k=='Fog':
            for s in (-1,1):
                x=s*3.917
                m.slab(x,0,0,.749,.749,.481,'ink')
                m.disc(.46,.19,1.28,'cloth',8,None,x,0)
                m.slab(x,0,1.536,.848,.848,.136,'ink')
                m.slab(x,0,1.672,.65,.65,.708,'light')
                m.disc(2.359,.805,.427,'ink',4,.219,x,0)
                m.block(-x,1.329,0,.76,2.658,.76)
            for j in (1,2,3):m.edge(.853*j,.039,.056,'skin',24)
        else:
            for s in (-1,1):
                x=3.918*s
                m.slab(x,0,.005,1.316,1.316,.536,'leather')
                m.stack([(.535,.823,.823,0,x),(3.452,.449,.449,0,x),(4.227,.018,.018,0,x)],['cloth','gold'],None,4,False)
                m.block(-x,2,0,1.261,4,1.261)
            for j in range(3):
                pts=[(math.sin(.21*i+j*2.094)*(.46+.137*i),math.cos(.21*i+j*2.094)*(.46+.137*i),.052) for i in range(21)]
                m.sweep(pts,.044,'gem',None,4,False,Z)
    m.export(realm,k,mats)
def inca(mats):
    m=Kit()
    for i in range(3):
        m.slab(0,0,i*.5,8,10,.487,'hair' if i%2==0 else 'cloth',.069)
    m.slab(0,0,1.458,8,10,.042,'lips')
    for i in range(5):
        for j in range(3):
            m.slab((j-1)*2.083,(i-2)*2,1.5,2.06,1.952,.028,'hair' if (j+i)%4 else 'copper',.008)
        for s in (-1,1):
            m.diamond(3.463*s,(i-2)*2,1.532,.182,.612,'skin')
    for s in (-1,1):m.slab(s*3.8,0,1.497,.104,9.956,.02,'gem')
    m.traversal='Terrace'
    m.block(0,.75,0,8,1.5,10)
    m.export('Inca','Terrace',mats)
    m=Kit()
    for i in range(10):
        # Continuous slope rises toward local +Z.
        y=3.6-i*.8
        m.slab(0,y,0,7.996,.797,(i+1)*.15,'hair' if i%2==0 else 'copper',.038)
        for s in (-1,1):m.slab(s*3.737,y,(i+1)*.15,.18,.794,.034,'gem')
    m.traversal='Ramp'
    m.export('Inca','Ramp',mats)
def eclipse(mats):
    m=Kit();dais(m,8.3,'center')
    # Four dark radial spokes keep the capture disc clear.
    m.disc(.159,4.62,.073,'shadow',48,4.523)
    # Brass graduations around the open capture floor.
    radial(m,4.194,.241,'edge',64,.027,.139)
    radial(m,7.317,.185,'cloth',48,.125,.348,pi/48)
    m.edge(7.593,.179,.04,'gem',48)
    m.edge(5.31,.173,.052,'gold',48)
    m.edge(5.179,.172,.032,'light',48)
    m.edge(4.435,.234,.109,'gold',48)
    m.edge(3.003,.234,.041,'light',48)
    m.edge(1.202,.236,.107,'gem',32)
    m.edge(1.048,.237,.023,'gold',32)
    radial(m,3.662,.241,'gem',16,.122,.462)
    radial(m,6.493,.181,'gold',32,.162,.72)
    radial(m,6.496,.184,'cloth',32,.097,.526)
    for j in range(4):
        t=j*pi*.5
        for s in (-1,1):
            x=cos(t+s*.497)*5.95;y=sin(t+s*.497)*5.95
            m.disc(.162,.479,.346,'gold',8,.392,x,y)
            m.disc(.506,.379,.61,'cloth',8,.261,x,y)
            m.disc(1.116,.262,.471,'light',6,.004,x,y)
            m.block(-x,.79,-y,.827,1.58,.827)
    m.export('Eclipse','Sanctuary',mats)
    m=Kit()
    m.disc(0,.69,.154,'ink',10,.626)
    m.disc(.154,.593,.074,'gold',10,.442)
    floating=len(m.v)
    m.orb((0,0,1.446),.551,'shadow',None,16,9)
    m.hoop((0,0,1.446),.629,.053,'edge',None,40,7,unit((1,-1,.23)))
    m.hoop((0,0,1.446),.853,.041,'gold',None,36,6,unit((.82,-1,-.963)))
    m.hoop((0,0,1.446),.918,.019,'light',None,36,6,unit((.82,-1,-.963)))
    for s in (-1,1):
        m.stack([(1.468+s*.766,.027,.027),(1.468+s*.946,.097,.097),(1.468+s*.971,.006,.006)][::s],'gold',None,6,False)
    for j in range(8):
        m.orb((.771*cos(j*TAU/8),.771*sin(j*TAU/8),1.409+.25*sin(1.572*j)),.055,'light',None,6,3)
    # Keep the free-floating assembly within the dial at 40 degrees of camera pitch.
    # The base, pivot and volume do not move.
    m.v[floating:]=[(x*.79,y*.79,(z-1.446)*.79+1.059) for x,y,z in m.v[floating:]]
    m.traversal='Relic'
    m.export('Eclipse','Relic',mats)
    m=Kit();dais(m,1.303,'spawn');m.edge(.518,.179,.054,'light',16)
    m.export('Eclipse','Seat',mats)
    m=Kit()
    for i in range(3):m.slab(0,0,.372*i,2.71-i*.319,2.71-i*.319,.389,'ink' if i%2==0 else 'gold')
    m.stack([(1.069,1.245,1.245),(1.476,1.049,1.049),(4.033,.554,.554),(4.448,.333,.333),(5.482,.007,.007)],
          ['gold','cloth','gold','light'],None,4,False)
    m.hoop((0,0,4.439),.78,.069,'gem',None,24,5,unit((1,-1,0)))
    m.block(0,2.1,0,2.48,4.2,2.48)
    m.export('Eclipse','Spire',mats)
def generate(task='kit',selected=()):
    from dressing import dress
    global STATIC_EXPORT
    init();ENTRIES.clear();ONLY.clear();COMPOSITES.clear()
    STATIC_EXPORT=task=='patina'
    stone_mask()
    if task=='finish':return
    mask=patina_mask()
    if task=='update':
        assert selected,'choose the modified module IDs or kinds'
        ONLY.update(selected)
    elif task=='objectives':ONLY.update(OBJECTIVES)
    elif task not in ('kit','patina'):raise ValueError(task)
    for realm in TILES:
        lo,hi,iv,leaf,deep=TILES[realm]
        p=BASE/'Textures'/f'DE_{realm}_Atlas.png'
        mats=atlas(realm,realm,p,{'hair':hi,'ivory':iv,'skin':leaf,'lips':deep,'copper':lo})
        mark(p.stem,'Generated',p)
        COMPOSITES[realm]=combined_surface(realm,mats[0],mask)
        mat=pavement(realm)
        tile(realm,'Ground',mat)
        pathwork(realm,mats)
        if realm=='Eclipse':
            eclipse(mats)
            objectives(mats)
        else:
            explorer(realm,mats)
            for side in ('CornerR','CornerL'):tile(realm,side,mat)
            for piece in (wall,gate,altar,sanctuary,relief,zone):piece(realm,mats)
            dress(realm,mats)
            if realm=='Inca':inca(mats)
    p=SRC/'Arena.blend'
    bpy.ops.wm.save_as_mainfile(filepath=str(p),compress=True)
    mark('Arena · Source','Saved',p)
    write_json(MANIFEST,dict(parts=ENTRIES))
    print('KIT',len(ENTRIES),'modules',sum(e['triangles'] for e in ENTRIES),'unique triangles')

OBJECTIVES=('Gold10G','DroppedGold','LostRelic','Guardian','StartingCache','Explorer')

def plinth(m,r=.868):
    m.traversal='Pickup'
    m.disc(.006,r,.07,'ink',12,r*.94)
    m.disc(.076,r*.92,.034,'gold',12,r*.86)
    m.disc(.11,r*.84,.08,'shadow',12,r*.778)
    m.edge(r*.705,.194,.04,'light',20)

def coin(m,p,normal,r,detail=False):
    c=V(p);d=unit(normal)
    m.bar(c-d*r*.19,c+d*r*.19,r,'gold',None,12,r*.962,False)
    m.bar(c+d*r*.19,c+d*r*.219,r*.761,'copper' if detail else 'edge',None,12,smooth=False)
    if detail:
        m.hoop(c+d*r*.219,r*.833,r*.075,'edge',None,12,4,d)
        u,v=frame(d)
        m.sweep([c+d*r*.223,c+d*r*.331],r*.56,'edge',None,4,False,u)
        m.sweep([c+d*r*.331,c+d*r*.368],r*.283,'gold',None,4,False,u)

def explorer(realm,mats):
    m=Kit();m.traversal='Pickup'
    # A raised compass needle on a low compass rose. No type or sacred figures on the floor.
    m.edge(.899,.031,.092,'ink',24)
    m.edge(.811,.037,.058,'gold',24)
    radial(m,.663,.041,'edge',8,.078,.26)
    m.disc(.021,.319,.115,'cloth',8,.218)
    m.disc(.136,.221,.136,'gold',8,.12)
    m.hoop((0,0,.981),.489,.049,'gold',None,16,5,unit((1,-1,0)))
    m.stack([(.434,.009,.009),(.926,.237,.237),(.99,.231,.231),(1.664,.006,.006)],
        ['cloth','gold','light'],None,4,False)
    m.hoop((0,0,.966),.247,.034,'edge',None,12,4,Z)
    m.export(realm,'Explorer',mats)

def objectives(mats):
    m=Kit();plinth(m,.836)
    for j,(x,y,n) in enumerate([(-.328,-.134,2),(.302,-.154,3),(0,.221,5)]):
        for i in range(n):
            coin(m,(x+.036*sin(i*2),y+.026*cos(3*i),.249+.107*i),Z,.254)
    coin(m,(0,0,1.211),(-1,1,.431),.467,True)
    for i in range(10):
        t=TAU*i/10
        p=V((0,0,1.211))+.594*(unit((1,1,0))*cos(t)+Z*sin(t))
        m.orb(p,(.051,.051,.097 if i%5==0 else .06),'edge',None,5,2,smooth=False)
    m.export('Eclipse','Gold10G',mats)
    # Spilled coins mark an unsecured drop. Keep the same diamond stamp.
    m=Kit();m.traversal='Pickup'
    m.stack([(.015,.22,.18),(.102,.414,.336),(.382,.476,.385),(.534,.28,.298),
           (.625,.192,.197),(.696,.237,.222),(.799,.316,.266)],
           ['ink','leather','leather','cloth','gold','trim'],None,10,False)
    for i in range(7):
        t=i*TAU/7+.24
        coin(m,(.627*cos(t),.537*sin(t),.072),(.201*cos(t),.156*sin(t),1),.246,i%2==0)
    coin(m,(.07,.025,.879),(-.755,.423,1),.246,True)
    m.export('Eclipse','DroppedGold',mats)
    m=Kit();plinth(m,.829)
    # A broken gold frame and floating shard keep this distinct from the central orrery.
    for j in (-1,1):
        m.sweep([(.14*j,0,.163),(.487*j,0,.439),(.632*j,0,1.014),(.536*j,0,1.388),(.302*j,0,1.71)],
            [.081,.116,.081,.058,.003],'gold',None,7,False)
        m.orb((.619*j,0,1.034),.111,'light',None,6,3,smooth=False)
    m.stack([(.451,.003,.003),(.994,.263,.196),(1.069,.246,.19),
          (1.421,.194,.134),(1.891,.006,.006)],['cloth','gold','light','gem'],None,5,False)
    for j in range(6):
        t=TAU*j/6
        m.orb((.404*cos(t),.404*sin(t),.783+.187*cos(2*t)),(.051,.051,.126),'light',None,5,2,smooth=False)
    m.export('Eclipse','LostRelic',mats)
    m=Kit();plinth(m,1.073)
    # Paired wings protect the tall center stone. The objective is a fixed prop.
    m.disc(.189,.639,.234,'cloth',8,.516)
    m.disc(.418,.548,.084,'gold',8,.593)
    m.stack([(.502,.471,.442),(1.396,.304,.285),(1.562,.414,.383),
           (1.653,.392,.377),(1.791,.28,.25)],['ink','gold','light','gold'],None,6,False)
    m.orb((0,0,1.997),.284,'light',None,8,4,smooth=False)
    m.hoop((0,0,2.011),.449,.046,'gold',None,20,5,unit((1,-1,.17)))
    for j in (-1,1):
        for k in range(3):
            a=.525+.146*k
            m.sweep([(.266*j,0,.404),(.465*j,0,.812),(.83*j,0,1.219),
                      (j*(.524+a*.51),0,1.421+k*.293)],
                [(.115,.067),(.129,.082),(.097,.067),(.016,.009)],
                'edge' if k==2 else 'cloth' if k==1 else 'gold',None,6,False,X)
        m.sweep([(.051*j,-.492,.658),(.348*j,-.389,1.035),(.305*j,-.27,1.406)],
                [.029,.067,.039],'edge',None,6)
    m.orb((0,-.431,1.125),(.134,.066,.251),'light',None,6,3,smooth=False)
    m.export('Eclipse','Guardian',mats)
    # A neutral supply case with a closed lid. Its contents remain undefined.
    m=Kit();m.traversal='Pickup'
    m.slab(0,0,.013,1.529,1.07,.173,'gold',.059)
    m.slab(0,0,.141,1.431,.976,.539,'cloth',.09)
    m.slab(0,0,.654,1.478,1.014,.073,'ink')
    m.slab(0,0,.724,1.498,1.026,.238,'ivory',.107)
    for s in (-1,1):
        m.slab(s*.494,0,.176,.126,1.054,.809,'gold')
        m.slab(s*.494,0,.977,.051,.863,.025,'cloth')
        m.slab(0,s*.516,.424,.292,.076,.359,'gold')
        m.orb((0,s*.556,.593),(.097,.033,.097),'light',None,6,3,smooth=False)
    m.disc(.963,.273,.026,'ink')
    m.edge(.264,.993,.05,'gold')
    m.diamond(0,0,.996,.124,.181,'light')
    m.export('Eclipse','StartingCache',mats)

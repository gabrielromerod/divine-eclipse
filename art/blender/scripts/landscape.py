"""Five original reliefs. Draw the visible road mask from the same metric graph as play."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
from routes import *
from form import *

COLORS=[
    ('606f59','a3b877','c7ae8a','d8ccbb','a19687','e3c38e'),
    ('34524c','748f56','986a59','b48b6b','685458','c1684c'),
    ('224641','96ad56','9c6644','b4a790','4e5145','cc9946'),
    ('c48450','f9d18a','ffda8e','e9b875','b57952','8d5e42'),
    ('282844','52577e','595877','69638b','373453','dbab64')]
def field(rng,h,w,k):
    noise=rng.standard_normal((k,k*2),dtype=np.float32)
    u,v=np.arange(w,dtype='f')*(k*2/w),np.arange(h,dtype='f')*(k/h)
    ix,iy=u.astype(int),v.astype(int)
    u=u%1;v=v%1
    u=u*u*(3-2*u);v=v*v*(3-2*v)
    row=noise[:,ix]*(1-u)+noise[:,(ix+1)%(2*k)]*u
    return row[iy]*(1-v[:,None])+row[(iy+1)%k]*v[:,None]

def ground(i,graph,fn):
    rng=np.random.default_rng(7310+17*i)
    area=18 if i==4 else 80
    bottom=-18 if i==4 else 0
    h,w=(1024,1024) if i==4 else (1024,2048)
    step=area*2/w
    x=np.arange(w,dtype='f')[None,:]*step-area+.5*step
    z=area-(np.arange(h,dtype='f')[:,None]+.5)*step
    lo,hi,soil,stone,mortar,trim=[rgb(k).astype('f') for k in COLORS[i]]
    base,grain,mid,detail=[field(rng,h,w,k) for k in (5,24,82,296)]
    grit=rng.standard_normal((h,w),dtype=np.float32)
    brush=base*.56+grain*.26+mid*.18+detail*.10
    def tint(a,b,t):return a+(b-a)*np.clip(t,0,1)[...,None]
    grass=tint(lo,hi,.48+brush*.39)
    grass=tint(grass,soil,(grain*.34+mid*.07+brush*.45-.20))
    if i==3:
        # Alternating narrow ridges and soft shadows follow the wind.
        ripples=np.sin((z+grain*.4+x*.29+np.sin(x*.44)*.52)*7)
        grass*=1.0+(.054*ripples+.057*mid)[...,None]
    if i==1:
        grass=tint(grass,rgb('fdbbb4'),(grit+grain*.4-2.15)*1.83)
    if i==2:
        courses=(z+.9*np.sin(x*.31))%11
        grass=tint(grass,rgb('abb654'),((abs(x)<23)&(z>28)&(z<54))*(.14+.14*np.sin(courses*2.2)))
    if i!=4:
        # Both sides of a diagonal share the same silt and gravel at the join.
        # Let broken fingers of soil extend irregularly into each biome.
        edge=np.maximum(z-abs(x),0)
        rim=tint(rgb('6f6e59'),rgb('b89b6d'),.43+.22*np.sin((z+abs(x))*1.8)+mid*.14)
        fringe=np.maximum(1.6,6.9+grain*1.7+mid*1.46+detail*.94)
        blend=np.clip((edge-.5)/fringe,0,1)
        grass=tint(rim,grass,blend*blend*(3-2*blend))
    # Use tight boxes to avoid visiting distant pixels for every segment.
    distance=np.full((h,w),200,dtype='f')
    side=np.zeros_like(distance);u=np.zeros_like(distance)
    for (ax,az),(bx,bz),r in graph.lines(i):
        dx=bx-ax;dz=bz-az;ll=hypot(dx,dz)
        col=slice(max(0,int((min(ax,bx)+area-r-3)/step)),min(w,max(0,int((max(ax,bx)+area+r+3)/step))))
        row=slice(max(0,int((area-max(az,bz)-r-3)/step)),min(h,max(0,int((area-min(az,bz)+r+3)/step))))
        xx=x[:,col]-ax;zz=z[row,:]-az
        along=(dx*xx+dz*zz)/ll
        k=np.clip(along/ll,0,1)
        d=np.hypot(xx-k*dx,zz-k*dz)
        mi=distance[row,col]>d-r
        distance[row,col][mi]=d[mi]-r
        side[row,col][mi]=d[mi]
        u[row,col][mi]=along[mi]
    dist=distance+.053*mid+.033*detail
    grass=tint(grass,soil,(1.13-dist)*.69)
    if i==3:
        road=tint(stone,mortar,.22+grain*.19+np.cos(6.2*side+mid*.42)*.09)
        road=tint(road,trim,((abs(dist+.35)<.06)|(abs(dist+.2)<.045))*.8)
    else:
        # Offset joints, beveled edges and hand-cut stones. Inca roads use smaller dry masonry.
        a=x+.033*mid+.023*detail;b=z+.025*mid-.026*detail
        if i==1:a,b=(a+b)*.71,(b-a)*.71
        nx=[1.89,.85,1.12,2,1.45][i];nz=[1.11,1.48,.60,2,1.45][i]
        if i==2:
            # Offset dry joints and rough, uneven stone flags. Avoid a brick grid.
            a=a+.123*np.sin(1.44*z+np.sin(x*2.7))+.038*grain
            b=b+.105*np.sin(x*1.91+np.cos(z*1.13))+.03*detail
        col=a/nx+.5*(np.floor(b/nz)%2)
        row=b/nz
        delta=np.minimum((.5-abs(col%1-.5))*nx,(.5-abs(row%1-.5))*nz)
        stones=rng.uniform(-.13,.11,(512,512))[np.floor(row).astype(int)%512,np.floor(col).astype(int)%512]
        if i==2:
            # Use the two nearest displaced sites for the abutting polygon edges.
            # The chipped surface varies per slab. Edge relief stays legible at 2K.
            u0=a/nx; v0=b/nz
            cx=np.floor(u0).astype(int);cy=np.floor(v0).astype(int)
            scatter=rng.uniform(-.325,.325,(3,256,256)).astype('f')
            first=np.full_like(u0,8); second=first.copy()
            for dx in (-1,0,1):
                for dy in (-1,0,1):
                    ix,iy=cx+dx,cy+dy
                    sx,sy,tintSeed=scatter[:,ix%256,iy%256]
                    dd=(u0-ix-.5-sx)**2+(v0-iy-.5-sy)**2
                    second=np.minimum(second,np.maximum(dd,first))
                    stones=np.where(dd<first,tintSeed*.36,stones)
                    first=np.minimum(first,dd)
            delta=.422*(np.sqrt(second)-np.sqrt(first))
        road=stone*(.98+stones+.056*grain+.049*mid)[...,None]
        road=tint(road,mortar,((.062-delta)*18))
        road*=1+(.108*np.exp(-((delta-.09)/.044)**2))[...,None]
        border=(abs(dist+.14)<.10)
        road=tint(road,mortar,border*.95)
        road=tint(road,trim,((abs(dist+.25)<.046)|((abs(u%1.95-.975)+abs(dist+.42))<.155))*.8)
    if i!=4:
        # Keep the road mask legible where two separate paving languages meet.
        road=tint(road,rgb('ba9f78'),(1.4-edge)*.64)
    out=tint(grass,road,(.06-dist)*8)
    for n,site in enumerate(graph.sites):
        if site['region']!=i:continue
        a,b=graph.xy(i,n)
        k=site['kind']
        if k not in ('Minor','Buff','Boss','Lightning','Cover','Sanctuary','Altar','Pass'):continue
        r=site['radius']; d=np.hypot(x-a,z-b)
        if i==2 and k in ('Boss','Buff','Minor','Pass','Altar','Sanctuary'):
            # Simple earth courts without decorative rings or ground glyphs.
            court=tint(soil,stone,.45+brush*.31+grain*.14)
            out=tint(out,court,(r+.44-d+.22*grain)*.97)
            continue
        if k=='Cover':
            out=tint(out,rgb('337465') if i==1 else rgb('789645'),(r+.21-d+mid*.15)*1.1)
        elif k=='Lightning':
            out=tint(out,rgb('475569'),(r+.24-d)*.65)
        else:
            out=tint(out,mortar,(r+.31-d)*.62)
            floor=tint(soil,stone,.55+brush*.39)
            if k in ('Boss','Minor','Buff'):
                angle=np.arctan2(z-b,x-a)
                floor=tint(floor,mortar,((abs(r-d-.49)<.13)|(abs(r-d-1.02)<.057))*.82)
                floor=tint(floor,trim,((abs(r-d-.48)<.065)|((abs(np.sin(angle*12))<.12)&(abs(d-r+.79)<.29)))*.95)
                # Mark the different encounters even before a creature is in sight.
                # Greek sunbursts, blossom lobes, Andean steps and a winged solar disc.
                if k=='Boss':
                    p=(x-a)/r;q=(z-b)/r
                    if i==0:
                        motif=(d/r < .44+.16*np.cos(12*angle))&(d/r>.29)
                    elif i==1:
                        motif=(abs(d/r-.404-.125*np.sin(5*angle))<.072)|(d/r<.13)
                    elif i==2:
                        u,v=np.minimum(abs(p),abs(q)),np.maximum(abs(p),abs(q))
                        motif=((u<.172)&(v<.541)|(u<.344)&(v<.354)) & (v>.165)
                    else:
                        motif=(d/r<.172)|((abs(p)>.184)&(abs(p)<.644)&(q<.126+abs(p)*.22)&(q>abs(p)*.55-.31)&(np.cos(p*51)>.05))
                    floor=tint(floor,mortar,motif*.51)
                    floor=tint(floor,trim,((abs(d-r*.218)<.057)|(abs(d-r*.69)<.053))*.81)
                elif k=='Buff':
                    floor=tint(floor,trim,(abs(d-r*.445+np.cos(6*angle)*.34)<.136)*.84)
            out=tint(out,floor,(r-.07-d)*5)
    if i==2:
        for a,b,rx,rz in [(-10,69,6.5,4.8),(-25,59,5.5,4.7),(-2,64,6,6)]:
            court=np.maximum(abs(x-a)/rx,abs(z-b)/rz)
            out=tint(out,road,(1.07-court+.05*grain)*9)
    if i==0:
        # A marble court around the acropolis, laid flush with the walkable hilltop.
        court=np.maximum(abs(x+1),abs(z-71.26))
        meander=(abs(court-6.94)<.073)|(abs(court-7.37)<.066)
        pave=tint(road,rgb('e7dac4'),.36+.078*detail)
        pave=tint(pave,rgb('394976'),(court>6.72)*.72)
        pave=tint(pave,trim,meander*.94)
        out=tint(out,pave,(7.62-court)*7)
    if i==4:
        d=np.hypot(x,z)
        k=np.sin(np.arctan2(z,x)*16)
        # Broken brass inlays make the threshold intentional at all four gates.
        edge=18-np.maximum(abs(x),abs(z))
        corner=np.minimum(abs(x),abs(z))
        out=tint(out,mortar,((edge<.83)&(corner>3.12))*.84)
        out=tint(out,trim,(((abs(edge-.107)<.069)|(abs(edge-.81)<.053)|
            (abs((corner%1.42)-.71)+abs(edge-.43)<.26))&(corner>3.12))*.93)
        out=tint(out,trim,((abs(d-9)<.047)|(abs(d-13.39)<.064)|((abs(k)<.073)&(abs(d-13.7)<.35)))*.93)
    out*=1+(.041*detail+.023*grit+.045*mid)[...,None]
    png(fn,np.uint8(np.clip(out,0,255)))
    mark(fn.stem+' · Texture','Painted',fn)

def surface(i,graph,update=True):
    name='DE_'+REALMS[i]+'_Landscape'
    path=ROOT_ASSETS/'Textures'/(name+'.png')
    if update:ground(i,graph,path)
    verts=[];faces=[];indices={}
    # Quads become two triangles except along the angled joins of compass sectors.
    left=-18 if i==4 else 18
    upper=18 if i==4 else 80
    for z in range(left,upper+1):
        edge=18 if i==4 else z
        for x in range(-edge,edge+1):
            indices[x,z]=len(verts);verts.append((-x,-z,height(i,x,z)))
    for z in range(left,upper):
        edge=18 if i==4 else z+1
        for x in range(-edge,edge):
            pts=[(x,z),(x+1,z),(x+1,z+1),(x,z+1)]
            faces.append(tuple(indices[v] for v in pts if v in indices))
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(verts,[],faces)
    mesh.polygons.foreach_set('use_smooth',np.ones(len(faces),dtype=bool))
    uv=mesh.uv_layers.new(name='Terrain')
    coords=[(.5-verts[idx][0]/(2*upper),(-verts[idx][1]+(18 if i==4 else 0))/(36 if i==4 else 80)) for face in faces for idx in face]
    uv.data.foreach_set('uv',np.asarray(coords,dtype='f').ravel())
    mesh.update();assert not mesh.validate()
    mat=bpy.data.materials.new(name);mat.use_nodes=True
    tree=mat.node_tree;tex=tree.nodes.new('ShaderNodeTexImage');tex.image=bpy.data.images.load(str(path));tex.image.pack()
    tree.links.new(tex.outputs['Color'],tree.nodes['Principled BSDF'].inputs['Base Color'])
    mesh.materials.append(mat)
    ob=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(ob)
    dest=ROOT_ASSETS/'Models'/(name+'.fbx')
    if update:fbx([ob],dest);mark(name,'Exported',dest)
    ob.rotation_euler[2]=-math.pi/2*i
    print('SURFACE',name,len(mesh.loop_triangles),flush=True)

if __name__=='__main__':
    init()
    g=Map()
    selected=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    for i in range(5):surface(i,g,not selected or REALMS[i] in selected)
    g.save()
    dst=SRC/'DE_Eclipse_Landscape.blend'
    bpy.ops.wm.save_as_mainfile(filepath=str(dst),compress=True)
    mark(dst.stem+' · Master','Generated',dst)

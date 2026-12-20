"""Mesh primitives, local UV islands and hand-authored textile functions."""
import math, bpy, numpy as np
from math import sin,cos,pi,sqrt,atan2
from mathutils import Vector as V, Quaternion, Matrix, geometry
from catalog import *
TAU=2*pi
X,Y,Z=V((1,0,0)),V((0,1,0)),V((0,0,1))
def rgb(code): return np.array(list(bytes.fromhex(code)),dtype=float)
def unit(a):return V(a).normalized()
def blend(a,b,t): return V(a).lerp(V(b),t)
def duo(a,b,t): return {a:1-t,b:t} if .001<t<.999 else (a if t<=.001 else b)
# Texture cells are laid out starting at the lower left. Border patterns are cut in UV space.
CELLS='ink cloth gold light skin shadow hair ivory copper leather trim trim2 gem edge lips black'.split()
def atlas(g,realm,p,extra=None):
    dark,coat,gold,light=PALS[realm]
    skin,hair,lip={'Zeus':('D08860','B8C2D9','974E39'),'Ra':('855037','21425C','543327'),
       'Inti':('A35B37','271929','7B3C30'),'Amaterasu':('FAC09B','211834','C62F4A')}.get(g,('997155','323244','7B4045'))
    colors=[dark,coat,'F5BD50',light,skin,dark,hair,'FFF2D9','AC512F','4B2931',coat,dark,gold,'FFE595',lip,'100F21']
    if extra:
        for k,v in extra.items():colors[CELLS.index(k)]=v
    a=np.zeros((1024,1024,3),dtype=float)
    y,x=np.indices((256,256),dtype=float)/255
    y=1-y
    rng=np.random.default_rng(812)
    for idx,k in enumerate(CELLS):
        base=rgb(colors[idx]); spec=k in ['gold','copper','edge','gem','light']
        lightness=.78+.24*y+.042*np.cos(2*pi*x*4)+.026*np.sin(2*pi*(x*8+y))
        if spec: lightness=.68+.32*y+.35*np.exp(-((y-.71-.09*np.cos(x*4*pi))/.12)**2)+.09*np.cos(8*pi*x)
        if k in ('skin','ivory','hair','lips'):lightness=.86+.16*y+.028*np.sin(8*pi*x)
        tint=lightness[:,:,None]*base
        if k in ('trim','trim2'):
            if g=='Inti':light='FFE18E'
            u=(x*8)%1; v=(y-.5)*2; f=np.abs(v)
            if realm=='Greek':
                line=(np.abs(v-.4*np.sign(u-.5))<.115)|((abs(u-.5)<.058)&(f<.46))|((abs(u-.5)>.444)&(f<.5))
            elif realm=='Egyptian':
                line=((abs(u-.5)<.14+.17*y)&(f<.63))|(np.abs(np.hypot((u-.5)*1.5,v)-.61)<.068)
            elif realm=='Japanese':
                line=(np.abs(np.sqrt(((u-.5)*1.45)**2+(v+.44)**2)-.66)<.104)|(np.abs(np.sqrt(((u-.5)*1.45)**2+(v+.44)**2)-.36)<.074)
            elif realm=='Inca':
                # Alternate cropped diamonds and divided squares as woven cells.
                u=(x*4)%1
                odd=np.floor(x*4)%2==1
                horizontal=np.abs(u-.5)*2
                line=np.where(odd,abs(horizontal+f-.61)<.12,
                    (abs(np.maximum(horizontal,f)-.51)<.11)|((horizontal<.09)&(f<.45)))
                line|=(horizontal>.86)|((horizontal+f)<.21)
            else:
                d=np.floor(np.abs(u-.5)*6)
                line=(abs(f-.19*(3-d))<.12)|(f+abs(u-.5)*1.8<.25)
            line|=(f>.74)&(f<.91)
            tint[line]=rgb('FFD575' if k=='trim' else light)*lightness[line,None]
        if k=='cloth':
            tint*=1+.012*(np.cos(x*120*pi)*np.sin(y*142*pi))[:,:,None]
        if k=='hair':tint*=1+.075*(np.sin(x*56*pi+y*1.9))[:,:,None]
        if k=='shadow':tint*=.52
        if g==realm and k in ('hair','ivory','skin','lips','copper','leather','shadow'):
            # Environment cells reserve broader, less directional tonal variation for paving.
            dust=.08*np.sin(7*x+2*np.sin(y*6))+.036*np.sin(15*y+5*x)+.016*np.sin(47*y-23*x)
            mottled=base*(.937+dust+.043*y)[...,None]
            if k=='shadow':mottled*=.52
            if k=='leather':mottled*=1-.157*np.maximum(np.sin(93*x+6*np.cos(14*y+4*x)),0)[...,None]**5
            if k in ('hair','ivory','copper'):
                veins=np.abs(np.sin(5*x+4*y+1.22*np.sin(9*y+x)+.195*np.sin(22*x+37*y)))
                mottled*=1+.066*np.exp(-veins[...,None]*16)
            tint=mottled
        if k=='light':tint+=15
        tint+=rng.normal(0,1.8,(256,256,1))
        j=3-idx//4;i=idx%4
        a[256*j:256*(j+1),256*i:256*(i+1)]=tint
    png(p,np.clip(a,0,255).astype('uint8'))
    print('ATLAS',g,p.name,1024,1024)
    img=bpy.data.images.load(str(p))
    mats=[]
    for name,metal,rough in [('Weave',.04,.68),('Inlay',.46,.32)]:
        m=bpy.data.materials.new(f'DE_{g}_{name}')
        m.use_nodes=True
        nt=m.node_tree
        node=nt.nodes.new('ShaderNodeTexImage');node.image=img;node.location=(-565,170)
        bs=nt.nodes.get('Principled BSDF')
        bs.inputs['Roughness'].default_value=rough;bs.inputs['Metallic'].default_value=metal
        nt.links.new(node.outputs['Color'],bs.inputs['Base Color'])
        if name=='Inlay':
            nt.links.new(node.outputs['Color'],bs.inputs['Emission Color'])
            bs.inputs['Emission Strength'].default_value=.17
        mats.append(m)
    img.pack()
    return mats

def frame(vec,ref=None):
    d=unit(vec)
    r=V(ref) if ref else (X if abs(d.x)<.84 else Y)
    u=(r-d*r.dot(d)).normalized()
    if u.length<.5:u=d.orthogonal().normalized()
    return u,d.cross(u)
class Mesh:
    def __init__(self):
        self.v=[];self.f=[];self.uv=[];self.w=[];self.mi=[];self.smooth=[]
    def vertex(self,p,w):
        idx=len(self.v);self.v.append(tuple(p));self.w.append(w)
        return idx
    def face(self,ids,k,coords=None,smooth=False):
        if coords is None: coords=[(.5+.48*cos(TAU*i/len(ids)),.5+.48*sin(TAU*i/len(ids))) for i in range(len(ids))]
        ix=CELLS.index(k)
        self.uv.extend([((ix%4+.045+.91*u)*.25,(ix//4+.045+.91*v)*.25) for u,v in coords])
        self.f.append(tuple(ids));self.mi.append(int(k in ('gold','edge','light','copper','gem')));self.smooth.append(smooth)
    def loft(self,rings,k,n=12,smooth=True,caps=True):
        # Each ring has (center, radius axis, second axis, weights). Optional custom perimeter.
        ids=[]
        for j,(p,u,v,w,*opt) in enumerate(rings):
            p=V(p);u=V(u);v=V(v);row=[]
            for i in range(n):
                t=TAU*i/n
                pt=p+u*sin(t)-v*cos(t)
                if opt and opt[0]: pt=opt[0](pt,t,i)
                row.append(self.vertex(pt,w))
            if j:
                c=k if isinstance(k,str) else k[j-1]
                for i in range(n):
                    ni=(i+1)%n
                    tu=i/n;tv=(i+1)/n
                    y,z=(0,1) if not isinstance(k,str) else ((j-1)/(len(rings)-1),j/(len(rings)-1))
                    self.face((ids[-1][i],ids[-1][ni],row[ni],row[i]),c,[(tu,y),(tv,y),(tv,z),(tu,z)],smooth)
            ids.append(row)
        if caps:
            self.face(ids[0][::-1],k if isinstance(k,str) else k[0])
            self.face(ids[-1],k if isinstance(k,str) else k[-1])
    def stack(self,rows,k,w,n=12,smooth=True,caps=True):
        # z, half width, half depth, Y offset, X offset, optionally override weights
        rings=[]
        for row in rows:
            z,a,b,y,x,d=(list(row)+[0,0,0,0,0,None])[:6]
            rings.append(((x,y,z),a*X,b*Y,d or w))
        self.loft(rings,k,n,smooth,caps)
    def sweep(self,pts,widths,k,w,n=8,smooth=True,ref=None,weights=None,caps=True):
        pts=list(map(V,pts));rs=[]
        for j,p in enumerate(pts):
            u,v=frame(pts[min(j+1,len(pts)-1)]-pts[max(j-1,0)],ref)
            r=widths[j] if isinstance(widths,list) else widths
            a,b=r if isinstance(r,tuple) else (r,r)
            rs.append((p,u*a,v*b,weights[j] if weights else w))
        self.loft(rs,k,n,smooth,caps)
    def bar(self,p,q,r,k,w,n=8,end=None,smooth=True):
        self.sweep([p,q],[r,r if end==None else end],k,w,n,smooth)
    def orb(self,p,r,k,w,n=10,m=6,rot=None,smooth=True):
        x,y,z=r if isinstance(r,tuple) else (r,r,r)
        mat=rot if rot is not None else Matrix.Identity(3)
        rings=[]
        for i in range(m+1):
            a=pi*((i+.12)/(m+.24)-.5)
            rings.append((V(p)+mat@(Z*z*sin(a)),mat@(X*x*cos(a)),mat@(Y*y*cos(a)),w))
        self.loft(rings,k,n,smooth)
    def box(self,p,size,k,w,rot=None,bevel=0):
        a,b,h=(v*.5 for v in size)
        mat=rot if rot is not None else Matrix.Identity(3)
        def section(t,cut):
            ax=a-cut;by=b-cut
            return (V(p)+mat@(Z*t),mat@(X*ax),mat@(Y*by),w,lambda pt,th,i: V(p)+mat@V(((-ax,ax,ax,-ax)[i],(-by,-by,by,by)[i],t)))
        rings=[section(-h,0),section(h,0)]
        if bevel:
            bvl=min(a*.45,b*.45,h*.48,bevel)
            rings=[section(-h,bvl),section(-h+bvl,0),section(h-bvl,0),section(h,bvl)]
        self.loft(rings,k,4,False)
    def panel(self,pts,k,w,thickness=.01,axis=Y):
        # Order the visible surface normal opposite the extrusion direction.
        ps=list(map(V,pts));d=V(axis).normalized()
        if sum((a.cross(b) for a,b in zip(ps,ps[1:]+ps[:1])),V((0,0,0))).dot(d)>0:ps.reverse()
        a=[self.vertex(p,w) for p in ps];b=[self.vertex(p+d*thickness,w) for p in ps]
        self.face(a,k);self.face(b[::-1],k)
        for j in range(len(ps)):
            i=j-1
            self.face([a[j],a[i],b[i],b[j]],k,[(0,1),(1,1),(1,0),(0,0)])
    def hoop(self,p,r,rad,k,w,n=24,m=6,normal=-Y):
        u,v=frame(normal);ctr=V(p);axis=unit(normal)
        rings=[]
        for i in range(n+1):
            d=u*cos(TAU*i/n)+v*sin(TAU*i/n)
            rings.append((ctr+d*r,d*rad,-axis*rad,w))
        self.loft(rings,k,m,True,False)
    def object(self,name,mats,rig=None):
        data=bpy.data.meshes.new(name);data.from_pydata(self.v,[],self.f)
        for mat in mats:data.materials.append(mat)
        data.polygons.foreach_set('material_index',np.array(self.mi,dtype=np.int32))
        data.polygons.foreach_set('use_smooth',np.array(self.smooth,dtype=bool))
        uv=data.uv_layers.new(name='Pattern')
        uv.data.foreach_set('uv',np.array(self.uv,dtype=np.float32).ravel())
        data.update()
        assert not data.validate(verbose=True),name
        ob=bpy.data.objects.new(name,data);bpy.context.collection.objects.link(ob)
        if rig:
            ob.parent=rig
            groups={b.name:ob.vertex_groups.new(name=b.name) for b in rig.data.bones}
            for i,w in enumerate(self.w):
                for bone,wt in ({w:1} if isinstance(w,str) else w).items():groups[bone].add([i],wt,'REPLACE')
            ob.modifiers.new('Shared Humanoid','ARMATURE').object=rig
        print('MESH',name,len(data.loop_triangles),'triangles',len(data.materials),'materials',flush=True)
        return ob
def init():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.preferences.filepaths.save_version=0
    sc=bpy.context.scene
    sc.render.fps=30
    sc.unit_settings.system='METRIC'
    return sc
def fbx(objects,p,animate=False,rigged=False,*,scratch=None):
    bpy.ops.object.select_all(action='DESELECT')
    for obj in objects:obj.select_set(True)
    bpy.context.view_layer.objects.active=objects[0]
    temp=path((scratch or TMP)/p.name)
    # A stationary Euler channel need not be zero. The FBX exporter
    # otherwise discards constant lower-arm and grip angles in slow idles.
    preserve=animate and objects[0].type=='ARMATURE' and 'GripR' in objects[0].pose.bones
    bpy.ops.export_scene.fbx(filepath=str(temp),use_selection=True,object_types={'MESH','ARMATURE'},
        axis_forward='-Z',axis_up='Y',bake_space_transform=not (animate or rigged),apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS',
        add_leaf_bones=False,mesh_smooth_type='OFF',use_triangles=True,path_mode='STRIP',
        bake_anim=animate,bake_anim_use_all_actions=False,bake_anim_use_nla_strips=animate,
        bake_anim_use_all_bones=preserve,bake_anim_simplify_factor=.12,bake_anim_force_startend_keying=True)
    temp.replace(path(p))
    print('FBX',p.name,p.stat().st_size,flush=True)

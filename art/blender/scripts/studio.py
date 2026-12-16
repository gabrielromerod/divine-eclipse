"""Blender turntable, portraits and consecutive frame proof sheets."""
from form import *
import OpenImageIO as oiio
def read(p):
    f=oiio.ImageInput.open(str(p))
    if not f:raise IOError(p)
    a=f.read_image(format=oiio.UINT8);f.close()
    return a
def background(p,realm,portrait=False):
    a=read(p)
    h,w,_=a.shape
    y,x=np.mgrid[0:h,0:w].astype('float32')
    x=x/w-.5;y=y/h-.5
    r=np.hypot(x,y+.05)
    base=rgb(PALS[realm][0])
    color=rgb(PALS[realm][1])
    if portrait:
        back=base*.49+np.clip(1-r[...,None]*1.53,0,1)*(color*1.15+56)
        line=np.minimum(abs(r-.39),abs(r-.407))
        bands=(line<.0035)|((r<.43)&(r>.41)&(np.cos(48*np.arctan2(y+.05,x))>.41))
        back[bands]=rgb('F8C775')*.87
        glow=np.clip(.4-r[...,None],0,1)
        back+=glow*rgb('FFE191')
    else:
        back=np.array([21.,25.,43.])+np.exp(-3*r[...,None]**2)*np.array([57.,68.,83.])
        back-=np.exp(-60*x[...,None]**2-820*(y[...,None]-.4)**2)*19
    alpha=a[:,:,3:4].astype(float)/255
    png(p,np.clip(a[:,:,:3]*alpha+back*(1-alpha),0,255).astype('uint8'))
def studio(sc):
    sc.render.engine='CYCLES'
    sc.cycles.device='CPU';sc.cycles.samples=6;sc.cycles.max_bounces=2
    sc.cycles.use_denoising=True
    sc.render.film_transparent=True
    sc.render.resolution_percentage=100
    sc.render.image_settings.file_format='PNG'
    sc.render.image_settings.color_mode='RGBA'
    sc.view_settings.view_transform='AgX'
    sc.view_settings.look='AgX - Medium High Contrast'
    sc.world=bpy.data.worlds.new('Sky');sc.world.use_nodes=True
    sc.world.node_tree.nodes.get('Background').inputs[0].default_value=(.34,.4,.56,1)
    for name,pt,color,power,size in [('Key',(-3,-4,5),(1,.81,.65),440,3),
                ('Bounce',(3,-2,3),(.55,.78,1),205,3.5),
                ('Rim',(2,2,4),(1,.72,.38),610,2),
                ('Silhouette',(-3,2,2),(.35,.64,1),410,2)]:
        lt=bpy.data.lights.new(name,'AREA')
        lt.color=color;lt.energy=power;lt.shape='DISK';lt.size=size
        ob=bpy.data.objects.new(name,lt);sc.collection.objects.link(ob)
        ob.location=pt;ob.rotation_euler=(V((0,0,1.32))-ob.location).to_track_quat('-Z','Y').to_euler()
    data=bpy.data.cameras.new('Portrait lens');data.type='ORTHO'
    cam=bpy.data.objects.new('Studio',data);sc.collection.objects.link(cam);sc.camera=cam
    return cam
def aim(cam,yaw,up,scale,z,x=0):
    f=math.radians(yaw);h=math.radians(up)
    cam.data.ortho_scale=scale
    direction=V((sin(f)*cos(h),-cos(f)*cos(h),sin(h)))
    cam.location=V((x,0,z))+direction*6
    cam.rotation_euler=(-direction).to_track_quat('-Z','Y').to_euler()
def shoot(sc,p,size,samples=6):
    sc.render.filepath=str(path(p))
    sc.render.resolution_x=size;sc.render.resolution_y=size
    sc.cycles.samples=samples
    bpy.ops.render.render(write_still=True)
def sheet(files,cols,p):
    a=read(files[0])[:,:,:3]
    h,w,c=a.shape
    out=np.zeros((((len(files)+cols-1)//cols)*h,w*cols,3),dtype='uint8')
    for i,file in enumerate(files):
        x=i%cols*w;y=i//cols*h
        out[y:y+h,x:x+w]=read(file)[:,:,:3]
    png(p,out)
def show(g,sc,rig,clips,quick=False):
    cam=studio(sc);out=OUT/g;realm=CHAMPS[g]
    for tr in rig.animation_data.nla_tracks:tr.mute=True
    rig.animation_data.action=clips['Idle'];sc.frame_set(1)
    files=[]
    for name,yaw,up in [('Front',0,4),('ThreeQuarter',-39,7),('Side',-90,3),('Back',180,4),('Isometric',-45,40)]:
        tall=g in ('Ra','Horus','Neith','Anubis','Raijin','Susanoo','Tsukuyomi','Viracocha','Pachamama')
        aim(cam,yaw,up,2.83 if tall else 2.77,1.245 if tall else 1.13)
        p=out/(name+'.png')
        shoot(sc,p,360 if quick else 640,3 if quick else 12)
        background(p,realm); files.append(p)
    sheet(files[:4],2,out/'Turntable.png')
    mark(g+' · Turntable','Rendered',out/'Turntable.png')
    aim(cam,-32 if g in ('Ra','Horus','Anubis') else -18,5,1.18 if tall else 1.01,1.974 if tall else 1.849)
    p=portrait(g)
    shoot(sc,p,512,8 if quick else 28)
    background(p,realm,True)
    mark(g+' · Portrait','Rendered',p)
def frame_motion(cam,g,sc,n):
    # Fit a single fixed camera to every posed vertex so a long attribute cannot
    # disappear above the contact sheet on a raised-arm or victory pose.
    obj=bpy.data.objects[f'DE_{g}_Regalia']
    lo=np.array([100.,100.]);hi=-lo
    axes=np.asarray(cam.rotation_euler.to_matrix())[:,:2]
    for i in range(1,CLIPS[n]+2):
        sc.frame_set(i)
        data=obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
        co=np.empty(len(data.vertices)*3,dtype='float32')
        data.vertices.foreach_get('co',co)
        v=co.reshape((-1,3))@axes
        lo=np.minimum(lo,v.min(0));hi=np.maximum(hi,v.max(0))
    mid=.5*(lo+hi)
    forward=cam.rotation_euler.to_matrix()@Z
    cam.location=V(axes@mid)+6*forward
    cam.data.ortho_scale=max(2.78,max(hi-lo)*1.116)
def sequence(g,sc,rig,clips,names):
    cam=studio(sc);out=OUT/g/'Motion'
    # The studio captures every animation sample. Rows form lossless contact sheets.
    sc.render.use_persistent_data=True
    sc.cycles.use_denoising=True
    for tr in rig.animation_data.nla_tracks:tr.mute=True
    for name in names:
        rig.animation_data.action=clips[name]
        files=[]
        aim(cam,-36,33,3.04 if name not in ('Ultimate','Victory','Death') else 3.7,1.18 if name!='Death' else .90)
        if g not in MVP:frame_motion(cam,g,sc,name)
        for i in range(1,CLIPS[name]+2):
            sc.frame_set(i)
            p=out/name/f'{i:03}.png'
            shoot(sc,p,208,8)
            background(p,CHAMPS[g]);files.append(p)
        sheet(files,8,out/(name+'.png'))
        mark(g+' · '+name,'Rendered',out/(name+'.png'))

def proof_grid(files,columns,file,factor=4):
    # Use integer box filters to keep single-pixel borders visible on a small review sheet.
    rows=[]
    for start in range(0,len(files),columns):
        cells=[]
        for source in files[start:start+columns]:
            a=read(source)[:,:,:3];h,w,c=a.shape
            cells.append(a.reshape(h//factor,factor,w//factor,factor,3).mean(axis=(1,3)).astype('uint8'))
        rows.append(np.hstack(cells))
    png(file,np.vstack(rows))
def fx_proofs():
    for realm in list(PALS)[:4]:
        files=[OUT/'VFX'/realm/g/f'{s}_{phase}.png' for g,(r,role) in ROSTER.items() if r==realm
               for s in SLOTS for phase in ('Warning','Impact')]
        target=OUT/'VFX'/f'{realm}.png'
        proof_grid(files,8,target)
        mark(f'{realm} · FX review','Captured',target)

def lineup(names,slug):
    # Link the final saved rigs side by side under a single orthographic lens.
    sc=init()
    n=len(names)
    span=2.68 if n==16 else 2.48
    for i,g in enumerate(names):
        with bpy.data.libraries.load(str(SRC/(g+'.blend')),link=False) as (source,imported):
            imported.objects=[s for s in source.objects if s in ('Armature',f'DE_{g}_Regalia')]
        rig=next(o for o in imported.objects if o.type=='ARMATURE')
        for obj in imported.objects:sc.collection.objects.link(obj)
        shift={'Poseidon':.133,'Viracocha':-.074}.get(g,0) if n==16 else 0
        rig.location.x=(i-(n-1)*.5)*span+shift
        rig.rotation_euler.z=.195
        assert rig.animation_data.action.name==f'DE_{g}_Anim_Idle'
    sc.frame_set(1)
    cam=studio(sc)
    factor=max(1.5,n*1.3)
    for ob in sc.objects:
        if ob.type!='LIGHT':continue
        target=V((0,0,1.32))
        ob.location=target+(ob.location-target)*factor
        ob.data.energy*=factor**2;ob.data.size*=factor
    aim(cam,0,8,n*span,1.24)
    width=536 if n==16 else 496
    sc.render.resolution_x=n*width;sc.render.resolution_y=608
    sc.cycles.samples=16
    p=path(OUT/'Roster'/(slug+'.png'))
    sc.render.filepath=str(p)
    bpy.ops.render.render(write_still=True)
    raw=read(p)
    for i,g in enumerate(names):
        a=raw[:,width*i:width*(i+1)]
        realm=CHAMPS[g];base=rgb(PALS[realm][0]);accent=rgb(PALS[realm][2])
        y,x=np.mgrid[0:608,0:width].astype('float32')
        x=x/width-.5;y=y/608
        radius=x*x+(y-.428)**2
        bg=base*.57+np.array([11,13,28])+np.exp(-4.9*radius[...,None])*np.array([38,51,71])
        bg-=np.exp(-22*x[...,None]**2-937*(y[...,None]-.894)**2)*24
        bg[595:599,34:-34]=accent
        bg[599:600,42:-42]=rgb(PALS[realm][3])
        alpha=a[:,:,3:4].astype(float)/255
        a[:,:,:3]=np.clip(a[:,:,:3]*alpha+bg*(1-alpha),0,255).astype('uint8')
        if n==16:assert max(alpha[:,:3].max(),alpha[:,-3:].max())<.01,g
        assert alpha[:4].max()<.01 and alpha[-4:].max()<.01,g
    flat=raw[:,:,:3]
    png(p,flat)
    mark('Lineup · '+slug,'Rendered',p)
    if len(names)==16:
        page=OUT/'Roster/ByPantheon.png'
        png(page,np.vstack(np.hsplit(flat,4)))
        mark('Lineup · By pantheon','Rendered',page)

def arena_proofs():
    evidence=json.loads((CHECK/'EventPreviews.json').read_text())
    area=OUT/'Arena/Events'
    regions=[d['region'] for d in evidence['weather']]
    radii=[int(d['requested']) for d in evidence['rings']]
    for name,files,columns,factor in [
        ('Weather',[f'{realm}_{phase}' for realm in regions for phase in ('Warning','Play','Motion','Stop')],4,4),
        ('Dials',[f'{realm}_Claim_{state}' for realm in [*regions,'Eclipse'] for state in ('000','050','100')],3,4),
        ('Radii',[f'Radius_{r}m' for r in radii],3,4),
        ('Edge',[f'Edge_{r}m' for r in radii],3,4),
        ('Landmarks',[f'{realm}_Coverage' for realm in regions],2,3)]:
        p=area/(name+'.png')
        proof_grid([area/(item+'.png') for item in files],columns,p,factor)
        mark('Preview sheet · '+name,'Generated',p)

def compare_atlas():
    """Compare the fixed arena cameras with the pre-optimization captures in 0882540."""
    source=TMP/'TwoSlot'
    reports=[]
    base=OUT/'Arena'
    for path in sorted(base.rglob('*.png')):
        name=path.relative_to(base)
        if not (source/name).is_file() or path.stem.startswith('Paths'):continue
        if path.parent.name=='Events' and '_' not in path.stem:continue
        a=read(source/name)[:,:,:3]
        b=read(path)[:,:,:3]
        assert a.shape==b.shape,name
        delta=np.abs(a.astype(np.int16)-b.astype(np.int16))
        reports.append(dict(name=name.as_posix(),pixels=int(np.prod(a.shape[:2])),
             mean=float(delta.mean()),percentile99=float(np.percentile(delta,99)),
             maxChange=int(delta.max()),changedOver32=float((np.max(delta,axis=-1)>32).mean())))
    assert len(reports)>=80
    p=CHECK/'MaterialComparison.json'
    write_json(p,dict(baseline='0882540',views=reports))
    print('Measured',len(reports),'views. Largest mean changes',sorted(reports,key=lambda r:-r['mean'])[:3])
    mark('Arena · Material comparison','Measured',p)

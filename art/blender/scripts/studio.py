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
        aim(cam,yaw,up,2.83 if g=="Ra" else 2.77,1.245 if g=="Ra" else 1.13)
        p=out/(name+'.png')
        shoot(sc,p,360 if quick else 640,3 if quick else 12)
        background(p,realm); files.append(p)
    sheet(files[:4],2,out/'Turntable.png')
    mark(g+' · Turntable','Rendered',out/'Turntable.png')
    aim(cam,-18 if g!='Ra' else -32,5,1.01 if g!='Ra' else 1.18,1.849 if g!='Ra' else 1.974)
    p=portrait(g)
    shoot(sc,p,512,8 if quick else 28)
    background(p,realm,True)
    mark(g+' · Portrait','Rendered',p)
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

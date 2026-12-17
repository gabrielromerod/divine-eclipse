"""Rebuild the game's sky, coronas and transparent key art in Blender, without editing models."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from studio import *

dest=UA/'Journey/Graphics'
dest.mkdir(exist_ok=True,parents=True)
def bake(name,values):
    png(dest/(name+'.png'),np.uint8(np.clip(values,0,255)))

def height_noise(u,rng,n):
    h=rng.uniform(-1,1,n+1)
    return np.interp(u,np.linspace(0,1,n+1),h)
def sky():
    rng=np.random.default_rng(61)
    h,w=1024,2048
    v,u=np.mgrid[:h,:w]/np.array([h,w])[:,None,None]
    r=np.hypot((u-.5)*1.55,v-.38)
    sky=np.zeros((h,w,3))+rgb('080B24')
    # Multiple frequencies of directional cloud filaments above mountain ridges.
    fog=np.zeros_like(r)
    for i in range(7):
        f=3*2**i
        hgrid=rng.normal(0,1,(f*2+2,f+2))
        x=u*f;y=(v+.10*np.sin(u*6+1.5*v)+.15)*f*1.3
        a,b=x.astype(int),y.astype(int);s=x-a;t=y-b
        fog+=((1-t)*(hgrid[b,a]*(1-s)+hgrid[b,a+1]*s)+t*(hgrid[b+1,a]*(1-s)+hgrid[b+1,a+1]*s))*.65**i
    sky+=np.clip(1.0-1.2*r+.07*fog,0,1)[...,None]*rgb('3D396B')
    sky+=np.exp(-((v-.48)*6)**2-((u-.5)*3)**2+.15*fog)[...,None]*rgb('C55631')
    for level in range(6):
        k=.42+level*.055
        y=k+.14*np.sin(u[0]*pi)+sum(.055*.58**i*height_noise(u[0],rng,12*2**i) for i in range(8))
        ridge=v>y
        tint=(1-level*.155)*rgb('4D374F')+rgb('09091B')
        sky[ridge]=tint
        sky[ridge]+=np.clip((v-y)[ridge]*5,0,1)[:,None]*rgb('231328')*(1-level/5)
        sky+=np.exp(-abs(y-v)*28)[...,None]*rgb('502337')*(1-level/5)
    sky+=rng.normal(size=(h,w,1))*1.2
    for _ in range(1600):
        y,x=rng.integers(2,h*47//100),rng.integers(2,w-3)
        shine=rng.uniform(.15,1)**2
        sky[y-1:y+2,x-1:x+2]+=rgb('F3DFAE')*shine*.17
        sky[y,x]+=rgb('F3DFAE')*shine
    bake('Firmament',sky)
    # Premade corona with transparent fringes, rotated independently of the disc.
    v,u=np.mgrid[-512:512,-512:512]/512
    r=np.hypot(v,u);t=np.arctan2(v,u)
    noise=sum(.045*np.sin(t*i+.8*i+3*r) for i in [9,14,23,73,60,114,89,162,271])
    a=np.clip(r-.50,0,1)
    power=np.exp(-12*a)*(1+noise*2.3)+np.exp(-3.6*a)*(1+noise)*.31
    power*=np.clip((1-r)*6,0,1)
    rgba=np.zeros((1024,1024,4))
    rgba[:,:,:3]=rgb('FC6938')+np.exp(-a*20)[...,None]*rgb('00A490')
    rgba[:,:,3]=power*235
    rgba[r<.502,:3]=rgb('110D22')
    rgba[r<.502,3]=255
    rgba[abs(r-.502)<.004]=[255,247,191,255]
    bake('Umbral',rgba)
    for name,c,fade in [('Veil','080A1C',np.minimum(np.clip((v+0.36)/.96,0,1)**1.38,1)),('Shade','08091C',np.clip(1.1-(u+1)*.7,0,1))]:
        rgba[:,:,:3]=rgb(c);rgba[:,:,3]=255*fade
        bake(name,rgba[::8,::8])

def champion(name,angle,action,frame):
    folder=dest if name in MVP else UA/'Resources/Journey/Champions'
    dst=folder/('Invocation_'+name+'.png')
    if '--figures' in sys.argv:
        ids=sys.argv[sys.argv.index('--figures')+1:]
        if ids and name not in ids:return
    elif dst.exists() and '--redraw' not in sys.argv:return
    sc=init()
    with bpy.data.libraries.load(str(SRC/(name+'.blend')),link=False) as (src,items):
        items.objects=[x for x in src.objects if x in ('Armature',f'DE_{name}_Regalia')]
        items.actions=[x for x in src.actions if x.endswith('_'+action)]
    for o in items.objects:sc.collection.objects.link(o)
    rig=next(o for o in items.objects if o.type=='ARMATURE')
    for track in rig.animation_data.nla_tracks:track.mute=True
    if items.actions:rig.animation_data.action=items.actions[0]
    sc.frame_set(frame)
    camera=studio(sc)
    aim(camera,angle,-5,2.46,1.31)
    # A single height used to crop boots, crowns, the taiko ring and
    # long staves. Fit the actual posed vertices, keeping the body centred.
    body=bpy.data.objects[f'DE_{name}_Regalia']
    mesh=body.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
    xyz=np.empty(3*len(mesh.vertices),dtype='float32')
    mesh.vertices.foreach_get('co',xyz)
    axes=np.asarray(camera.rotation_euler.to_matrix())[:,:2]
    projected=xyz.reshape((-1,3))@axes
    high=projected.max(0);low=projected.min(0)
    centre=(low+high)*.5
    centre[0]*=.3
    radius=np.max(np.maximum(high-centre,centre-low))
    camera.data.ortho_scale=2.08*radius
    camera.location=V(axes@centre)+6*(camera.rotation_euler.to_matrix()@Z)
    for o in sc.objects:
        if o.type=='LIGHT':
            if o.name.startswith('Rim'):o.data.energy*=2.5
            elif o.name.startswith('Key'):o.data.energy*=.78
    shoot(sc,dst,960,12)

if not (dest/'Firmament.png').exists() or '--redraw' in sys.argv:sky()
for row in [('Zeus',-24,'Idle',12),('Amaterasu',24,'Channel',9),('Ra',-32,'Idle',8),('Inti',36,'Idle',16)]:
    champion(*row)

for name in ROSTER:
    if name not in MVP:champion(name,22,'Idle',8)

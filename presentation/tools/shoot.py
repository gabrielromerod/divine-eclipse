"""Render moving hero plates with the original skinned rigs. No source writes."""
import bpy, sys, math, json, time, argparse
import numpy as np
from pathlib import Path
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
P=Path(__file__).resolve().parents[1]
S=P.parent/'art'/'blender'/'source'
# action, start/end in animation, orbit degrees, vertical angle, lens height span, target height
SET={
 'Zeus':('Ultimate',2,35,-43,-13,-9,1.95,1.43,1.65),
 'Poseidon':('H1',2,24,44,-2,-12,1.72,2.81,1.56),
 'Ares':('BasicAttack',3,20,-51,-6,-8,2.26,1.44,1.63),
 'Athena':('BasicAttack',2,22,47,18,-6,2.1,1.24,1.68),
 'Ra':('Victory',9,51,47,8,-13,1.28,2.41,1.73),
 'Horus':('H2',3,29,-48,-10,-10,2.72,1.5,1.68),
 'Neith':('BasicAttack',2,22,-29,16,-4,2.15,1.61,1.75),
 'Anubis':('Channel',1,46,-70,-22,-8,1.95,1.13,1.84),
 'Inti':('Ultimate',1,33,-33,8,-7,2.7,1.57,1.7),
 'Pachamama':('Channel',4,45,43,3,-6,1.37,2.18,1.67),
 'Viracocha':('Victory',10,58,-48,-12,-15,2.5,1.76,1.66),
 'Supay':('Idle',5,62,48,5,-4,1.85,1.04,1.81),
 'Amaterasu':('Ultimate',2,32,33,-7,-7,2.18,1.29,1.68),
 'Susanoo':('H1',2,24,-42,18,-9,1.93,2.52,1.49),
 'Tsukuyomi':('Channel',1,42,56,20,-8,2.6,1.48,1.71),
 'Raijin':('BasicAttack',1,23,-32,13,-12,1.62,2.57,1.64),
 'Oath':('Idle',8,58,76,56,-3,1.12,.76,1.82),
 'Price':('Idle',10,62,-77,-51,-3,1.27,.86,1.89),
 'Blade':('BasicAttack',4,20,55,20,-4,2.32,1.26,1.58),
 'Weight':('Ultimate',5,32,-40,-8,-6,2.4,1.65,1.67),
}
ROLE={'Oath':'Athena','Price':'Amaterasu','Blade':'Athena','Weight':'Amaterasu'}
PALS=[((.24,.56,1.0),(1,.72,.46)),((1,.58,.21),(.13,.57,.85)),((1,.46,.12),(.22,.78,.46)),((1,.19,.10),(.46,.62,1))]
def look(o,target):o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
def lamp(s,name,pt,col,energy,size,z=1.6):
    data=bpy.data.lights.new(name,'AREA');data.shape='DISK';data.color=col;data.energy=energy;data.size=size
    o=bpy.data.objects.new(name,data);s.collection.objects.link(o);o.location=pt;look(o,(0,0,z));return o
def bounds(scene,cam):
    # Project evaluated skinned vertices. Keep 32 pixels of transparent overscan for denoising.
    dg=bpy.context.evaluated_depsgraph_get()
    sr=scene.render; W,H=sr.resolution_x,sr.resolution_y
    projection=cam.calc_matrix_camera(dg,x=W,y=H) @ cam.matrix_world.inverted()
    edges=[]
    for o in scene.objects:
        if o.hide_render or o.type!='MESH':continue
        mesh=o.evaluated_get(dg)
        co=np.empty(len(mesh.data.vertices)*3,dtype=np.float32)
        if not co.size:continue
        mesh.data.vertices.foreach_get('co',co)
        m=np.asarray(projection @ mesh.matrix_world)
        p=co.reshape(-1,3) @ m[:,:3].T + m[:,3]
        edges.append(.5+.5*p[:,:2]/p[:,3:])
    sr.use_border=False
    if not edges:return
    e=np.concatenate(edges)
    a,b=np.maximum(0,e.min(axis=0)-np.array([32/W,32/H]))
    c,d=np.minimum(1,e.max(axis=0)+np.array([32/W,32/H]))
    if c<=a or d<=b:return
    sr.use_border=True;sr.use_crop_to_border=False
    sr.border_min_x=float(a);sr.border_max_x=float(c);sr.border_min_y=float(b);sr.border_max_y=float(d)
def plate(shot,args,observe=None):
    hero=ROLE.get(shot,shot)
    folder=P/'.work'/args.dest/shot;folder.mkdir(exist_ok=True,parents=True)
    bpy.ops.wm.open_mainfile(filepath=str(S/(hero+'.blend')),load_ui=False,use_scripts=False)
    sc=bpy.context.scene; rig=bpy.data.objects['Armature'];data=rig.animation_data
    for tr in data.nla_tracks:tr.mute=True
    action,a,b,left,right,tilt,wide,close,height=SET[shot]
    if args.portrait:action='Idle';a=1;b=50;left=(-1 if left<0 else 1)*25;right=left;tilt=-4;wide=close=2.56;height=1.23
    data.action=bpy.data.actions['DE_'+hero+'_Anim_'+action]
    for o in sc.objects:o.hide_render=o.type not in ('ARMATURE','MESH')
    slot=list(SET).index(hero)//4
    col,edge=PALS[slot]
    if hero in ('Anubis','Supay','Tsukuyomi','Poseidon'):col,edge=edge,col
    if hero=='Raijin':col=(.56,.22,1.)
    sc.render.engine='CYCLES';sc.cycles.device='CPU'
    prefs=bpy.context.preferences.addons['cycles'].preferences
    if (not args.cpu or args.metal_denoise) and 'METAL' in [v[0] for v in prefs.get_device_types(bpy.context)]:
        prefs.compute_device_type='METAL';prefs.refresh_devices()
        for dev in prefs.devices:dev.use=dev.type=='METAL'
        if not args.cpu:sc.cycles.device='GPU'
    if hasattr(sc.cycles,'denoising_use_gpu'):sc.cycles.denoising_use_gpu=args.metal_denoise
    sc.cycles.samples=args.samples;sc.cycles.max_bounces=2;sc.cycles.use_denoising=not args.raw
    sc.cycles.use_adaptive_sampling=True;sc.cycles.adaptive_threshold=.08
    sc.render.threads_mode='FIXED';sc.render.threads=args.threads;sc.render.use_persistent_data=True;sc.render.film_transparent=True
    sc.render.image_settings.file_format='PNG';sc.render.image_settings.color_mode='RGBA';sc.render.image_settings.compression=32
    sc.render.resolution_percentage=100;sc.render.resolution_x=round(args.size*16/9);sc.render.resolution_y=args.size
    sc.view_settings.view_transform='AgX';sc.view_settings.look='AgX - Medium High Contrast';sc.view_settings.exposure=-.48
    sc.world=bpy.data.worlds.new("Black stage");sc.world.use_nodes=True
    sc.world.node_tree.nodes.get("Background").inputs[0].default_value=(.045,.053,.072,1)
    for mat in bpy.data.materials:
        if not mat.node_tree or not mat.users:continue
        nt=mat.node_tree;bs=next((n for n in nt.nodes if n.type=='BSDF_PRINCIPLED'),None)
        if not bs:continue
        metal='Inlay' in mat.name
        bs.inputs['Roughness'].default_value=.29 if metal else .53
        bs.inputs['Metallic'].default_value=.62 if metal else .085
        tc=nt.nodes.new('ShaderNodeTexCoord');tex=nt.nodes.new('ShaderNodeTexNoise')
        tex.inputs['Scale'].default_value=185 if metal else 265;tex.inputs['Detail'].default_value=2
        nt.links.new(tc.outputs['Generated'],tex.inputs['Vector'])
        bump=nt.nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.19 if metal else .14
        bump.inputs['Distance'].default_value=.0035
        nt.links.new(tex.outputs['Fac'],bump.inputs['Height']);nt.links.new(bump.outputs['Normal'],bs.inputs['Normal'])
    camdata=bpy.data.cameras.new('Portrait prime');camdata.lens=64;camdata.sensor_width=36;camdata.sensor_fit='VERTICAL';camdata.sensor_height=36
    anchor={'Zeus':.609,'Poseidon':.424,'Athena':.63,'Ares':.395,'Ra':.64,'Anubis':.356,'Horus':.395,'Neith':.605,'Inti':.43,'Pachamama':.67,'Viracocha':.407,'Supay':.60,'Amaterasu':.62,'Susanoo':.393,'Tsukuyomi':.658,'Raijin':.392,'Oath':.64,'Price':.36,'Blade':.645,'Weight':.373}[shot]
    camdata.shift_x=(.5-anchor)*16/9
    cam=bpy.data.objects.new('Dolly',camdata);sc.collection.objects.link(cam);sc.camera=cam
    rim=lamp(sc,'Eclipse',(-1.35,1.8,2.45),col,830,1.65)
    counter=lamp(sc,'Edge',(1.65,1.7,2.73),edge,680,1.1)
    key=lamp(sc,'Window',(-1.65,-1.83,3.06),(1,.78,.58),200,1.7)
    glint=lamp(sc,'Kick',(1.06,-.62,1.32),col,44,.82)
    fill=lamp(sc,'Eye light',(.34,-2.2,2.25),(.82,.9,1),32,1.35)
    start=time.monotonic()
    for i in args.frames:
        out=folder/f'{i:03}.png'
        if (out.exists() and out.with_suffix('.json').exists() and not args.force
                and out.stat().st_mtime >= (S / (hero+'.blend')).stat().st_mtime):continue
        t=i/max(1,args.length-1);q=t*t*(3-2*t)
        beat=.59
        motion=(.40*t+.60*(1/(1+math.exp(-9*(t-.56)))))
        if action in ('Idle','Channel','Victory'):motion=t
        u=a+(min(b,data.action.frame_range[1])-a)*motion;sc.frame_set(int(u),subframe=u-int(u))
        yaw=math.radians(left+(right-left)*(.4*t+.6*q));el=math.radians(tilt+4.4*q)
        target=Vector((0,0,height+(.09*(q-.5) if close<wide else .04*(q-.5))))
        dist=(wide+(close-wide)*q)*camdata.lens/36
        cam.location=target+Vector((math.sin(yaw)*math.cos(el),-math.cos(yaw)*math.cos(el),math.sin(el)))*dist
        look(cam,target);cam.rotation_euler.rotate_axis('Z',math.radians((t-.5)*(3 if slot%2==0 else -3)))
        k=1 if args.portrait else .06+.94*min(1,max(0,(t-.035)/.34))**1.35
        flash=math.exp(-((t-beat)/.09)**2)
        key.data.energy=(115+48*flash)*k
        key.location.x=(-1.34 if left>0 else 1.44)+.47*(t-.5);look(key,(0,0,1.7))
        rim.data.energy=650+320*flash;counter.data.energy=300+175*q
        glint.data.energy=(9+35*flash)*k;fill.data.energy=k*22
        bpy.context.view_layer.update()
        pts={}
        for bone in ['Head','LeftHand','RightHand','Sign','LeftSign','Chest','GripR','GripL']:
            if bone not in rig.pose.bones:continue
            pb=rig.pose.bones[bone]
            v=world_to_camera_view(sc,cam,rig.matrix_world@((pb.head+pb.tail)/2))
            pts[bone]=[round(v.x,5),round(1-v.y,5)]
        if observe:
            observe(sc,cam,rig,shot,i,pts)
            continue
        if args.bounds:bounds(sc,cam)
        sc.render.filepath=str(out);bpy.ops.render.render(write_still=True)
        if not out.is_file():raise RuntimeError('Incomplete frame')
        out.with_suffix('.json').write_text(json.dumps(dict(shot=shot,hero=hero,frame=i,action=action,time=u,bones=pts,raw=args.raw,samples=args.samples)))
        print(f'PLATE {shot} {i} {sc.cycles.device} {time.monotonic()-start:.2f}s',flush=True)
if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('--shots',default='all');ap.add_argument('--frames',default='all')
    ap.add_argument('--dest',default='film');ap.add_argument('--size',type=int,default=1350);ap.add_argument('--length',type=int,default=105)
    ap.add_argument('--metal-denoise',action='store_true');ap.add_argument('--raw',action='store_true');ap.add_argument('--bounds',action='store_true');ap.add_argument('--threads',type=int,default=8)
    ap.add_argument('--samples',type=int,default=7);ap.add_argument('--cpu',action='store_true');ap.add_argument('--force',action='store_true')
    ap.add_argument('--portrait',action='store_true')
    args=ap.parse_args(sys.argv[sys.argv.index('--')+1:])
    args.frames=list(range(args.length)) if args.frames=='all' else list(map(int,args.frames.split(',')))
    for name in (list(SET) if args.shots=='all' else args.shots.split(',')):plate(name,args)

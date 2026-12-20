"""Blender plates for comparing the unmodified and revised rigs at matched poses."""
from pathlib import Path
import sys, argparse, json, time
P=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(P.parent/'art/blender/scripts'))
import studio
from motion import *
from gait import GAITS,WALK_FRAMES,holds
from bpy_extras.object_utils import world_to_camera_view
ROOT=P/'.work/gait'
p=argparse.ArgumentParser()
p.add_argument('--quality',choices=['sheet','check','close'],default='sheet')
p.add_argument('--heroes',nargs='+',default=list(ROSTER))
p.add_argument('--clips',nargs='+',default=list(GAITS))
version=p.add_mutually_exclusive_group()
version.add_argument('--baseline',action='store_true')
version.add_argument('--archive',action='store_true')
p.add_argument('--frames',nargs='+',type=int)
p.add_argument('--yaw',type=float)
p.add_argument('--force',action='store_true')
args=p.parse_args(sys.argv[sys.argv.index('--')+1:])
def view(g):
    ref='5aa754b4' if args.archive else '5b1a50da' if args.baseline else ''
    src=ROOT/('archive' if args.archive else 'original')/(g+'.backup') if ref else SRC/(g+'.blend')
    if ref and not src.exists():
        import subprocess
        src.parent.mkdir(parents=True,exist_ok=True)
        src.write_bytes(subprocess.check_output(['git','show',f'{ref}:art/blender/source/{g}.blend'],cwd=P.parent))
    bpy.ops.wm.open_mainfile(filepath=str(src),load_ui=False,use_scripts=False)
    rig=bpy.data.objects['Armature']
    sc=bpy.context.scene
    sc.render.use_persistent_data=True
    for track in rig.animation_data.nla_tracks:track.mute=True
    for ob in sc.objects:ob.hide_render=ob.type not in ('MESH','ARMATURE')
    cam=studio.studio(sc)
    sc.render.threads_mode='FIXED';sc.render.threads=4
    sc.render.image_settings.compression=15
    sc.cycles.max_bounces=1
    sc.view_settings.exposure=-.32
    sc.world.node_tree.nodes.get('Background').inputs[0].default_value=(.21,.26,.37,1)
    bpy.data.lights['Key'].energy=520
    bpy.data.lights['Bounce'].energy=325
    bpy.data.lights['Silhouette'].energy=355
    for take in args.clips:
        name='DE_'+g+'_Anim_'+take
        if ref and name not in bpy.data.actions:continue
        rig.animation_data.action=bpy.data.actions[name]
        n=round(rig.animation_data.action.frame_range[1])
        assert n==(WALK_FRAMES+1 if take=='Walk' else CLIPS[take]+1)
        for i in (args.frames or range(n)):
            if i>=n:continue
            sc.frame_set(i+1)
            angles=[-52,53] if args.yaw==None else [args.yaw]
            for yaw in angles:
                mode='archive' if args.archive else 'before' if args.baseline else 'after'
                to=ROOT/args.quality/g/mode/take/(f'{yaw:g}deg')
                file=to/f'{i:03d}.png'
                info=file.with_suffix('.json')
                if info.exists() and file.exists() and not args.force:continue
                # Identical framing for each comparison. No per-pose auto-centering.
                tall=g in ('Raijin','Horus','Viracocha','Pachamama','Ra','Anubis','Tsukuyomi','Poseidon','Neith','Athena')
                z=1.326 if g=='Raijin' else 1.194 if tall or g=='Susanoo' else 1.10
                size,samples,scale={'sheet':(592,5,2.86),'close':(1576,11,2.86),'check':(704,5,2.86)}[args.quality]
                studio.aim(cam,yaw,8,3.12 if g=='Raijin' else scale if tall or g in ('Ares','Susanoo') else scale-.18,z)
                sc.render.resolution_x=sc.render.resolution_y=size
                bpy.context.view_layer.update()
                points={}
                for b in ['GripR','GripL','LeftHand','RightHand','RightLowerArm','LeftLowerArm','LeftFoot','RightFoot']:
                    v=world_to_camera_view(sc,cam,rig.matrix_world@rig.pose.bones[b].head)
                    points[b]=[round(v.x*size,3),round((1-v.y)*size,3)]
                studio.shoot(sc,file,size,samples)
                info.write_text(json.dumps(points))
                print('POSE',g,mode,take,i,yaw,time.monotonic(),flush=True)
for g in args.heroes:view(g)

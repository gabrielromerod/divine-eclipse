"""Run in Blender from the repository root. Only the explicit --save step updates source files."""
from pathlib import Path
import sys
P = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(P.parent/'art/blender/scripts'))
import locomotion as locom
import argparse
parser = argparse.ArgumentParser()
job = parser.add_mutually_exclusive_group()
job.add_argument('--save',action='store_true')
job.add_argument('--baseline',action='store_true')
parser.add_argument('--output',default='.work/gait/test')
parser.add_argument('cast',nargs='*')
args = parser.parse_args(sys.argv[sys.argv.index('--')+1:])
failed=[]
for god in (args.cast or locom.ROSTER):
    print('ACTOR',god,flush=True)
    if args.baseline:
        # The working rig can already be fixed. Always measure the exact same revision as the camera.
        import subprocess
        import bpy
        ref='5b1a50da'
        original=P/'.work/gait/original'/(god+'.backup')
        original.parent.mkdir(exist_ok=True,parents=True)
        raw=subprocess.check_output(['git','show',f'{ref}:art/blender/source/{god}.blend'],cwd=P.parent)
        if not original.exists() or original.read_bytes()!=raw:original.write_bytes(raw)
        locom.actor(god)
        bpy.ops.wm.open_mainfile(filepath=str(original),load_ui=False,use_scripts=False)
        sc=bpy.context.scene
        rig=bpy.data.objects['Armature']
        for tr in rig.animation_data.nla_tracks:tr.mute=True
        obj=bpy.data.objects[f'DE_{god}_Regalia']
        run=bpy.data.actions[f'DE_{god}_Anim_Run']
        old=locom.metrics(sc,rig,obj,{'Run':run},god)
        locom.write_json(P/'.work/gait/baseline'/(god+'.json'),old)
        continue
    data=locom.refit(god,args.save,P/args.output)
    try:
        locom.check(data)
        print('PASS',god,flush=True)
    except AssertionError as e:
        failed.append(god)
        print('FAIL',god,e,flush=True)
if failed:raise AssertionError(failed)

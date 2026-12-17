"""Update Idle and Run in place. Preserve all other armature actions and NLA strip order."""
from motion import *
from audit import geometry_check

OUTPUT=CHECK/'online/visuals/hands'
STEPS=('Idle','Run')

def metrics(sc,rig,clips):
    result={}
    # Compare actual animated joint matrices to bind space. The outward
    # surface of the hand is +Y in the original sculpt, so -Y is its palm.
    rest={b.name:b.matrix_local.to_quaternion().inverted() for b in rig.data.bones}
    for name,clip in clips.items():
        rig.animation_data.action=clip
        dots=[];roll=[];up=[];bend=[]
        for i in range(CLIPS[name]+1):
            sc.frame_set(i+1)
            def turn(key):return rig.pose.bones[key].matrix.to_quaternion()@rest[key]
            for s,l in SIDES:
                q=turn('Grip'+l[0]);wrist=turn(l+'Hand');fore=turn(l+'LowerArm')
                dots.append((-s*X).dot(q@(-Y)))
                up.append((q@(-Y)).z)
                a=math.degrees(fore.rotation_difference(wrist).angle)
                roll.append(min(a,360-a))
                bend.append(math.degrees((fore@X).angle(q@X)))
        result[name]=dict(handSamples=len(dots),minInward=round(min(dots),4),
                          maxPalmZ=round(max(up),4),maxWristDeg=round(max(roll),3),
                          maxAxisBendDeg=round(max(bend),3))
    return result

def refit(g,save):
    actor(g)
    src=SRC/(g+'.blend')
    bpy.ops.wm.open_mainfile(filepath=str(src),load_ui=False)
    bpy.context.preferences.filepaths.save_version=0
    sc=bpy.context.scene
    rig=bpy.data.objects['Armature']
    obj=bpy.data.objects[f'DE_{g}_Regalia']
    ad=rig.animation_data
    for tr in ad.nla_tracks:tr.mute=True
    clips={n:bpy.data.actions[f'DE_{g}_Anim_{n}'] for n in STEPS}
    before=metrics(sc,rig,clips)
    ad.action=None
    clips,keys=animate(rig,g,replace=STEPS)
    data=dict(before=before,after=metrics(sc,rig,clips),motion=keys)
    data['geometry']=geometry_check(sc,obj,rig,clips)
    print('INWARD',g,data['after'],flush=True)
    if not save:
        write_json(TMP/'visuals'/(g+'.json'),data)
        return
    for clip in STEPS:
        assert data['after'][clip]['minInward']>.65,(g,clip)
        assert not data['geometry'][clip]['groups'],(g,clip)
        assert keys[clip]['loopJointGapMm']<.1,(g,clip)
    ad.action=None
    for tr in ad.nla_tracks:tr.mute=False
    sc.frame_set(0)
    for bone in rig.pose.bones:bone.matrix_basis=Matrix.Identity(4)
    bpy.context.view_layer.update()
    fbx([rig,obj],champ(g)/'Models'/f'DE_{g}_Humanoid.fbx',True)
    for tr in ad.nla_tracks:tr.mute=True
    ad.action=clips['Idle']
    sc.frame_set(1)
    bpy.ops.wm.save_as_mainfile(filepath=str(src),compress=True)
    write_json(OUTPUT/(g+'.json'),data)

"""Run with Blender --background --factory-startup --python-exit-code 1 --python ... -- <task> ..."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from champions import *
import studio
def build(g,quick):
    sc=init()
    root=champ(g)
    tex=root/'Textures'/f'DE_{g}_Atlas.png'
    mats=atlas(g,CHAMPS[g],tex,wardrobe(g))
    mark(g+' · Atlas','Generated',tex)
    rig=armature(g);m=Mesh();body(m,g);face(m,g)
    obj=m.object(f'DE_{g}_Regalia',mats,rig)
    expression(obj,m,rig,g)
    clips,report=animate(rig,g)
    data=dict(champion=g,triangles=len(obj.data.loop_triangles),vertices=len(obj.data.vertices),materials=len(obj.data.materials),
        speed=speed(g),releaseFrames=releases(g) if g not in MVP else {},maxWeights=max(len(v.groups) for v in obj.data.vertices),texture=list(bpy.data.images.get(tex.name).size),animation={name:report[name] for name in CLIPS},walk=report['Walk'])
    write_json(CHECK/f'{g}.json',data)
    if type(quick)==list:
        studio.sequence(g,sc,rig,clips,quick)
        return
    if quick=='audit':
        import audit
        d=audit.geometry_check(sc,obj,rig,clips)
        write_json(TMP/f'{g}-test.json',d)
        return
    if not quick:
        assert 8000<=data['triangles']<=15000 and data['materials']<=2 and data['maxWeights']<=2
        p=root/'Models'/f'DE_{g}_Humanoid.fbx'
        for tr in rig.animation_data.nla_tracks:
            tr.strips[0].extrapolation='NOTHING'
            tr.mute=False
        sc.frame_set(0)
        for bone in rig.pose.bones:bone.matrix_basis=Matrix.Identity(4)
        bpy.context.view_layer.update()
        fbx([rig,obj],p,True)
        mark(g+' · Model','Exported',p)
        for tr in rig.animation_data.nla_tracks:tr.mute=True
        rig.animation_data.action=clips['Idle']
        sc.frame_set(1)
        p=path(SRC/(g+'.blend'))
        bpy.ops.wm.save_as_mainfile(filepath=str(p),compress=True)
        mark(g+' · Source','Saved',p)
    studio.show(g,sc,rig,clips,quick)
def main(argv):
    task,g,*options=argv
    actor(g)
    if task in ('gait-preview','gait'):
        import locomotion
        for key in [g,*options]:locomotion.refit(key,task=='gait')
    elif task=='evidence':
        for key in [g,*options]:
            main(['audit',key])
            main(['motion',key])
    elif task=='stage':
        for key in [g,*options]:main(['build',key])
    elif task=='inspect':
        for key in [g,*options]:main(['check',key])
    elif task=='fit':
        for key in [g,*options]:
            main(['check',key])
            main(['preview',key])
    elif task=='release':
        for key in [g,*options]:
            for step in ('build','audit','motion'):main([step,key])
    elif task=='refit':
        main(['build',g])
        main(['audit',g])
        main(['motion',g,*options])
    elif task=='check':build(g,'audit')
    elif task=='pose':build(g,options)
    elif task in ('preview','build'):build(g,task=='preview')
    elif task in ('motion','show'):
        bpy.ops.wm.open_mainfile(filepath=str(SRC/(g+'.blend')))
        rig=bpy.data.objects['Armature']
        # Walk is a separate source action, outside the ten legacy model takes.
        keys = options if task == 'motion' and options else CLIPS
        clips={n:bpy.data.actions[f'DE_{g}_Anim_{n}'] for n in keys}
        if task=='motion':studio.sequence(g,bpy.context.scene,rig,clips,keys)
        else:studio.show(g,bpy.context.scene,rig,clips)
    elif task=='export':
        bpy.ops.wm.open_mainfile(filepath=str(SRC/(g+'.blend')))
        rig=bpy.data.objects['Armature']
        rig.animation_data.action=None
        for tr in rig.animation_data.nla_tracks:tr.mute=False
        bpy.context.scene.frame_set(0)
        for bone in rig.pose.bones:bone.matrix_basis=Matrix.Identity(4)
        bpy.context.view_layer.update()
        fbx([rig,bpy.data.objects[f'DE_{g}_Regalia']],champ(g)/'Models'/f'DE_{g}_Humanoid.fbx',True)
    elif task=='audit':
        import audit
        bpy.ops.wm.open_mainfile(filepath=str(SRC/(g+'.blend')))
        rig=bpy.data.objects['Armature']
        clips={n:bpy.data.actions[f'DE_{g}_Anim_{n}'] for n in (options or CLIPS)}
        d=audit.geometry_check(bpy.context.scene,bpy.data.objects[f'DE_{g}_Regalia'],rig,clips)
        write_json(CHECK/f'{g}-inspection.json',d)
    elif task=='skin':
        import audit
        for key in [g,*options]:
            actor(key);audit.unity_check(key)
    elif task=='details':
        import signals,icons
        for key in [g,*options]:
            signals.generate(key)
            icons.generate(key)
    elif task=='signals':
        import signals
        signals.generate(g)
    elif task=='ui':
        import icons
        icons.generate(g)
    elif task=='lineup':
        names=['Zeus','Poseidon'] if g=='Calibration' else list(ROSTER)
        studio.lineup(names,g)
    elif task=='proofs':
        if g=='motion':studio.motion_review()
        elif g=='arena':studio.arena_proofs()
        elif g=='materials':studio.compare_atlas()
        elif g=='seats':
            dest=OUT/'Roster'/'UnityArena.png'
            studio.proof_grid([OUT/'Roster/InArena'/(god+'.png') for god in ROSTER],4,dest,2)
            mark('Arena · 16 champion comparison','Rendered',dest)
        else:studio.fx_proofs()
    elif task=='weather':
        import weather
        weather.generate()
    elif task=='sky':
        import sky
        sky.generate()
    elif task=='arena':
        import arena
        arena.generate(g,options)
    else:raise ValueError(task)
if __name__=='__main__':main(sys.argv[sys.argv.index('--')+1:])

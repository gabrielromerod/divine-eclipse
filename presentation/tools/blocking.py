"""Preview a range of camera paths without changing a single pose or writing a film frame.

Trace the eye line through prop and hand meshes. A separate lens check lets us distinguish
the weapon obscuring the face from contact with the face. Eye points are approximations,
especially for the animal and mask heads. Use the actual images to make the decision.
"""
from pathlib import Path
from mathutils.bvhtree import BVHTree
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from shoot import *
from types import SimpleNamespace
import argparse
from collections import Counter
def profile(sc,cam,rig,shot,i,pts):
    skin=next(o for o in sc.objects if o.type=='MESH' and not o.hide_render)
    evaluated=skin.evaluated_get(bpy.context.evaluated_depsgraph_get())
    if i==0:
        mesh=skin.data;mesh.calc_loop_triangles()
        labels=[skin.vertex_groups[max(v.groups,key=lambda q:q.weight).group].name for v in mesh.vertices]
        tris=np.array([list(t.vertices) for t in mesh.loop_triangles
                if labels[t.vertices[0]] in ('GripR','GripL','Sign','LeftSign','Thread','RightHand','LeftHand')],dtype=np.int32)
        inds,remap=np.unique(tris.reshape(-1),return_inverse=True)
        profile.index=inds,remap.reshape(-1,3).tolist()
        profile.records=[]
    inds,tri=profile.index
    xyz=np.empty(len(evaluated.data.vertices)*3,dtype=np.float32)
    evaluated.data.vertices.foreach_get('co',xyz)
    xyz=xyz.reshape((-1,3))[inds]
    prop=BVHTree.FromPolygons(xyz.tolist(),tri,all_triangles=True)
    view=skin.matrix_world.inverted()@cam.location
    skull=skin.matrix_world.inverted()@rig.matrix_world@rig.pose.bones['Head'].matrix@rig.data.bones['Head'].matrix_local.inverted()
    covered=[]
    for dx in (-.057,.057):
        eye=skull@Vector((dx,-.147,1.938))
        occlusion=0
        for y in [-.014,0,.014]:
            for x in [-.018,0,.018]:
                ray=eye+Vector((x,0,y))-view
                p=prop.ray_cast(view,ray.normalized(),ray.length)
                occlusion+=int(p[0] is not None)
        covered.append(occlusion)
    sr=sc.render
    mat=np.asarray(cam.calc_matrix_camera(bpy.context.evaluated_depsgraph_get(),x=sr.resolution_x,y=sr.resolution_y)@cam.matrix_world.inverted()@skin.matrix_world)
    n=xyz@mat[:,:3].T+mat[:,3]
    uv=.5+.5*n[:,:2]/n[:,3:]
    profile.records.append(dict(f=i,covered=covered,left=float(uv[:,0].min()),right=float(uv[:,0].max()),hx=pts['Head'][0]))
def scan(key,angles,step):
    orig=SET[key]
    for angle in angles or [orig[4]]:
        SET[key]=(*orig[:4],angle,*orig[5:])
        options=SimpleNamespace(cpu=True,metal_denoise=False,raw=False,threads=2,samples=7,portrait=False,dest='sightline',
                                frames=sorted({*range(0,105,step),104}),force=True,size=1350,length=105)
        plate(key,options,profile)
        records=profile.records
        count=sum(sum(x['covered']) for x in records)
        all_cover=[r['f'] for r in records if min(r['covered'])>4]
        print('SIGHT',key,angle,len(records),count,all_cover,flush=True)
        (P/'.work/sightline'/f'{key}-{angle}.json').write_text(json.dumps(records))
    SET[key]=orig
if __name__=='__main__':
    p=argparse.ArgumentParser()
    p.add_argument('--shots',nargs='+',default=list(SET));p.add_argument('--angles',nargs='+',type=int)
    p.add_argument('--step',default=1,type=int)
    o=p.parse_args(sys.argv[sys.argv.index('--')+1:])
    for name in o.shots:scan(name,o.angles,o.step)

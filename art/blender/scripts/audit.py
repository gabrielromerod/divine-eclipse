"""Sample skinned vertices at authored frames. Exclude intentional joins and grip contacts."""
from motion import *
from mathutils.bvhtree import BVHTree
def geometry_check(sc,obj,rig,clips):
    group={g.index:g.name for g in obj.vertex_groups}
    names=[]
    for v in obj.data.vertices:
        b=group[max(v.groups,key=lambda q:q.weight).group]
        if b in ('UpperChest','Neck','Spine','Chest','Hips'):
            if v.co.y>.18 and v.co.z<1.1:b='Cape'
            else:b='Body'
        names.append(b)
    faces={}
    for tri in obj.data.loop_triangles:
        a,b,c=[names[i] for i in tri.vertices]
        if b==c:a=b
        faces.setdefault(a,[]).append(tuple(tri.vertices))
    pairs=[('Sign',k) for k in ('Body','Head','RightUpperArm','RightLowerArm','LeftHand','RightUpperLeg','RightLowerLeg')]
    pairs+=[(l+b,k) for l in ['Right','Left'] for b in ('Hand','LowerArm') for k in ('Head','Body',l+'UpperLeg',l+'LowerLeg','Cape')]
    pairs+=[('LeftUpperLeg','RightUpperLeg'),('LeftLowerLeg','RightLowerLeg'),('LeftHand','RightHand')]
    report={}
    for n,clip in clips.items():
        rig.animation_data.action=clip
        stats=[];overlap={}
        for i in range(CLIPS[n]+1):
            sc.frame_set(i+1)
            mesh=obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
            a=np.empty(len(mesh.vertices)*3,dtype=np.float32)
            mesh.vertices.foreach_get('co',a)
            a=a.reshape((-1,3))
            stats.append((i+1,names[np.argmin(a[:,2])],round(float(np.min(a[:,2]))*1000,2)))
            if n=='Death' and i==CLIPS[n]:
                print("GROUND", {b:round(float(a[[j for j,g in enumerate(names) if g==b],2].min()),3) for b in set(names)})
            verts=a.tolist();cache={}
            def tree(b):
                if b not in cache:cache[b]=BVHTree.FromPolygons(verts,faces[b],all_triangles=True)
                return cache[b]
            for a1,a2 in pairs:
                if a1 in faces and a2 in faces:
                    hit=tree(a1).overlap(tree(a2))
                    if hit and i==CLIPS[n]:
                        print('JOIN',a1,a2, [tuple(round(v,3) for v in obj.data.vertices[idx].co) for idx in faces[a1][hit[0][0]]])
                    if hit:overlap.setdefault(a1+'-'+a2,[]).append(i+1)
        report[n]=dict(deepest=min(stats,key=lambda s:s[2]),groups=overlap)
        print('POSE TEST',n,report[n]['deepest'],{k:(min(v),max(v),len(v)) for k,v in overlap.items()},flush=True)
    return report

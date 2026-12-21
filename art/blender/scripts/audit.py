"""Sample skinned vertices at authored frames. Exclude intentional joins and grip contacts."""
from motion import *
from mathutils.bvhtree import BVHTree
def geometry_check(sc,obj,rig,clips,*,subsamples=1,extra_pairs=()):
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
    local={}
    for key, triangles in faces.items():
        ids, indices=np.unique(np.asarray(triangles).reshape(-1),return_inverse=True)
        local[key]=ids,indices.reshape((-1,3)).tolist()
    pairs=list(dict.fromkeys(intersections()+list(extra_pairs)))
    report={}
    for n,clip in clips.items():
        rig.animation_data.action=clip
        stats=[];overlap={}
        count=round(clip.frame_range[1]-clip.frame_range[0])
        for tick in range(count*subsamples+1):
            i=tick/subsamples if subsamples!=1 else tick
            sc.frame_set(1+tick//subsamples,subframe=(tick%subsamples)/subsamples)
            mesh=obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
            a=np.empty(len(mesh.vertices)*3,dtype=np.float32)
            mesh.vertices.foreach_get('co',a)
            a=a.reshape((-1,3))
            stats.append((i+1,names[np.argmin(a[:,2])],round(float(np.min(a[:,2]))*1000,2)))
            if n=='Death' and i==CLIPS[n]:
                print("GROUND", {b:round(float(a[[j for j,g in enumerate(names) if g==b],2].min()),3) for b in set(names)})
            verts=a;cache={}
            def tree(b):
                if b not in cache:
                    ids,indices=local[b]
                    cache[b]=BVHTree.FromPolygons(verts[ids].tolist(),indices,all_triangles=True)
                return cache[b]
            for a1,a2 in pairs:
                if a1 in faces and a2 in faces:
                    hit=tree(a1).overlap(tree(a2))
                    if hit and a1+'-'+a2 not in overlap:
                        print('CONTACT',n,i+1,a1,a2,*[tuple(round(v,3) for v in obj.data.vertices[faces[b][hit[0][idx]][0]].co)
                                                     for idx,b in enumerate((a1,a2))],tuple(tuple(round(q,2) for q in verts[x]) for x in faces[a1][hit[0][0]]))
                    if hit and i==count:
                        print('JOIN',a1,a2, [tuple(round(v,3) for v in obj.data.vertices[idx].co) for idx in faces[a1][hit[0][0]]])
                    if hit:overlap.setdefault(a1+'-'+a2,[]).append(i+1)
        report[n]=dict(deepest=min(stats,key=lambda s:s[2]),groups=overlap)
        print('POSE TEST',n,report[n]['deepest'],{k:(min(v),max(v),len(v)) for k,v in overlap.items()},flush=True)
    return report

def intersections():
    pairs=[('Sign',k) for k in ('Body','Head','RightUpperArm','RightLowerArm','LeftHand','RightUpperLeg','RightLowerLeg')]
    pairs+=[(l+b,k) for l in ['Right','Left'] for b in ('Hand','LowerArm') for k in ('Head','Body',l+'UpperLeg',l+'LowerLeg','Cape')]
    for label,short in (('Right','R'),('Left','L')):
        sign='Sign' if short=='R' else 'LeftSign'
        pairs.append((sign,'Grip'+short))
        if label=='Left':
            pairs+=[(sign,k) for k in ('Body','Head','LeftUpperArm','LeftLowerArm','LeftUpperLeg','LeftLowerLeg','RightHand','GripR','Sign')]
        pairs+=[('Grip'+short,k) for k in ('Head','Body',label+'UpperLeg',label+'LowerLeg','CapeR','CapeL')]
    pairs+=[('LeftUpperLeg','RightUpperLeg'),('LeftLowerLeg','RightLowerLeg'),('LeftHand','RightHand')]
    return pairs

def unity_check(g):
    report={}
    with open(TMP/f'{g}-skin.bin','rb') as f:
        count,n=struct.unpack('<ii',f.read(8))
        tris=np.fromfile(f,dtype='<i4',count=n).reshape((-1,3))
        names=[f.read(f.read(1)[0]).decode() for _ in range(count)]
        parts={}
        for tri in tris:
            a,b,c=(names[j] for j in tri)
            parts.setdefault(b if b==c else a,[]).append(tri)
        local={}
        for key,tri in parts.items():
            ids,remap=np.unique(np.array(tri).reshape(-1),return_inverse=True)
            local[key]=(ids,remap.reshape((-1,3)).tolist())
        pairs=[(a,b) for a,b in intersections() if a in parts and b in parts]
        for clip,frames in CLIPS.items():
            stats=[];hits={};peakStep=0;peakFrame=0;prev=None
            for i in range(frames+1):
                posed=np.fromfile(f,dtype='<f4',count=3*count).reshape((count,3))
                if prev is not None:
                    shift=float(np.linalg.norm(posed-prev,axis=1).max())
                    if shift>peakStep:peakFrame=i+1;peakStep=shift
                prev=posed
                cache={}
                def tree(k):
                    if k not in cache:
                        ids,ts=local[k]
                        cache[k]=BVHTree.FromPolygons(posed[ids].tolist(),ts,all_triangles=True)
                    return cache[k]
                for a,b in pairs:
                    if tree(a).overlap(tree(b)):
                        hits.setdefault(a+'-'+b,[]).append(i+1)
                j=posed[:,1].argmin()
                stats.append([i+1,names[j],round(float(posed[j,1])*1000,3)])
            d=dict(groups=hits,deepest=min(stats,key=lambda s:s[2]),end=stats[-1],
                   peakDisplacementMm=round(peakStep*1000,2),peakFrame=peakFrame)
            report[clip]=d
            print('POSE TEST',clip,d['deepest'],d['end'],{k:(min(v),max(v),len(v)) for k,v in hits.items()},flush=True)
        assert not f.read(1),'extra Unity frames'
    out=CHECK/f'{g}-skin.json'
    write_json(out,report)
    mark(g+' · Unity skin','Sampled',out)

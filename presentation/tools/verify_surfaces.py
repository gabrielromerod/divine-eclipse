"""Read each sampled, retargeted Unity skin. Test intersecting surfaces in Blender."""
from pathlib import Path
import struct, json, sys
import numpy as np
from mathutils.bvhtree import BVHTree
P=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(P.parent/'art/blender/scripts'))
from catalog import ROSTER

def sweep(god):
    with (P/'.work/gait/release/skin'/f'{god}.bin').open('rb') as f:
        vertices,count=struct.unpack('<ii',f.read(8))
        indices=np.fromfile(f,dtype='<i4',count=count).reshape(-1,3)
        parts=[f.read(f.read(1)[0]).decode() for _ in range(vertices)]
        groups={}
        for triangle in indices:
            a,b,c=[parts[j] for j in triangle]
            groups.setdefault(b if b==c else a,[]).append(triangle)
        patches={}
        for key,ts in groups.items():
            ids,tris=np.unique(np.asarray(ts).reshape(-1),return_inverse=True)
            patches[key]=(ids,tris.reshape(-1,3).tolist())
        body="Head Hips Spine UpperChest Neck Chest CapeL CapeR CordL CordR StripL StripR".split()
        legs=[side+seg for side in ['Left','Right'] for seg in ('UpperLeg','LowerLeg','Foot','Toes')]
        arms=[side+seg for side in ['Left','Right'] for seg in ('UpperArm','LowerArm')]
        focus=['Sign','LeftSign','GripR','GripL','Thread']
        pairs=[(a,b) for a in focus for b in body+legs]
        pairs.extend((a,b) for a in ['Sign','LeftSign','Thread'] for b in arms+['GripR','GripL'])
        pairs.extend([('Sign','LeftSign'),('GripR','GripL')])
        pairs=[(a,b) for a,b in pairs if a in patches and b in patches]
        assert len(pairs)>=40
        report={}
        labels=('Idle','Run','Walk')
        blends=[(a+'->'+b,504 if (god,a,b)==('Ares','Run','Walk') else 36)
                for a in labels for b in labels if a!=b]
        for clip,n in [('Run',37),('Walk',65),*blends]:
            hits={}
            steps=7 if n==504 else 3
            for step in range(n):
                pts=np.fromfile(f,dtype='<f4',count=3*vertices).reshape(vertices,3)
                cache={}
                def tree(key):
                    if key not in cache:
                        ids,tri=patches[key]
                        cache[key]=BVHTree.FromPolygons(pts[ids].tolist(),tri,all_triangles=True)
                    return cache[key]
                for a,b in pairs:
                    if tree(a).overlap(tree(b)):hits.setdefault(a+'/'+b,[]).append([step//steps,step%steps+1] if '->' in clip else step*.5)
            report[clip]=dict(poses=n,triangles=count//3,pairs=len(pairs),contacts=hits)
        assert not f.read(1), 'unexpected skin data'
        return report
out={}
for god in sorted(ROSTER,key=lambda g:g!='Ares'):
    out[god]=sweep(god)
    print('MESH',god,[(k,list(v['contacts'])) for k,v in out[god].items()],flush=True)
(P/'.work/gait/release/skin.json').write_text(json.dumps(out,indent=2)+'\n')
assert not any(v['contacts'] for g in out.values() for v in g.values())

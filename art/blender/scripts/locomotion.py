"""Rebake just the two travel actions. Preserve the ten model strips and release poses."""
from motion import *
from gait import holds, POLES
from fittings import hand
from audit import geometry_check
from mathutils.bvhtree import BVHTree


def recurl(obj, god):
    """Update the two hand islands only. Keep all skin indices and Neith's shape keys."""
    geometry = obj.data
    for s, label in SIDES:
        palm = Mesh()
        hand(palm, god, s, label)
        first = next(v.index for v in geometry.vertices
                     if any(obj.vertex_groups[w.group].name == label + 'Hand' for w in v.groups))
        for j, (point, weights) in enumerate(zip(palm.v, palm.w)):
            v = geometry.vertices[first+j]
            names = {obj.vertex_groups[w.group].name for w in v.groups}
            expected = {weights} if isinstance(weights, str) else set(weights)
            assert names == expected, (god, label, j, 'hand topology changed')
            v.co = point
            if geometry.shape_keys:
                for shape in geometry.shape_keys.key_blocks:
                    shape.data[v.index].co = point
    geometry.update()


def grips(obj, god):
    """Index real finger loops and the exact surfaces of each prop in the skin."""
    tags=[obj.vertex_groups[max(v.groups, key=lambda x:x.weight).group].name for v in obj.data.vertices]
    result={}
    for s,l in SIDES:
        start=tags.index(l+'Hand')+6*9
        if not holds(god,s):continue
        sign='Sign' if s<0 else 'LeftSign'
        triangles=np.array([list(tr.vertices) for tr in obj.data.loop_triangles if tags[tr.vertices[0]]==sign])
        ids,remap=np.unique(triangles.reshape(-1),return_inverse=True)
        result[l]=(start,ids,remap.reshape(-1,3).tolist())
    return result


def get_contacts(obj,indices):
    co=obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).data.vertices
    xyz=np.empty(len(co)*3,dtype=np.float32)
    co.foreach_get('co', xyz)
    xyz=xyz.reshape((-1,3))
    for l,(start,ids,tris) in indices.items():
        item=BVHTree.FromPolygons(xyz[ids].tolist(),tris,all_triangles=True)
        nearest=[]
        for k in range(5):
            finger=xyz[start+36*k:start+36*k+(35 if k==4 else 36)]
            # Sample the inner facets too. The nearest surface to a
            # cylindrical handle generally lies between phalanx rings.
            rings=finger.reshape((-1,7 if k==4 else 6,3))
            mid=(rings[:-1]+rings[1:])*.5
            probes=np.vstack((finger,mid.reshape((-1,3)),((mid+np.roll(mid,1,axis=1))*.5).reshape((-1,3))))
            nearest.append(min(item.find_nearest(pt)[3]*1000 for pt in probes.tolist()))
        yield l,nearest


def metrics(sc, rig, obj, clips, god, subsamples=8):
    """Measure the evaluated action, including interpolation, on both sides of the rig."""
    rest = {b.name:b.matrix_local.to_quaternion().inverted() for b in rig.data.bones}
    frame = rig.pose.bones
    report = {}
    sockets = grips(obj, god)
    for name, clip in clips.items():
        rig.animation_data.action = clip
        points = {l:[] for s,l in SIDES}
        fingers = {l:[] for l in sockets}
        lean, root, pole = [], [], []
        keys = [b for b in frame if b.name in BONES]
        first_pose = None
        n = round(clip.frame_range[1] - clip.frame_range[0])
        for tick in range(n * subsamples + 1):
            sc.frame_set(1 + tick // subsamples, subframe=(tick % subsamples)/subsamples)
            def turn(k):
                return frame[k].matrix.to_quaternion() @ rest[k]
            here = np.array([list(b.head) + list(b.tail) for b in keys])
            if first_pose is None:first_pose = here
            chest = turn('UpperChest') @ Z
            lean.append(math.degrees(atan2(-chest.y,chest.z)))
            root.append(frame['Hips'].head.z)
            if tick % subsamples == 0:
                for key, contact in get_contacts(obj,sockets):fingers[key].append(contact)
            for s,l in SIDES:
                palm = 'Grip'+l[0]
                socket = 'Sign' if s < 0 else 'LeftSign'
                q = turn(palm)
                normal, thumb = q @ (-Y), q @ Z
                upper = frame[l+'LowerArm'].head - frame[l+'UpperArm'].head
                lower = frame[l+'Hand'].head - frame[l+'LowerArm'].head
                if holds(god, s):
                    tip = frame[socket].head
                    tilt = (thumb - turn(socket) @ Z).length
                    shift = (tip - frame[palm].head).length
                    if god in POLES:
                        from gait import pole_height
                        pole.append(1000 * abs(tip.z - pole_height(turn(socket), god)))
                else:
                    tilt = shift = 0.
                points[l].append([normal.dot(-s * X), normal.z, thumb.z,
                       math.degrees(upper.angle(lower)), math.degrees(lower.angle(q @ (s * X))),
                       frame[l+'Foot'].head.y, frame[palm].head.y, tilt, shift])
        result = {}
        for s,l in SIDES:
            a = np.array(points[l])
            corr = np.corrcoef(a[:-1,5], a[:-1,6])[0,1]
            result[l] = dict(loaded=holds(god,s), samples=len(a), minInward=a[:,0].min(),
                    maxPalmUp=a[:,1].max(), minThumbUp=a[:,2].min(),
                    minElbowDeg=a[:,3].min(), maxElbowDeg=a[:,3].max(), peakWristDeg=a[:,4].max(),
                    handAnkleCorrelation=corr, handTravelCm=np.ptp(a[:,6])*100,
                    shaftAxisError=a[:,7].max(), pivotErrorMm=a[:,8].max()*1000)
            if l in fingers:result[l]['digitToItemMm']=np.max(fingers[l],axis=0).tolist()
        report[name] = dict(frames=n+1, hands=result, maxJointSeamMm=float(abs(here-first_pose).max()*1000),
                            minLeanDeg=min(lean), maxLeanDeg=max(lean), bounceCm=np.ptp(root)*100,
                            maxStaffGapMm=max(pole,default=None))
        report[name] = json.loads(json.dumps(report[name]),parse_float=lambda v:round(float(v),6))
    return report


def load_actor(god):
    actor(god)
    bpy.ops.wm.open_mainfile(filepath=str(SRC / (god+'.blend')), load_ui=False, use_scripts=False)
    bpy.context.preferences.filepaths.save_version=0
    rig = bpy.data.objects['Armature']
    for track in rig.animation_data.nla_tracks:track.mute=True
    return bpy.context.scene, rig, bpy.data.objects[f'DE_{god}_Regalia']


def export_actor(sc, rig, obj, god, clips, staging):
    """Export a compatible main model and one isolated, independently looping Walk."""
    ad = rig.animation_data
    ad.action = None
    assert len(ad.nla_tracks) == len(CLIPS)
    for tr in ad.nla_tracks: tr.mute=False
    def bind():
        sc.frame_set(0)
        for bone in rig.pose.bones:bone.matrix_basis=Matrix.Identity(4)
        bpy.context.view_layer.update()
    model = f'DE_{god}_Humanoid.fbx'
    base = staging / 'models' if staging else champ(god) / 'Models'
    bind()
    fbx([rig,obj],base / model,True,scratch=staging)
    for tr in ad.nla_tracks: tr.mute=True
    label = clips['Walk'].name
    track = ad.nla_tracks.new()
    track.name = label
    strip = track.strips.new(label, 1, clips['Walk'])
    strip.extrapolation = 'NOTHING'
    strip.name = label
    bind()
    fbx([rig,obj], (staging or TMP) / 'walk' / (label+'.fbx'), True,scratch=staging)
    ad.nla_tracks.remove(track)
    ad.action = bpy.data.actions['DE_'+god+'_Anim_Idle']
    sc.frame_set(1)
    bpy.ops.wm.save_as_mainfile(filepath=str(SRC/(god+'.blend')),compress=True)


def check(report):
    for clip, result in report['after'].items():
        assert result['maxJointSeamMm'] < .1, result
        assert report['motion'][clip]['stanceSlideMm'] < .15, clip
        assert not report['geometry'][clip]['groups'], report['geometry'][clip]
        assert (result['maxStaffGapMm'] or 0)<.1, result
        assert report['geometry'][clip]['deepest'][2]>-.2, report['geometry'][clip]
        for side, hand_data in result['hands'].items():
            assert hand_data['maxPalmUp'] <= 0 and hand_data['minInward'] > .90, (side, hand_data)
            assert hand_data['minThumbUp'] > 0 and hand_data['peakWristDeg'] < 8, (side, hand_data)
            assert hand_data['handAnkleCorrelation'] < -.85, (side,hand_data)
            assert hand_data['pivotErrorMm'] < .01 and hand_data['shaftAxisError'] < .001, (side,hand_data)
            if hand_data['loaded']:
                d=hand_data['digitToItemMm']
                assert max(d[:4])<3.5 and d[4]<8, (side,d)
            if clip == 'Run':
                assert 80 <= hand_data['minElbowDeg'] <= hand_data['maxElbowDeg'] <= 90, (side,hand_data)


def refit(g, save, staging=None):
    sc,rig,obj=load_actor(g)
    old={k:bpy.data.actions['DE_'+g+'_Anim_'+k] for k in GAITS if 'DE_'+g+'_Anim_'+k in bpy.data.actions}
    before=metrics(sc,rig,obj,old,g)
    rig.animation_data.action=None
    recurl(obj,g)
    # A planted pole shares the same palm plane through rest and travel.
    # Re-author only those idle clips that participate in this correction.
    clips,keys=animate(rig,g,replace=(*GAITS, 'Idle') if g in POLES else GAITS)
    idle=clips.pop('Idle',None)
    keys.pop('Idle',None)
    data=dict(before=before, after=metrics(sc,rig,obj,clips,g), motion=keys)
    if idle:
        rest_pose=metrics(sc,rig,obj,{'Idle':idle},g)['Idle']
        data['atRest']=rest_pose
        for arm in rest_pose['hands'].values():
            assert arm['maxPalmUp']<=0 and arm['minThumbUp']>0, (g,arm)
        assert rest_pose['maxStaffGapMm'] < .1, (g,rest_pose)
    body=('Body','Head','Neck','Cape','CapeL','CapeR','CordL','CordR','StripL','StripR')
    limbs=tuple(side+part for _,side in SIDES for part in
                ('UpperArm','LowerArm','UpperLeg','LowerLeg','Foot','Toes'))
    pairs=[(prop,k) for prop in ('Sign','LeftSign','Thread') for k in body+limbs+('GripL','GripR')]
    pairs.extend((p,k) for p in ('GripR','GripL') for k in body+limbs if 'Arm' not in k)
    data['geometry']=geometry_check(sc,obj,rig,clips,subsamples=8,extra_pairs=pairs)
    write_json((staging or (CHECK/'online/visuals/hands' if save else TMP/'visuals'))/(g+'.json'), data)
    if save:
        check(data)
        # The new mesh also appears in attacks. Protect all existing actions.
        rest={k:bpy.data.actions['DE_'+g+'_Anim_'+k] for k in CLIPS if k not in GAITS}
        other=geometry_check(sc,obj,rig,rest)
        assert not any(v['groups'] for v in other.values()), (g,other)
        if staging: write_json(staging/'other'/(g+'.json'),other)
        export_actor(sc,rig,obj,g,clips,staging)
    return data

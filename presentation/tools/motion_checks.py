"""Publish checks that can be repeated from the sources, the Unity copy and the frame renders."""
from pathlib import Path
from review_motion import *
import hashlib
R=M/'release'
C=OUT/'checks'
C.mkdir(exist_ok=True)
ARENA=ROOT/'.work/studio/art/evidence/online/visuals/hands'
def read(path):return json.loads(path.read_text())
def dump(path,d):path.write_text(json.dumps(d,indent=2)+'\n')
def rows(path):
    with path.open() as f:return list(csv.DictReader(f))
def publish(name,contents):
    with (C/(name+'.csv')).open('w') as out:
        writer=csv.DictWriter(out,fieldnames=list(contents[0]),lineterminator='\n')
        writer.writeheader()
        writer.writerows(contents)
def full():
    actors={}
    solved=[]
    current={}
    baseline=rows(ARENA/'source/measured.csv')
    for batch in ('first','others','poles','ares'):
        # A fresh, single batch takes precedence when reproducing the import.
        if not (ARENA/batch).exists():continue
        for row in rows(ARENA/batch/'measured.csv'):current[row['champion']]=batch
    if (ARENA/'full').exists():
        current={g:'full' for g in CAST}
    gauges=[]
    (OUT/'unity').mkdir(exist_ok=True)
    for g in CAST:
        first=M/'baseline'/(g+'.json')
        info=read(R/(g+'.json'))
        info['before']=read(first)
        info['otherActions']=read(R/'other'/(g+'.json'))
        assert len(info['otherActions'])==9 and not any(v['groups'] for v in info['otherActions'].values())
        info['sourceSha256']=hashlib.sha256((ROOT.parent/'art/blender/source'/(g+'.blend')).read_bytes()).hexdigest()
        for name in GAITS:
            data=info['after'][name]
            assert not info['geometry'][name]['groups'] and data['maxJointSeamMm']==0
            assert info['motion'][name]['stanceSlideMm'] < .15 and (data['maxStaffGapMm'] or 0)<.1
            for side,v in data['hands'].items():
                assert v['minInward']>.90 and v['maxPalmUp']<0 and v['minThumbUp']>0
                assert v['pivotErrorMm']<.01 and v['shaftAxisError']<.001
                assert v['handAnkleCorrelation']<-.85 and v['peakWristDeg']<8
                if v['loaded']:
                    assert max(v['digitToItemMm'][:4])<3.5 and v['digitToItemMm'][4]<8
                    gauges.append(dict(god=g,clip=name,hand=side,**dict(zip(['indexMm','middleMm','ringMm','pinkyMm','thumbMm'],v['digitToItemMm'])),pivotErrorMm=v['pivotErrorMm']))
        actors[g]=info
        at=ARENA/current[g]
        solved.extend(x for x in rows(at/'measured.csv') if x['champion']==g)
        shutil.copy(at/(g+'.jpg'),OUT/'unity'/(g+'.jpg'))
    assert len(solved)==len(baseline)==32 and all(float(r['maxUp'])<0 for r in solved)
    assert max(float(r['peakPlantGapMm']) for r in solved)<.1 and max(float(r['peakPoleGapMm']) for r in solved)<.1
    publish('arena',solved);publish('arena-before',baseline)
    publish('ferrules',rows(ARENA/('full' if (ARENA/'full').exists() else 'poles')/'staffs.csv'))
    publish('fingers',gauges)
    dump(C/'blender.json',actors)
    measures=rows(R/'unity.csv')
    blends=rows(R/'blends.csv')
    skin=read(R/'skin.json')
    assert len(measures)==64 and len(blends)==192 and len(skin)==16
    for g in CAST:
        assert {(r['from'],r['to'],r['arm']) for r in blends if r['god']==g}=={
            (a,b,h) for a,b in itertools.permutations(['Idle','Walk','Run'],2) for h in ['Left','Right']}
        assert len(skin[g])==8 and not any(d['contacts'] for d in skin[g].values())
        assert {(r['clip'],r['side']) for r in measures if r['god']==g}=={(m,h) for m in GAITS for h in ('Left','Right')}
    assert all(float(r['maxPalmUp'])<0 and float(r['minThumbUp'])>0 and float(r['minInward'])>.90 for r in measures+blends)
    assert all(float(r['loopMm'])<.01 and float(r['maxWristDeg'])<8 and float(r['handAnkleCorrelation'])<-.85 and int(r['humanBones'])==22 for r in measures)
    assert all(80<=float(r['minElbowDeg'])<=float(r['maxElbowDeg'])<=90 for r in measures if r['clip']=='Run')
    for item in ['unity.csv','blends.csv','skin.json']:(C/item).write_text((R/item).read_text())
    d={'cast':len(actors),'gaits':len(actors)*2,'bones':22}
    for group,name in [(measures,'gait'),(blends,'transition')]:
        d[name]=dict(samples=sum(int(v['samples']) for v in group),traces=len(group),
            maxUp=max(float(v['maxPalmUp']) for v in group),minThumb=min(float(v['minThumbUp']) for v in group),minInward=min(float(v['minInward']) for v in group))
    for take in GAITS:
        legs=[p['after'][take] for p in actors.values()]
        stats=[v for v in measures if v['clip']==take]
        d[take]=dict(minElbow=min(float(v['minElbowDeg']) for v in stats),maxElbow=max(float(v['maxElbowDeg']) for v in stats),
          worstWrist=max(float(v['maxWristDeg']) for v in stats),pairing=max(float(v['handAnkleCorrelation']) for v in stats),
          loopMm=max(float(v['loopMm']) for v in stats),maxSlideMm=max(v['motion'][take]['stanceSlideMm'] for v in actors.values()),
          lean=[min(v['minLeanDeg'] for v in legs),max(v['maxLeanDeg'] for v in legs)],
          bounceCm=[min(v['bounceCm'] for v in legs),max(v['bounceCm'] for v in legs)])
    d['handDistanceMm']=max(max(v[k] for k in ('indexMm','middleMm','ringMm','pinkyMm')) for v in gauges)
    d['thumbDistanceMm']=max(v['thumbMm'] for v in gauges)
    d['plantedFootGapMm']=max(float(r['peakPlantGapMm']) for r in solved)
    d['ferruleGapMm']=max(float(r['peakPoleGapMm']) for r in solved)
    d['allMeshes']=sum(i['poses'] for v in skin.values() for i in v.values())
    d['bodyPairChecks']=sum(i['pairs']*i['poses'] for v in skin.values() for i in v.values())
    d['otherActions']=sum(len(i['otherActions']) for i in actors.values())
    d['collisions']=0
    print(d)
    dump(C/'totals.json',d)
    if all((M/'folio'/f'{g}-{take}.json').exists() for g in CAST for take in GAITS):
        frames={g:{t:read(M/'folio'/f'{g}-{t}.json') for t in GAITS} for g in CAST}
        assert all(not v['clipped'] for g in frames.values() for v in g.values())
        dump(C/'frames.json',frames)
if __name__=='__main__':full()

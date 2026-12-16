"""Refresh both English tables from the actual Blender and Editor observations."""
from catalog import *
from collections import Counter
from statistics import median
import csv
VIS=UA/'Scripts/Visuals'
PRACTICE=CHECK/'Practice'
SCREEN=OUT/'Practice'
EVENTS=SCREEN/'Events'
GAME=UA/'Scripts/Arena'
TOOLS=UA.parent/'ArenaTools'
ROUTES=UNITY/'Environment/Arena/DE_Eclipse_Layout.json'
AREAS=['Greek','Japanese','Inca','Egyptian','Eclipse']
def measurements(name):
    with (PRACTICE/(name+'.csv')).open() as f:
        return list(csv.DictReader(f))
def proof(name,label=None):return link(PRACTICE/name,label)
def picture(name,label=None):return link(SCREEN/(name+'.png'),label)

LIGHT=UA/'Scenes/Arena_MVP'
REPORT=ROOT/'docs/art'
ARENA=UNITY/'Environment/Arena'
EDITOR=UA/'Editor/Art'
KIT=json.loads((EDITOR/'ArenaKit.json').read_text())['parts']
def data(p):return json.loads(p.read_text())
def link(p,text=None):
    assert p.exists(),p
    return f'[{text or p.name}](../../{rel(p).replace(" ","%20")})'
def links(seq):return ' · '.join(link(p) for p in seq)
def table(names,rows):
    def line(a):return '| '+' | '.join(str(x) for x in a)+' |'
    return '\n'.join((line(names),line(['---']*len(names)),*(line(r) for r in rows)))
def dims(p):
    with p.open('rb') as f: buf=f.read(24)
    assert buf[:4]==b'\x89PNG'
    return struct.unpack('>II',buf[16:24])
def evidence(g,tag=''):return CHECK/f'{g}{tag}.json'
def fx_json(g,s):return CHECK/'VFX'/(vfx(g,s).stem+'.json')
def fx_imgs(g,s):
    d=OUT/'VFX'/ROSTER[g][0]/g
    return [d/f'{s}_{n}.png' for n in ('Warning','Impact')]
def out(g):return OUT/g
def fx(g,s):
    d=data(fx_json(g,s))
    assert d['ability']==NAMES[g,s] and d['god']==g and d['slot']==s
    assert abs(d['footprintM']-d['meters'])<.04 and d['peakParticles']<=d['cap']
    assert dims(icon(g,s))==(256,256)
    return d
def record(p,lines):
    p.write_text('\n\n'.join(lines)+'\n')
    mark(p.stem,'Updated',p)
def actors():
    return [g for g in ROSTER if '--in-progress' not in sys.argv or g in MVP or
        (evidence(g,'-skin').exists() and (g+' · Motion sheets | Inspected') in LOG.read_text())]
def manifest():
    parts=['# Art asset manifest',
        '[Champions](#champions) · [Clips](#animation-inventory) · [Ability previews](#ability-previews-and-icons) · [Arena](#arena) · [Creatures](#jungle-encounters) · [Objectives and spawns](#map-checklist) · [Lighting](#baked-lighting) · [Displays](#scene-displays) · [All positions](#all-scene-placements)',
        'The [glossary](../glossary.md) supplies ability names. The asset IDs Poseidon and Athena correspond to Poseidón and Atenea. Links resolve to the exact source or Unity path. Each Unity asset travels with its .meta file. See [production log](PROGRESS.md), [pipeline](pipeline.md) and [measurements](qa-report.md).',
        '## Champions',f"The competitive [MVP](../09-mvp-scope.md) has four champions. All 16 are selectable in [local practice](../06-match-flow.md#playing-in-unity). The [art extension](../decisions/2026-12-16-full-roster-art.md) adds twelve sets with {link(EDITOR/'Roster.json','release frames')} and a {link(VIS/'ChampionReleaseVisual.cs','receiver')} for the four existing effects per god. {link(OUT/'Roster/All.png','Lineup')} · {link(OUT/'Roster/UnityArena.png','Earlier 120 m comparison')} · {link(OUT/'Roster/Portraits.png','Portraits')}.",
        'Every row uses one shared Humanoid layout. The FBX contains the avatar and ten takes. The Animator uses in-place native clips. The triangle limit is 8,000–15,000 including attributes, with at most two materials and two 1,024 px atlases. Each portrait is a 512 px sprite.']
    heroes=[];moves=[]
    for g in actors():
        hero=champ(g)
        d=data(evidence(g,'-Unity'))
        assert dims(portrait(g))==(512,512) and d['humanoid'] and d['avatarValid'] and len(d['clips'])==10
        anim=hero/'Animations'
        heroes.append([g,ROSTER[g][1],link(SRC/(g+'.blend')),link(hero/'Models'/f'DE_{g}_Humanoid.fbx'),
                       links(sorted((hero/'Materials').glob('*.mat'))),link(hero/'Textures'/f'DE_{g}_Atlas.png'),
                       link(anim/f'DE_{g}_Controller.controller'),link(hero/'Prefabs'/f'DE_{g}_Champion.prefab'),
                       link(portrait(g)),link(evidence(g,'-Unity'),'Verified')])
        for clip in d['clips']:
            n=clip['name']
            moves.append([g,link(anim/f'DE_{g}_Anim_{n}.anim'),f"{clip['seconds']:.3f}",'Loop' if clip['looping'] else 'Once',
                link(out(g)/'Motion'/n,'Frames'),link(out(g)/'Unity'/f'{n}.png','Played')])
    parts+=[table(['Champion','Class','Source','Model and avatar','URP Lit','Atlas','Animator','Prefab','Portrait','Status'],heroes),
            '### Animation inventory',table(['Champion','Clip','Seconds','Mode','Blender','Unity'],moves)]
    parts+=['## Ability previews and icons',
        f"All 64 shapes and warning times in {link(EDITOR/'AbilityPreviews.json')} are configurable art previews. Line and Sweep show range. Area and Ultimate show radius. Guard uses a decorative 1.05 m halo. No effect requires a character. Each icon is a 256 px sprite, also checked at {link(OUT/'UI/Readability64.png','64 px')}. Cap is the sum of per-emitter particle limits. Each seal is a 128 px mask.",
        table(['Champion','Slot','Ability','Preview','Meters','Warning (s)','Cap','Standalone prefab','Sprite','Seal','Status'],
          ([g,s,n,d['shape'],f"{d['meters']:g}",f"{d['warning']:.2f}",d['cap'],link(vfx(g,s)),link(icon(g,s)),
            links(vfx(g,s).parent/f'DE_{g}_{s}_Seal.{ext}' for ext in ('png','mat')),link(fx_json(g,s),'Checked')]
            for (g,s),n in NAMES.items() for d in [fx(g,s)])),
        '### Shared and signature marks',f"One 256 px texture per material. All use {link(UNITY/'VFX/DE_Additive.shader')}.",
        table(['Mask','Material','Status'],([link(p),link(p.with_suffix('.mat')),'Rendered'] for p in sorted((UNITY/'VFX').rglob('*.png')) if not p.stem.endswith('_Seal')))]
    parts+=practice_manifest()
    text='\n'.join(parts).replace('%20',' ')
    for directory in (UNITY,LIGHT,VIS,SRC,GAME):
        for p in directory.rglob('*'):
            if p.is_file() and p.suffix!='.meta':
                assert rel(p)+')' in text,'Missing from manifest: '+rel(p)
    record(REPORT/'asset-manifest.md',parts)
def qa():
    proofs=[];clips=[];frames=0;triggers=[];gaps=[];drift=[]
    imported=data(PRACTICE/'ImportReview.json')
    for g in actors():
        b=data(evidence(g));u=data(evidence(g,'-Unity'));ins=data(evidence(g,'-inspection'))
        assert all(not v['groups'] for v in ins.values()),g
        assert b['triangles']==u['triangles'] and b['materials']==u['materialCount'] and b['texture']==[1024,1024]
        assert 8000<=b['triangles']<=15000 and u['materialCount']<=2 and b['maxWeights']<=2
        assert not u['rootMotion'] and u['humanoid'] and u['avatarValid'] and u['mappedBones']==22
        proofs.append([g,link(evidence(g),f"{b['triangles']:,}"),u['materialCount'],u['atlasSize'],f"{u['skinnedHeight']:.3f}",
             link(evidence(g,'-Unity'),'22 bones · 10 clips'),link(out(g)/'Turntable.png','Four angles'),
             link(out(g)/'Isometric.png','Isometric'),link(evidence(g,'-inspection'),'Pairs clear')])
        if g not in MVP:
            import_check=data(evidence(g,'-skin'))
            assert all(not d['groups'] and d['deepest'][2]>-1 for d in import_check.values()),g
            receipt=data(evidence(g,'-releases'))
            events=receipt['items']
            assert receipt['playMode'] and [e['effect'] for e in events]==[vfx(g,s).stem for s in SLOTS]
            assert all(abs(30*e['time']-e['releaseFrame'])<.001 and e['systems']>0 for e in events)
            assert len(events)==4 and all(e['fired']==1 and e['releaseFrame']==releases(g)[e['move']] for e in events)
            assert b['speed']==speed(g)==u['velocity'] and u['clips'][2]['frames']==basic_frames(g)+1
            triggers.append([g,speed(g),f"{u['clips'][2]['seconds']:.3f}",*(e['releaseFrame'] for e in events),
                link(evidence(g,'-releases'),'4/4'),link(evidence(g,'-skin'),'Clear'),
                f"{min(x['deepest'][2] for x in import_check.values()):.3f}",
                f"{max(x['maxTurnDeg'] for x in u['clips']):.1f}"])
        for c in u['clips']:
            n=c['name'];p=out(g)/'Motion'/n
            assert c['played'] and c['frames']==len(list(p.glob('*.png')))==b['animation'][n]['frames']
            assert c['loopGapMM']<1 and c['contactDriftMM']<1
            gaps.append(c['loopGapMM']);drift.append(c['contactDriftMM'])
            frames+=c['frames']
            clips.append([g,link(p.with_suffix('.png'),n),c['frames'],f"{c['seconds']:.3f}",f"{c['loopGapMM']:.4f}" if c['looping'] else '—',
                         f"{c['contactDriftMM']:.4f}" if n=='Run' else '—',ins[n]['deepest'][2],link(out(g)/'Unity'/(n+'.png'),'Played')])
    sampled=data(evidence('SequenceReview'))['records']
    loops=[r for r in sampled if r['clip'] in LOOPS]
    assert len({(d['champion'],d['clip']) for d in sampled})==len(sampled)==160
    assert all(s['frames']==s['matchingCells'] and s['minMarginPx']>0 for s in sampled)
    assert sum(s['frames'] for s in sampled)==7192 and len(loops)==48 and all(s['loopChange']==0 for s in loops)
    peak=max(sampled,key=lambda m:m['peakChange'])
    lines=['# Art QA report',
           '[Champions](#character-budgets) · [Motion](#motion-review) · [Releases](#extended-roster) · [Arena](#arena) · [Practice](#local-practice) · [Lighting](#lighting) · [Event previews](#event-previews) · [Rendering](#editor-rendering) · [Particles](#effect-budgets) · [Regression](#import-and-regression) · [Limits](#open-issues-and-limits)',
           'Recorded December 16, 2026 on Apple Silicon with Blender 5.2.2 LTS, Unity 6000.7.0f1 and URP 17.7.0. The paired map profiles used the Mobile quality tier. The populated Play Mode profile used the same render pipeline on the Standalone PC tier. [Pipeline](pipeline.md) · [asset paths](asset-manifest.md) · [production log](PROGRESS.md).',
           f"All {len(imported['instances'])} Humanoid prefabs loaded in Arena_MVP. The {link(PRACTICE/'ImportReview.json','batch review')} played {imported['clips']} states and verified {imported['releases']} releases on the twelve additions. {link(OUT/'Roster/UnityArena.png','Earlier Unity lineup')} · {picture('Map/Isometric','Arena overview')} · {picture('HUD/local','In play')}. Device frame rates remain unmeasured.",
           '## Character budgets',
           '![Earlier art comparison of all sixteen champions on the 120 m map](../../art/renders/Roster/UnityArena.png)',
           'Unity and Blender triangle counts agree. Each character has a valid Humanoid avatar and two URP Lit materials sharing one square atlas. Vertex influence count is at most two. Height includes regalia in the imported idle pose.',
           table(['God','Triangles','Materials','Atlas px','Height m','Avatar and controller','Turntable','Camera','Inspection'],proofs),
           '## Motion review',
           f'{frames:,} frames at 30 Hz, including endpoints. Reviewed consecutive contact sheets for jumps, contact shifts, collisions and loop seams. Unity played every state through its controller with root motion off. Loop gap is the maximum mapped joint displacement across the seam. Stance drift compares foot positions over the two contact intervals, with class travel added. The failure threshold is 1 mm. The largest loop gap was {max(gaps):.5f} mm. The largest contact drift was {max(drift):.5f} mm.',
           f"{link(ART/'blender/scripts/audit.py','Mesh inspection')} checks selected free limb, torso, prop and cloth pairs each frame. Intentional joins and grips are excluded. Floor is the lowest sampled vertex relative to ground. Values within 0.01 mm of zero reflect numeric precision. This sampled test cannot exclude contact between frames.",
           f"The {link(evidence('SequenceReview'),'frame audit')} decoded each 208 px PNG and compared it pixel for pixel with the corresponding contact sheet cell. All cells matched. Foreground pixels differing from the empty studio by over 8 levels on any RGB channel stayed at least {min(s['minMarginPx'] for s in sampled)} px from the image edge. The {len(loops)} rendered loops had identical endpoint pixels. The largest adjacent-frame mean RGB change was {peak['peakChange']:.2f}/255 during {link(out(peak['champion'])/'Motion'/(peak['clip']+'.png'),peak['champion']+'’s basic attack')}.",
           'Early checks caught sliding contacts and intersections near a forearm and lower cloth. Corrected stance travel, held attributes and cloth clearances before the recorded passes. Recovered missing floor orientation on static FBX import and corrected horizontal billboard scaling against the grid.',
           '<details>\n<summary>All 160 motion sequences and individual playback checks</summary>',
           table(['God','Sequence','Frames','Seconds','Loop mm','Stance mm','Floor mm','Unity'],clips),'</details>']
    lines+=['### Extended roster',
           f"Poseidon and Zeus share one camera and light rig in the {link(OUT/'Roster/Calibration.png','calibration render')}. The new prefabs add explicit grip curves and four AnimationEvents. The original four remain at the [MVP baseline](../decisions/2026-12-16-full-roster-art.md).",
           'Frames start at zero. In Play Mode the Editor advances each Animator controller across the key in half-frame bounds, checks the effect reference and verifies exactly one callback with active emitters. A second mesh audit uses actual Unity BakeMesh samples at 30 Hz. Floor is the lowest observed height and turn is the largest per-frame rotation of the held attribute. The mesh audit uses a 1 mm ground tolerance.',
           table(['God','Run m/s','Basic s','Basic','H1','H2','Ult','Fired','Unity pairs','Floor mm','Turn °'],triggers)]
    lines+=['The following sheets group three consecutive Blender frames for Basic, H1, H2 and Ultimate in that order. The rule under the middle pose indicates the Unity release frame. Each sheet uses the timing report for the three champions listed from top to bottom.',
            table(['Review','Champion order'],([link(OUT/'Roster'/(realm+'Releases.png'),realm),
                ', '.join(g for g in ROSTER if g not in MVP and CHAMPS[g]==realm)] for realm in list(PALS)[:4]))]
    lines+=[f"Common-scale {link(OUT/'Roster/All.png','lineup of sixteen')} and {link(OUT/'Roster/ByPantheon.png','four rows')} use one Blender camera and light rig. The rows show Mage, Tank, Assassin and Support from left to right. The {link(OUT/'Roster/Portraits.png','portrait sheet')} compares the 512 px portraits at half size. Expanding the roster did not change the four original prefabs."]
    lines+=[f"Neith’s {link(out('Neith')/'Unity/BasicAttackDraw.png','draw')} and {link(out('Neith')/'Unity/BasicAttackReleased.png','release')} use an animated bowstring. The {link(out('Poseidon')/'Motion/BasicAttack.png','Poseidon thrust')} and {link(out('Susanoo')/'Motion/BasicAttack.png','Susanoo sweep')} are contact attacks. The {proof('Scope.json','protected file check')} covers original model sources, Unity assets, effects and icon sets."]
    lines+=practice_qa()
    fxrows=[]
    for g,s in NAMES:
        d=fx(g,s);w,i=fx_imgs(g,s)
        fxrows.append([g,link(fx_json(g,s),s),f"{d['footprintM']:.3f}",d['samples'],f"{d['peakParticles']}/{d['cap']}",
            d['peakOverdraw'],d['peakVisibleLayers'],f"{d['peakCoveredLayers']:.3f}",f"{d['peakScreenLayers']:.3f}",link(w,'Warning'),link(i,'Impact')])
    lines+=['## Effect budgets',
        'One prefab at a time. Each 512 px pair covers 16 m on a 1 m grid. Measured mesh edges give range for traces and radius for circles. Guard values are preview-only. The 30 Hz sampler adds warning and impact samples. Live/cap gives the largest observed live population and the sum of emitter caps.',
        'The Editor draws baked Particle System quads into a 256 × 256 floating-point counting target without depth rejection. Peak counts fragments per pixel. Masked counts fragments above the 4% alpha threshold. Covered and screen are peak mean layers over covered pixels and the full target. These are separate maxima. Viewing angle, concurrent effects and hardware change the result.',
        ' · '.join(link(OUT/'VFX'/(r+'.png'),r) for r in list(PALS)[:4]),
        table(['God','Slot','Meters','Samples','Live/cap','Peak','Masked','Covered','Screen','Grid','Burst'],fxrows),
        ]
    lines+=integration(imported)
    record(REPORT/'qa-report.md',lines)

def visual_tests():
    evidence_file=PRACTICE/'EventPreviews.json'
    preview=data(evidence_file)
    assert len(set(preview['frames']))==47 and preview['quality']=='Mobile'
    linked=set()
    def frame(name,label):
        p=EVENTS/(name+'.png')
        assert rel(p) in preview['frames']
        linked.add(rel(p))
        return link(p,label)
    weather=[]
    for item in preview['weather']:
        region=item['region']
        assert item['warningSeconds']==5 and item['playSeconds']==dict(Greek=1,Japanese=20,Egyptian=20,Inca=15)[region]
        assert item['carvedDuringWarning']==item['carvedAfterStop']==0 and item['carvedDuringEffect']==(2 if region=='Inca' else 0)
        assert item['animationDelta']>.025 and item['stoppedDelta']<.1
        weather.append([region,item['effect'],item['warnings'],f"{item['playSeconds']:g}",
            *(frame(region+'_'+step,step) for step in ('Warning','Play','Motion','Coverage','Stop')),
            f"{item['animationDelta']:.2f}",f"{item['stoppedDelta']:.2f}"])
    dim=preview['outsideMeanRGB8At33']
    assert all(a>b for a,b in zip(dim,dim[1:]))
    requested=[113,73,53,33,16,4]
    assert [p['requested'] for p in preview['rings']]==requested
    circles=[]
    for p in preview['rings']:
        r=int(p['requested']);tier=p['tier']
        assert p['absoluteError']<.18 and p['insideDelta']<.27
        circles.append([r,tier,f"{p['peakRadius']:.3f}",f"{p['absoluteError']:.3f}",f"{p['pixelMeters']:.4f}",
          f"{p['insideDelta']:.3f}",f"{dim[tier]:.2f}",frame(f'Radius_{r}m','Top'),frame(f'Edge_{r}m','Edge')])
    dials=[]
    for dial in preview['captures']:
        realm=dial['name']
        assert dial['walkableSamples']==9 and dial['resetDelta']<.1 and dial['fullDelta']>dial['halfDelta']>.05
        dials.append([realm,f"{dial['indicatorRadius']:.2f}",dial['walkableSamples'],dial['swatch'],
            *(frame(f'{realm}_Claim_{percent:03d}',str(percent)+'%') for percent in (0,50,100)),f"{dial['resetDelta']:.2f}"])
    assert linked==set(preview['frames'])
    return ['## Event previews',
        f"The {link(EDITOR/'ArenaPreview.cs','preview window')} drove {link(evidence_file,'47 captures')} in the Mobile profile of the Mac Editor. CaptureMobile exercised the same controls on a temporary scene load outside Play Mode. The NavMesh closure tests ran in Play Mode. The visuals have no event schedule, damage, chance or scoring logic.",
        '### Regional events',
        f"All four received a five-second warning. Lightning uses a one-second sample for art review. The other durations match [the event table](../05-map-and-eclipse.md#advanced-environmental-mechanics). The caller controls each transition. Only the two Inca obstacles were active during a collapse.",
        'Motion change compares two samples while the effect plays. Stop change compares the final frame with the clear region. Both are mean absolute differences per RGB channel on a 0–255 scale.',
        table(['Region','Effect','Zones','Play input (s)','Telegraph','Active','Next','Coverage','Clear','Motion change','Stop change'],weather),
        '### Eclipse boundary',
        f"Each 1,536 px overhead image measures the brightest added radial band against the same view without the boundary. Interior change excludes the 0.85 m nearest the band. To isolate tint strength, a separate test held the radius at 33 m and measured mean RGB from 36 to 67 m for each tier. The exterior darkens at every step.",
        table(['Requested m','Tier','Peak m','Error m','m/px','Interior change','Exterior at 33 m','Overhead','Isometric'],circles),
        '### Capture areas',
        f"Each dial has nine walkable samples, one at its center and eight at 76% of its displayed radius. The visual radius follows the dais. The [relic](../07-economy.md#the-final-eclipse-and-pot-closure) represents a 20-second capture. The four [Altar of Faith](../07-economy.md#divine-contracts) displays accept the same normalized fill input. Only the caller determines eligibility, elapsed time and ownership. Resetting fill preserved the given owner. Restoring the neutral color then reproduced the initial frame.",
        table(['Region','Visual m','Walkable','Swatch','Empty','Half','Full','Reset change'],dials)]

def creatures():
    rows=[]
    for meta in data(EDITOR/'Guardians.json')['items']:
        name=meta['id']
        motions=[r for r in measurements('Guardians') if r['id']==name]
        assert len(motions)==len(meta['clips']) and len(motions)==(6 if meta['boss'] else 5)
        for row in motions:
            assert int(row['triangles'])==meta['triangles'] and int(row['materials'])==meta['materials']==1
            assert int(row['atlas'])==meta['texture']==1024 and float(row['travelM'])>0
            assert row['loop']=='False' or float(row['endpointMM'])<1
        rows.append((name,meta,motions))
    return rows


def creature_manifest():
    active=Counter(r['occupant'] for r in measurements('Sites') if r['occupant'])
    entries=[]
    clips=[]
    for name,d,motions in creatures():
        folder=UNITY/'Environment/Guardians'/d['region']/name
        model='DE_'+name+'_Guardian'
        atlas=folder/'Textures'/('DE_'+name+'_Atlas.png')
        assert dims(atlas)==(1024,1024)
        assets=[folder/'Models'/(model+'.fbx'),folder/'Animations'/('DE_'+name+'_Controller.controller'),
                folder/'Prefabs'/(model+'.prefab'),folder/'Materials'/('DE_'+name+'_Coat.mat'),atlas]
        entries.append([name,d['region'],'Boss' if d['boss'] else 'Camp',active[name],f"{d['triangles']:,}",
                        link(SRC/('DE_'+name+'.blend')),*(link(p) for p in assets),
                        proof('Guardians/'+name+'.json','Measured')])
        clips.append([name,d['bones'],*(next((f"{float(r['seconds']):.3f}" for r in motions if r['clip']==clip),'—')
            for clip in ('Idle','Run','Attack','HitReact','Death','Special'))])
    assert sum(row[3] for row in entries)==16
    return ['## Jungle encounters',
        f"Eight minor camps, four buff camps and four bosses use nine original rigs. Each uses one material and one 1,024 px atlas. Minor and buff creatures share a 1,500–4,000 triangle budget. Bosses use 8,000–15,000. {link(EDITOR/'Guardians.json','Import catalog')} · {link(ART/'blender/scripts/creatures.py','Blender source')} · [rewards](../04-pantheons-and-champions.md#jungle-encounters).",
        table(['Creature','Region','Use','Sites','Triangles','Source','FBX','Animator','Prefab','Material','Atlas','Status'],entries),
        f"The FBX contains the clips. Idle and Run loop. Durations below come from {proof('Guardians.csv','49 imported clips')} in seconds.",
        table(['Creature','Bones','Idle','Run','Attack','Hit react','Death','Special'],clips)]


def regional_views():
    shots=('TopDown','Isometric','Landmark','Village','Altar','Sanctuary')
    return table(['Region','Overhead','Isometric','Landmark','Village','Altar','Sanctuary'],
        ([r or 'Whole map']+[picture('Map/'+r+v,v) if i<2 or r not in ('Eclipse','') else '—'
               for i,v in enumerate(shots)] for r in AREAS+['']))


def practice_manifest():
    measured=data(PRACTICE/'Placements.json')
    placements=measured['placement']
    render=Counter(Path(p['asset']).stem for p in placements)
    visible=Counter(Path(p['asset']).stem for p in placements if p['active'])
    shapes={Path(p['asset']).stem:p for p in placements}
    scenery={r:EDITOR/('DE_'+r+'_Scenery.json') for r in AREAS}
    catalog={part['id']:(part['role'],part['triangles'],part['materials']) for part in KIT}
    for path in scenery.values():
        for part in data(path)['parts']:
            catalog[part['id']]=(part['style'],part['triangles'],1)
    meshes={Path(row['asset']).stem:int(row['instances']) for row in measurements('MeshBakes')}
    models=sorted((ARENA/'Models').glob('*.fbx'))
    modules=[]
    for model in models:
        name=model.stem
        if name in shapes:
            shape=shapes[name]
            role,tri,mats=shape['kind'],shape['triangles'],shape['slots']
            if name in catalog:
                assert tri==catalog[name][1],(name,tri,catalog[name][1])
        else:
            role,tri,mats=catalog[name]
        prefab=ARENA/'Prefabs'/(name+'.prefab')
        binding=link(prefab,'Prefab') if prefab.exists() else 'Direct'
        status='Placed' if visible[name] else ('Inactive' if render[name] else 'Library')
        if name in meshes and name.endswith('Deck'):
            status='Collider × '+str(meshes[name])
        modules.append([name,role,visible[name],render[name],f'{tri:,}',mats,link(model,'FBX'),binding,status])
    assert len(set(shapes))==129 and len(modules)==178
    sites=measurements('Sites')
    spawns=[r for r in sites if r['role']=='Spawn']
    assert len(spawns)==12 and all(abs((float(r['x'])**2+float(r['z'])**2)**.5-12.4)<.001 for r in spawns)
    parts=['## Arena',
        f"The {link(UA/'Scenes/Arena_MVP.unity','160 × 160 m practice scene')} uses {link(ROUTES,'one trail graph')}, {link(SRC/'DE_Eclipse_Landscape.blend','five terrain meshes')} and a {link(ARENA/'Navigation/DE_Eclipse_Walkable.asset','baked Humanoid surface')}. The {link(ARENA/'DE_PracticeCatalog.asset','runtime catalog')} binds prefabs, icons and display assets. {link(ARENA/'DE_Practice.asset','Practice settings')} supply the numerical rules.",
        f"Original {link(SRC/'Arena.blend','kit')} · {link(EDITOR/'ArenaKit.json','shared module catalog')} · {link(SRC/'Weather.blend','event meshes')} · {proof('MeshBakes.csv','collision settings')}. The scene instantiates champions and creatures at runtime. The saved map has {measured['activeTriangles']:,} active triangles at rest. [Editor budgets](qa-report.md#editor-rendering) cover individual views.",
        '### Regional dressing',
        'Olympus has a colonnade, white houses, olives, laurel and a cloud edge. In the east, tiered eaves, torii and wooden homes overlook bamboo, meadow and koi. Stone steps and fields connect the Inca settlement to the sun stone above the stream. In the west, pylons and an obelisk overlook reeds, palms, dunes and a riverside village. The neutral sanctuary has a concentric floor and armillary frames.',
        regional_views(),
        table(['Region','Blender collection','Placement list','Authored spots','Runtime materials'],
            ([r,link(SRC/('DE_'+r+'_Countryside.blend')),link(path),len(data(path)['spots']),
              links(sorted((ARENA/'Materials').glob('DE_'+r+'_*.mat')))] for r,path in scenery.items())),
        table(['Texture','Width px','Height px'],([link(p),*dims(p)] for p in sorted((ARENA/'Textures').glob('*.png')))),
        '### Map checklist',
        f"{proof('Sites.csv','141 site coordinates')} in Unity world meters. North is +Z and east is +X. Twelve starts lie 12.4 m from center, in four groups of three. The radius column is a layout parameter. The dials, abilities and navigation capsule have their own dimensions. Direct trail degree can be zero for a site accessed from nearby terrain. All starts reached every open destination in the [walk tests](qa-report.md#navigation-and-sightlines).",
        table(['Site','X','Y','Z','Radius m','Trails','Occupant'],([r[k] or '—' for k in ('site','x','y','z','radiusM','trailConnections','occupant')] for r in sites)),
        '### Contract, discovery and loot views',
        f"The eight 10 G markers, Lost Relic, Custodian objective, four Explorer markers, four [starting caches](../11-open-items.md#art-integration-questions) and central relic are visible in the {proof('Sightlines.json','sightline inventory')}. The [dropped variant](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_DroppedGold.prefab) starts inactive. Practice grants [exploration XP](../04-pantheons-and-champions.md) on region entry. The props are visual references for the [planned economy](../07-economy.md).",
        'Earlier isolated prop views · '+' · '.join(link(p,p.stem) for p in sorted((OUT/'Arena/Objects').glob('*.png'))),
        '### Baked lighting',
        f"{proof('Lighting.json','Bake results')} · {picture('Map/EclipseSky','Eclipse sky')} · [per-region response](qa-report.md#lighting).",
        table(['Lighting resource','Use'],([link(p), 'Baked data' if LIGHT in p.parents else 'Settings']
              for root in (ARENA/'Lighting',LIGHT) for p in sorted(root.glob('*')) if p.is_file() and p.suffix!='.meta')),
        '### Scene displays',
        f"One lightning, fog, sandstorm and landslide display, four altar dials, one central dial and one ring. {proof('EventPreviews.json','47 verified states')} · [images](qa-report.md#event-previews) · {proof('Ambient.csv','animated scenery')} · {link(UNITY/'UI/DE_Eclipse_Chart.png','selection backdrop')}.",
        links(sorted(ARENA.rglob('*.shader'))),
        '### All scene placements',
        f"{proof('Placements.json','All 899 renderers')} records hierarchy, FBX path, kind, pivot, rotation, scale, triangle count, materials, colliders, lightmap, active state and static batching. {proof('RegionGeometry.csv','Regional totals')} · {proof('TraversalSolids.csv','solid positions')} · {proof('Exits.csv','trail ends, stairs and exits')}.",
        'Active and total counts are renderer instances. The geometry and material columns are per model. Direct mesh bindings have no separate prefab. Library parts are available for authoring. Collider-only decks have no visible renderer.',
        table(['Model','Role','Active','Total','Triangles','Slots','Source','Binding','Use'],modules)]
    parts+=creature_manifest()
    parts+=['## Practice scripts and interface',
        f"The {link(EDITOR/'PracticeBindings.cs','scene binding')} connects the map and catalog to the practice interface. [Controls](../06-match-flow.md#playing-in-unity) · [UI checks](qa-report.md#unity-ui-review).",
        table(['Folder','Files'],([rel(d).split('Assets/')[-1],links(sorted(p for p in d.iterdir() if p.is_file() and p.suffix!='.meta'))]
              for d in (GAME,GAME/'UI',GAME/'Tests',VIS,TOOLS)))]
    return parts

def practice_qa():
    scene=data(PRACTICE/'Placements.json')
    checks=data(PRACTICE/'Gameplay.json')
    move=checks['movement']
    graph=checks['layout']
    geo=measurements('RegionGeometry')
    assert sum(int(v['activeTriangles']) for v in geo)==scene['environment']
    assert scene['environment']+scene['indicators']==scene['activeTriangles'] and scene['indicators']==10
    displays=[v for v in scene['placement'] if v['kind']=='Visual']
    assert sum(int(v['totalTriangles']) for v in geo)+sum(v['triangles'] for v in displays)==scene['allTriangles']
    geo.append(dict(region='Display layer',activeRenderers=sum(v['active'] for v in displays),
        activeTriangles=scene['indicators'],totalTriangles=sum(v['triangles'] for v in displays),
        colliders=sum(v['colliders'] for v in displays)))
    routes=[]
    for state in ('Open','Closed','Restored'):
        line=(PRACTICE/f'Practice{state}.txt').read_text().strip()
        shape,nav,goals,n,trails,flags=line.split(' / ')
        assert shape=='(160.00, 4.66, 160.00)' and flags=='0 flags'
        walked=checks['walk'+state]
        assert walked['routes']==int(n.split()[0])
        routes.append([state,nav.split()[0],goals.split()[0],trails.split()[0],
            proof('Practice'+state+'.csv',n),proof('Walk'+state+'.csv',f"{walked['steps']:,}"),flags])
    opened={(r['start'],r['destination']):float(r['lengthM']) for r in measurements('PracticeOpen')}
    detours=[float(r['lengthM'])-opened[r['start'],r['destination']] for r in measurements('PracticeClosed')]
    bake=data(PRACTICE/'Lighting.json')
    assert bake['realtime']==1 and bake['baked']==9 and len(bake['samples'])==5 and len(bake['maps'])==3
    assert sum(m['receivers'] for m in bake['maps'])==bake['mapped']
    ambience=measurements('Ambient')
    assert all(r['pass']=='True' for r in ambience)
    lines=['## Arena',
        f"The {proof('PracticeOpen.txt','walkable surface bounds')} measure **160 × 160 m** across X and Z. The height span is 4.66 m. Horizons extend beyond that footprint. The {proof('Placements.json','saved scene')} has {scene['placedModules']} placed modules, {scene['activeRenderers']} active renderers and {scene['activeTriangles']:,} active triangles. Including inactive objects gives {scene['allTriangles']:,} triangles. Actors spawn after selection.",
        '![Four landmark views from the game camera](../../art/renders/Practice/Map/LandmarkComparison.png)',
        f"Compare the {picture('Map/TopDownComparison','top-down')} and {picture('Map/IsometricComparison','isometric')} sets in compass order. Marble columns, layered eaves, planted Andean terraces and the pylon entrance are the main orientation cues. [Site list](asset-manifest.md#map-checklist) · [style references](style-guide.md#reading-the-landscape).",
        regional_views(),
        f"{proof('RegionGeometry.csv','Scene inventory')} counts the saved geometry by root. The separate display layer adds five active two-triangle dials plus inactive weather and ring geometry. Camera-dependent costs appear in [Editor rendering](#editor-rendering).",
        table(['Group','Active renderers','Active triangles','All triangles','Colliders'],([r['region']]+[f'{int(r[k]):,}' for k in
            ('activeRenderers','activeTriangles','totalTriangles','colliders')] for r in geo)),
        '### Navigation and sightlines',
        f"The [pre-change audit](movement-audit.md) records the old faults by position. The current {link(GAME/'ArenaFooting.cs','motor')} sweeps a 0.46 m radius, 2 m tall capsule. {proof('TraversalSolids.csv',str(move['sweeps'])+' approaches')} stopped at {move['sweeps']//4} solids. {proof('TraversalGaps.csv',str(move['gaps'])+' passages')} passed both ways. Narrowest gap {move['minWidth']:.3f} m against a 1.5 m minimum. South Japanese path at (49, −42) measured 4.337 m. {proof('TraversalNarrow.csv','No narrow pairs flagged')}.",
        f"The {proof('SolidAlignment.csv','mesh comparison')} found a renderer for each collider and checked {checks['alignment']['samples']:,} perimeter samples against triangles in the 2 m standing band. Seventeen overhead colliders clear the capsule. Seventy samples were inside other solid supports with no walkable point within one capsule radius. The largest exposed distance was {checks['alignment']['maxExposedM']:.4f} m. The [castle review](movement-audit.md#visible-supports) keeps the raw outlier.",
        f"The {proof('Exits.csv','endpoint survey')} and {proof('Gameplay.json','graph audit')} show {graph['trails']} connected trails through {graph['nodes']} nodes, zero unused ends and zero exitless platforms. The temple is the only single-connection destination. All {graph['stairs']} stairs have two ends. All {graph['platforms']} decks have at least {graph['minExits']} exits. {proof('Seams.csv','Terrain seams')} differ by at most {1000*graph['maxHeightErrorM']:.2f} mm. {proof('CornerWalks.csv','Thirty corner walks')} passed across the three class speeds.",
        f"All 12 spawns reached the other 11 starts and every available site, including trail nodes, landmarks, camps and bosses. The two closed passes alone drop out while carved. All 5,016 paths also passed separate stepwise capsule traversal. Blocking the passes lengthened {sum(d>.1 for d in detours)} routes by more than 0.1 m. The largest increase was {max(detours):.2f} m. The restored navigation CSV matches the open one byte for byte.",
        table(['State','Nav triangles','Sites','Direct trails','NavMesh','Capsule steps','Issues'],routes),
        f"Static sightline checks compare a white target in isolation and with its surroundings as occluders. The {proof('Sightlines.json','19 pickups, markers and relics')} retained {checks['Sightlines']:.0%} at rest. The least visible of {proof('CaptureSightlines.json','five dials')} retained {checks['CaptureSightlines']:.2%}. The {proof('Field.txt','Play Mode check')} exposed {picture('Field/Acropolis','the player below the roof')} and found no overlap among {picture('Field/Cluster','clustered labels')} or with controls in the test view.",
        '### Lighting',
        f"The {proof('Lighting.json','Progressive GPU bake')} covers {bake['mapped']} renderers with three non-directional BC6H lightmaps at {bake['texelsPerMeter']:g} texels/m. The scene has {bake['probeCount']:,} probes, {bake['probeReceivers']} probe receivers, {bake['baked']} baked lights, one real-time directional light and a {bake['probeResolution']} px reflection probe. {picture('Map/EclipseSky','Eclipse sky')} · [baked files](asset-manifest.md#baked-lighting).",
        'The last column measures the mean RGB difference on a 0–255 scale when toggling the local volume at the sample position.',
        table(['Region','Profile','Temperature','Tint','Mean change'],([s['region'],link(UA.parent/s['profile']),
               f"{s['temperature']:g}",f"{s['tint']:g}",f"{s['mean8BitDelta']:.3f}"] for s in bake['samples'])),
        '### Ambient motion',
        f"All {proof('Ambient.csv',str(len(ambience))+' regional material groups')} changed between paired captures. Each 384 × 240 comparison counts pixels whose summed RGB difference exceeded 12 between 0.23 s and 1.27 s. The {link(TOOLS/'AmbientReview.cs','probe')} isolates a representative mesh from each group.",
        table(['Region','Motion','Instances','Example','Changed pixels'],([r['region'],r['mode'],r['instances'],
            picture('Ambient/'+r['region']+r['mode'],r['sample']),r['pixelsChanged']] for r in ambience))]
    return lines+visual_tests()+practice_tests(checks)+rendering()

def practice_tests(checks):
    guardians=[]
    for name,d,motions in creatures():
        loop=max(float(r['endpointMM']) for r in motions if r['loop']=='True')
        preview=lambda v:picture('Guardians/'+name+'_'+v,v)
        guardians.append([proof('Guardians/'+name+'.json',name),'8–15k' if d['boss'] else '1.5–4k',
            f"{d['triangles']:,}",d['materials'],d['texture'],len(motions),f'{loop:.3f}',preview('Idle'),preview('Attack'),
            preview('Special') if d['boss'] else '—',picture('Field/'+name,'Warning') if d['boss'] else '—'])
    assert len(guardians)==9
    patrols=measurements('Journeys')
    ui=data(PRACTICE/'UIStates.json')
    assert ui['status']=='completed' and ui['summary']['passed']==1 and not ui['summary']['failed']
    return ['## Local practice',
        f"[Play the scene](../06-match-flow.md#playing-in-unity) · {proof('Gameplay.json','check totals')} · {proof('Tuning.json','serialized parameters')} · {link(GAME/'PracticeSession.cs','simulation')} · {link(VIS/'PracticeView.cs','scene and input')}. The tests use local 30 Hz rules. This pass has no networked match, wallet, Gold, settlement or standings.",
        table(['Report','Passed','Coverage'],(
            (proof('Rules.txt','Terrain and progression'),checks['Rules'],'0.8× sand, 1× road, 2% storm per second, 8% lightning, 19/24 m vision, XP boundaries, warning, skip, six radii and interpolation'),
            (proof('Combat.txt','Combat and rewards'),checks['Combat'],'Both roster sizes, ally protection, lethal hits, 20/30/120 XP, buff refresh and respawn, 90 s blessings, contested last hit'),
            (proof('Encounters.txt','Encounter and visibility cases'),checks['Encounters'],'Approach, retaliation, reset, telegraphed specials, loss of targeting, in-flight shots, 1 HP floor, simultaneous impacts, 48 dashes at obstacles'),
            (proof('Session.txt','Play Mode input'),checks['Session'],'Selection, movement, basic and aimed special, terrace aim, cover, escape from closure, pause, skip, automatic phase, defeat, minute 15, restart and reset'),
            (proof('Field.txt','In-scene visual checks'),checks['Field'],'Roof cutaway, clustered labels and all four boss attacks'),
            (proof('Combat.csv','All actions in simulation'),checks['CombatActions'],'16 champions × four slots × two roster sizes, cooldown and single-release checks'),
            (proof('PlayCasts.csv','All actions in Play Mode'),checks['PlayCastsActions'],'Actual controllers and emitters, release count, target HP, healing, shields and cooldown locks'))),
        'The action matrix grants 450 XP to each champion through progression in a disposable test. Normal runs start at zero. Separate checks cover 99/100, 249/250, 449/450 and 699/700 XP. Time-boundary cases advance the test clock directly. [36 provisional specials](../04-pantheons-and-champions.md#provisional-abilities-for-local-practice) and the four original kits use the same rules for player and AI.',
        f"All ten concealment patches broke targeting from outside. Pursuers in the same patch could see the target. Attacks revealed champions through tick 59 and cover resumed at tick 60. AI retained the last sighting. In-flight projectiles kept their original direction. The player could target the 4.5 m terrace with zero measured aim error. {picture('Session/Bamboo','Bamboo')} · {picture('Session/Terrace','Terrace')} · {picture('Session/LandslideWarning','Warning')} · {picture('Session/Landslide','Blocked passes')}.",
        '### Creatures and encounters',
        f"Blender and the {proof('Guardians.csv','Unity Animator measurements')} agree on triangles, the single material and one 1,024 px atlas per creature. Idle and Run loop. Endpoint is the greater of the two measured loop displacements. Boss warnings locked the target 1.167 s before impact in the dodge tests. Standing in each marked area in the separate field test produced one 128 HP hit.",
        table(['Rig','Tri budget','Triangles','Materials','Atlas px','Clips','Endpoint mm','Idle','Attack','Special','In play'],guardians),
        'Minor camps stayed cleared. Buff camps reduced cooldowns by 15% for 60 s, reappeared at 90 s and refreshed without more XP. Each boss stayed down. The killer received XP. The four 10% effects changed damage, resistance, healing or maximum HP for 90 s. Eligible allies shared the blessing during preparation. A nearer late projectile won the contested Amaru hit.',
        '### Rival exploration',
        f"{proof('Journeys.csv','Eight accelerated sessions')} used normal progression, a stationary human slot and either three or eleven AI. Each ran until defeat or the time limit. All {checks['patrol']['agents']} {proof('JourneysActors.csv','AI participants')} visited all four regions and cast abilities. Longest observed idle interval was {checks['patrol']['maxIdleSeconds']:.2f} s. Multiple attackers on the same boss count as a contest. Camp counts include returning buff camps.",
        table(['Player','AI','End s','Min prep HP','At 1 HP before combat','Clears','Boss kills','Contested','PvP hits','Hits on player','Top XP'],
            ([r[k] for k in ('player','rivals','endSeconds','minimumPrepHP','atFloorBeforeCombat','creatureClears','bossKills','contestedBosses','championHits','hitsOnPlayer','topXP')] for r in patrols)),
        f"Earlier five-second position traces cover {proof('Roam3.csv','three')} and {proof('Roam11.csv','eleven')} rivals. The initial {proof('PatrolAudit.csv','patrol audit')} found six to nine champions at the floor in the larger group. After withdrawal and healing changes, three to six still entered combat at 1 HP. [Human playtesting](../11-open-items.md) should address this before balance changes.",
        f"The survival runs ended before minute six. A separate {link(TOOLS/'RingRetreat.cs','Eclipse probe')} placed one full-health AI outside the ring with a stationary player at the relic. It advanced the clock to 9:00, 11:00, 13:00 or 14:45 before enabling simulation at a boss site, village, altar or spawn respectively. All 16 champions retreated on the first tick, took damage and reached safety in at most {checks['ringRetreat']['slowestEntry']:.3f} s across {proof('RingRetreat.csv',str(checks['ringRetreat']['approaches'])+' tests')}. In the {checks['ringRetreat']['finalHits']} final approaches, every rival reached safety before hitting the player. The latest first hit came {checks['ringRetreat']['latestFirstHit']:.3f} s after placement.",
        '### Unity UI review',
        f"The interface follows the project’s existing UI Toolkit setup. {link(GAME/'UI/Practice.uxml','Layout')} · {link(GAME/'UI/Practice.uss','styles')} · {link(GAME/'UI/PracticeHud.cs','controller')} · {link(GAME/'UI/Compass.cs','map and indicators')} · {link(GAME/'Tests/ArenaHudStates.cs','test fixture')}. The only package addition was the bundled UI Test Framework 6.7.0 for the fixture.",
        f"The {proof('UIStates.json','Play Mode UI test')} passed selection, both group sizes, interaction and layout checks, drag aiming, attack hold, map expansion, skip, pause, defeat and restart. The initial attempt exposed an incorrectly sized root. After fixing the hit bounds, the first visual pass introduced the star chart, larger type and pantheon selection cues. New images showed weak cooldown contrast and an unclear map. A second pass strengthened the controls and corrected the inverted map axis. Final captures aligned the map with camera-relative movement.",
        table(['Mock state','Dark','Light'],([state,picture('HUD/'+state+'-dark','Dark'),picture('HUD/'+state+'-light','Light')]
              for state in ('initial','choose','prepare','navigation','combat','defeat'))),
        f"Actual Game views show {picture('HUD/roster','all 16 choices')}, {picture('HUD/local','movement and XP controls')} and {picture('HUD/eclipse','the boundary')}. The final checks placed labels outside the controls and verified the cutaway above the player. Pointer tests cover touch-style input. A phone has yet to be tested.",
        'Unity 6000.7 references consulted for the interface',
        '[Panel Renderer component](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/panel-renderer-component.md) · [Panel Settings](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-panel-settings.md) · [Theme Style Sheet](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/uie-tss.md) · [USS properties reference](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/reference.md) · [USS custom properties](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/variables/custom-properties.md) · [Transitions](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uie-transitions.md)',
        '[Set background images](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds.md) · [Visual elements](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-element-ref.md) · [Work with text](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-work-with-text.md) · [Events](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events.md) · [Manipulators](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events/uie-manipulators.md)',
        '[Generate 2D visual content](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-generate-2d-visual-content.md) · [Radial progress](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-radial-progress-use-vector-api.md) · [USS selectors](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/selectors.md) · [Painter2D](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/painter2d.md) · [FillGradient](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/fillgradient.md)']

def rendering():
    old=data(PRACTICE/'BeforeFrames.json')
    current=data(PRACTICE/'EditorFrames.json')
    samples=measurements('Comparison')
    def paired(r,kind):
        low,high=int(r[kind+'Min']),int(r[kind+'Max'])
        return f'{low:,}' if low==high else f'{low:,}–{high:,}'
    comparisons=[]
    for before,after in zip(samples[:11],samples[11:]):
        assert before['view']==after['view']
        comparisons.append([before['view'],*(paired(row,k) for k in ['tris','draw'] for row in (before,after)),
                            before['srpBatches'],after['srpBatches'],paired(after,'pass')])
    assert len(comparisons)==11
    live=measurements('Populated')
    assert len(live)==600
    def interval(rows,k):
        a=[int(row[k]) for row in rows]
        return f'{min(a):,}' if min(a)==max(a) else f'{min(a):,}–{max(a):,}'
    loads=[]
    for key in ('Spawn',*AREAS[:4]):
        rows=[row for row in live if row['location']==key]
        assert len(rows)==120
        loads.append([picture('Populated/'+key+'28',key),picture('Populated/'+key+'78','Later'),
            interval(rows,'activeModels'),interval(rows,'triangles'),interval(rows,'draws'),
            f"{median(int(r['draws']) for r in rows):g}",interval(rows,'srpFlushes'),interval(rows,'dynamicBatches'),
            rows[-1]['starts'],rows[-1]['damageEvents']])
    return ['## Editor rendering',
        f"{proof('BeforeFrames.json','120 m baseline')} and {proof('EditorFrames.json','160 m map')} used {current['gpu']} and {current['api']} in the multithreaded Editor. Each used the Mobile profile at {current['width']} × {current['height']} and {current['configuredRenderScale']:.1f} render scale. One isometric camera, eight warmups and sixteen sampled frames per view. A separate [Frame Debugger capture](https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/srpbatcher/srpbatcher-profile) per view confirmed that the count of SRP batches agreed with the SRPBatcher.Flush counter in all 352 frames.",
        f"{proof('Comparison.csv','Paired measurements')} report triangles and draw calls from the render counters. SRP columns count batches. The debugger reported zero static, dynamic, instanced and hybrid batches in these views. SetPass is a separate counter. Both scenes use the same gameplay framing at corresponding locations. Whole-map framing and ring radii scale with the arena. The old scene had four static champion previews and {old['activeTriangles']:,} active triangles. The new scene starts with no actors and {current['activeTriangles']:,} active triangles.",
        table(['Camera','120 m tris','160 m tris','120 m draws','160 m draws','120 m SRP','160 m SRP','160 m SetPass'],comparisons),
        'Gameplay views ranged from 143–192 draws before and 119–172 afterward. The Inca event view rose from 146 to 167. Framing the entire scene increased the draw count from 590 to 879. The camera, region and visible actors all affect cost.',
        '### Populated camera views',
        f"The {link(TOOLS/'PopulationReview.cs','Play Mode probe')} recorded {proof('Populated.csv','600 additional samples')} in an isolated Standalone Editor. The PC quality tier used Mobile_RPAsset, a 1,920 × 1,080 offscreen camera and ten warmups before each 120-frame run. A fixed 1/60 s capture step advances the 30 Hz simulation. The capture step is synthetic. These counters measure rendering work. The offscreen camera excludes the overlay interface.",
        'The first run began at the normal spawn. In each stress run, a fresh Zeus and 11 AI started at level one, 4.35 m from one boss, then used normal AI and combat. The Actors column counts active Animators. Starts and damage count simulation events since entering the scene. SRP flushes and dynamic batches come from the Profiler Recorder. No device FPS was measured.',
        table(['Start','Frame 78','Actors','Triangles','Draws','Median draws','SRP flushes','Dynamic batches','Starts','Damage events'],loads),
        'The highest draw count was 276 near Amaru. The largest triangle count was 444,513 near the Oni. These are separate peaks in controlled encounters. Measure device performance with concurrent effects, health labels and the map before approving 30 or 60 FPS.']


def integration(review):
    clean=data(PRACTICE/'CleanImport.json')
    scope=data(PRACTICE/'Scope.json')
    trial=data(PRACTICE/'TrainingRegression.json')
    player=data(PRACTICE/'MacPlayer.json')
    assert player['playerSHA256']==data(PRACTICE/'ArenaBuild.json')['executableSHA256']
    checks=[s['check'] for s in trial['readings']]
    assert checks==['Title','Start','Movement','Pause','Held','Resume','Pickup','Delivery','Restart','Timeout','Retry']
    assert trial['bestUnchanged'] and trial['pausedFrames']>=18
    assert clean['exitCode']==clean['importErrors']==clean['artWarnings']==0
    assert all(hashlib.sha256((PRACTICE/f).read_bytes()).hexdigest()==h for f,h in clean['matchesWorkingEditor'].items())
    assert review['missingScripts']==0 and review['trainingEnabled'] and len(review['instances'])==16
    assert all(i['human'] and i['valid'] and len(i['played'])==10 and not i['rootMotion'] and
               i['releaseEvents']==(0 if i['god'] in MVP else 4) for i in review['instances'])
    builds=[]
    for stem in ('TrainingBuild','ArenaBuild'):
        d=data(PRACTICE/(stem+'.json'))
        assert d['errors']==0 and d['result']=='Succeeded' and 'arm64' in d['binary'] and d['unchangedSceneList']
        builds.append([proof(stem+'.json',Path(d['packedScenes'][0]).stem),d['revision'][:7],
            'Override' if stem=='ArenaBuild' else 'Default',d['result'],f"{d['seconds']:.2f}",
            f"{d['bytes']:,}",d['errors'],d['warnings']])
    return ['## Import and regression',
        f"A {proof('CleanImport.json','fresh batch import')} of {clean['revision'][:7]} started without a Library folder. Unity refreshed {clean['distinctAssetPaths']:,} asset paths in {clean['initialRefreshSeconds']:.3f} s, returned code 0 and reported zero import errors and zero art warnings. Sites, collision settings and open path measurements match the working Editor. The report preserves two existing PlayerAuthentication warnings, built-in shader notices and a licensing refresh notice. Local entitlements resolved.",
        f"The {proof('ImportReview.json','batch check')} opened both scenes with no missing scripts. It verified {review['modules']} shared kit modules, {review['materials']} materials, {review['shaders']} custom shaders, {review['portraits']} portraits, {review['icons']} icons and {review['effects']} effects with {review['emitters']} Particle Systems. Each prefab loaded at a spawn in a temporary scene, with a valid Humanoid avatar, root motion disabled and ten played clips.",
        ' · '.join(link(ROOT/i['render'],i['god']) for i in review['instances']),
        f"The {proof('TrainingRegression.json','Sun Trial Play Mode run')} covered {len(checks)} observations and paused for {trial['pausedFrames']} frames. Start, movement, pickup, delivery, restart, timeout and retry passed. The existing best time was unchanged.",
        table(['Mac arm64 player','Revision','Scene list','Result','Seconds','Bytes','Errors','Warnings'],builds),
        f"The first arena-only build identified {proof('OutcropAudit.json','four missing convex bake settings')}. The final build had {proof('MeshBakes.csv','107 pre-baked mesh colliders')} and packed 132 environment, 16 champion and nine creature FBXs plus 64 icons. The collision warning cleared. Only the four collision import flags and three Editor files changed in Unity after the frame and default build tests. Sun Trial remains the sole default scene.",
        f"In the {proof('MacPlayer.json','windowed Mac player')}, Zeus entered Olympus, gained 40 XP and cast Chain Lightning with eleven AI. Pachamama started with three AI, reached high ground and retained 40 XP on the skip to 5:00. The map, pause and restart controls responded. Restart restored full HP and zero XP. The process exited normally with code {player['exitCode']} and no logged exceptions or errors. Unity printed thread-finalization notices at shutdown. The existing [project-wide sign-in](../../client/Divine%20Eclipse/Assets/PlayerAuthentication/PlayerAuthentication.cs) ran on startup. Local combat has no network dependency.",
        f"The {proof('Scope.json','Git and metadata audit')} found no changes in {scope['protected']['champions']} protected champion files or {scope['protected']['abilities']} effects, icons and portraits relative to {scope['base'][:7]}. The check found {scope['uniqueGUIDs']:,} distinct asset GUIDs and no missing metadata. The original design, economy, training assets, default scene list, telemetry registry, server and programs are untouched.",
        '## Open issues and limits',
        '- Device FPS, thermal behavior, memory and real touch input remain unmeasured. The PC and Mobile Editor profiles serve different checks.',
        '- Each isolated Mac build reported two warnings about a missing Services project link and missing credentials for native symbol upload. The training test covers local behavior. Cloud delivery was outside this pass. The isolated populated probe also logged a Package Manager pipe error on shutdown after the complete samples and images were written.',
        '- Review [low preparation HP and XP pace](../11-open-items.md) with human players. Additional ability tuning and presentation shapes are provisional. The local practice clock ends at defeat or 15 minutes. No competitive acceptance test is claimed.',
        '- [Starting resources, Custodian selection and Neith’s class range](../11-open-items.md#art-integration-questions) retain their recorded status. Weapon length, hand grip and wrist motion remain for an art pass. Motion, collision and visibility checks cover sampled states.']


if __name__=='__main__':
    manifest()
    qa()

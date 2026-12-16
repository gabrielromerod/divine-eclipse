"""Refresh both English tables from the actual Blender and Editor observations."""
from catalog import *
from collections import Counter
from statistics import mean
VIS=UA/'Scripts/Visuals'
EVENTS=OUT/'Arena/Events'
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
    placed=data(evidence('Placements'))['placement']
    used=Counter(Path(row['asset']).stem for row in placed)
    assert len(used)==len(KIT)+7 and all(used[part['id']]>0 for part in KIT)
    parts=['# Art asset manifest',
        '[Champions](#champions) · [Clips](#animation-inventory) · [Ability previews](#ability-previews-and-icons) · [Arena](#arena) · [Objectives and spawns](#map-checklist) · [Lighting](#baked-lighting) · [Displays](#scene-displays) · [All positions](#all-scene-placements)',
        'The [glossary](../glossary.md) supplies ability names. The asset IDs Poseidon and Athena correspond to Poseidón and Atenea. Links resolve to the exact source or Unity path. Each Unity asset travels with its .meta file. See [production log](PROGRESS.md), [pipeline](pipeline.md) and [measurements](qa-report.md).',
        '## Champions',f"The [MVP](../09-mvp-scope.md) still has four champions. The [art extension](../decisions/2026-12-16-full-roster-art.md) adds twelve sets with {link(EDITOR/'Roster.json','release frames')} and a {link(VIS/'ChampionReleaseVisual.cs','receiver')} for the four existing effects per god. {link(OUT/'Roster/All.png','Lineup')} · {link(OUT/'Roster/UnityArena.png','Arena comparison')} · {link(OUT/'Roster/Portraits.png','Portraits')}.",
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
    parts+=['## Arena',
        f"Editable {link(SRC/'Arena.blend')} · {link(UA/'Scenes/Arena_MVP.unity')} · {link(EDITOR/'ArenaKit.json','Import map')} · {link(evidence('Arena'),'Scene measurements')}. Triangles describe one module. Repeat placements share the same source. Paving and color atlases are 1,024 px. The linear finish mask is 128 px. Its red and alpha channels set metallic response and smoothness. Wind and warning masks are 512 px. The sky is 2,048 × 1,024 px.",
        table(['Realm','Texture','Material','Status'],([r,links(sorted((ARENA/'Textures').glob(f'DE_{r}_*.png'))),
               links(sorted((ARENA/'Materials').glob(f'DE_{r}_*.mat'))),'Imported'] for r in PALS)),
        table(['Kit part','Role','Count','Triangles','Materials','Model','Prefab','Status'],([p['id'],p['role'],used[p['id']],p['triangles'],p['materials'],
            link(ARENA/'Models'/(p['id']+'.fbx')),link(ARENA/'Prefabs'/(p['id']+'.prefab')),'Built'] for p in KIT))]
    parts+=['### Regional dressing',
         'Grove is an olive in Olympus, a cherry tree in the east, a palm in the west and ichu on a rock bank in the south. Greek laurel, Japanese pines, bamboo and torii, Inca terraces and stone walls, Egyptian obelisks and dunes flank open approaches. Terrain, ruins, rocks and low edging use the regional palettes.',
         table(['Region','Overhead','Isometric','Altar','Sanctuary','Dressing'],([r]+[link(OUT/'Arena'/(r+shot+'.png'),shot) for shot in ['TopDown','Isometric','Altar','Sanctuary','Garden']] for r in list(PALS)[:4])),
         f"Central sanctuary · {link(OUT/'Arena/EclipseTopDown.png','Overhead')} · {link(OUT/'Arena/EclipseIsometric.png','Isometric')}"]
    nav=data(evidence('NavMeshOpen'))
    checklist=[]
    for p in nav['points']:
        if p['kind'] in ('Grove','Terrain','Spire','Seat','Verge','Bamboo','StoneWall','Pine','Laurel','Ruin','Obelisk'):continue
        purpose={'Gold10G':'Unsecured 10 G','DroppedGold':'Unsecured replacement, inactive','Explorer':'Discovery and Explorer',
          'Guardian':'Custodian objective','StartingCache':'One neutral design, contents undefined','LostRelic':'Carry to a sanctuary',
          'Altar':'Altar of Faith · 120 s','Relic':'The Final Eclipse · 20 s',
          'Sanctuary':'Eclipse Sanctuary' if p['realm']=='Eclipse' else 'Secure loot and Lost Relic',
          'Gate':'Access','Landslide':'Inactive, carving box','Terrace':'Elevated path','Ramp':'Walkable incline',
          'Terrace end':'Navigation sample'}.get(p['kind'],'Spawn' if p['kind'].startswith('Spawn') else 'Event landmark')
        x,y,z=(p['position'][i] for i in 'xyz')
        fmt=lambda f:f'{f:.3f}' if abs(f)>=.0005 else '0'
        checklist.append([p['key'],fmt(x),fmt(y),fmt(z),purpose,'Path complete' if p['objective'] else 'Placed'])
    parts+=['### Map checklist',
       f"Unity world coordinates in meters, with +Z north and +X east. {link(evidence('NavMeshOpen'),'Measured pivots and routes')} · {link(evidence('NavMeshClosed'),'Both landslides active')}. The [contract and loot amounts](../07-economy.md) identify the art. No component applies a reward or times a capture. Four placements share one neutral [starting cache](../11-open-items.md#art-integration-questions). Each of the eight Gold pickups represents 10 G. The inactive dropped variant is outside that count. The Guardian marks the Custodian objective.",
       table(['Element','X','Y','Z','Use','Check'],checklist),
       '### Contract, discovery and loot views',
       ' · '.join(link(p,p.stem) for p in sorted((OUT/'Arena/Objects').glob('*.png'))),
       f"Humanoid {link(ARENA/'Navigation/DE_Eclipse_Walkable.asset','baked navigation data')} · {link(EDITOR/'ArenaNavigation.cs','bake and path checks')}"]
    parts+=installation(placed)
    text='\n'.join(parts).replace('%20',' ')
    for directory in (UNITY,LIGHT,VIS,SRC):
        for p in directory.rglob('*'):
            if p.is_file() and p.suffix!='.meta':
                assert rel(p)+')' in text,'Missing from manifest: '+rel(p)
    record(REPORT/'asset-manifest.md',parts)
def qa():
    proofs=[];clips=[];frames=0;triggers=[];gaps=[];drift=[]
    imported=data(evidence('ImportReview'))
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
           '[Champions](#character-budgets) · [Motion](#motion-review) · [Releases](#extended-roster) · [Arena](#arena) · [Lighting](#lighting) · [Event previews](#event-previews) · [Rendering](#editor-rendering) · [Particles](#effect-budgets) · [Regression](#import-and-regression) · [Limits](#open-issues-and-limits)',
           'Recorded December 16, 2026 on Apple Silicon with Blender 5.2.2 LTS, Unity 6000.7.0f1 and URP 17.7.0. Arena captures and frame measurements used the Mobile quality tier. [Pipeline](pipeline.md) · [asset paths](asset-manifest.md) · [production log](PROGRESS.md).',
           f"All {len(imported['instances'])} Humanoid prefabs loaded in Arena_MVP. The {link(evidence('ImportReview'),'batch review')} played {imported['clips']} states and verified {imported['releases']} releases on the twelve additions. {link(OUT/'Roster/UnityArena.png','Unity lineup')} · {link(OUT/'Arena/Isometric.png','Arena overview')} · {link(EVENTS/'Weather.png','Four events')}. Device frame rates remain unmeasured.",
           '## Character budgets',
           '![The sixteen champions at their spawn points in Arena_MVP](../../art/renders/Roster/UnityArena.png)',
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
    lines+=[f"Neith’s {link(out('Neith')/'Unity/BasicAttackDraw.png','draw')} and {link(out('Neith')/'Unity/BasicAttackReleased.png','release')} use an animated bowstring. The {link(out('Poseidon')/'Motion/BasicAttack.png','Poseidon thrust')} and {link(out('Susanoo')/'Motion/BasicAttack.png','Susanoo sweep')} are contact attacks. The {link(evidence('Scope'),'protected file check')} covers original model sources, Unity assets, effects, icon sets and review images."]
    a=data(evidence('Arena'))
    lines+=['## Arena',
         '![Four regional approaches and the central sanctuary beneath the eclipse](../../art/renders/Arena/Isometric.png)',
         f"{link(evidence('Arena'),'Unity measurement')} · {a['width']:.3f} × {a['depth']:.3f} m · {len(KIT)} kit parts · {a['pieces']} instances · {a['triangles']:,} environment triangles. The scene contains {a['altars']} regional altars, {a['regionalSanctuaries']} regional sanctuaries, {a['centralSanctuaries']} central sanctuary, {a['relics']} central relic and {a['accesses']} gates. Four MVP prefabs instantiated.",
         ' · '.join(link(OUT/'Arena'/(k+'.png'),k) for k in ('TopDown','Isometric','Gameplay','Greek','Japanese','Inca','Egyptian')),
         'See [all overhead, oblique and close views](asset-manifest.md#regional-dressing) and the [map checklist and positions](asset-manifest.md#map-checklist).',
         'A 0.5 m flood fill uses floor raycasts and a capsule to test structure approaches, access points and spawns from the center. This physics test is independent of pathfinding.',
         table(['Configuration','Reachable cells','Missing floor cells','Routes'],([link(OUT/'Arena'/img,k),f"{a[k]['reachable']:,}",a[k]['missingFloor'],len(a[k]['routes'])] for k,img in [('open','PathsOpen.png'),('landslides','PathsBlocked.png')]))]
    op,blocked=[data(evidence('NavMesh'+v)) for v in ('Open','Closed')]
    sightings=data(evidence('Sightlines'))['items']
    assert op['targets']==blocked['targets'] and not op['carved'] and blocked['carved']
    assert all(p['status']=='PathComplete' for t in (op,blocked) for p in t['paths'])
    assert len(op['paths'])==len(blocked['paths'])==4*(op['targets']-1)
    by_key=lambda t:{(r['spawn'],r['target']):r['length'] for r in t['paths']}
    lengths=by_key(op)
    detours=[l-lengths[k] for k,l in by_key(blocked).items() if l>lengths[k]+.1]
    assert len(detours)>=8 and len(sightings)==19
    lines+=['### Navigation and sightlines',
        f"Unity AI Navigation 2.0.17. DE_Eclipse_Arena uses the Humanoid profile with {op['radius']} m radius, {op['height']:g} m height and {op['climb']} m climb. Its NavMeshSurface collects child colliders at {op['voxel']} m per voxel in tiles of {op['tileSize']} voxels. Two stationary box obstacles carve the terraces. No movement agents or links are needed for the art pass.",
        f"Each of four spawns reached the other three and every designated objective and route sample. Tested {len(op['paths'])} paths per state in Play Mode. The nearest walkable point must be within 0.24 m horizontally. {link(evidence('NavMeshOpen'),'Open')} had {op['triangles']:,} navigation triangles. {link(evidence('NavMeshClosed'),'Blocked')} had {blocked['triangles']:,}. {len(detours)} routes lengthened by more than 0.1 m. The longest detour added {max(detours):.2f} m. Reopening restored both terrace centers.",
        f"{link(evidence('Sightlines'),'Visibility')} compares 256 px white silhouettes before and after restoring surrounding geometry as black occluders. View angle matches gameplay. Lowest retained area across {len(sightings)} active pickups, markers and relics was {min(p['fraction'] for p in sightings):.2%}. Moving a Gold pickup along its lane and reducing a tree restored the Japanese sightlines. This measures static geometry at rest."]
    lines+=arena_checks(op)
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

def installation(placed):
    lighting=ARENA/'Lighting'
    lights=data(evidence('Lighting'))
    rows=[[link(lighting/'DE_Eclipse_Dawn.lighting'),'Bake settings',f"{lights['texelsPerMeter']:g} texels/m"],
          [link(LIGHT/'LightingData.asset'),'Baked scene data',f"{lights['probeCount']} probes"]]
    for record in lights['samples']:
        rows.append([link(UA.parent/record['profile']),record['region']+' volume',
                     'Global' if record['region']=='Eclipse' else '4 m blend'])
    for m in lights['maps']:
        rows.append([link(UA.parent/m['asset']),m['format']+' lightmap',f"{m['width']} × {m['height']} px · {m['receivers']} receivers"])
    for p in sorted(LIGHT.glob('Reflection*.exr')):
        rows.append([link(p),'Baked reflection','128 px per face'])
    visuals=[p for p in placed if p['kind']=='Visual']
    parts=['### Baked lighting',
        f"One real-time directional light, nine baked points and one sky. {link(evidence('Lighting'),'Light samples')} · {link(OUT/'Arena/EclipseSky.png','Sky view')}.",
        table(['Asset','Use','Setting'],rows),'### Scene displays',
        f"Three meshes from {link(SRC/'Weather.blend')} are bound directly in Arena_MVP. {link(EDITOR/'ArenaDisplays.cs','Assembly')} · {link(EDITOR/'ArenaPreview.cs','Preview controls')} · {link(EDITOR/'PreviewReview.cs','Verification')} · {link(evidence('EventPreviews'),'Measurements')}.",
        table(['Mesh','Purpose','Triangles','Instances'],(
            [link(UA.parent/f),{'Footprint':'Ground marks, capture and boundary','Veil':'Moving atmospheric layers','Fork':'Lightning'}[Path(f).stem.split('_')[-1]],
             next(x['triangles'] for x in visuals if x['asset']==f),sum(x['asset']==f for x in visuals)] for f in sorted(set(v['asset'] for v in visuals)))),
        'URP shaders · '+links(sorted((ARENA/'Materials').glob('*.shader'))),
        table(['Component','Count','Role'],[
            [link(VIS/'EnvironmentalEventVisual.cs'),4,'Warn, show and clear a regional event. The Inca assembly toggles two carving obstacles.'],
            [link(VIS/'EclipseRingVisual.cs'),1,'Depth-aware safe boundary and exterior shade'],
            [link(VIS/'CaptureAreaVisual.cs'),5,'Four regional altars and the central relic. Fill and owner come from the caller.']]),
        '### All scene placements',
        f"{link(evidence('Placements'),'Full renderer inventory')} includes FBX, transform, active state, colliders, lightmap, material count, static batching flag and triangle count. The tables below give every renderer pivot in meters. Indices distinguish repeated names. The [map checklist](#map-checklist) also includes empty spawn transforms and route samples. The four original champions occupy the seats for scale. The scene contains no mobs."]
    groups={}
    for p in placed:
        root,sub,tail=p['hierarchy'].split('/',2)
        key=root if p['kind']=='Visual' else root+'/'+sub
        name=sub+'/'+tail if p['kind']=='Visual' else tail
        coords=['0' if abs(x)<.0005 else f'{x:.3f}' for x in (p['pivot'][axis] for axis in 'xyz')]
        groups.setdefault(key,[]).append(['`'+name+'`',*coords,'Shown' if p['active'] else 'Off'])
    assert len(groups)==6 and len(placed)==sum(map(len,groups.values()))
    for key,items in groups.items():
        parts+=['<details>\n<summary>'+key+' · '+str(len(items))+' renderers</summary>',
                table(['Path','X','Y','Z','At rest'],items),'</details>']
    return parts

def arena_checks(op):
    assert op==data(evidence('NavMeshReopened'))
    goals=[p for p in op['points'] if p['objective']]
    spawns=[p for p in goals if p['kind'].startswith('Spawn ')]
    for route in ('Open','Closed','Reopened'):
        report=data(evidence('NavMesh'+route))
        assert {(x['spawn'],x['target']) for x in report['paths'] if x['status']=='PathComplete'}=={
            (s['key'],d['key']) for s in spawns for d in goals if s!=d}
    distance=lambda v:(v['x']**2+v['z']**2)**.5
    radii=[distance(s['position']) for s in spawns]
    assert len(spawns)==4 and max(radii)-min(radii)<.001
    assert all(sum(p['kind']=='Gold10G' and p['realm']==region for p in goals)==2 for region in PALS if region!='Eclipse')
    visible=data(evidence('CaptureSightlines'))['items']
    assert len(visible)==5 and min(c['fraction'] for c in visible)>.98
    lights=data(evidence('Lighting'))
    assert len(lights['samples'])==5 and all(d['mean8BitDelta']>.15 for d in lights['samples'])
    assert lights['mapped']==sum(d['receivers'] for d in lights['maps'])
    parts=[f"The four spawns sit {radii[0]:.2f} m from center at 90° intervals. Each state contains exactly {len(goals)-1} complete paths from each spawn, including both Gold positions per region. The {link(evidence('NavMeshReopened'),'restored path report')} matches the original open report, including lengths and corner counts.",
        f"The least visible of the five {link(evidence('CaptureSightlines'),'capture indicators')} retained {min(x['fraction'] for x in visible):.2%} of its projected area after reducing and lowering the floating part of the relic. The relic pivot stayed fixed.",
        '### Lighting',
        f"The {link(evidence('Lighting'),'reloaded bake')} uses one real-time directional light, {lights['baked']} baked point lights, {lights['probeCount']} light probes and a {lights['probeResolution']} px reflection probe. {lights['mapped']} static surfaces map to {len(lights['maps'])} non-directional lightmaps. {lights['probeReceivers']} mesh renderers and the four champion skins use blended probes. See [lighting paths](asset-manifest.md#baked-lighting) and the {link(OUT/'Arena/EclipseSky.png','eclipse sky')}.",
        'Each reading samples upward incident RGB at 1.6 m above the center or regional altar. The last column measures mean absolute 8-bit RGB change with that volume toggled. The camera samples each grade at its ground focus.',
        table(['Profile','Temperature','Tint','Probe RGB','Mean change / 255'],(
            [link(UA.parent/s['profile'],s['region']),f"{s['temperature']:g}",f"{s['tint']:g}",
             ', '.join(f"{s['incident'][x]:.3f}" for x in 'rgb'),f"{s['mean8BitDelta']:.2f}"] for s in lights['samples']))]
    return parts+visual_tests()+rendering()

def visual_tests():
    evidence_file=evidence('EventPreviews')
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
    dim=preview['outsideMeanRGB8At25']
    assert all(a>b for a,b in zip(dim,dim[1:]))
    requested=[85,55,40,25,12,3]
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
        f"All four received a five-second warning. Lightning uses a one-second sample for art review. The other durations match [the event table](../05-map-and-eclipse.md#advanced-environmental-mechanics). The caller controls each transition. Only the two Inca obstacles were active during a collapse. {link(EVENTS/'Weather.png','Four-state comparison')} · {link(EVENTS/'Landmarks.png','Regional coverage')}.",
        'Motion change compares two samples while the effect plays. Stop change compares the final frame with the clear region. Both are mean absolute differences per RGB channel on a 0–255 scale.',
        table(['Region','Effect','Zones','Play input (s)','Telegraph','Active','Next','Coverage','Clear','Motion change','Stop change'],weather),
        '### Eclipse boundary',
        f"Each 1,536 px overhead image measures the brightest added radial band against the same view without the boundary. Interior change excludes the 0.85 m nearest the band. To isolate tint strength, a separate test held the radius at 25 m and measured mean RGB from 28 to 53 m for each tier. The exterior darkens at every step. {link(EVENTS/'Radii.png','Six radii')} · {link(EVENTS/'Edge.png','Edge views')}.",
        table(['Requested m','Tier','Peak m','Error m','m/px','Interior change','Exterior at 25 m','Overhead','Isometric'],circles),
        '### Capture areas',
        f"Each {link(EVENTS/'Dials.png','dial')} has nine walkable samples, one at its center and eight at 76% of its displayed radius. The visual radius follows the dais. The [relic](../07-economy.md#the-final-eclipse-and-pot-closure) represents a 20-second capture. The four [Altar of Faith](../07-economy.md#divine-contracts) displays accept the same normalized fill input. Only the caller determines eligibility, elapsed time and ownership. Resetting fill preserved the given owner. Restoring the neutral color then reproduced the initial frame.",
        table(['Region','Visual m','Walkable','Swatch','Empty','Half','Full','Reset change'],dials)]

def rendering():
    placements=data(evidence('Placements'))
    pre=data(evidence('BeforeAtlas'))
    cur=data(evidence('EditorFrames'))
    comp=data(evidence('MaterialComparison'))
    assert {k:v for k,v in pre.items() if k!='views'}=={k:v for k,v in cur.items() if k!='views'}
    assert len(pre['views'])==len(cur['views'])==11 and cur['samples']==16
    assert placements['activeTriangles']==sum(p['triangles'] for p in placements['placement'] if p['active'])
    assert placements['allTriangles']==sum(p['triangles'] for p in placements['placement'])
    rows=[];before=[];after=[]
    for a,b in zip(pre['views'],cur['views']):
        for key in ('name','orthoSize','focus'):assert a[key]==b[key]
        for view in (a,b):
            assert len(view['frames'])==cur['samples']
            assert all(sample['drawCalls'] and sample['srpFlushes'] and sample['triangles'] for sample in view['frames'])
        def peak(view,name):return max(frame[name] for frame in view['frames'])
        batches=' / '.join(str(peak(b,s+'Batches')) for s in ('static','dynamic','instanced'))
        rows.append([b['name'],peak(a,'drawCalls'),peak(b,'drawCalls'),f"{peak(b,'triangles'):,}",
            peak(b,'srpDraws'),peak(b,'srpFlushes'),batches,peak(a,'passes'),peak(b,'passes')])
        if b['name']!='Whole map':
            before.append(peak(a,'drawCalls'));after.append(peak(b,'drawCalls'))
    delta=[m['mean'] for m in comp['views']]
    parts=['## Editor rendering',
        f"At gameplay zoom, the ten sampled views took **{min(after)}–{max(after)} draw calls**. The whole-map review took {rows[-1][2]}. The {link(evidence('Placements'),'scene inventory')} has {placements['activeTriangles']:,} active mesh triangles at rest. That includes {placements['environment']:,} triangles for the environment, {placements['characters']:,} for four champions and {placements['indicators']} for five capture indicators. All enabled and disabled geometry totals {placements['allTriangles']:,} triangles. Submitted triangles below vary with culling and render passes.",
        f"Unity {cur['engine']} on {cur['gpu']} with {cur['api']}, {cur['pipeline']}, render scale {cur['configuredRenderScale']:.1f}, one {cur['width']} × {cur['height']} camera target and SRP Batcher enabled. The {link(EDITOR/'FrameReview.cs','Editor sampler')} skipped {cur['warmups']} warm-up frames and recorded {cur['samples']} frames per view. Each cell gives the peak for that counter. Event views include a boundary at 40 m. The final view at play scale includes a half-filled relic and the 3 m boundary.",
        f"Batch columns use the Render profiler category. SRP draws count calls handled by the SRP Batcher. Flushes count occurrences of the SRPBatcher.Flush marker. S / D / I gives static, dynamic and instanced batches separately. The editor reported zeros for those three counters. {placements['batchableInstances']} renderers carry the static batching flag. The Batches Count counter in this Editor belongs to UI Toolkit. It cannot measure scene batches.",
        table(['View','Draws before','Draws now','Triangles','SRP draws','Flushes','S / D / I','SetPass before','SetPass now'],rows),
        f"Combining the stone and inlay finish on 50 modules brought the {link(evidence('BeforeAtlas'),'original')} {min(before)}–{max(before)} gameplay draws down to the {link(evidence('EditorFrames'),'current counts')}. SetPass calls increased. Across {link(evidence('MaterialComparison'),str(len(delta))+' camera pairs')} the mean absolute RGB difference averaged {mean(delta):.2f}/255 per view and reached {max(delta):.2f}/255 in the most changed view. These samples do not establish mobile FPS."]
    return parts

def integration(review):
    clean=data(evidence('CleanImport'))
    scope=data(evidence('Scope'))
    trial=data(evidence('TrainingRegression'))
    classes=scope['protectedChampions']
    checks=[s['check'] for s in trial['readings']]
    assert checks==['Title','Start','Movement','Pause','Held','Resume','Pickup','Delivery','Restart','Timeout','Retry']
    assert trial['bestUnchanged'] and trial['pausedFrames']>=18
    assert clean['commit']==scope['importedRevision'] and clean['exitCode']==clean['importErrors']==clean['artWarnings']==0
    assert all(hashlib.sha256((CHECK/f).read_bytes()).hexdigest()==h for f,h in clean['identicalToEditorSHA256'].items())
    assert review['missingScripts']==0 and review['trainingEnabled'] and len(review['instances'])==16
    assert len(data(evidence('CollisionReview'))['fixedImporters'])==review['prebaked']==28
    assert all(i['human'] and i['valid'] and len(i['played'])==10 and not i['rootMotion'] and
               i['releaseEvents']==(0 if i['god'] in MVP else 4) for i in review['instances'])
    builds=[]
    for stem in ('MacBuild','ArenaBuild'):
        d=data(evidence(stem))
        assert d['totalErrors']==0 and d['result']=='Succeeded' and 'arm64' in d['binary']
        builds.append([link(evidence(stem),Path(d['packedScenes'][0]).stem),'Override' if d['sceneListOverride'] else 'Default',
            d['result'],f"{d['buildTimeMs']/1000:.2f}",f"{d['totalSizeBytes']:,}",d['totalErrors'],d['totalWarnings']])
    return ['## Import and regression',
        f"A {link(evidence('CleanImport'),'fresh batch import')} of {clean['commit'][:7]} started without a Library folder. Unity rebuilt the asset database in {clean['initialRefreshSeconds']:.3f} s, returned code 0 and reported zero asset import errors and zero art warnings. Its {link(evidence('ImportReview'),'integration report')} and open path report matched the working Editor byte for byte. The clean copy emitted two existing compiler warnings in PlayerAuthentication. The import record lists the licensing refresh and unsupported built-in shader notices.",
        f"The test opened both scenes with no missing scripts. It checked {review['modules']} modules, {review['materials']} materials, {review['shaders']} custom shaders, {review['portraits']} portraits, {review['icons']} icons and {review['effects']} effects with {review['emitters']} Particle Systems. It loaded and exercised each prefab in a temporary copy of the arena. The saved scene retains the four original models.",
        f"The {link(evidence('TrainingRegression'),'SunTrial Play Mode run')} covered {len(checks)} observations. The UI pause held movement and the clock for {trial['pausedFrames']} frames. Start, movement, pickup, delivery, restart, timeout and retry passed. The existing best time was unchanged.",
        table(['Mac arm64 player','Scene list','Result','Seconds','Bytes','Errors','Warnings'],builds),
        f"The first arena-only build flagged {link(evidence('CollisionReview'),'28 missing collision bake settings')}. The importer now pre-bakes those triangle meshes. The repeat build packed all 77 environment FBXs, five arena shaders, baked maps, navigation and display scripts with no collision warning. The default build still ships only SunTrial. Neither player was distributed.",
        f"The {link(evidence('Scope'),'Git and metadata audit')} compared {sum(c['files'] for c in classes.values()):,} protected champion files and {scope['preservedEffectsAndIcons']['files']} effect and icon files with the MVP art baseline. No protected files changed. The audit found {scope['uniqueAssetGuids']:,} unique Unity asset IDs and no missing metadata. The training scene, build list, gameplay, services code, server, programs and design tables remain unchanged. The sole dependency addition was AI Navigation 2.0.17.",
        '## Open issues and limits',
        '- Physical Android and iOS testing at 60 and 30 FPS is deferred by agreement. Profile concurrent casts, thermal behavior and memory on hardware before claiming those targets.',
        '- Both Mac builds reported a Unity Services project-link warning and a native symbol upload warning. Training Play Mode also reported inactive Engine Diagnostics in the batch process. The regression covers local behavior. It does not verify Cloud or telemetry delivery.',
        '- [Starting resources, Guardian selection and Neith’s class range](../11-open-items.md#art-integration-questions) retain their documented status. Presentation radii, inferred ability shapes and visual timing are configurable previews. Game code must supply transitions and progress.',
        '- Motion checks sampled rendered frames and selected surface pairs. They cannot guarantee every possible transition or camera angle. No unresolved art defect was observed in the tested states.']

if __name__=='__main__':
    manifest()
    qa()

"""Refresh both English tables from the actual Blender and Editor observations."""
from catalog import *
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
        'The [glossary](../glossary.md) supplies ability names. The asset IDs Poseidon and Athena correspond to Poseidón and Atenea. Links resolve to the exact source or Unity path. Each Unity asset travels with its .meta file. See [production log](PROGRESS.md), [pipeline](pipeline.md) and [measurements](qa-report.md).',
        '## Champions','Every row uses one shared Humanoid layout. The FBX contains the avatar and ten takes. The Animator uses in-place native clips. The triangle limit is 8,000–15,000 including attributes, with at most two materials and two 1,024 px atlases. Each portrait is a 512 px sprite.']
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
        f"Editable {link(SRC/'Arena.blend')} · {link(UA/'Scenes/Arena_MVP.unity')} · {link(EDITOR/'ArenaKit.json','Import map')} · {link(evidence('Arena'),'Scene measurements')}. Triangles describe one module. Repeat placements share the same source. Paving and surface atlases are 1,024 px.",
        table(['Realm','Texture','Material','Status'],([r,links(sorted((ARENA/'Textures').glob(f'DE_{r}_*.png'))),
               links(sorted((ARENA/'Materials').glob(f'DE_{r}_*.mat'))),'Imported'] for r in PALS)),
        table(['Kit part','Role','Triangles','Materials','Model','Prefab','Status'],([p['id'],p['role'],p['triangles'],p['materials'],
            link(ARENA/'Models'/(p['id']+'.fbx')),link(ARENA/'Prefabs'/(p['id']+'.prefab')),'Built'] for p in KIT))]
    parts+=['### Regional dressing',
         'Grove is an olive with exposed roots in Olympus, a cherry tree in the east, a palm in the west and ichu on a rock bank in the south. Terrain groups carry rocks or dunes. Each region has matching edging, ruins and sanctuary details. The Japanese gate and lintel use the torii silhouette.',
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
       f"Unity world coordinates in meters, with +Z north and +X east. {link(evidence('NavMeshOpen'),'Measured pivots and routes')} · {link(evidence('NavMeshClosed'),'Both landslides active')}. The [contract and loot amounts](../07-economy.md) identify the art. No component applies a reward or times a capture. Four placements share one [placeholder](../11-open-items.md).",
       table(['Element','X','Y','Z','Use','Check'],checklist),
       '### Contract, discovery and loot views',
       ' · '.join(link(p,p.stem) for p in sorted((OUT/'Arena/Objects').glob('*.png'))),
       f"Humanoid {link(ARENA/'Navigation/DE_Eclipse_Walkable.asset','baked navigation data')} · {link(EDITOR/'ArenaNavigation.cs','bake and path checks')}"]
    record(REPORT/'asset-manifest.md',parts)
def qa():
    proofs=[];clips=[];frames=0;triggers=[]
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
            events=data(evidence(g,'-releases'))['items']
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
            frames+=c['frames']
            clips.append([g,link(p.with_suffix('.png'),n),c['frames'],f"{c['seconds']:.3f}",f"{c['loopGapMM']:.4f}" if c['looping'] else '—',
                         f"{c['contactDriftMM']:.4f}" if n=='Run' else '—',ins[n]['deepest'][2],link(out(g)/'Unity'/(n+'.png'),'Played')])
    lines=['# Art QA report','Recorded on Apple Silicon with Blender 5.2.2 LTS, Unity 6000.7.0f1 and URP 17.7.0. The Editor used the Mobile quality tier. [Pipeline](pipeline.md) · [asset paths](asset-manifest.md) · [production log](PROGRESS.md).',
           '## Character budgets',
           'Unity and Blender triangle counts agree. Each character has a valid Humanoid avatar and two URP Lit materials sharing one square atlas. Vertex influence count is at most two. Height includes regalia in the imported idle pose.',
           table(['God','Triangles','Materials','Atlas px','Height m','Avatar and controller','Turntable','Camera','Inspection'],proofs),
           '## Motion review',
           f'{frames:,} frames at 30 Hz, including endpoints. Reviewed consecutive contact sheets for jumps, contact shifts, collisions and loop seams. Unity played every state through its controller with root motion off. Loop gap is the maximum mapped joint displacement across the seam. Stance drift compares foot positions over the two contact intervals, with class travel added. The failure threshold is 1 mm.',
           f"{link(ART/'blender/scripts/audit.py','Mesh inspection')} checks selected free limb, torso, prop and cloth pairs each frame. Intentional joins and grips are excluded. Floor is the lowest sampled vertex relative to ground. Values within 0.01 mm of zero reflect numeric precision. This sampled test cannot exclude contact between frames.",
           'Early checks caught sliding contacts and intersections near a forearm and lower cloth. Corrected stance travel, held attributes and cloth clearances before the recorded passes. Recovered missing floor orientation on static FBX import and corrected horizontal billboard scaling against the grid.',
           table(['God','Sequence','Frames','Seconds','Loop mm','Stance mm','Floor mm','Unity'],clips)]
    lines+=['### Extended roster',
           f"Poseidon and Zeus share one camera and light rig in the {link(OUT/'Roster/Calibration.png','calibration render')}. The new prefabs add explicit grip curves and four AnimationEvents. The original four remain at the [MVP baseline](../decisions/2026-12-16-full-roster-art.md).",
           'Frames start at zero. The Editor advances each Animator controller across the key in half-frame bounds, checks the effect reference and verifies exactly one callback with active emitters. A second mesh audit uses actual Unity BakeMesh samples at 30 Hz. Floor is the lowest observed height and turn is the largest per-frame rotation of the held attribute. The mesh audit uses a 1 mm ground tolerance.',
           table(['God','Run m/s','Basic s','Basic','H1','H2','Ult','Fired','Unity pairs','Floor mm','Turn °'],triggers)]
    lines+=[f"Common-scale {link(OUT/'Roster/All.png','lineup of sixteen')} and {link(OUT/'Roster/ByPantheon.png','four rows')} use one Blender camera and light rig. The rows show Mage, Tank, Assassin and Support from left to right. Wider staves have space at the edges. Expanding the roster did not change the four original prefabs."]
    a=data(evidence('Arena'))
    lines+=['## Arena',
         f"{link(evidence('Arena'),'Unity measurement')} · {a['width']:.3f} × {a['depth']:.3f} m · {len(KIT)} kit parts · {a['pieces']} instances · {a['triangles']:,} environment triangles. The scene contains {a['altars']} regional altars, {a['regionalSanctuaries']} regional sanctuaries, {a['centralSanctuaries']} central sanctuary, {a['relics']} central relic and {a['accesses']} gates. Four MVP prefabs instantiated.",
         ' · '.join(link(OUT/'Arena'/(k+'.png'),k) for k in ('TopDown','Isometric','Gameplay','Greek','Japanese','Inca','Egyptian')),
         'See [all overhead, oblique and close views](asset-manifest.md#regional-dressing) and the [map checklist and positions](asset-manifest.md#map-checklist).',
         'A 0.5 m flood fill uses floor raycasts and a capsule to test structure approaches, access points and spawns from the center. This physics test is independent of pathfinding.',
         table(['Configuration','Reachable cells','Missing floor cells','Routes'],([link(OUT/'Arena'/img,k),a[k]['reachable'],a[k]['missingFloor'],len(a[k]['routes'])] for k,img in [('open','PathsOpen.png'),('landslides','PathsBlocked.png')]))]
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
        '## Import and regression','The incremental batch Editor checks above cover the generated assets. The clean import and macOS build are scheduled after the roster and arena extensions.',
        '## Open issues and limits','No unresolved baseline art defects were identified in the sampled tests. Physical Android and iOS performance testing at 60 and 30 FPS is deferred by agreement. Individual targeting shapes and visual durations remain configurable pending gameplay decisions.']
    record(REPORT/'qa-report.md',lines)
if __name__=='__main__':
    manifest()
    qa()

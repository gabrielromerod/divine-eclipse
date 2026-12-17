"""Refresh both English tables from the actual Blender and Editor observations."""
from catalog import *
from collections import Counter
import csv
VIS=UA/'Scripts/Visuals'
PRACTICE=CHECK/'Practice'
SCREEN=OUT/'Practice'
EVENTS=SCREEN/'Events'
GAME=UA/'Scripts/Arena'
TOOLS=UA.parent/'ArenaTools'
PROOF=CHECK/'Presentation'
SHOT=OUT/'Presentation'
SCRIPTS=ART/'blender/scripts'
SETTINGS=UA/'Settings'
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
        '## Champions',f"The competitive [MVP](../09-mvp-scope.md) has four champions. All 16 are selectable in [local practice](../06-match-flow.md#playing-in-unity). The [art extension](../decisions/2026-12-16-full-roster-art.md) adds twelve sets with {link(EDITOR/'Roster.json','release frames')} and a {link(VIS/'ChampionReleaseVisual.cs','receiver')} for the four existing effects per god. {link(OUT/'Roster/All.png','Lineup')} · {link(SHOT/'Profiles.png','Face profiles')} · {link(OUT/'Roster/Portraits.png','Portraits')}.",
        'Every row uses one shared Humanoid layout. The [presentation revision](../decisions/2026-12-16-presentation-polish.md) covers all 16 sets. The FBX contains the avatar and ten takes. The Animator uses in-place native clips. The triangle limit is 8,000–15,000 including attributes, with at most two materials and two 1,024 px atlases. Each portrait is a 512 px sprite.']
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
    parts+=['## Presentation assets',
        f"The {link(PROOF/'Presets.csv','verified platform assignments')} share {link(UA.parent/'ProjectSettings/QualitySettings.asset','quality settings')} across scenes. {link(PROOF/'Scope.json','Asset changes')} · [motion, lighting and budget checks](qa-report.md#presentation-checklist).",
        table(['Profile','URP asset','Renderer','Platform'],([name,link(SETTINGS/(name+'_RPAsset.asset')),link(SETTINGS/(renderer+'_Renderer.asset')),target]
            for name,renderer,target in [('Mobile','Mobile','Android and iOS'),('Web','Mobile','WebGL'),('Desktop','PC','Standalone')])),
        f"Runtime contact lines, strike ribbons, springs and storm effects are generated by the [display scripts](#practice-scripts-and-interface). {link(PROOF/'Thunder.wav','Thunder sample')} · {link(PROOF/'Releases.csv','Socket and effect checks')} · {link(PROOF/'AmbientLayout.csv','Ambient placement checks')}.",
        '### Generator and review tools',
        table(['Stage','Sources'],[[title,links(sorted(d.glob(ext)))] for title,d,ext in [
            ('Blender and evidence',SCRIPTS,'*.py'),('Editor',EDITOR,'*.cs'),('Binding data',EDITOR,'*.json'),('Editor measurement',EDITOR,'*.shader')]])]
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
           'Recorded December 16, 2026 on Apple Silicon with Blender 5.2.2 LTS, Unity 6000.7.0f1 and URP 17.7.0. The profile comparison covers Mobile, Web and Desktop in the Mac Editor. [Presentation checklist](#presentation-checklist) · [Andean ridge](#andean-ridge) · [Contacts and shadows](#contacts-and-shadows) · [Storm](#olympus-storm). [Pipeline](pipeline.md) · [asset paths](asset-manifest.md) · [production log](PROGRESS.md).',
           f"All {len(imported['instances'])} Humanoid prefabs loaded in Arena_MVP. The {link(PRACTICE/'ImportReview.json','batch review')} played {imported['clips']} states and verified {imported['releases']} releases on the twelve additions. {link(SCREEN/'InArena','All imported actors')} · {picture('Map/Isometric','Arena overview')} · {link(SHOT/'Storm/PlayHUD.png','In play')}. Device frame rates remain unmeasured.",
           '## Character budgets',
           '![Sixteen revised portraits with the same framing and lighting](../../art/renders/Roster/Portraits.png)',
           'Unity and Blender triangle counts agree. Each character has a valid Humanoid avatar and two URP Lit materials sharing one square atlas. Vertex influence count is at most two. Height includes regalia in the imported idle pose.',
           table(['God','Triangles','Materials','Atlas px','Height m','Avatar and controller','Turntable','Camera','Inspection'],proofs),
           '## Motion review',
           f'{frames:,} frames at 30 Hz, including endpoints. Reviewed consecutive contact sheets for jumps, contact shifts, collisions and loop seams. Unity played every state through its controller with root motion off. Loop gap is the maximum mapped joint displacement across the seam. Stance drift compares foot positions over the two contact intervals, with class travel added. The failure threshold is 1 mm. The largest loop gap was {max(gaps):.5f} mm. The largest contact drift was {max(drift):.5f} mm.',
           f"{link(ART/'blender/scripts/audit.py','Mesh inspection')} checks selected free limb, torso, prop and cloth pairs each frame. The check includes hands and prop contacts. Intended surface joins and the attachment anchors are excluded. Floor is the lowest sampled vertex relative to ground. Values within 0.01 mm of zero reflect numeric precision. This sampled test cannot exclude contact between frames.",
           f"The {link(evidence('SequenceReview'),'frame audit')} decoded each 208 px PNG and compared it pixel for pixel with the corresponding contact sheet cell. All cells matched. Foreground pixels differing from the empty studio by over 8 levels on any RGB channel stayed at least {min(s['minMarginPx'] for s in sampled)} px from the image edge. The {len(loops)} rendered loops had identical endpoint pixels. The largest adjacent-frame mean RGB change was {peak['peakChange']:.2f}/255 during {link(out(peak['champion'])/'Motion'/(peak['clip']+'.png'),peak['champion']+'’s basic attack')}.",
           'Early checks caught sliding contacts and intersections near a forearm and lower cloth. Corrected stance travel, held attributes and cloth clearances before the recorded passes. Recovered missing floor orientation on static FBX import and corrected horizontal billboard scaling against the grid.',
           '<details>\n<summary>All 160 motion sequences and individual playback checks</summary>',
           table(['God','Sequence','Frames','Seconds','Loop mm','Stance mm','Floor mm','Unity'],clips),'</details>']
    lines+=['### Extended roster',
           f"The [approved pass](../decisions/2026-12-16-presentation-polish.md) revises all 16. The twelve extension prefabs expose four AnimationEvents for independent preview. Practice suppresses preview events and calls the visual release from the simulation for all 16.",
           'Frames start at zero. In Play Mode the Editor advances each Animator controller across the key in half-frame bounds, checks the effect reference and verifies exactly one callback with active emitters. A second mesh audit uses actual Unity BakeMesh samples at 30 Hz. Floor is the lowest observed height and turn is the largest per-frame rotation of the held attribute. The mesh audit uses a 1 mm ground tolerance.',
           table(['God','Run m/s','Basic s','Basic','H1','H2','Ult','Fired','Unity pairs','Floor mm','Turn °'],triggers)]
    lines+=['The following sheets group three consecutive Blender frames for Basic, H1, H2 and Ultimate in that order. The rule under the middle pose indicates the Unity release frame. Each sheet uses the timing report for the three champions listed from top to bottom.',
            table(['Review','Champion order'],([link(OUT/'Roster'/(realm+'Releases.png'),realm),
                ', '.join(g for g in ROSTER if g not in MVP and CHAMPS[g]==realm)] for realm in list(PALS)[:4]))]
    lines+=[f"Common-scale {link(OUT/'Roster/All.png','lineup of sixteen')} and {link(OUT/'Roster/ByPantheon.png','four rows')} use one Blender camera and light rig. The rows show Mage, Tank, Assassin and Support from left to right. The {link(OUT/'Roster/Portraits.png','portrait sheet')} compares the 512 px portraits at half size."]
    lines+=[f"Neith’s {link(out('Neith')/'Unity/BasicAttackDraw.png','draw')} and {link(out('Neith')/'Unity/BasicAttackReleased.png','release')} use an animated bowstring. The {link(out('Poseidon')/'Motion/BasicAttack.png','Poseidon thrust')} and {link(out('Susanoo')/'Motion/BasicAttack.png','Susanoo sweep')} are contact attacks. The {link(PROOF/'Scope.json','protected file check')} records display changes and verifies the non-art boundaries."]
    lines+=presentation_tests()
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

def samples(name):
    with (PROOF/(name+'.csv')).open() as f:
        return list(csv.DictReader(f))

def presentation_tests():
    summary=data(PROOF/'Contacts.json')
    scope=data(PROOF/'Scope.json')
    keys=samples('AnimationKeys')
    full=sum(int(r['denseReferenceKeys']) for r in keys)
    stored=sum(int(r['storedKeys']) for r in keys)
    assert len(keys)==160 and 0<stored<full and len(summary)==25 and not scope['changedProtected']
    crest=[
        ('Zeus','Swept white brows, high cheekbones, branching crown','Vertical bolt, overhead call and downward stroke'),
        ('Poseidon','Deep blue beard and wave crest','Trident thrust and trailing water'),
        ('Ares','Bronze cheek plates under a crested helm','Direct sword cut'),
        ('Athena','Winged helm and level, angled brows','Left shield drives one spectral spear'),
        ('Ra','Light falcon face and high solar disc','Solar power raised and brought down from above'),
        ('Horus','Dark hooked falcon profile and double crown','Long straight blade with a closed grip'),
        ('Neith','Tall red crown and framed eyes','Nock, draw, loose and string recovery'),
        ('Anubis','Long muzzle and upright jackal ears','Long grounded staff carried through the stride'),
        ('Raijin','Fierce face, tusks and white mane','Two sticks strike the back-mounted drum ring'),
        ('Susanoo','Square jaw and storm-swept knot','Storm blade and bright edge'),
        ('Tsukuyomi','Long narrow face and crescent cap','Open silver lunar focus'),
        ('Amaterasu','Dark framed face and solar headdress','Mirror turns toward the cast'),
        ('Inti','Golden face, solar disc and stepped rays','Gold regalia and solar emphasis'),
        ('Viracocha','High headpiece and weathered cheeks','Paired staffs and rain motifs'),
        ('Supay','Angular mineral mask and green inlays','Paired dark forms evoke Ukhu Pacha'),
        ('Pachamama','Rounded cheeks and sprouting crown','Seed, woven mantle and living green')]
    assert {g for g,_,_ in crest}==set(ROSTER)
    fixes=[]
    for g,identity,read in crest:
        clip=data(evidence(g,'-Unity'))['clips'][2]
        assert clip['name']=='BasicAttack' and clip['frames']==basic_frames(g)+1
        assert data(evidence(g))['speed']==speed(g)
        frames=sorted((SHOT/'Releases/Desktop').glob(g+'_*.png'))
        assert frames
        fixes.append([link(SCREEN/'InArena'/(g+'.png'),g),identity,read,
            link(out(g)/'Motion/Run.png',f"{speed(g):g} m/s"),
            link(out(g)/'Motion/BasicAttack.png',f"{clip['seconds']:.3f} s"),
            ' · '.join(link(p,p.stem.split('_')[-1]) for p in frames),
            link(evidence(g,'-skin'),'Clear')])
    shots=lambda folder:' · '.join(link(p,p.stem) for p in sorted((SHOT/folder).glob('*.png')))
    lines=[
        '## Presentation checklist',
        table(['Check','Result','Evidence'],[
            ['Andean region','Met in the reviewed kit and views','[Before and after](#andean-ridge) · [references](references.md)'],
            ['Connected terrain','Met with either pass state','[Reachability](#navigation-and-sightlines) · [sight tests](../../art/evidence/Presentation/HighGround.csv)'],
            ['Faces, handling and movement','Met at the sampled poses','[All sixteen](#champion-identities) · [clip tests](#motion-review)'],
            ['Cast shadows and contacts','Met at the measured precision','[Twenty-five actors](#contacts-and-shadows) · [bake](#lighting)'],
            ['Collision','Met for the tested solids and passages','[Capsule tests and approximation limits](#navigation-and-sightlines)'],
            ['Springs and magic','Met for the two simulation budgets','[Runs, attacks, cloth and releases](#secondary-motion-and-magic)'],
            ['Off-trail storm and scheduled strike','Met','[Live traces](#olympus-storm) · [pause and restart](../../art/evidence/Presentation/StormPlayback.txt)'],
            ['Regional life and retained layouts','Met','[Ambient movement](#ambient-motion) · [preserved positions](../../art/evidence/Presentation/Scope.json)'],
            ['Generated assets and shared skeleton','Met','[Sources](references.md) · [pipeline](pipeline.md) · [models and budgets](#character-budgets)'],
            ['Unchanged rules, tuning and protected code','Met','[Scope audit](../../art/evidence/Presentation/Scope.json) · [brief](../decisions/2026-12-16-presentation-polish.md)'],
            ['Editor budget','Met in the matched Mac views','[Preset counts and methods](#editor-rendering)'],
            ['Physical device and browser FPS','Not met · unmeasured','[Limits](#open-issues-and-limits)'],
            ['Import, practice and Mac builds','Met','[Regression](#import-and-regression)']]),
        '### Andean ridge',
        f"The south now climbs 7.2 m in three stages. The two paths meet at the crop terraces and rejoin the settlement above. The Inca sanctuary stands at 7.369 m. The peaks frame the playable ridge. Compare the matching cameras below. The [reference notes](references.md) record the architectural and textile cues used in the original meshes.",
        table(['Camera','Previous 160 m map','Current 160 m map'],([view,link(SHOT/'Before'/('Inca'+view+'.png'),'Before'),
            link(SHOT/'After'/('Inca'+view+'.png'),'After')] for view in ['Isometric','TopDown','Landmark','Village'])),
        '![Final ridge with the climb, stream and mountain edge](../../art/renders/Presentation/After/IncaIsometric.png)',
        table(['Visual check','Result','Inspect'],[
            ['Mountain edge, rolling soil, cropped andenes, ichu, stream, cloud forest','Present',picture('Map/IncaIsometric','Landscape')],
            ['Interlocking irregular ashlar, tapered portals, niches and openings','Present',link(SCRIPTS/'andes.py','Masonry construction')+' · '+picture('Map/IncaLandmark','Court')],
            ['Stone stairs, plazas, fitted roads and waystation','Present',picture('Map/IncaVillage','Qhapaq Ñan and tambo')+' · '+proof('Exits.csv','Stair ends')],
            ['Fieldstone homes, gabled ichu roofs and woven panels','Present',link(SHOT/'After/IncaVillage.png','Settlement')],
            ['Intihuatana-style carved stone and red, gold, green and earth textiles','Present',link(SHOT/'After/IncaLandmark.png','Upper plaza')],
            ['Feline Amaru, mineral and gold scales, no plumage','Present',picture('Guardians/Amaru_Idle','Boss')+' · '+picture('Guardians/Amaru_Special','Special')],
            ['Temple pyramids, feathered serpents, calendar stones, Maya or Aztec glyphs and wooden houses','Absent in the inspected south',link(EDITOR/'DE_Inca_Scenery.json','Placement catalog')+' · '+link(SHOT/'After','Final views')]]),
        f"Earlier modeling views show the construction sequence. {shots('Ridge')}. The final scene and placement counts are in the [manifest](asset-manifest.md#all-scene-placements).",
        f"{link(PROOF/'HighGround.csv','192 observations')} put each god in the human and AI slots on two approaches, both intermediate landings, the ridge and the sanctuary. Sight was 19 m below the 1.25 m threshold and 24 m above it. A target at 21 m became visible on high ground, one at 25 m stayed out of sight and a covered target stayed hidden at 1 m. Neither movement speed nor any of the four action ranges changed. {link(TOOLS/'RidgeReview.cs','Test method')}.",
        '### Champion identities',
        f"Compared the {link(SHOT/'Before/Portraits.png','prior portraits')}, {link(OUT/'Roster/Portraits.png','revised faces')}, {link(SHOT/'Profiles.png','profiles')} and the [four-angle renders](#character-budgets). Horus and Raijin established the scale and grip treatment. The {link(SCRIPTS/'fittings.py','hand shapes')} follow separate left and right sockets. The {link(SCRIPTS/'gestures.py','pose curves')} include wrist follow-through, shoulder counter-rotation and contact targets. The run and basic columns open complete frame sequences. Numbered frames show Unity effects on the release and selected surrounding poses.",
        table(['Arena instance','Identity','Attribute and action','Run','Basic','Release frames','Retargeted pairs'],fixes),
        ' · '.join(link(SHOT/(realm+'Motion.png'),realm+' motion') for realm in AREAS[:4]),
        f"The Unity importer uses keyframe reduction with rotation error 0.025 and position and scale errors 0.01. {link(PROOF/'AnimationKeys.csv','Native clip measurements')} found {stored:,} keys on the imported float curves. At 30 Hz the same bindings would require {full:,} keys if sampled on every frame, including endpoints. The clips retain {stored/full:.2%} of that reference. This comparison measures key density. It does not measure the size of the player or a change in RAM usage.",
    ]
    maxGap=max(r['maxRestGapMm'] for r in summary)
    maxStep=max(r.get('maxPlantedGapMm',0) for r in summary)
    maxTip=max(r.get('maxWalkingTipGapMm',0) for r in summary)
    assert max(maxGap,maxStep,maxTip)<.05
    travel=data(PROOF/'CreatureTravel.json')
    assert len(travel)==13 and all(r['samples']==510 and r['correctedIssues']==0 for r in travel)
    biggestLift=max(r['maxSupportMm'] for r in travel)
    motion=samples('Releases')
    drum=max(abs(float(r[k])) for k in ('rightDrumErrorMm','leftDrumErrorMm') for r in motion)
    assert len(motion)==128 and all(r['pass']=='True' for r in motion)
    lines+=['### Contacts and shadows',
        f"At rest all 25 actors measured **0.00 cm** to the nearest 0.01 cm. The largest absolute gap or penetration was {maxGap:.6f} mm. The acceptance tolerance is 0.05 mm. The {link(EDITOR/'SupportReview.cs','independent sampler')} baked the posed mesh on the CPU and raycast the low vertices of each support against the actual court, stair relief and slope at four idle phases. The {link(PROOF/'Rest.csv','744 readings')} include paws, talons, the Amaru coil and planted staff tips. The {link(VIS/'PoseFooting.cs','pose solver')} adjusts the visual skeleton after animation. The motor owns world travel. No agent or root motion translates the rig.",
        f"The {link(PROOF/'Stairs.csv','1,184 stair samples')} cover 37 positions per run and 37 basic poses per champion. The largest planted foot error was {maxStep:.5f} mm and the worst walking tip error was {maxTip:.5f} mm. Swing feet are allowed to rise. Inspect {link(SHOT/'Supports','Anubis’s 18-frame stride')}. The floor column in the clip tables records raw imported motion before the terrain correction.",
        f"The {link(TOOLS/'TravelReview.cs','creature test')} independently skinned the nine moving rigs at their configured speeds. Two cycles in each direction across the court, stairs and incline give {sum(r['samples'] for r in travel):,} poses across {len(travel)} rig and camp combinations. It measured the lowest visible vertex and the closest support against the surface. The tolerance was 0.5 mm. The largest absolute support error was {biggestLift:.6f} mm. {link(PROOF/'Travel.csv','Whole frames')} · {link(PROOF/'HalfSteps.csv','Interpolated frames')} · {link(PROOF/'CreatureTravel.json','By role')}.",
        f"The {link(PROOF/'Before/Travel.csv','first sweep')} found {sum(r['baselineIssues'] for r in travel)} frames with raised supports. Removing the terrain tilt from the stride calculation revealed {link(PROOF/'Before/TiltCorrection.csv','three shell contacts')} on descending stairs. Raising the scarab’s underside by 56 mm preserved its width, top and joints. Only running poses lose common lift. Boss leaps keep their authored height.",
        table(['Creature','Camp','Speed m/s','Poses','Lowest vertex mm','Max support error mm','Outside tolerance'],
              ([r['actor'],r['camp'],r['speed'],r['samples'],f"{r['minVertexMm']:.6f}",f"{r['maxSupportMm']:.6f}",r['correctedIssues']] for r in travel)),
        f"The {link(EDITOR/'PresentationReview.cs','shadow test')} renders idle and attack poses with the Mobile pipeline. Disabling the caster and then rendering only the shadow isolates the silhouette from the character. The changed-pixel count compares the two masks. {link(PROOF/'Shadows.csv','Raw differences')} · {link(PROOF/'Contacts.json','per-actor summary')} · {link(PROOF/'Supports.csv','support counts')}.",
        table(['Actor','Samples','Max rest mm','Planted mm','Tip mm','Attack frame','Changed px','Peak shadow'],(
            [r['actor'],r['restSamples'],f"{r['maxRestGapMm']:.6f}",f"{r['maxPlantedGapMm']:.5f}" if 'maxPlantedGapMm' in r else '—',
             f"{r['maxWalkingTipGapMm']:.5f}" if 'maxWalkingTipGapMm' in r else '—',r['attackFrame'],f"{r['changedShadowPixels']:,}",
             link(SHOT/'Shadows'/(r['actor']+'.png'),'Capture')] for r in summary)),
        f"At normal play zoom, {link(PROOF/'GameplayShadows.csv','six Desktop comparisons')} of Athena and Raijin on the court, road and meadow recorded 932–3,028 changed pixels. Restoring the caster restored each frame exactly. {link(SHOT/'Distance.png','Caster, control and difference crops')} · {link(SHOT/'Distance','full frames')} · {link(PROOF/'Before/GameplayShadows.csv','first pass')} · {link(PROOF/'Before/Medium.csv','filter comparison')}. The separate contact contour follows the planted support points.",
        '### Secondary motion and magic',
        f"The {link(PROOF/'Springs.csv','64 run and attack sequences')} measured 24 updates per second for four secondary joints on Mobile and Web, and 60 updates for eight joints on Desktop. Neith has one additional string joint on both. Cape, hair or headdress, strips and cords follow the body. Anchors and restored poses measured zero drift. Each of {link(PROOF/'Pennants.csv','twelve banners')} used two or three moving links, with the top fixed. Compare {link(SHOT/'Springs/Budget','lower-cost motion')} and {link(SHOT/'Springs/Desktop','full motion')}.",
        f"{link(PROOF/'Releases.csv','128 release trials')} tested four actions per champion in both simulation budgets. The maximum measured gap at the launch socket was {max(float(r['releaseOriginMm']) for r in motion):g} mm. No traces remained after reset. The additional {link(VIS/'ArenaStrokes.cs','ribbons and arcs')} use a shared procedural mesh with up to {max(int(r['strokeTriangles']) for r in motion)} triangles observed in one test and no new particle emitters. {link(SHOT/'Releases/Budget','Budget captures')} · {link(SHOT/'Releases/Desktop','Desktop captures')}.",
        f"At frame 12 Athena’s {link(SHOT/'Releases/Desktop/Athena_12.png','shield bash')} launches one spectral spear on the existing confirmed release. Neith’s bow keeps a visible string through nocking, draw, release and recovery. Raijin’s stick-to-drum errors stayed within {drum:.4f} mm across the eight paired checks. Inspect {link(SHOT/'Releases/Desktop/Raijin_16.png','the drum arc')}, {link(SHOT/'Releases/Desktop/Zeus_12.png','Zeus’s bolt')} and {link(SHOT/'Releases/Desktop/Poseidon_16.png','the water trail')}. The [particle table](#effect-budgets) measures the stand-alone prefabs separately.",
        '### Olympus storm',
        f"The four off-trail zones use cloud edges, moving wind and scorched rocks. No warning is painted onto the trail. {link(SHOT/'Storm/Boundary.png','Approach')} · {link(SHOT/'Storm/PlayFlash.png','flash')} · {link(SHOT/'Storm/PlayContact.png','strike')} · {link(SHOT/'Storm/PlaySparks.png','sparks')} · {link(SHOT/'Storm/PlayTrail.png','back on the road')} · {link(PROOF/'Thunder.wav','generated thunder')}.",
        '![An exposed champion struck by lightning in Play Mode](../../art/renders/Presentation/Storm/PlayHUD.png)',
        f"The {link(PROOF/'Storm.csv','67 recorded observations')} and {link(PROOF/'Storm.txt','damage measurements')} show 20.9985 HP lost from 1,050 HP in one second off the trail at (12.86, 33.09), within 0.0002 percentage points of 2%. On the trail in the charged area the loss was zero. The preparation limit held at 1 HP. The [five-second warning](../../art/evidence/Practice/Rules.txt) and separate 8% strike at 90 s remain independent. All {link(PROOF/'StormPlayback.txt','nine playback checks')} passed, including pause, thunder, return to the road and reset. {link(VIS/'OlympusStorm.cs','Visual driver')} · {link(SHOT/'Storm/Scheduled.png','regional strike')}.",
        f"The {link(PROOF/'Scope.json','layout comparison')} against {scope['base'][:8]} preserved {scope['otherRegions']['sites']} sites, {scope['otherRegions']['roads']} road segments and {sum(v['unchanged'] for v in scope['otherRegions']['dressing'].values())} existing decorative placements outside the south. The {link(PROOF/'AmbientLayout.csv','life pass')} added one nonblocking group per sector. See [ambient motion](#ambient-motion) for animation and coverage."
    ]
    return lines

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
    assert len(set(shapes))==137 and len(modules)==185
    sites=measurements('Sites')
    spawns=[r for r in sites if r['role']=='Spawn']
    assert len(spawns)==12 and all(abs((float(r['x'])**2+float(r['z'])**2)**.5-12.4)<.001 for r in spawns)
    parts=['## Arena',
        f"The {link(UA/'Scenes/Arena_MVP.unity','160 × 160 m practice scene')} uses {link(ROUTES,'one trail graph')}, {link(SRC/'DE_Eclipse_Landscape.blend','five terrain meshes')} and a {link(ARENA/'Navigation/DE_Eclipse_Walkable.asset','baked Humanoid surface')}. The {link(ARENA/'DE_PracticeCatalog.asset','runtime catalog')} binds prefabs, icons and display assets. {link(ARENA/'DE_Practice.asset','Practice settings')} supply the numerical rules.",
        f"Original {link(SRC/'Arena.blend','kit')} · {link(EDITOR/'ArenaKit.json','shared module catalog')} · {link(SRC/'Weather.blend','event meshes')} · {proof('MeshBakes.csv','collision settings')}. The scene instantiates champions and creatures at runtime. The saved map has {measured['activeTriangles']:,} active triangles at rest. [Editor budgets](qa-report.md#editor-rendering) cover individual views.",
        '### Regional dressing',
        'Olympus has a colonnade, white houses, olives, laurel and a cloud edge. In the east, tiered eaves, torii and wooden homes overlook bamboo, meadow and koi. In the south, a branch of the Qhapaq Ñan links fieldstone homes and a tambo to agricultural benches, an ashlar court and a carved sun stone. The Amaru has a feline head and mineral scales. In the west, pylons and an obelisk overlook reeds, palms, dunes and a riverside village. The neutral sanctuary has a concentric floor and armillary frames.',
        regional_views(),
        table(['Region','Blender collection','Placement list','Authored spots','Runtime materials'],
            ([r,link(SRC/('DE_'+r+'_Countryside.blend')),link(path),len(data(path)['spots']),
              links(sorted((ARENA/'Materials').glob('DE_'+r+'_*.mat')))] for r,path in scenery.items())),
        table(['Texture','Width px','Height px'],([link(p),*dims(p)] for p in sorted((ARENA/'Textures').glob('*.png')))),
        '### Map checklist',
        f"{proof('Sites.csv','143 site coordinates')} in Unity world meters. North is +Z and east is +X. Twelve starts lie 12.4 m from center, in four groups of three. The radius column is a layout parameter. The dials, abilities and navigation capsule have their own dimensions. Direct trail degree can be zero for a site accessed from nearby terrain. All starts reached every open destination in the [walk tests](qa-report.md#navigation-and-sightlines).",
        table(['Site','X','Y','Z','Radius m','Trails','Occupant'],([r[k] or '—' for k in ('site','x','y','z','radiusM','trailConnections','occupant')] for r in sites)),
        '### Contract, discovery and loot views',
        'The eight visual markers for planned 0.10 USDC pickups, Lost Relic, Guardian objective, four Explorer markers, four [starting caches](../11-open-items.md#art-integration-questions) and central relic are visible in the [sightline inventory](../../art/evidence/Practice/Sightlines.json). The [dropped variant](../../client/Divine%20Eclipse/Assets/Art/Environment/Arena/Prefabs/DE_Eclipse_DroppedGold.prefab) starts inactive. Practice grants [exploration XP](../04-pantheons-and-champions.md) on region entry. The props are visual references for the [planned economy](../07-economy.md).',
        'Legacy asset names and scene IDs below and in the placement tables identify existing files and objects only. They do not set currency or payout amounts.',
        'Earlier isolated prop views · '+' · '.join(link(p,p.stem) for p in sorted((OUT/'Arena/Objects').glob('*.png'))),
        '### Baked lighting',
        f"{proof('Lighting.json','Bake results')} · {picture('Map/EclipseSky','Eclipse sky')} · [per-region response](qa-report.md#lighting).",
        table(['Lighting resource','Use'],([link(p), 'Baked data' if LIGHT in p.parents else 'Settings']
              for root in (ARENA/'Lighting',LIGHT) for p in sorted(root.glob('*')) if p.is_file() and p.suffix!='.meta')),
        '### Scene displays',
        f"One lightning, fog, sandstorm and landslide display, four altar dials, one central dial and one ring. {proof('EventPreviews.json','47 verified states')} · [images](qa-report.md#event-previews) · {proof('Ambient.csv','animated scenery')} · {link(UNITY/'UI/DE_Eclipse_Chart.png','selection backdrop')}.",
        links(sorted(ARENA.rglob('*.shader'))),
        '### All scene placements',
        f"The {proof('Placements.json','inventory of '+str(measured['allRenderers'])+' renderers')} records hierarchy, FBX path, kind, pivot, rotation, scale, triangle count, materials, colliders, lightmap, active state and static batching. {proof('RegionGeometry.csv','Regional totals')} · {proof('TraversalSolids.csv','solid positions')} · {proof('Exits.csv','trail ends, stairs and exits')}.",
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
    contact=data(PROOF/'SurfaceFit.json')
    fit=contact['passes'][-1]
    assert fit['solids']*4==move['sweeps']
    bands=measurements('SolidAlignment')
    far=max(bands,key=lambda r:float(r['maxExposedDistanceM'] or 0))
    strikes=samples('GroundedSweeps')
    same=next(s for s in strikes if all(s[k]==far[k] for k in ('solid','x','y','z')))
    widest=max(strikes,key=lambda s:float(s['maxGapM'] or 0))
    gaps=measurements('TraversalGaps')
    crossing=next(r for r in gaps if r['left']=='Southern path toward Inca')
    trees=min(gaps,key=lambda r:(float(r['midX'])-49)**2+(float(r['midZ'])+42)**2 if r!=crossing else 1000)
    assert set((trees['left'],trees['right']))=={'DE_Japanese_RedPine','DE_Japanese_Sakura'}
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
        assert shape=='(160.00, 7.82, 160.00)' and flags=='0 flags'
        walked=checks['walk'+state]
        assert walked['routes']==int(n.split()[0])
        routes.append([state,nav.split()[0],goals.split()[0],trails.split()[0],
            proof('Practice'+state+'.csv',n),proof('Walk'+state+'.csv',f"{walked['steps']:,}"),flags])
    opened={(r['start'],r['destination']):float(r['lengthM']) for r in measurements('PracticeOpen')}
    detours=[float(r['lengthM'])-opened[r['start'],r['destination']] for r in measurements('PracticeClosed')]
    bake=data(PRACTICE/'Lighting.json')
    assert bake['realtime']==0 and bake['mixed']==1 and bake['shadowMasks']==3 and bake['baked']==9 and len(bake['samples'])==5 and len(bake['maps'])==3
    assert sum(m['receivers'] for m in bake['maps'])==bake['mapped']
    ambience=measurements('Ambient')
    assert all(r['pass']=='True' for r in ambience)
    lines=['## Arena',
        f"The {proof('PracticeOpen.txt','walkable surface bounds')} measure **160 × 160 m** across X and Z. The height span is 7.82 m. Horizons extend beyond that footprint. The {proof('Placements.json','saved scene')} has {scene['placedModules']} placed modules, {scene['activeRenderers']} active renderers and {scene['activeTriangles']:,} active triangles. Including inactive objects gives {scene['allTriangles']:,} triangles. Actors spawn after selection.",
        '![Four landmark views from the game camera](../../art/renders/Practice/Map/LandmarkComparison.png)',
        f"Compare the {picture('Map/TopDownComparison','top-down')} and {picture('Map/IsometricComparison','isometric')} sets in compass order. Marble columns, layered eaves, planted Andean terraces and the pylon entrance are the main orientation cues. [Site list](asset-manifest.md#map-checklist) · [style references](style-guide.md#reading-the-landscape).",
        regional_views(),
        f"{proof('RegionGeometry.csv','Scene inventory')} counts the saved geometry by root. The separate display layer adds five active two-triangle dials plus inactive weather and ring geometry. Camera-dependent costs appear in [Editor rendering](#editor-rendering).",
        table(['Group','Active renderers','Active triangles','All triangles','Colliders'],([r['region']]+[f'{int(r[k]):,}' for k in
            ('activeRenderers','activeTriangles','totalTriangles','colliders')] for r in geo)),
        '### Navigation and sightlines',
        f"The [pre-change audit](movement-audit.md) records the old faults by position. The current {link(GAME/'ArenaFooting.cs','motor')} sweeps a 0.46 m radius, 2 m tall capsule. {proof('TraversalSolids.csv',str(move['sweeps'])+' approaches')} stopped at {move['sweeps']//4} solids. {proof('TraversalGaps.csv',str(move['gaps'])+' passages')} passed both ways. Narrowest gap {move['minWidth']:.3f} m against a 1.5 m minimum. The southern Japanese shortcut at (49, −42) passed in both directions. The pine and cherry trunks have {trees['widthM']} m of horizontal clearance. The explicit path test measured {crossing['widthM']} m in 3D. {proof('TraversalNarrow.csv','No narrow pairs flagged')}.",
        f"The {proof('SolidAlignment.csv','mesh comparison')} found a renderer for each collider and checked {checks['alignment']['samples']:,} perimeter samples against triangles in the 2 m standing band. {checks['alignment']['abovePlayer']} overhead colliders clear the capsule. {checks['alignment']['insideBase']} samples were inside other solid supports with no walkable point within one capsule radius. The largest shell difference was {checks['alignment']['maxExposedM']:.4f} m at {far['solid']} ({far['x']}, {far['z']}). The projected shell includes parts of the convex hull below the visible surface. At that outcrop the {same['contacts']} grounded contacts differed by at most {same['maxGapM']} m in plan. The [original audit](movement-audit.md#visible-supports) retains the castle measurements.",
        f"The {link(TOOLS/'SolidAlignment.cs','grounded test')} measures the distance from a capsule’s first physics hit to the visible footprint within its standing height. It recorded {fit['contacts']:,} hits on {fit['sampled']} of {fit['solids']} solids. The other {fit['solids']-fit['sampled']} had no directly sampled standing contact. The separate four-direction sweeps include them. The largest measured gap was {100*fit['maxM']:.3f} cm at {widest['solid']} ({widest['hitX']}, {widest['hitY']}, {widest['hitZ']}). These are discrete samples. Beveled corners still differ from simple collision shapes.",
        table(['Capsule test','Hits','Greek columns cm','Central posts cm','Curved trunks cm','Largest gap cm'],
              ([link(PROOF/entry['source'],label),f"{entry['contacts']:,}",*[f"{100*entry[k]:.3f}" for k in ('columns','posts','trees','maxM')]]
               for label,entry in zip(['Before fitting','After shaft and base fit','After trunk fit'],contact['passes']))),
        f"The {link(PROOF/'SurfaceFit.json','refit comparison')} preserved the visual bindings of all {contact['renderers']} placed renderers and the lighting bake. The {link(PROOF/'RoundedVoxels.txt','navigation trials')} found a clean crossing at 0.0625 m per voxel. The {link(PROOF/'TreeTrials.txt','trunk tests')} compared five offsets before the final bake.",
        f"The {proof('Exits.csv','endpoint survey')} and {proof('Gameplay.json','graph audit')} show {graph['trails']} connected trails through {graph['nodes']} nodes, zero unused ends and zero exitless platforms. The temple is the only single-connection destination. All {graph['stairs']} stairs have two ends. All {graph['platforms']} decks have at least {graph['minExits']} exits. {proof('Seams.csv','Terrain seams')} differ by at most {1000*graph['maxHeightErrorM']:.2f} mm. {proof('CornerWalks.csv','Thirty corner walks')} passed across the three class speeds.",
        f"All 12 spawns reached the other 11 starts and every available site, including trail nodes, landmarks, camps and bosses. The two closed passes alone drop out while carved. The {sum(checks['walk'+s]['routes'] for s in ('Open','Closed','Restored')):,} paths also passed {sum(checks['walk'+s]['steps'] for s in ('Open','Closed','Restored')):,} capsule steps in a separate traversal test. Blocking the passes lengthened {sum(d>.1 for d in detours)} routes by more than 0.1 m. The largest increase was {max(detours):.2f} m. The restored navigation CSV matches the open one byte for byte.",
        table(['State','Nav triangles','Sites','Direct trails','NavMesh','Capsule steps','Issues'],routes),
        f"Static sightline checks compare a white target in isolation and with its surroundings as occluders. The {proof('Sightlines.json','19 pickups, markers and relics')} retained {checks['Sightlines']:.0%} at rest. The least visible of {proof('CaptureSightlines.json','five dials')} retained {checks['CaptureSightlines']:.2%}. The {proof('Field.txt','Play Mode check')} exposed {picture('Field/Acropolis','the player below the roof')} and found no overlap among {picture('Field/Cluster','clustered labels')} or with controls in the test view.",
        '### Lighting',
        f"The {proof('Lighting.json','Progressive GPU bake')} covers {bake['mapped']} renderers with three non-directional BC6H lightmaps at {bake['texelsPerMeter']:g} texels/m. The scene has {bake['probeCount']:,} probes, {bake['probeReceivers']} probe receivers, {bake['baked']} baked lights, one mixed directional sun with three shadow masks and a {bake['probeResolution']} px reflection probe. {picture('Map/EclipseSky','Eclipse sky')} · [baked files](asset-manifest.md#baked-lighting).",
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
        f"[Play the scene](../06-match-flow.md#playing-in-unity) · {proof('Gameplay.json','check totals')} · {proof('Tuning.json','serialized parameters')} · {link(GAME/'PracticeSession.cs','simulation')} · {link(VIS/'PracticeView.cs','scene and input')}. The tests use local 30 Hz rules. This pass has no networked match, wallet, USDC, settlement or standings.",
        table(['Report','Passed','Coverage'],(
            (proof('Rules.txt','Terrain and progression'),checks['Rules'],'0.8× sand, 1× road, 2% storm per second, 8% lightning, 19/24 m vision, XP boundaries, warning, skip, six radii and interpolation'),
            (proof('Combat.txt','Combat and rewards'),checks['Combat'],'Both roster sizes, ally protection, lethal hits, 20/30/120 XP, buff refresh and respawn, 90 s blessings, contested last hit'),
            (proof('Encounters.txt','Encounter and visibility cases'),checks['Encounters'],'Approach, retaliation, reset, telegraphed specials, loss of targeting, in-flight shots, 1 HP floor, simultaneous impacts, 48 dashes at obstacles'),
            (proof('Session.txt','Play Mode input'),checks['Session'],'Selection, movement, basic and aimed special, terrace aim, cover, escape from closure, pause, skip, automatic phase, defeat, minute 15, restart and reset'),
            (proof('Field.txt','In-scene visual checks'),checks['Field'],'Roof cutaway, clustered labels and all four boss attacks'),
            (proof('Combat.csv','All actions in simulation'),checks['CombatActions'],'16 champions × four slots × two roster sizes, cooldown and single-release checks'),
            (proof('PlayCasts.csv','All actions in Play Mode'),checks['PlayCastsActions'],'Actual controllers and emitters, release count, target HP, healing, shields and cooldown locks'))),
        'The action matrix grants 450 XP to each champion through progression in a disposable test. Normal runs start at zero. Separate checks cover 99/100, 249/250, 449/450 and 699/700 XP. Time-boundary cases advance the test clock directly. [36 provisional specials](../04-pantheons-and-champions.md#provisional-abilities-for-local-practice) and the four original kits use the same rules for player and AI.',
        f"All ten concealment patches broke targeting from outside. Pursuers in the same patch could see the target. Attacks revealed champions through tick 59 and cover resumed at tick 60. AI retained the last sighting. In-flight projectiles kept their original direction. The player could target the 5.46 m terrace with zero measured aim error. {picture('Session/Bamboo','Bamboo')} · {picture('Session/Terrace','Terrace')} · {picture('Session/LandslideWarning','Warning')} · {picture('Session/Landslide','Blocked passes')}.",
        '### Creatures and encounters',
        f"Blender and the {proof('Guardians.csv','Unity Animator measurements')} agree on triangles, the single material and one 1,024 px atlas per creature. Idle and Run loop. Endpoint is the greater of the two measured loop displacements. Boss warnings locked the target 1.167 s before impact in the dodge tests. Standing in each marked area in the separate field test produced one 128 HP hit.",
        table(['Rig','Tri budget','Triangles','Materials','Atlas px','Clips','Endpoint mm','Idle','Attack','Special','In play'],guardians),
        'Minor camps stayed cleared. Buff camps reduced cooldowns by 15% for 60 s, reappeared at 90 s and refreshed without more XP. Each boss stayed down. The killer received XP. The four 10% effects changed damage, resistance, healing or maximum HP for 90 s. Eligible allies shared the blessing during preparation. A nearer late projectile won the contested Amaru hit.',
        '### Rival exploration',
        f"{proof('Journeys.csv','Eight accelerated sessions')} used normal progression, a stationary human slot and either three or eleven AI. Each ran until defeat or the time limit. All {checks['patrol']['agents']} {proof('JourneysActors.csv','AI participants')} visited all four regions and cast abilities. Longest observed idle interval was {checks['patrol']['maxIdleSeconds']:.2f} s. Multiple attackers on the same boss count as a contest. Camp counts include returning buff camps.",
        table(['Player','AI','End s','Min prep HP','At 1 HP before combat','Clears','Boss kills','Contested','PvP hits','Hits on player','Top XP'],
            ([r[k] for k in ('player','rivals','endSeconds','minimumPrepHP','atFloorBeforeCombat','creatureClears','bossKills','contestedBosses','championHits','hitsOnPlayer','topXP')] for r in patrols)),
        f"Earlier five-second position traces cover {proof('Roam3.csv','three')} and {proof('Roam11.csv','eleven')} rivals. The initial {proof('PatrolAudit.csv','patrol audit')} found six to nine champions at the floor in the larger group. In the current four runs with eleven rivals, two to three entered combat at 1 HP. [Human playtesting](../11-open-items.md) should address this before balance changes.",
        f"The survival runs ended before minute six. A separate {link(TOOLS/'RingRetreat.cs','Eclipse probe')} placed one full-health AI outside the ring with a stationary player at the relic. It advanced the clock to 9:00, 11:00, 13:00 or 14:45 before enabling simulation at a boss site, village, altar or spawn respectively. All 16 champions retreated on the first tick, took damage and reached safety in at most {checks['ringRetreat']['slowestEntry']:.3f} s across {proof('RingRetreat.csv',str(checks['ringRetreat']['approaches'])+' tests')}. In the {checks['ringRetreat']['finalHits']} final approaches, every rival reached safety before hitting the player. The latest first hit came {checks['ringRetreat']['latestFirstHit']:.3f} s after placement.",
        '### Unity UI review',
        f"The interface follows the project’s existing UI Toolkit setup. {link(GAME/'UI/Practice.uxml','Layout')} · {link(GAME/'UI/Practice.uss','styles')} · {link(GAME/'UI/PracticeHud.cs','controller')} · {link(GAME/'UI/Compass.cs','map and indicators')} · {link(GAME/'Tests/ArenaHudStates.cs','test fixture')}. The fixture uses the existing UI Test Framework. This pass added no packages.",
        f"The {proof('UIStates.json','Play Mode UI test')} passed selection, both group sizes, interaction and layout checks, drag aiming, attack hold, map expansion, skip, pause, defeat and restart. The initial attempt exposed an incorrectly sized root. After fixing the hit bounds, the first visual pass introduced the star chart, larger type and pantheon selection cues. New images showed weak cooldown contrast and an unclear map. A second pass strengthened the controls and corrected the inverted map axis. The current cards keep faces in frame and Raijin’s mark matches the drum ring.",
        table(['Mock state','Dark','Light'],([state,picture('HUD/'+state+'-dark','Dark'),picture('HUD/'+state+'-light','Light')]
              for state in ('initial','choose','prepare','navigation','combat','defeat'))),
        f"Earlier practice captures show {picture('HUD/roster','all 16 choices')}, {picture('HUD/local','movement and XP controls')} and {picture('HUD/eclipse','the boundary')}. For the current art see the [standalone check](#import-and-regression) and the [storm view](../../art/renders/Presentation/Storm/PlayHUD.png). Pointer tests cover touch-style input. A phone has yet to be tested.",
        'Unity 6000.7 references consulted for the interface',
        '[Panel Renderer component](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/panel-renderer-component.md) · [Panel Settings](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-panel-settings.md) · [Theme Style Sheet](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/uie-tss.md) · [USS properties reference](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/reference.md) · [USS custom properties](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/variables/custom-properties.md) · [Transitions](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uie-transitions.md)',
        '[Set background images](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds.md) · [Visual elements](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-element-ref.md) · [Work with text](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-work-with-text.md) · [Events](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events.md) · [Manipulators](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events/uie-manipulators.md)',
        '[Generate 2D visual content](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-generate-2d-visual-content.md) · [Radial progress](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-radial-progress-use-vector-api.md) · [USS selectors](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/selectors.md) · [Painter2D](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/painter2d.md) · [FillGradient](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/fillgradient.md)']

def rendering():
    rows=samples('Performance')
    captures=samples('CameraEvents')
    assert len(rows)==48 and len(captures)==50
    assert all(r['budget']=='pass' for r in rows)
    profiles=samples('Presets')
    assert len(profiles)==4
    before=data(PROOF/'Before/Mobile.json')
    after=data(PROOF/'After/Mobile.json')
    measured=data(PRACTICE/'Placements.json')
    assert measured['activeTriangles']==after['activeTriangles']
    keys=['Triangles','Draws','SRP','Dynamic','Batches','Shadows']
    def peaks(r):
        return [f"{int(r['before'+k+'Peak']):,} → {int(r['after'+k+'Peak']):,}" for k in keys]
    comparisons=[]
    matches=[]
    def report(phase,tier):
        path=PROOF/phase
        return ' · '.join(link(path/(tier+tail),caption) for tail,caption in [
            ('.json','Fixed'),('Crowd.csv','Play'),('Events.csv','Debugger')])
    for tier,base in [('Mobile','Mobile'),('Web','Mobile'),('Desktop','PC')]:
        section=[r for r in rows if r['tier']==tier]
        assert len(section)==16 and all(r['baseline']==base for r in section)
        record=data(PROOF/'After'/(tier+'.json'))
        assert record['pipeline']==tier+'_RPAsset' and record['activeTriangles']==measured['activeTriangles']
        matches.append([tier,base,report('Before',base),report('After',tier),link(SHOT/'Populated'/tier,'Frame pairs')])
        for row in section:
            assert all(float(row['after'+k+s])<=float(row['before'+k+s]) for k in ['Draws','Batches'] for s in ['Mean','Peak'])
    for mode in ['Fixed','Practice']:
        items=[]
        for r in rows:
            if r['method']!=mode:continue
            camera=r['view']
            if mode=='Practice':
                pairs=SHOT/'Populated'/r['tier']
                camera=link(pairs/(r['view']+'28.png'),camera)+' · '+link(pairs/(r['view']+'78.png'),'later')
            items.append([r['tier'],camera,*peaks(r)])
        comparisons.append(table(['Tier','View','Triangles','Draws','SRP','Dynamic','Batches','Shadow casters'],items))
    fights=[r for r in rows if r['method']=='Practice' and r['view']!='Spawn']
    overview=[]
    for tier in ['Mobile','Web','Desktop']:
        cases=[r for r in fights if r['tier']==tier]
        assert len(cases)==4
        def maxpair(k):
            return ' → '.join(f"{max(int(r[era+k+'Peak']) for r in cases):,}" for era in ('before','after'))
        overview.append([tier,*(maxpair(k) for k in ('Triangles','Draws','Batches','Shadows'))])
    repeated=sum(r['uninterruptedSRP']==r['debuggerSRP'] for r in captures)
    assert all(r['replaySRP']==r['debuggerSRP'] for r in captures)
    more=sum(int(r['afterTrianglesPeak'])>int(r['beforeTrianglesPeak']) for r in rows)
    return ['## Editor rendering',
        f"**48 of 48 comparisons passed** for average and peak draw calls and batch counts. The {link(PROOF/'Performance.csv','paired measurements')} cover every view separately. The tables show the previous 160 m arena at e3036ee2 → the revised 160 m arena at {data(PRACTICE/'CleanImport.json')['revision'][:8]}. Peak counters need not occur on the same frame.",
        'Peak values across the four boss fights',
        table(['Preset','Triangles','Draw calls','Batches','Shadow casters'],overview),
        f"Geometry cost rose in {more} views. The scene has {after['activeTriangles']:,} active triangles at rest, up from {before['activeTriangles']:,}. The new ridge and longer visible silhouettes make triangle and shadow costs worth monitoring even when draws fall. No device FPS is inferred.",
        '### Quality presets',
        f"The {link(PROOF/'Presets.csv','saved quality map')} selects the active URP asset by platform. Mobile and Web share renderer data and use separate pipeline assets. The Desktop pipeline keeps the former PC asset identity. These defaults are project-wide and also affect SunTrial and SampleScene. See [pipeline and rollback](pipeline.md#quality-and-lighting).",
        table(['Platform','Tier','Render scale','Shadow atlas','Distance m','Cascades','Filter','Spring Hz'],
            ([r['platform'],r['tier'],r['renderScale'],r['shadowSize'],r['range'],r['cascades'],'Soft' if r['soft']=='True' else 'Hard',r['rateHz']] for r in profiles)),
        f"Each profile ran in its own Editor process on {after['gpu']} under {after['api']} at 1,920 × 1,080 with multithreaded rendering. The previous Web default used Mobile. The platform filter can show Standalone’s tier during Play Mode. Each sample checks the actual pipeline asset. {link(SCRIPTS/'presentation_verify.py','Comparison script')}.",
        table(['Profile','Previous','Baseline data','Revision data','Stress captures'],matches),
        '### Fixed cameras',
        f"The {link(EDITOR/'FrameReview.cs','fixed camera test')} recorded 16 frames after eight warmups for each of 11 viewpoints. The same objectives, zoom settings and weather states are compared. Cameras follow the revised Inca objectives. A separate Frame Debugger capture confirmed the SRP batch count in each view. No static, dynamic or instanced batches were recorded in these views.",
        comparisons[0],
        '### Populated camera views',
        f"The {link(TOOLS/'PopulationReview.cs','Play Mode probe')} recorded 120 consecutive frames after ten warmups at spawn and around each boss. Every boss test starts Zeus and eleven level-one AI 4.35 m from the boss. The runs share the same time steps, trigger the same actions and include thirteen active combatants in the fight. Normal spawn visibility varies. The two images per view are samples 28 and 78.",
        comparisons[1],
        f"The generic Batches Count counter returned zero in this Editor. The batch column combines SRP flushes and Unity’s Dynamic Batches Count **within each frame**, then reports the maximum. Static and instanced batch counters read zero. In the {link(PROOF/'CameraEvents.csv','separate diagnostic replays')} the camera paused at sample 30 or 78. Frame Debugger SRPBatch events matched the profiler on all 50 paused replays and {repeated} of the corresponding uninterrupted frames. DynamicGeometry and InstancedMesh are separate event types and remain in the raw debugger captures. The reported sum is a proxy for grouped submissions. It excludes individual unbatched draws.",
        f"The {link(PROOF/'ViewBounds.csv','visibility test')} compared 30 gameplay pairs at 896 × 504 with no pixel exceeding two levels of channel difference. The five overview LODs remove small airborne details on 74 of 451,584 pixels at orthographic size 84. The extra bounds test covers 37 noncasting renderers in 434 spans. Native shadow culling remains active for casters. {link(EDITOR/'SceneryBudget.cs','Editor setup')} · {link(VIS/'SceneryBounds.cs','bounds data')}."
    ]


def integration(review):
    clean=data(PRACTICE/'CleanImport.json')
    scope=data(PROOF/'Scope.json')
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
        assert d['revision']==clean['revision']
        builds.append([proof(stem+'.json',Path(d['packedScenes'][0]).stem),d['revision'][:8],
            'Override' if stem=='ArenaBuild' else 'Default',d['result'],f"{d['seconds']:.2f}",
            f"{d['bytes']:,}",d['errors'],d['warnings']])
    arena=data(PRACTICE/'ArenaBuild.json')
    signatures=data(PROOF/'Signatures.json')
    assert player['exceptionsOrErrors']==player['exitCode']==0
    assert player['revision']==clean['revision']==arena['revision']
    assert len(signatures['apps'])==3 and all(r['exitCode']==0 and r['revision']==clean['revision'] and
        r['validOnDisk'] and r['satisfiesDesignatedRequirement'] for r in signatures['apps'])
    assert not scope['missingMetadata'] and not scope['changedProtected'] and scope['unchangedPackages']
    return ['## Import and regression',
        f"A {proof('CleanImport.json','fresh batch import')} of {clean['revision'][:8]} started without a Library folder. Unity refreshed {clean['distinctAssetPaths']:,} asset paths in {clean['initialRefreshSeconds']:.3f} s, returned code 0 and reported zero import errors and zero art warnings. Sites, collision settings and open path measurements match the working Editor. The report lists two existing PlayerAuthentication warnings, built-in shader notices and a licensing refresh notice. Local entitlements resolved.",
        f"The {proof('ImportReview.json','batch check')} opened both scenes with no missing scripts. It verified {review['modules']} shared kit modules, {review['materials']} materials, {review['shaders']} custom shaders, {review['portraits']} portraits, {review['icons']} icons and {review['effects']} effects with {review['emitters']} Particle Systems. Each prefab loaded at a spawn in a temporary scene with a valid Humanoid avatar, root motion disabled and ten played clips.",
        ' · '.join(link(ROOT/i['render'],i['god']) for i in review['instances']),
        table(['Mac arm64 player','Revision','Scene list','Result','Seconds','Bytes','Errors','Warnings'],builds),
        f"The arena player packed {arena['environmentMeshes']} environment FBXs, including three dedicated collision meshes, {arena['championMeshes']} champions, {arena['guardianMeshes']} creatures and {arena['abilityIcons']} ability icons. The {proof('MeshBakes.csv','collision import check')} covers {len(measurements('MeshBakes'))} placed mesh assets with {sum(int(r['instances']) for r in measurements('MeshBakes'))} instances. The separate shared kit check also validated {review['prebaked']} collider prefabs. SunTrial remains the sole default build scene. The {proof('TrainingRegression.json','earlier training Play Mode run')} covers {len(checks)} observations. This pass opened and built SunTrial and exercised Arena_MVP in Play Mode.",
        f"Both builds and the local copy passed {link(PROOF/'Signatures.json','macOS integrity checks')}. These were local builds without distribution notarization. The {proof('MacPlayer.json','windowed arena test')} matched {player['localCopy']['matchingEntries']} files to the arm64 build. The process exited with code {player['exitCode']} and no logged errors or exceptions. Unity printed {player['shutdownNotices']} thread finalization notices on exit. The app retains the existing [authentication component](../../client/Divine%20Eclipse/Assets/PlayerAuthentication/PlayerAuthentication.cs).",
        '\n'.join('- '+line for line in player['observed']),
        f"The {link(PROOF/'Scope.json','Git and metadata audit')} found {scope['uniqueGUIDs']:,} distinct asset GUIDs and no missing metadata. The simulation, tuning, design numbers, SunTrial scene, default scene list, package manifests, authentication, telemetry, economy, server and programs are unchanged against {scope['base'][:8]}. Shared quality settings apply to every scene. The work stayed on the local art branch.",
        '## Open issues and limits',
        '- Device and browser FPS, memory, thermal behavior and touch performance remain unmeasured. Budget passes cover the tested Mac Editor views. No sustained 30 or 60 FPS result is claimed.',
        '- Each isolated Mac build reported two warnings about Services linkage and native symbol upload. The isolated profiler runs also logged a Package Manager pipe error at shutdown after saving their counters. They exited successfully. The [clean import](../../art/evidence/Practice/CleanImport.json) and player checks are separate.',
        '- Pose and visibility tests sample frames and viewpoints. They cannot rule out every overlap during transitions or occlusion from every angle. The [collision checks](#navigation-and-sightlines) use fitted proxies. The maximum projected shell difference was 17.42 cm. The maximum at a sampled standing capsule hit was 4.322 cm. Resting contact rounds to zero at the stated precision.',
        '- Review [preparation HP and XP pace](../11-open-items.md) with human players. Additional ability tuning and presentation shapes are provisional. The local practice clock ends at defeat or 15 minutes. No competitive acceptance test is claimed.',
        '- [Starting resources, Guardian selection and Neith’s class range](../11-open-items.md#art-integration-questions) retain their recorded status.']


if __name__=='__main__':
    manifest()
    qa()

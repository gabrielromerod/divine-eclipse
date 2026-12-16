"""Record local integration results and verify the art boundary without editing the Unity project."""
from catalog import *
import subprocess
from collections import Counter

PROJECT=UA.parent
BASE='79eca18'
def run(*args):
    return subprocess.check_output(args,cwd=ROOT,text=True).strip()
def git(*args):return run("git",*args)
def digest(file):return hashlib.sha256(file.read_bytes()).hexdigest()
def save(label,status,stem,info):
    target=CHECK/(stem+'.json')
    write_json(target,info)
    mark('Integration · '+label,status,target)
    print(rel(target),status)

def clean_import():
    clean=TMP/'clean'
    log=clean/'import.log'
    lines=log.read_text(errors='replace').splitlines()
    def first(token):
        return next(s for s in lines if token in s)
    result=first('DIVINE_ECLIPSE_IMPORT_OK')
    assert 'return code 0' in first('Application will exit with return code')
    assert 'Rebuilding Library' in first('asset database could not be found')
    duration=float(re.search(r'Total: ([0-9.]+) seconds',first('InitialRefreshV2(ForceSynchronousImport)'))[1])
    errors=re.compile(r'(?i)(?:\berror\b|exception\b|aborting|failed to import|import failed|missing (script|reference))')
    failures=[s for s in lines if errors.search(s) and not s.startswith(('Importing ', '[Licensing::'))]
    assert not failures,failures[:5]
    assert not any('warning ' in s.lower() and ('/Art/' in s or '/Visuals/' in s) for s in lines)
    warnings=sorted({s.split(': A type')[0] for s in lines if s.startswith('Assets/') and ': warning ' in s})
    notes=sorted({s.split(' - All')[0] for s in lines if s.startswith(('WARNING: Shader Unsupported:', 'Shader Hidden/ChartRasterizerHardware'))})
    if any('[Licensing::Module] Error:' in s for s in lines):
        first('Successfully resolved entitlement details')
        notes.append('Unity reported a licensing token refresh failure and successfully resolved entitlement details.')
    comparisons={}
    for name in ('ImportReview.json','NavMeshOpen.json'):
        f=clean/'art/evidence'/name
        assert f.read_bytes()==(CHECK/name).read_bytes()
        comparisons[name]=digest(f)
    assert len(list((clean/'art/renders/Roster/InArena').glob('*.png')))==16
    review=json.loads((CHECK/'ImportReview.json').read_text())
    paths={m[1] for s in lines if (m:=re.match(r"Importing .*?Path: (Assets/[^']+)' with importer",s))}
    assert len(paths)>900 and review['missingScripts']==0
    revision=(clean/'commit').read_text().strip()
    assert revision==git('rev-parse',revision)
    assert not git('diff','--name-only',revision,'HEAD','--',rel(UA),rel(PROJECT/'Packages'),rel(PROJECT/'ProjectSettings'))
    info=dict(commit=revision,unity=review['unity'],snapshot=['Assets','Packages','ProjectSettings'],
              options=['-batchmode','-quit','-executeMethod','DivineEclipse.Art.ArtPipeline.ValidateImport'],
              newLibrary=True,initialRefreshSeconds=duration,distinctProjectPathsInImportLog=len(paths),exitCode=0,
              validationLine=result,importErrors=len(failures),artWarnings=0,otherSourceWarnings=warnings,
              otherEditorNotices=notes,logSHA256=digest(log),identicalToEditorSHA256=comparisons)
    save('Clean batch import','Passed', 'CleanImport',info)

def build(label,report,scene):
    """Read the detailed BuildReport before a later build replaces Temp/pipeline_build_report.json."""
    d=json.loads((TMP/(report+'BuildDetail.json')).read_text())
    assert d['status']=='completed' and d['result']=='Succeeded' and not d['failed']
    assert d['totalErrors']==0 and d['platform']=='StandaloneOSX'
    paths={v['assetPath'] for packed in d['packedAssets'] for v in packed['contents']}
    levels=sorted(v for v in paths if v.endswith('.unity') and v.startswith('Assets/Scenes/'))
    assert levels==['Assets/Scenes/'+scene+'.unity'],levels
    app=Path(d['outputPath'])
    binary=app/'Contents/MacOS/Divine Eclipse'
    architecture=run('file','-b',str(binary))
    assert 'arm64' in architecture
    assert not git('diff',BASE,'--',rel(PROJECT/'ProjectSettings/EditorBuildSettings.asset'))
    info={k:d[k] for k in ('result','platform','totalSizeBytes','buildTimeMs',
        'buildStartedAt','buildEndedAt','totalWarnings','totalErrors')}
    info.update(sceneListOverride=scene=='Arena_MVP',packedScenes=levels,app=rel(app),
        binary=architecture,executableSHA256=digest(binary),
        warnings=[entry['message'].splitlines()[0] for entry in d['warnings']])
    if scene=='Arena_MVP':
        required=[UA/'Art/Environment/Arena/Navigation/DE_Eclipse_Walkable.asset',
                  *(UA/'Scenes/Arena_MVP').glob('*.exr'),*(UA/'Scripts/Visuals').glob('*.cs'),
                  *(UA/'Art/Environment/Arena/Materials').glob('*.shader')]
        names=sorted(f.relative_to(PROJECT).as_posix() for f in required)
        assert set(names)<=paths,set(names)-paths
        assert not any('collision' in s.lower() for s in info['warnings'])
        info['checkedInPlayer']=names
        info['packedEnvironmentModels']=len([v for v in paths if v.startswith('Assets/Art/Environment') and v.endswith('.fbx')])
        assert info['packedEnvironmentModels']==77
    save(label,'Compiled for macOS',label,info)

def builds():
    build('MacBuild','Training','SunTrial')
    build('ArenaBuild','Baked','Arena_MVP')

def scope():
    """Compare tracked content, including Unity GUIDs, with the original art and training snapshots."""
    base=git('rev-parse',BASE)
    training=git('rev-parse','5816e98')
    run('git','merge-base','--is-ancestor',base,'HEAD')
    revision=json.loads((CHECK/'CleanImport.json').read_text())['commit']
    assert not git('diff','--name-only',revision,'HEAD','--',rel(UA),rel(PROJECT/'Packages'),rel(PROJECT/'ProjectSettings'))
    assert not git('diff','--name-only',revision,'--',rel(UA),rel(PROJECT/'Packages'))
    def frozen(*files):
        paths=[rel(f) for f in files]
        lines=git('ls-tree','-r',base,'--',*paths).splitlines()
        assert lines and not git('diff','--name-only',base,'--',*paths)
        return {'files':len(lines),'treeListSHA256':hashlib.sha256(('\n'.join(lines)+'\n').encode()).hexdigest()}
    heroes={}
    for g in MVP:
        heroes[g]=frozen(champ(g),champ(g).with_suffix('.meta'),portrait(g),Path(str(portrait(g))+'.meta'),
            SRC/(g+'.blend'),OUT/g,CHECK/(g+'.json'),CHECK/(g+'-Unity.json'),CHECK/(g+'-inspection.json'))
    fx=frozen(UNITY/'VFX',UNITY/'UI/AbilityIcons',OUT/'VFX',CHECK/'VFX',UA/'Editor/Art/AbilityPreviews.json')
    changed=git('diff','--name-only',training,'--',rel(UA),'server','programs',rel(PROJECT/'ProjectSettings/EditorBuildSettings.asset')).splitlines()
    for p in changed:
        a=Path(p).relative_to(UA.relative_to(ROOT)).as_posix()
        assert a in ('Art.meta','Editor.meta','Editor/Art.meta','Scripts.meta','Scripts/Visuals.meta',
                     'Scenes/Arena_MVP.unity','Scenes/Arena_MVP.unity.meta','Scenes/Arena_MVP.meta') or a.startswith((
                     'Art/','Editor/Art/','Scripts/Visuals/','Scenes/Arena_MVP/')),p
    assert not git('diff','--name-only',training,'HEAD','--',rel(PROJECT/'ProjectSettings'),'server','programs',
                   'docs/0*.md','docs/10*.md','docs/glossary.md','docs/source')
    for name in ('manifest.json','packages-lock.json'):
        p=PROJECT/'Packages'/name
        deps=json.loads(p.read_text())
        d=deps['dependencies'].pop('com.unity.ai.navigation')
        assert (d if isinstance(d,str) else d['version'])=='2.0.17'
        assert deps==json.loads(git('show',training+':'+rel(p)))
    guids={}
    assets=git('ls-files','--',rel(UA)).splitlines()
    tracked=set(assets)
    for name in assets:
        p=ROOT/name
        if name.endswith('.meta'):
            assert Path(str(p)[:-5]).exists(),p
            key=re.search('^guid: ([0-9a-f]{32})$',p.read_text(),re.M)[1]
            assert key not in guids,(p,guids.get(key))
            guids[key]=name
        else:
            assert name+'.meta' in tracked,name
            for d in p.parents:
                if d==UA:break
                assert rel(d)+'.meta' in tracked,d
    assert not list(UA.rglob('*.blend*'))
    assert all(x.startswith(rel(SRC)+'/') for x in git('ls-files','--','*.blend').splitlines())
    assert not git('ls-files','--others','--exclude-standard','--',rel(UA))
    count=Counter(p.suffix for p in (UNITY/'Characters').rglob('*') if p.is_file())
    assert [count[k] for k in ('.fbx','.anim','.controller','.prefab','.mat','.png')]==[16,160,16,16,32,16]
    assert len(list((UNITY/'UI/Portraits').glob('*.png')))==16
    assert len(list((UNITY/'UI/AbilityIcons').glob('*.png')))==64
    assert len(list((UNITY/'VFX').rglob('*.prefab')))==64
    trial=UA/'Scenes/SunTrial.unity'
    save('Scope and metadata','Verified','Scope',dict(
        artBase=base,trainingBase=training,importedRevision=revision,protectedChampions=heroes,
        preservedEffectsAndIcons=fx,changedProtectedAssets=[],sunTrialSHA256=digest(trial),
        buildListSHA256=digest(PROJECT/'ProjectSettings/EditorBuildSettings.asset'),
        changedProjectDependencies=['com.unity.ai.navigation@2.0.17'],
        uniqueAssetGuids=len(guids),missingMetadata=[],characterInventory=dict(sorted(count.items())),
        visualScripts=sorted(rel(p) for p in (UA/'Scripts/Visuals').glob('*.cs')),
        blendsOutsideSource=[]))

def documents():
    """Verify repository-local links in the tracked Markdown and coverage of the art ledger."""
    from urllib.parse import unquote,urlsplit
    tracked=set(git('ls-files').splitlines())
    targets={ROOT/name for name in tracked}
    valid=targets.union(d for p in targets for d in p.parents if d==ROOT or ROOT in d.parents)
    docs={p:p.read_text() for p in targets if p.suffix=='.md'}
    count=anchors=0
    for doc,source in sorted(docs.items()):
        prose=re.sub(r'(?ms)^```.*?^```','',source)
        for ref in re.findall(r'\]\(([^)\n]+)\)',prose):
            url=urlsplit(ref)
            if url.scheme or url.netloc:continue
            dest=Path(os.path.normpath(doc.parent/unquote(url.path))) if url.path else doc
            assert dest in valid and dest.exists(),(doc,ref)
            count+=1
            if url.fragment:
                ids=[re.sub(r'[^\w\- ]','',h.lower()).replace(' ','-')
                    for h in re.findall(r'(?m)^#{1,6} (.*)$',docs[dest])]
                assert unquote(url.fragment) in ids,(doc,ref)
                anchors+=1
        if doc.parent==LOG.parent:
            columns=0
            for n,line in enumerate(prose.splitlines(),1):
                if not line.startswith('|'):
                    columns=0
                    continue
                width=line.count('|')-1
                assert line.endswith('|') and (columns==0 or columns==width),(rel(doc),n)
                columns=width
    manifest=docs[LOG.parent/'asset-manifest.md'].replace('%20',' ')
    inventory=[p for p in targets if (UNITY in p.parents or SRC in p.parents or UA/'Scenes/Arena_MVP' in p.parents or
               UA/'Scripts/Visuals' in p.parents or UA/'Scripts/Arena' in p.parents or PROJECT/'ArenaTools' in p.parents) and p.suffix!='.meta']
    missing=[rel(p) for p in inventory if rel(p)+')' not in manifest]
    assert not missing,missing
    lines=[row.split(' | ') for row in docs[LOG].splitlines() if row.startswith('| ')][2:]
    ids=Counter(row[0][2:] for row in lines)
    assert not [k for k,v in ids.items() if v>1] and not any(row[1] in ('Queued','Pending') for row in lines)
    for g in ROSTER:
        for key in ('Model','Avatar','Controller','Prefab','Portrait','Atlas','Source','Turntable',*CLIPS):
            assert ids[g+' · '+key]==1,(g,key)
        for s in SLOTS:
            for kind in ('VFX','Icon'):assert ids[f'{g} · {s} · {kind}']==1,(g,s,kind)
    print(f'{len(docs)} Markdown files, {count} local links, {anchors} anchors, {len(inventory)} manifest assets, {len(ids)} ledger entries')

if __name__=='__main__':
    for name in sys.argv[1:] or ['scope']:
        {'import':clean_import,'builds':builds,'scope':scope,'docs':documents}[name]()

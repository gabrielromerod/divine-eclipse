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

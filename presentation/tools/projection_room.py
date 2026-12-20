"""Validate the package against a fresh tree before using it for new WebGL captures."""
import json, re, tarfile, subprocess, hashlib, sys
from pathlib import Path
P=Path(__file__).resolve().parents[1]
BASE='5b1a50da1c8f6d601972fe6b3e2fb39ce761bbee'
package=P/'locomotion/divine-eclipse-motion.unitypackage'
cache=P/'.work/web-screen'
project=cache/'client/Divine Eclipse'
def guid(meta):
    return re.search(rb'(?m)^guid: ([0-9a-f]+)',meta).group(1).decode()
def prepare():
    if project.exists():raise SystemExit("Web screening copy already present. Use check mode after initial preparation.")
    cache.mkdir(exist_ok=True,parents=True)
    with subprocess.Popen(['git','archive',BASE,*['client/Divine Eclipse/'+name for name in ['Packages','ProjectSettings','Assets']]],cwd=P.parent,stdout=subprocess.PIPE) as command:
        subprocess.run(['tar','-xf','-','-C',str(cache)],stdin=command.stdout,check=True)
        assert command.wait()==0
def check(seed):
    evidence={'base':BASE,'package':package.name,'sha256':hashlib.sha256(package.read_bytes()).hexdigest(),'assets':[]}
    with tarfile.open(package,'r:gz') as f:
        parts=sorted(k.name.split('/')[0] for k in f.getmembers() if k.name.endswith('/pathname'))
        assert len(parts)==len(set(parts))==72
        def get(part,k):return f.extractfile(part+'/'+k).read()
        listed={guid(path.read_bytes()):path for path in (project/'Assets/Art/Characters').rglob('*.meta')}
        for part in parts:
            name=get(part,'pathname').decode().strip()
            target=project/name
            payload,meta=get(part,'asset'),get(part,'asset.meta')
            assert re.fullmatch(r'Assets/Art/Characters/[A-Za-z]+/[A-Za-z]+/(Models|Animations|Prefabs)/DE_\w+\.(anim|controller|fbx|prefab)',name),name
            assert guid(meta)==part
            meta_target=Path(str(target)+'.meta')
            if meta_target.exists():assert guid(meta_target.read_bytes())==part
            if part in listed:assert listed[part]==meta_target
            if seed:
                if not target.exists():assert name.endswith('_Anim_Walk.anim')
                target.write_bytes(payload)
                meta_target.write_bytes(meta)
            assert target.read_bytes()==payload and guid(meta_target.read_bytes())==part
            evidence['assets'].append({'path':name,'guid':part,'sha256':hashlib.sha256(payload).hexdigest()})
        walks=[x for x in evidence['assets'] if x['path'].endswith('_Anim_Walk.anim')]
        assert len(walks)==16
        for entry in walks:
            ctrl=project/entry['path'].replace('_Anim_Walk.anim','_Controller.controller')
            assert entry['guid'] in ctrl.read_text()
        evidence['states']=len(walks)
    (P/'locomotion/checks').mkdir(exist_ok=True)
    (P/'locomotion/checks/package.json').write_text(json.dumps(evidence,indent=2)+'\n')
    print(len(parts),'validated files in',len(walks),'Humanoid controllers')
if __name__=='__main__':
    if '--stage' in sys.argv:prepare()
    check('--stage' in sys.argv)

"""Restore only the reviewed SDK files, verify each and install atomically."""
from pathlib import Path
import hashlib, subprocess, tempfile
directory = Path(__file__).resolve().parent
target = directory.parent/'Divine Eclipse/Packages/com.solana.unity_sdk'
pin = 'bd0d30f648ed2368c0775e8c2eecd578eb6e4999'
manifest = {line[66:]:line[:64] for line in (directory/'sdk.sha256').read_text().splitlines()}
def check(path):
    for name, sha in manifest.items():
        file = path/name
        if not file.resolve().is_relative_to(path.resolve()) or file.is_symlink():
            raise SystemExit('Invalid SDK path')
        if hashlib.sha256(file.read_bytes()).hexdigest()!=sha:
            raise SystemExit('Unexpected SDK file: '+name)
if target.exists():
    check(target)
else:
    with tempfile.TemporaryDirectory(dir=target.parent) as tmp:
        repo=Path(tmp)/'upstream'
        clean=Path(tmp)/'sdk'
        subprocess.run(['git','init','-q',repo],check=True)
        subprocess.run(['git','-C',repo,'fetch','--depth=1','https://github.com/magicblock-labs/Solana.Unity-SDK.git',pin],check=True)
        subprocess.run(['git','-C',repo,'-c','core.autocrlf=false','checkout','-q','--detach',pin],check=True)
        for name in manifest:
            source=repo/name
            if source.is_symlink() or not source.resolve().is_relative_to(repo.resolve()):
                raise SystemExit('Invalid SDK path')
            file=clean/name
            file.parent.mkdir(parents=True,exist_ok=True)
            data=source.read_bytes()
            if hashlib.sha256(data).hexdigest()!=manifest[name]:
                if name.endswith('.meta'):
                    data=(directory/'sdk-meta'/(source.name+'.txt')).read_bytes()
                else:
                    data=data.replace(b'\r\n',b'\n')
            file.write_bytes(data)
        check(clean)
        clean.rename(target)
print('Verified',len(manifest),'SDK files at',pin)

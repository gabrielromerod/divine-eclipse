"""Stage the simulated Mac input fixture only in a disposable Unity project."""
from pathlib import Path
from hashlib import sha256
import json
import sys
import tempfile


def stage(copy):
    project = Path(__file__).resolve().parent.parent/"Divine Eclipse"
    copy = copy.resolve(strict=True)
    if (copy == project or (copy/"Temp/UnityLockfile").exists()
            or not any(p.resolve() in copy.parents for p in (Path("/private/tmp"),Path(tempfile.gettempdir())))
            or copy.name!="peer-copy" or (copy/".git").exists()):
        raise ValueError("Use an inactive, disposable peer-copy under the system temporary directory")
    root = Path("Assets/Scripts/Menu")
    target = copy/root
    if target.resolve() != target:
        raise ValueError("Unexpected link")
    hook = target/"MenuController.cs"
    peer = target/"OnlinePeer.cs"
    source = Path(__file__).resolve().with_name("OnlinePeer.cs").read_bytes()
    if hook.is_symlink() or peer.is_symlink() or peer.exists() and peer.read_bytes()!=source:
        raise ValueError("Unexpected fixture")
    original = (project/root/hook.name).read_text()
    if hook.read_text()!=original or original.count("#if UNITY_EDITOR\n")!=2 or original.count("BeforeBoot")!=2:
        raise ValueError("Check the Menu hook and refresh the disposable copy")
    fixture = original.replace("#if UNITY_EDITOR\n","#if UNITY_EDITOR || UNITY_STANDALONE_OSX\n")
    peer.write_bytes(source)
    hook.write_text(fixture)
    print(json.dumps({"disposable":True,"releasePlayer":False,"injectedFiles":{
        path.name:sha256(path.read_bytes()).hexdigest() for path in (hook,peer)}},indent=2))


if __name__=="__main__":
    stage(Path(sys.argv[1]))

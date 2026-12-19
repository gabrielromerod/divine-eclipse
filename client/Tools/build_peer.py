"""Stage the native simulated QA peer in a disposable Unity project copy."""
from pathlib import Path
import shutil
import sys

root = Path(__file__).resolve().parents[2]
project = Path(sys.argv[1]).resolve()
if project.name != "peer-copy" or project.is_relative_to(root) or (project/"Temp/UnityLockfile").exists():
    raise SystemExit("Use a closed disposable peer-copy outside the checkout")
source = root/"client/Divine Eclipse"
for relative in ("ProjectSettings/ProjectSettings.asset", "Assets/Scripts/Menu/MenuController.cs"):
    path = project/relative
    if not path.resolve().is_relative_to(project) or path.samefile(source/relative):
        raise SystemExit("Invalid copy")
    body = path.read_text()
    if body != (source/relative).read_text():
        raise SystemExit("Refresh the QA copy first")
    if relative.endswith(".asset"):
        body = body.replace("productName: Divine Eclipse", "productName: Eclipse Peer")
        body = body.replace("Standalone: com.Unity-Technologies.URP-Blank", "Standalone: com.divineeclipse.peer")
        assert "Standalone: com.divineeclipse.peer" in body and "productName: Eclipse Peer" in body
    else:
        body = body.replace("#if UNITY_EDITOR\n", "#if UNITY_EDITOR || UNITY_STANDALONE_OSX\n")
        assert body.count("#if UNITY_EDITOR || UNITY_STANDALONE_OSX") == 2
    path.write_text(body)
hook = project/"Assets/Scripts/Menu/OnlinePeer.cs"
if hook.exists() or hook.is_symlink():
    raise SystemExit("Remove the previous fixture by refreshing the copy")
shutil.copyfile(Path(__file__).with_name(hook.name), hook)

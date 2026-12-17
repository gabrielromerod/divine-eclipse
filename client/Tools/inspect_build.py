"""Check a batch build's Unity log, BuildReport, scene list and executable together.

Run after JourneyBuild.Mac or JourneyBuild.Web. Pass the Unity project path and a
path to the log relative to that project. Prints a path-free JSON report.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re


def inspect(project, log, platform):
    data = (project / log).read_text(errors="replace")
    report = Path(os.environ.get("DE_BUILD_PROOF", project.parent.parent / "art/evidence/ui")) / f"{platform}-build.json"
    build = json.loads(report.read_text())
    output = project / build["artifact"]
    binary = (output / "Contents/MacOS/Divine Eclipse" if platform == "mac"
              else next((output / "Build").glob("*.wasm*")))
    digest = hashlib.sha256(binary.read_bytes()).hexdigest()
    scenes = ["Assets/Scenes/" + x + ".unity" for x in ["Menu", "SunTrial", "Arena_MVP"]]
    opened = set(re.findall(r"^Loaded scene '(Assets/Scenes/.*?\.unity)'", data, re.M))
    requested = set(re.findall(r"^Importing 'GUID: (\w+) - Path: Assets/", data, re.M))
    imported = set(re.findall(r"^Imported 'GUID: (\w+)' ->", data, re.M))
    failures = re.findall(
        r"^(?:.*: error CS\d+|Shader error|Error importing|Asset import failed|"
        r"Failed to import|Unhandled Exception|[\w.]+Exception:).*$", data, re.M | re.I)
    if failures or requested - imported:
        raise RuntimeError((failures[:5], sorted(requested - imported)))
    # A successful player build can still have stripped all variants of a
    # runtime effect. An incremental build may reuse a shader without a log.
    programs = {shader: int(count) for shader, count in re.findall(
        r"Serialized binary data for shader Hidden/Universal Render Pipeline/"
        r"(Bloom|GaussianDepthOfField|UberPost) in [^\n]+\n\s+\w+ \(total internal programs: (\d+)", data)}
    if any(count == 0 for count in programs.values()):
        raise RuntimeError(f"Prologue post-processing shader was stripped: {programs}")
    checks = {
        "successfulExit": "Application will exit with return code 0" in data,
        "buildMethodCompleted": f"Journey build passed {platform}" in data,
        "expectedScenesOpened": scenes == build["scenes"] and set(scenes) <= opened,
        "targetMatches": build["platform"] == {"mac": "StandaloneOSX", "web": "WebGL"}[platform],
        "success": build["result"] == "Succeeded" and build["errors"] == 0,
        "defaultMock": build["mockDefault"],
        "verifiedBinary": build["sha256"] == digest,
    }
    if not all(checks.values()):
        raise RuntimeError(checks)
    return dict(engine=build["engine"], target=build["platform"], sha256=digest,
                rebuiltLibrary="Rebuilding Library because the asset database could not be found!" in data,
                uniqueProjectImports=len(requested), matchedImports=len(requested & imported),
                importOrCompilerErrors=len(failures), buildWarnings=build["warnings"],
                prologueShaderPrograms=programs, checks=checks, cloudTokenUnavailable="Access token is unavailable" in data,
                servicesUnlinked="To use Unity's dashboard services" in data,
                nativeSymbolsSkipped="Native symbols will not be uploaded" in data)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("platform", choices=("mac", "web"))
    parser.add_argument("project", type=Path)
    parser.add_argument("log", type=Path)
    args = parser.parse_args()
    print(json.dumps(inspect(args.project, args.log, args.platform), indent=2))

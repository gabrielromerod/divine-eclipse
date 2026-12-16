"""Check the local arena evidence. No Unity settings or author assets are modified."""
import csv
import json
import re
import shutil
import sys
from pathlib import Path
from collections import Counter

from catalog import ROOT, UA, SRC, UNITY, CHECK, OUT, TMP, ROSTER, rel, write_json
from verify import git, digest, run, documents

BASE = "5dd0f6c"
PROJECT = UA.parent
DEST = CHECK / "Practice"
CLEAN = TMP / "Regression"
SAMPLE = CLEAN / "art/evidence/Practice"


def read(p):
    return json.loads(p.read_text())


def table(name):
    with (DEST / (name + ".csv")).open() as f:
        return list(csv.DictReader(f))


def scope():
    revision = git("rev-parse", BASE)
    run("git", "merge-base", "--is-ancestor", revision, "HEAD")
    fixed = {}
    groups = {
        "champions": [UNITY / "Characters", *(SRC / (n+".blend") for n in ROSTER)],
        "abilities": [UNITY / "VFX", UNITY / "UI/AbilityIcons", UNITY / "UI/Portraits"],
        "training": [UA / "Scenes/SunTrial.unity", UA / "Scenes/SunTrial.unity.meta",
                     UA / "Training", PROJECT / "ProjectSettings/EditorBuildSettings.asset"],
        "design": [ROOT / "docs/source", ROOT / "docs/07-economy.md", ROOT / "docs/glossary.md"],
        "services": [ROOT / "server", ROOT / "programs", UA / "Resources/Telemetry"]
    }
    for key, paths in groups.items():
        args = [rel(path) for path in paths]
        changed = git("diff", "--name-only", revision, "--", *args)
        assert not changed, changed
        fixed[key] = len(git("ls-tree", "-r", revision, "--", *args).splitlines())
    assert not git("diff", "--name-only", revision, "HEAD", "--", rel(PROJECT/"ProjectSettings"))
    for file in ("manifest.json", "packages-lock.json"):
        path = PROJECT / "Packages" / file
        packages = read(path)
        ui = packages["dependencies"].pop("com.unity.ui.test-framework")
        assert (ui if isinstance(ui,str) else ui["version"]) == "6.7.0"
        assert packages == json.loads(git("show", revision + ":" + rel(path)))
    paths = set(git("ls-files", "--", rel(UA)).splitlines())
    seen = {}
    for name in sorted(paths):
        path = ROOT / name
        if name.endswith(".meta"):
            guid = re.search(r"^guid: ([0-9a-f]{32})$", path.read_text(), re.M)[1]
            assert guid not in seen, (name,seen.get(guid))
            assert Path(str(path)[:-5]).exists(), path
            seen[guid] = name
        else:
            assert name + ".meta" in paths, name
            for parent in path.parents:
                if parent == UA:
                    break
                assert rel(parent) + ".meta" in paths, parent
    assert not list(UA.rglob("*.blend*"))
    assert all(p.startswith(rel(SRC)+"/") for p in git("ls-files","--","*.blend").splitlines())
    assert not git("ls-files","--others","--exclude-standard","--",rel(UA))
    assert not git("diff", "--name-only","HEAD","--",rel(UA),rel(PROJECT/"Packages"))
    report = dict(base=revision, protected=fixed, changedProtected=[], uniqueGUIDs=len(seen), missingMetadata=[],
                  packageAdded="com.unity.ui.test-framework@6.7.0",
                  sunTrialSHA256=digest(UA / "Scenes/SunTrial.unity"),
                  defaultScenesSHA256=digest(PROJECT / "ProjectSettings/EditorBuildSettings.asset"))
    write_json(DEST / "Scope.json", report)
    print(report)


def verify_source():
    revision = (CLEAN / "commit").read_text().strip()
    assert revision == git("rev-parse", revision)
    assert not git("diff", "--name-only", revision, "HEAD", "--",
                   rel(UA), rel(PROJECT/"Packages"), rel(PROJECT/"ProjectSettings"))
    return revision


def frames():
    locations = ["Center", "Greek altar", "Japanese altar", "Inca altar", "Egyptian altar",
                 "Greek event and boundary", "Japanese event and boundary", "Inca event and boundary",
                 "Egyptian event and boundary", "Final relic and boundary", "Whole map"]
    original = read(DEST / "BeforeFrames.json")
    sampled = read(SAMPLE / "EditorFrames.json")
    assert not original["practice"] and sampled["practice"]
    assert original["activeTriangles"] == 324802
    assert sampled["activeTriangles"] == read(DEST / "Placements.json")["activeTriangles"]
    for field in ("engine", "api", "gpu", "quality", "pipeline", "threading", "width",
                  "height", "warmups", "samples", "configuredRenderScale", "srpBatcher"):
        assert original[field] == sampled[field], field
    data = []
    for tag, scene in (("before",original),("practice",sampled)):
        assert scene["srpBatcher"] and scene["threading"] == "MultiThreaded"
        assert [v["name"] for v in scene["views"]] == locations
        for v in scene["views"]:
            samples = v["frames"]
            assert len(samples)==16 and v["debuggerFrames"]==1
            assert all(s["srpFlushes"] == v["srpBatches"] > 0 for s in samples), v["name"]
            bounds = []
            for k in ("triangles", "drawCalls", "srpDraws", "passes"):
                values = [f[k] for f in samples]
                assert min(values)>0
                bounds.extend([min(values),max(values)])
            data.append([tag, v["name"], *bounds, v["srpBatches"], v["staticBatches"],
                         v["dynamicBatches"], v["instancedMeshes"], v["hybridBatches"]])
    with (DEST / "Comparison.csv").open("w", newline="") as f:
        w = csv.writer(f,lineterminator="\n")
        w.writerow("arena,view,trisMin,trisMax,drawMin,drawMax,srpDrawMin,srpDrawMax,passMin,passMax,srpBatches,staticBatches,dynamicBatches,instancedMeshes,hybridBatches".split(","))
        w.writerows(data)
    shutil.copyfile(SAMPLE / "EditorFrames.json",DEST / "EditorFrames.json")
    print("Matched 2 scenes, 352 frames and 22 diagnostic captures", verify_source()[:7])


def gameplay():
    checks = {}
    for name in ("Rules", "Combat", "Encounters", "Session", "Field"):
        rows = (DEST/(name+".txt")).read_text().splitlines()
        assert rows and not any("FAIL" in line for line in rows),name
        checks[name] = sum(line.startswith("pass |") for line in rows)
    for file, count in (("Combat",128), ("PlayCasts",128)):
        casts = table(file)
        assert len(casts)==count
        assert all(list(row.values())[-1]=="pass" for row in casts)
        assert Counter(row["champion"] for row in casts) == Counter({g:8 for g in ROSTER})
        assert Counter(row["rivals"] for row in casts) == Counter({"3":64,"11":64})
        checks[file+"Actions"] = count
    guards = table("Guardians")
    assert len(guards)==49 and len({g["id"] for g in guards})==9
    for g in guards:
        boss = g["boss"]=="True"
        low,high = (8000,15000) if boss else (1500,4000)
        assert low<=int(g["triangles"])<=high and int(g["materials"])<=2 and int(g["atlas"])<=1024
        wanted = {"Idle","Attack","Run","HitReact","Death"}
        if boss:
            wanted.add("Special")
        assert {h["clip"] for h in guards if h["id"]==g["id"]}==wanted
    checks["creatureClips"] = len(guards)
    for mode,count in (("Open",1680),("Closed",1656),("Restored",1680)):
        nav = table("Practice"+mode)
        walks = table("Walk"+mode)
        assert len(nav)==len(walks)==count
        assert all(a["status"]=="PathComplete" for a in nav)
        assert all(a["result"]=="pass" for a in walks)
        assert {(a["start"],a["destination"]) for a in nav}=={(a["start"],a["end"]) for a in walks}
        checks["walk"+mode] = dict(routes=count,steps=sum(int(q["steps"]) for q in walks))
    assert len(table("Sites"))==141
    assert len(table("CornerWalks"))==30 and all(s["result"]=="pass" for s in table("CornerWalks"))
    gaps,solids = table("TraversalGaps"),table("TraversalSolids")
    assert len(gaps)>1000 and len(solids)>750
    assert not table("TraversalNarrow")
    assert all(s["result"]=="pass" and float(s["widthM"])>=1.499 for s in gaps)
    assert all(s["result"]=="pass" and int(s["blockedApproachesOf4"])==4 for s in solids)
    checks["movement"] = dict(sweeps=len(solids)*4,gaps=len(gaps),narrow=0,
                               minWidth=min(float(s["widthM"]) for s in gaps))
    runs = table("Journeys")
    actors = table("JourneysActors")
    assert len(runs)==8 and len(actors)==56
    assert all(row["pass"]=="True" and int(row["championHits"])>0 and int(row["bossKills"])>0 and
               float(row["minimumPrepHP"])>=1 for row in runs)
    assert all(int(a["regions"])==4 and int(a["casts"])>0 for a in actors)
    checks["patrol"] = dict(runs=len(runs),agents=len(actors),maxIdleSeconds=max(float(a["stationarySeconds"]) for a in actors))
    assert read(DEST/"UIStates.json")["summary"]["passed"]==1
    images = {p.stem for p in (OUT/"Practice/Map").glob("*.png")}
    expected = {place+view for place in ("Greek","Inca","Japanese","Egyptian")
                for view in ("TopDown","Isometric","Village","Altar","Sanctuary","Landmark")}
    expected.update(("TopDown","Isometric","EclipseIsometric","EclipseTopDown","EclipseSky",
                     "TopDownComparison","IsometricComparison","LandmarkComparison"))
    assert expected <= images,expected-images
    assert len(list((OUT/"Practice/Events").rglob("*.png")))==47
    write_json(DEST/"Gameplay.json",checks)
    print(checks)


def clean_import():
    revision=verify_source()
    log=CLEAN / "Clean.log"
    lines=log.read_text(errors="replace").splitlines()
    def line(key):
        return next(s for s in lines if key in s)
    result=line("DIVINE_ECLIPSE_IMPORT_OK")
    assert "return code 0" in line("Application will exit with return code")
    assert "Rebuilding Library" in line("asset database could not be found")
    refresh=float(re.search(r"Total: ([0-9.]+) seconds",line("InitialRefreshV2(ForceSynchronousImport)"))[1])
    bad=re.compile(r"(?i)(?:\berror\b|exception\b|aborting|failed to import|import failed|missing (script|reference))")
    failures=[s for s in lines if bad.search(s) and not s.startswith(("Importing ","[Licensing::"))]
    assert not failures,failures[:5]
    warnings=sorted({s.split(": A type")[0] for s in lines if s.startswith("Assets/") and ": warning " in s})
    art_warnings=[s for s in lines if "warning " in s.lower() and any(part in s for part in ("/Art/","/Visuals/","/Scripts/Arena/"))]
    assert not art_warnings,art_warnings[:3]
    notes=sorted({s.split(" - All")[0] for s in lines if s.startswith(("WARNING: Shader Unsupported:", "Shader Hidden/ChartRasterizerHardware"))})
    if any("[Licensing::Module] Error:" in s for s in lines):
        line("Successfully resolved entitlement details")
        notes.append("Token refresh failed. Unity resolved local entitlement details.")
    review=read(SAMPLE / "ImportReview.json")
    images=CLEAN / "art/renders/Practice/InArena"
    assert len(list(images.glob("*.png")))==16
    assert review["batch"] and review["missingScripts"]==0 and review["trainingEnabled"]
    assert review["clips"]==160 and review["releases"]==48 and len(review["instances"])==16
    assert review["activeTriangles"]==read(DEST/"Placements.json")["activeTriangles"]
    files={}
    for p in ("Sites.csv","ImportOpen.txt","ImportOpen.csv"):
        assert (SAMPLE/p).read_bytes()==(DEST/p).read_bytes(),p
        files[p]=digest(DEST/p)
    paths={m[1] for s in lines if (m:=re.match(r"Importing .*?Path: (Assets/[^']+)' with importer",s))}
    assert len(paths)>900
    shutil.copyfile(SAMPLE/"ImportReview.json",DEST/"ImportReview.json")
    shutil.copytree(images,OUT/"Practice/InArena",dirs_exist_ok=True)
    report=dict(revision=revision,unity=review["unity"],snapshot=["Assets","Packages","ProjectSettings"],
        newLibrary=True,initialRefreshSeconds=refresh,distinctAssetPaths=len(paths),exitCode=0,
        validation=result,importErrors=0,artWarnings=0,otherSourceWarnings=warnings,
        notices=notes,logSHA256=digest(log),matchesWorkingEditor=files)
    write_json(DEST/"CleanImport.json",report)
    print(result)


def builds():
    revision=verify_source()
    for label in ("Arena","Training"):
        filename=label+"Build.json"
        d=read(SAMPLE/filename)
        log=CLEAN/(label+".log")
        lines=log.read_text(errors="replace").splitlines()
        assert any("DIVINE_ECLIPSE_BUILD_OK "+label in s for s in lines)
        assert any("Application will exit with return code 0" in s for s in lines)
        assert d["result"]=="Succeeded" and d["errors"]==0 and d["platform"]=="StandaloneOSX"
        assert d["unchangedSceneList"] and d["packedScenes"]==[d["scene"]]
        assert not any("collision" in s.lower() and "warning" in s.lower() for s in lines)
        binary=CLEAN/rel(PROJECT)/d["app"]/"Contents/MacOS/Divine Eclipse"
        d["binary"]=run("file","-b",str(binary))
        assert "arm64" in d["binary"] and digest(binary)==d["executableSHA256"]
        d["revision"]=revision
        d["logSHA256"]=digest(log)
        write_json(DEST/filename,d)
        print(label,d["result"],d["errors"],d["warnings"],d["binary"])


if __name__=="__main__":
    for key in sys.argv[1:] or ["gameplay","scope","docs"]:
        {"gameplay":gameplay,"scope":scope,"import":clean_import,"builds":builds,
         "frames":frames,"docs":documents}[key]()

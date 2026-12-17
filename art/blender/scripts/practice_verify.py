"""Check the local arena evidence. No Unity settings or author assets are modified."""
import csv
import json
import os
import re
import shutil
import sys
from pathlib import Path
from collections import Counter

from catalog import ROOT, UA, SRC, UNITY, CHECK, OUT, TMP, ROSTER, NAMES, SLOTS, MVP, rel, rows, write_json
from verify import git, digest, run, documents

BASE = "5dd0f6c"
PROJECT = UA.parent
DEST = CHECK / "Practice"
CLEAN = Path(os.environ.get("DE_SNAPSHOT", TMP / "BakedPractice"))
SAMPLE = CLEAN / "art/evidence/Practice"
# Only four outcrop importer flags and three Editor checks changed after the
# profiling and training builds. A fresh run can use BakedPractice for all steps.
MEASURE = TMP / "Regression" if "DE_SNAPSHOT" not in os.environ and (TMP / "Regression/commit").is_file() else CLEAN
PROFILE = MEASURE / "art/evidence/Practice"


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
        "services": [ROOT / "server", ROOT / "programs", UA / "Resources/Telemetry", UA / "PlayerAuthentication"]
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
    seen = unity_metadata()
    report = dict(base=revision, protected=fixed, changedProtected=[], uniqueGUIDs=len(seen), missingMetadata=[],
                  packageAdded="com.unity.ui.test-framework@6.7.0",
                  sunTrialSHA256=digest(UA / "Scenes/SunTrial.unity"),
                  defaultScenesSHA256=digest(PROJECT / "ProjectSettings/EditorBuildSettings.asset"))
    write_json(DEST / "Scope.json", report)
    print(report)


def unity_metadata():
    """Check every tracked asset, directory and GUID without writing to the project."""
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
    return seen


def verify_source(directory=CLEAN):
    revision = (directory / "commit").read_text().strip()
    assert revision == git("rev-parse", revision)
    changes = set(git("diff", "--name-only", revision, "HEAD", "--",
                      rel(UA), rel(PROJECT/"Packages"), rel(PROJECT/"ProjectSettings")).splitlines())
    if changes and directory != CLEAN:
        assert revision == git("rev-parse", "678a919")
        meshes = {rel(UNITY/"Environment/Arena/Models"/f"DE_{region}_Outcrop.fbx.meta")
                  for region in ("Inca","Greek","Egyptian","Japanese")}
        validators = {rel(UA/"Editor/Art"/(script+".cs"))
                      for script in ("ArenaAssembly","PracticeDressing","PracticeReview")}
        assert changes == meshes | validators, changes
        for path in meshes:
            before = git("show", revision+":"+path)
            assert before.replace("preBakeConvexCollisionMesh: 0", "preBakeConvexCollisionMesh: 1") == git("show", "HEAD:"+path)
    else:
        assert not changes, changes
    return revision


def frames():
    locations = ["Center", "Greek altar", "Japanese altar", "Inca altar", "Egyptian altar",
                 "Greek event and boundary", "Japanese event and boundary", "Inca event and boundary",
                 "Egyptian event and boundary", "Final relic and boundary", "Whole map"]
    original = read(DEST / "BeforeFrames.json")
    sampled = read(PROFILE / "EditorFrames.json")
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
    shutil.copyfile(PROFILE / "EditorFrames.json",DEST / "EditorFrames.json")
    print("Matched 2 scenes, 352 frames and 22 diagnostic captures", verify_source(MEASURE)[:7])


def populated():
    revision=verify_source(MEASURE)
    source=PROFILE/"Populated.csv"
    with source.open() as f:
        rows=list(csv.DictReader(f))
    assert len(rows)==600
    images=MEASURE/"art/renders/Practice/Populated"
    proof=OUT/"Practice/Populated"
    proof.mkdir(parents=True,exist_ok=True)
    for location in ("Spawn","Greek","Japanese","Inca","Egyptian"):
        subset=[r for r in rows if r["location"]==location]
        assert [int(r["sample"]) for r in subset]==list(range(1,121))
        assert all(r["pipeline"]=="Mobile_RPAsset" and int(r["triangles"])>0 and
                   int(r["draws"])>0 and int(r["srpFlushes"])>0 for r in subset)
        if location!="Spawn":
            assert all(int(r["activeModels"])>=13 for r in subset)
            assert int(subset[-1]["starts"])>0 and int(subset[-1]["damageEvents"])>0
        for key in (28,78):
            name=location+str(key)+".png"
            with (images/name).open("rb") as f:
                assert f.read(24).hex().endswith("0000078000000438"),name
            shutil.copyfile(images/name,proof/name)
    shutil.copyfile(source,DEST/source.name)
    print("Validated 600 populated camera samples, 10 captures",revision[:7])


def tuning():
    # Compare the actual serialized ScriptableObject export, not the initializer.
    from math import isclose
    def numeric(group, pairs):
        for k,expected in pairs.items():
            assert isclose(group[k],expected,abs_tol=.00001),(k,group[k],expected)
    cfg=read(DEST/"Tuning.json")
    c=cfg["combat"]
    defs=list(rows("04-pantheons-and-champions.md"))
    by_key={r[0]:r[1:] for r in defs}
    classes=("Tank","Assassin","Mage","Support")
    regions=("Greek","Japanese","Inca","Egyptian")
    stats=["Maximum health (HP)","Basic damage","Attacks per second","Speed (m/s)","Basic attack range (m)"]
    for i,s in enumerate(c["classes"]):
        assert s["role"]==i and by_key["Attribute"][i]==classes[i]
        numeric(s,dict(zip(("hp","damage","frequency","speed","range"),
                           (float(by_key[key][i].replace(",","")) for key in stats))))
    assert [int(r[1]) for r in defs if len(r)==3 and r[0].isdigit()]==cfg["progression"]["thresholds"]==[0,100,250,450,700]
    numeric(cfg["progression"],dict(levelBonus=.1,discovery=40,elimination=100,minor=20,firstBuff=30,boss=120,
            buffReduction=.15,buffSeconds=60,respawn=90,blessingSeconds=90,strength=.1,healing=.1,vitality=.1,resistance=.1))
    numeric(c,dict(defaultRivals=11,castRange=12,areaRadius=3,ultimateRadius=5))
    climate=cfg["climate"]
    numeric(climate,dict(ticksPerSecond=30,preparation=300,duration=900,sandSpeed=.8,stormDamage=.02,
            lightningDamage=.08,eventInterval=90,warning=5,fog=20,closure=15,sandstorm=20,coverReveal=2))
    schedule=[(int(r[0]),float(r[1].split()[0]),float(r[2].removesuffix("%"))) for r in
              rows("05-map-and-eclipse.md") if r[0].isdigit()]
    assert schedule==list(zip(climate["minutes"],climate["radius"],[round(100*rate,4) for rate in climate["eclipseDamage"]]))
    assert len(schedule)==6 and [s[1] for s in schedule]==[113,73,53,33,16,4]
    mvp={(r[0],r[1]):r[2:] for r in defs if len(r)==4 and r[0] in MVP}
    assert len(mvp)==16 and len(c["roster"])==16 and {k["id"] for k in c["roster"]}==set(ROSTER)
    for kit in c["roster"]:
        hero=kit["id"]
        assert (regions[kit["region"]],classes[kit["role"]])==ROSTER[hero]
        base=c["classes"][kit["role"]]
        assert len(kit["actions"])==4
        for slot,a in zip(SLOTS,kit["actions"]):
            assert a["name"]==NAMES[hero,slot] and 0<a["release"]<a["cooldown"]
            if slot=="Basic":
                numeric(a,dict(damage=base["damage"],cooldown=1/base["frequency"]))
            if hero in MVP:
                rule,interval=mvp[hero,a["name"]]
                desc=[int(n) for n in re.findall(r"[0-9]+",rule)]
                values=[a[k] for k in ("damage","heal","shield","selfHeal") if a[k]>0]
                assert desc==values,(hero,a["name"],desc,values)
                numeric(a,dict(cooldown=float(interval.split()[0])))
    return dict(classes=4,actions=64,approvedMvpValues=len(mvp),milestones=len(schedule),
                settingsSHA256=digest(UNITY/"Environment/Arena/DE_Practice.asset"),exportSHA256=digest(DEST/"Tuning.json"))


def gameplay():
    checks = {}
    for name in ("Rules", "Combat", "Encounters", "Session", "Field"):
        rows = (DEST/(name+".txt")).read_text().splitlines()
        assert rows and not any("FAIL" in line for line in rows),name
        checks[name] = sum(line.startswith("pass |") for line in rows)
    assert checks == dict(Rules=45,Combat=169,Encounters=139,Session=43,Field=18), checks
    checks["tuning"]=tuning()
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
    sites=table("Sites")
    spawns={s["site"] for s in sites if s["role"]=="Spawn"}
    assert len(spawns)==12 and len(sites)==143
    for region in ("Greek","Japanese","Inca","Egyptian"):
        roles=Counter(s["role"] for s in sites if s["region"]==region)
        for kind,n in dict(Minor=2,Buff=1,Boss=1,Gold10G=2,Gate=2,Altar=1,Landmark=1,Sanctuary=1,Village=1).items():
            assert roles[kind]==n,(region,kind,roles[kind])
    for mode,count in (("Open",1704),("Closed",1680),("Restored",1704)):
        nav = table("Practice"+mode)
        walks = table("Walk"+mode)
        assert len(nav)==len(walks)==count
        assert all(a["status"]=="PathComplete" for a in nav)
        assert all(a["result"]=="pass" for a in walks)
        goals={s["site"] for s in sites if mode!="Closed" or s["role"]!="Pass"}
        pairs={(a,b) for a in spawns for b in goals if a!=b}
        assert len(pairs)==count
        assert {(a["start"],a["destination"]) for a in nav}=={(a["start"],a["end"]) for a in walks}==pairs
        summary=(DEST/("Practice"+mode+".txt")).read_text()
        assert summary.startswith("(160.00, 7.82, 160.00)") and summary.strip().endswith("0 flags")
        checks["walk"+mode] = dict(routes=count,steps=sum(int(q["steps"]) for q in walks))
    assert table("PracticeOpen")==table("PracticeRestored")
    graph=read(UNITY/"Environment/Arena/DE_Eclipse_Layout.json")
    assert 2*graph["halfSize"]==160 and len(graph["roads"])==153
    assert [s["id"] for s in graph["sites"]]==[s["site"] for s in sites]
    paths={}
    for road in graph["roads"]:
        a,b=road["start"],road["end"]
        assert a!=b and road["width"]>=1.5
        paths.setdefault(a,set()).add(b)
        paths.setdefault(b,set()).add(a)
    seen=set()
    fringe={0}
    while fringe:
        i=fringe.pop()
        seen.add(i)
        fringe.update(paths[i]-seen)
    assert seen==set(paths) and sum(map(len,paths.values()))==2*len(graph["roads"])
    ends=[sites[i]["site"] for i,neighbors in paths.items() if len(neighbors)==1]
    assert ends==["Greek.Landmark.temple"],ends
    gates=table("Exits")
    assert {g["location"] for g in gates if g["type"]=="trail"}=={sites[i]["site"] for i in paths}
    decks=[int(g["connections"]) for g in gates if g["type"]=="platform"]
    stairs=[int(g["connections"]) for g in gates if g["type"]=="stairs"]
    assert len(decks)==9 and min(decks)>=2 and stairs==[2]*6
    seams=table("Seams")
    assert {s["crossing"] for s in seams}=={"pass","solid nearby","perimeter"}
    delta=max(float(s["absDifference"]) for s in seams)
    assert delta<.002
    checks["layout"]=dict(trails=len(graph["roads"]),nodes=len(seen),terminalLandmarks=ends,
                          deadEnds=0,platforms=len(decks),minExits=min(decks),stairs=len(stairs),
                          seams=len(seams),crossings=sum(s["crossing"]=="pass" for s in seams),maxHeightErrorM=delta)
    assert len(table("CornerWalks"))==30 and all(s["result"]=="pass" for s in table("CornerWalks"))
    gaps,solids = table("TraversalGaps"),table("TraversalSolids")
    assert len(gaps)>1000 and len(solids)>750
    assert not table("TraversalNarrow")
    assert all(s["result"]=="pass" and float(s["widthM"])>=1.499 for s in gaps)
    assert all(s["result"]=="pass" and int(s["blockedApproachesOf4"])==4 for s in solids)
    alignment=table("SolidAlignment")
    assert len(alignment)==len(solids) and all(r["renderer"] for r in alignment)
    assert Counter(s["solid"] for s in alignment)==Counter(s["solid"] for s in solids)
    assert all(int(s["samples"])>0 or float(s["clearanceM"])>=2 for s in alignment)
    assert all(int(s["samples"])==int(s["insideBase"]) or s["maxExposedDistanceM"] for s in alignment)
    furthest=max(float(s["maxExposedDistanceM"] or 0) for s in alignment)
    assert furthest<=.2,furthest
    checks["alignment"]=dict(samples=sum(int(r["samples"]) for r in alignment),
                            abovePlayer=sum(not int(r["samples"]) for r in alignment),
                            insideBase=sum(int(r["insideBase"]) for r in alignment),maxExposedM=furthest)
    checks["movement"] = dict(sweeps=len(solids)*4,gaps=len(gaps),narrow=0,
                               minWidth=min(float(s["widthM"]) for s in gaps))
    shortcut=next(s for s in gaps if s["left"]=="Southern path toward Inca")
    assert float(shortcut["widthM"])>=1.5 and shortcut["right"]=="both directions"
    bakes=table("MeshBakes")
    assert all(s["prebaked"]=="True" for s in bakes)
    checks["meshInstances"]=sum(int(s["instances"]) for s in bakes)
    runs = table("Journeys")
    actors = table("JourneysActors")
    assert len(runs)==8 and len(actors)==56
    assert all(row["pass"]=="True" and int(row["championHits"])>0 and int(row["bossKills"])>0 and
               float(row["minimumPrepHP"])>=1 for row in runs)
    assert all(int(a["regions"])==4 and int(a["casts"])>0 for a in actors)
    checks["patrol"] = dict(runs=len(runs),agents=len(actors),maxIdleSeconds=max(float(a["stationarySeconds"]) for a in actors))
    retreats = table("RingRetreat")
    radii = {540:53, 660:33, 780:16, 885:5.5}
    assert len(retreats)==len({(r["rival"],r["start"]) for r in retreats})==256
    assert Counter((r["rival"],int(r["second"])) for r in retreats)==Counter(
        {(champion,second):4 for champion in ROSTER for second in radii})
    for r in retreats:
        start = int(r["second"])
        assert r["pass"]==r["retreat"]=="True" and float(r["hpLost"])>0
        assert float(r["initialDistance"])>float(r["initialRadius"])==radii[start]
        assert float(r["entryDistance"])<=float(r["entryRadius"])<radii[start]
        assert abs(float(r["secondsToSafety"])-int(r["ticksToSafety"])/30)<.001
        if start==885:
            assert float(r["secondsToSafety"])<float(r["firstHitSeconds"])<15
    hits = [float(r["firstHitSeconds"]) for r in retreats if r["firstHitSeconds"]]
    assert len(hits)==64
    checks["ringRetreat"] = dict(approaches=len(retreats),finalHits=len(hits),
        slowestEntry=max(float(r["secondsToSafety"]) for r in retreats),latestFirstHit=max(hits))
    assert read(DEST/"UIStates.json")["summary"]["passed"]==1
    images = {p.stem for p in (OUT/"Practice/Map").glob("*.png")}
    expected = {place+view for place in ("Greek","Inca","Japanese","Egyptian")
                for view in ("TopDown","Isometric","Village","Altar","Sanctuary","Landmark")}
    expected.update(("TopDown","Isometric","EclipseIsometric","EclipseTopDown","EclipseSky",
                     "TopDownComparison","IsometricComparison","LandmarkComparison"))
    assert expected <= images,expected-images
    assert len(list((OUT/"Practice/Events").rglob("*.png")))==47
    events=read(DEST/"EventPreviews.json")
    assert len(events["frames"])==47 and all((ROOT/p).exists() for p in events["frames"])
    assert [r["requested"] for r in events["rings"]]==[113,73,53,33,16,4]
    assert all(r["absoluteError"]<.11 for r in events["rings"])
    assert len(events["weather"])==4 and all(r["warningSeconds"]==5 and r["stoppedDelta"]==0 for r in events["weather"])
    assert len(events["captures"])==5 and all(c["resetDelta"]==0 and c["walkableSamples"]==9 for c in events["captures"])
    for file,n,threshold in (("Sightlines",19,1),("CaptureSightlines",5,.98)):
        items=read(DEST/(file+".json"))["items"]
        assert len(items)==n and all(s["fraction"]>=threshold for s in items)
        checks[file]=min(s["fraction"] for s in items)
    moving=table("Ambient")
    assert len(moving)==30 and all(s["pass"]=="True" and int(s["pixelsChanged"])>0 and
        (OUT/"Practice/Ambient"/(s["region"]+s["mode"]+".png")).is_file() for s in moving)
    checks["movingGroups"]=len(moving)
    training=read(DEST/"TrainingRegression.json")
    assert training["bestUnchanged"] and len(training["readings"])==11 and training["pausedFrames"]>=18
    write_json(DEST/"Gameplay.json",checks)
    print(checks)


def player():
    smoke=read(DEST/"MacPlayer.json")
    build=read(DEST/"ArenaBuild.json")
    assert smoke["exitCode"]==smoke["exceptionsOrErrors"]==0
    assert smoke["playerSHA256"]==build["executableSHA256"] and smoke["revision"]==build["revision"]
    app_log=CLEAN/"App.log"
    if app_log.exists():
        assert digest(app_log)==smoke["logSHA256"]
    if "localCopy" in smoke:
        copy = smoke["localCopy"]
        candidate = ROOT / copy["path"]
        assert candidate in (PROJECT / build["app"], PROJECT / "Build/PresentationPolish/Divine Eclipse.app",
                             PROJECT / "Build/PresentationGrounded/Divine Eclipse.app")
        assert copy["exitCode"] == 0
        original = CLEAN / rel(PROJECT / build["app"])
        if original.is_dir() and candidate.is_dir():
            def bundle(app):
                return {p.relative_to(app):digest(p) for p in app.rglob("*") if p.is_file()}
            files = bundle(candidate)
            assert len(files)==copy["matchingEntries"] and files==bundle(original)
            assert smoke["playerSHA256"] in files.values()
            print("Identical local app entries",len(files))
    print("Standalone observations match arena binary", smoke["revision"][:7])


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
    for p in ("Sites.csv","ImportOpen.txt","ImportOpen.csv","MeshBakes.csv"):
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
    for label in ("Arena","Training"):
        directory=CLEAN if label=="Arena" else MEASURE
        revision=verify_source(directory)
        filename=label+"Build.json"
        d=read(directory/"art/evidence/Practice"/filename)
        log=directory/(label+".log")
        lines=log.read_text(errors="replace").splitlines()
        assert any("DIVINE_ECLIPSE_BUILD_OK "+label in s for s in lines)
        assert any("Application will exit with return code 0" in s for s in lines)
        assert d["result"]=="Succeeded" and d["errors"]==0 and d["platform"]=="StandaloneOSX"
        assert d["unchangedSceneList"] and d["packedScenes"]==[d["scene"]]
        assert not any("Pre-baked collision is disabled" in s for s in lines)
        counts = tuple(d[k] for k in ("environmentMeshes","championMeshes","guardianMeshes","abilityIcons"))
        # Include the foundation meshes referenced only by the baked colliders.
        models = {r["asset"] for r in read(DEST/"Placements.json")["placement"]}
        models.update(r["asset"] for r in table("MeshBakes"))
        assert all(k.startswith("Assets/Art/Environment/Arena/") and k.endswith(".fbx") for k in models)
        assert counts == ((len(models),16,9,64) if label=="Arena" else (0,0,0,0)),counts
        d["notices"]=[]
        if any("To use Unity's dashboard services" in s for s in lines):
            d["notices"].append("Project ID unavailable to Unity Services in the isolated build.")
        if any("Access token is empty. Native symbols" in s for s in lines):
            d["notices"].append("No Unity Cloud credentials for native symbol upload.")
        binary=directory/rel(PROJECT)/d["app"]/"Contents/MacOS/Divine Eclipse"
        d["binary"]=run("file","-b",str(binary))
        assert "arm64" in d["binary"] and digest(binary)==d["executableSHA256"]
        d["revision"]=revision
        d["logSHA256"]=digest(log)
        write_json(DEST/filename,d)
        print(label,d["result"],d["errors"],d["warnings"],d["binary"])


if __name__=="__main__":
    from presentation_verify import scope as presentation_scope
    for key in sys.argv[1:] or ["gameplay","scope","docs"]:
        {"gameplay":gameplay,"scope":presentation_scope,"legacy-scope":scope,"import":clean_import,"builds":builds,
         "frames":frames,"populated":populated,"player":player,"docs":documents}[key]()

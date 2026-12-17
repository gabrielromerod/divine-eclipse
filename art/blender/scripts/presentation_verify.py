"""Check the presentation pass against the last main revision, using saved observations."""
from collections import Counter
import csv
from itertools import product
import json
import sys

from catalog import CHECK, CLIPS, MVP, OUT, ROOT, ROSTER, SLOTS, UA, UNITY, icon, rel, speed, vfx, write_json
from practice_verify import PROJECT, DEST, read, table, unity_metadata
from verify import git, digest

BASE = "e3036ee2"
PROOF = CHECK / "Presentation"
SHOTS = OUT / "Presentation"
PRESETS = {"Mobile": "Mobile", "Web": "Mobile", "Desktop": "PC"}


def rows(name):
    with (PROOF / (name + ".csv")).open() as stream:
        return list(csv.DictReader(stream))


def before(file):
    return json.loads(git("show", BASE + ":" + rel(file)))


def compare_layout():
    # Adding two junctions changes the exported ordinal suffixes. Compare the
    # actual locations, geometry and endpoints, including multiplicities.
    layout = UNITY / "Environment/Arena/DE_Eclipse_Layout.json"

    def outside(data):
        nodes = [(s["region"], s["kind"], s["point"]["x"], s["point"]["z"],
                  s["y"], s["radius"]) for s in data["sites"]]
        roads = [(nodes[r["start"]], nodes[r["end"]], r["width"]) for r in data["roads"]]
        return (Counter(n for n in nodes if n[0] != 2),
                Counter(r for r in roads if r[0][0] != 2 and r[1][0] != 2))

    sites, roads = outside(read(layout))
    assert (sites, roads) == outside(before(layout))
    preserved = {}
    for region in ("Greek", "Japanese", "Egyptian", "Eclipse"):
        source = UA / "Editor/Art" / f"DE_{region}_Scenery.json"
        spots = read(source)["spots"]
        previous = before(source)["spots"]
        for spot in previous:
            spots.remove(spot)
        assert len(spots) == 1 and spots[0]["id"].endswith(("Wings", "CherryDrift")), spots
        preserved[region] = dict(unchanged=len(previous), addition=spots[0]["id"])
    return dict(sites=sum(sites.values()), roads=sum(roads.values()), dressing=preserved)


def verify_emblems():
    # The basic emblem is shared by the icon and actor-independent particle seal.
    # Check that palette changes in serialized effects stop at the color field.
    andes = [name for name, (realm, role) in ROSTER.items() if realm == "Inca"]
    icons = {icon(name, slot) for name in andes for slot in SLOTS}
    icons.add(icon("Raijin", "Basic"))
    def seal(name, slot):
        return vfx(name, slot).parent / f"DE_{name}_{slot}_Seal.png"
    seals = {seal("Raijin", "Basic"), seal("Inti", "Basic"), seal("Viracocha", "H1")}
    effects = {vfx(name, slot) for name in andes for slot in SLOTS}
    revised = {ROOT / f for f in git("diff", "--name-only", BASE, "--", rel(UNITY / "VFX"),
                                        rel(UNITY / "UI/AbilityIcons")).splitlines()}
    assert revised == icons | seals | effects, revised ^ (icons | seals | effects)
    for prefab in effects:
        delta = git("diff", "-U0", BASE, "--", rel(prefab))
        edits = [s[1:].lstrip() for s in delta.splitlines() if s.startswith(("+", "-"))
                 and not s.startswith(("---","+++"))]
        assert edits and all(s.startswith("maxColor:") for s in edits), prefab
    previews = UA / "Editor/Art/AbilityPreviews.json"
    def inputs(items):
        return [{k:v for k,v in x.items() if k not in ("accent","light")} for x in items["items"]]
    assert inputs(read(previews)) == inputs(before(previews))
    return dict(icons=len(icons), seals=len(seals), recoloredEffects=len(effects),
                changedEffectGeometryOrTiming=0)


def scope():
    revision = git("rev-parse", BASE)
    git("merge-base", "--is-ancestor", revision, "HEAD")
    groups = {
        "programsAndServer": [ROOT / p for p in ("server", "programs", "backend")],
        "site": [ROOT / p for p in ("web", "landing", "presentation", "site")],
        "simulation": [*(UA / "Scripts/Arena").rglob("*.cs"), UNITY / "Environment/Arena/DE_Practice.asset",
                       DEST / "Tuning.json", UA / "Editor/Art/Roster.json"],
        "training": [UA / "Scenes/SunTrial.unity", UA / "Training", UA / "Settings/TrainingPanel.asset",
                     PROJECT / "ProjectSettings/EditorBuildSettings.asset"],
        "services": [UA / "PlayerAuthentication", UA / "Resources/Telemetry", PROJECT / "Packages"],
        "design": [ROOT / "docs/source", ROOT / "docs/glossary.md", *sorted((ROOT / "docs").glob("0*.md")),
                   ROOT / "docs/10-reconnection-and-failures.md"],
    }
    protected = {}
    for category, paths in groups.items():
        args = [rel(p) for p in paths]
        changes = git("diff", "--name-only", revision, "--", *args)
        assert not changes, changes
        protected[category] = len(git("ls-tree", "-r", revision, "--", *args).splitlines())
    # This also covers future teammate-owned directories not yet on main.
    permitted = ("docs/art/", "docs/decisions/2026-12-16-presentation-polish.md",
                 "docs/README.md", "docs/11-open-items.md", "README.md", "art/",
                 rel(PROJECT / "ArenaTools") + "/", rel(PROJECT / "ProjectSettings/QualitySettings.asset"),
                 *(rel(UA / p) + "/" for p in ["Art", "Editor/Art", "Scripts/Visuals", "Settings"]),
                 rel(UA / "Scripts/Arena/UI/Practice.uss"), rel(UA / "Scenes/Arena_MVP.unity"),
                 rel(UA / "Scenes/Arena_MVP") + "/")
    changes = git("diff", "--name-only", revision, "HEAD").splitlines()
    outside = [p for p in changes if not p.startswith(permitted)]
    assert not outside, outside
    metadata = unity_metadata()
    result = dict(base=revision, protected=protected, changedProtected=outside,
                  uniqueGUIDs=len(metadata), missingMetadata=[], unchangedPackages=True,
                  sunTrialSHA256=digest(UA / "Scenes/SunTrial.unity"),
                  defaultScenesSHA256=digest(PROJECT / "ProjectSettings/EditorBuildSettings.asset"),
                  tuningSHA256=digest(UNITY / "Environment/Arena/DE_Practice.asset"),
                  otherRegions=compare_layout(), displayEdits=verify_emblems())
    write_json(PROOF / "Scope.json", result)
    print("Unchanged simulation, design and services.", len(metadata), "unique GUIDs.", result["otherRegions"])


def max_abs(samples, field):
    return max(abs(float(r[field])) for r in samples if r[field])


def terraces_and_keys():
    # The ridge check places every kit in both observer roles on the actual ground.
    ground, curves = rows("HighGround"), rows("AnimationKeys")
    assert len(ground) == 192 and len(curves) == 160
    assert Counter((r["observer"], r["control"]) for r in ground) == {
        pair: 6 for pair in product(ROSTER, ("AI", "human"))}
    for name in ROSTER:
        samples = [r for r in ground if r["observer"] == name]
        for control in ("human", "AI"):
            heights = [round(float(r["y"]), 3) for r in samples if r["control"] == control]
            assert heights == [0, 0, 2.4, 4.8, 7.2, 7.369]
        for k in ("basicM", "h1M", "h2M", "ultimateM", "speedMps"):
            assert len({r[k] for r in samples}) == 1
        for r in samples:
            high = float(r["y"]) >= 1.25
            assert r["high"] == r["visibleAt21"] == r["visibleAt24"] == str(high)
            assert r["sightM"] == ("24" if high else "19")
            assert r["visibleAt19"] == "True" and r["visibleAt25"] == r["visibleInCoverAt1"] == "False"
            assert float(r["speedMps"]) == speed(name)
        clips = {c["name"]: c for c in read(CHECK / (name + "-Unity.json"))["clips"]}
        assert set(clips) == {r["clip"] for r in curves if r["actor"] == name} == set(CLIPS)
        for row in (r for r in curves if r["actor"] == name):
            assert row["compression"] == "KeyframeReduction" and int(row["fps"]) == 30
            assert int(row["frames"]) == clips[row["clip"]]["frames"]
            assert (float(row["rotationError"]),float(row["positionError"]),float(row["scaleError"])) == (.025,.01,.01)
            assert 0 < int(row["storedKeys"]) < int(row["denseReferenceKeys"]) == int(row["frames"]) * int(row["floatCurves"])
    print(len(ground), "vision comparisons,", sum(int(c["storedKeys"]) for c in curves), "keys across", len(curves), "clips.")


def surface_fit():
    passes = []
    groups = {
        "columns": {"DE_Greek_Peristyle","DE_Greek_RuinedShaft"},
        "posts": {"DE_Eclipse_Sanctuary.Column"},
        "trees": {"DE_Greek_OliveTree","DE_Japanese_Sakura"}
    }
    for source in ("Before/GroundedSweeps","Before/ColumnFit","GroundedSweeps"):
        contacts = rows(source)
        for r in contacts:
            assert int(r["total"]) == sum(int(r[k]) for k in
                ("offNavOrNoFloor","initialOverlap","otherHit","noContact","contacts"))
            assert bool(r["maxGapM"]) == (int(r["contacts"]) > 0)
        count = sum(int(r["contacts"]) for r in contacts)
        peaks = {k:max_abs([r for r in contacts if r["solid"] in models],"maxGapM") for k,models in groups.items()}
        passes.append(dict(source=source+".csv",solids=len(contacts),contacts=count,
                           sampled=sum(int(r["contacts"])>0 for r in contacts),maxM=max_abs(contacts,"maxGapM"),**peaks))
    first, intermediate, last = passes
    assert last["maxM"] < .05 and last["columns"] < first["columns"] and last["posts"] < first["posts"]
    assert last["trees"] < intermediate["trees"] and last["contacts"] >= first["contacts"]
    assert Counter(r["solid"] for r in contacts) == Counter(r["solid"] for r in table("TraversalSolids"))
    original, current = (json.loads(git("show", "cde116b0:" + rel(DEST / "Placements.json"))),
                         read(DEST / "Placements.json"))
    def renderers(data):
        return {p["hierarchy"]:{k:v for k,v in p.items() if k!="colliders"} for p in data["placement"]}
    assert renderers(original) == renderers(current)
    assert not git("diff","--name-only","cde116b0","--",rel(UA/"Scenes/Arena_MVP"))
    assert len({r["start"] for r in table("PracticeOpen")}) == 12
    assert (DEST/"PracticeOpen.csv").read_bytes() == (DEST/"PracticeRestored.csv").read_bytes()
    write_json(PROOF/"SurfaceFit.json",dict(prior="cde116b0",renderers=len(renderers(current)),
        changedVisualProperties=0,bakedFilesChanged=0,passes=passes))
    print(last["contacts"], "grounded contacts,", last["maxM"], "m maximum. Renderer bindings preserved.")


def creature_travel():
    # Test the same mesh at both speeds when it appears in two camp types.
    cfg = read(DEST / "Tuning.json")["combat"]
    jobs = {(pack[key], kind) for pack in cfg["wildlife"]
            for key, kind in (("first","Minor"),("second","Minor"),("buff","Buff"),("boss","Boss"))}
    assert len(jobs) == 13
    sites = {"court": (8,-11), "stairs": (9,-32.58), "incline": (6.15,-32.45)}
    def check(source, odd=False):
        cases = rows(source)
        wanted = set(product(jobs, sites, (-1,1), range(int(odd), 85, 2)))
        for case in cases:
            role, direction, frame = case["camp"], int(case["direction"]), float(case["frame"])
            wanted.remove(((case["actor"],role),case["surface"],direction,frame*2))
            velocity = cfg[role.lower()]["speed"]
            assert abs(float(case["speed"]) - velocity) < .0001
            x,z = sites[case["surface"]]
            assert abs(float(case["x"]) - x) < .0001
            assert abs(float(case["z"]) - z - direction*velocity*(frame-21)/30) < .0001
            assert float(case["lowestGapMm"]) <= float(case["lowestPadMm"])
        assert not wanted
        return cases

    raw, tilted = (check("Before/" + stem) for stem in ("Travel", "TiltCorrection"))
    revised, between = check("Travel"), check("HalfSteps", True)
    def failures(items):
        return [r for r in items if float(r["lowestGapMm"]) < -.5 or float(r["lowestPadMm"]) > .5]
    assert len(failures(raw)) == 398
    assert len(failures(tilted)) == 3 and {r["actor"] for r in failures(tilted)} == {"Scarab"}
    assert not failures(revised + between)
    summary = []
    for actor, role in sorted(jobs):
        def select(group):
            return [r for r in group if (r["actor"],r["camp"]) == (actor,role)]
        body = select(revised + between)
        summary.append(dict(actor=actor, camp=role, speed=float(body[0]["speed"]), samples=len(body),
                            baselineIssues=len(failures(select(raw))), correctedIssues=len(failures(body)),
                            minVertexMm=min(float(r["lowestGapMm"]) for r in body),
                            maxSupportMm=max_abs(body, "lowestPadMm")))
    write_json(PROOF/"CreatureTravel.json", summary)
    print(len(revised)+len(between), "moving creature poses,", len(jobs), "rig and role pairs.")


def storm_trace():
    """Check exposure, a frozen tick, shelter and the independent scheduled hit."""
    samples = rows("Storm")
    assert [int(s["tick"]) for s in samples] == [*range(7), 6, 6, 6, 6, *range(7, 62), 2700]
    assert all(s["charged"] == "True" for s in samples)
    assert samples[6:11] == [samples[6]] * 5
    ticks = {int(s["tick"]): s for s in samples}
    cap = float(ticks[0]["hp"])
    per_tick = cap * .02 / 30
    exposed = [ticks[t] for t in range(31)]
    assert all(s["trail"] == "False" for s in exposed)
    assert {s["phase"] for s in exposed} == {"Telegraph", "Contact", "Sparks", "Wind"}
    assert all(abs(float(s["hp"]) - (cap - t * per_tick)) < .003 for t, s in enumerate(exposed))
    first = next(t for t, s in enumerate(exposed) if s["phase"] == "Contact")
    assert all(int(s["thunder"]) == int(t >= first) for t, s in enumerate(exposed))
    for t in range(31, 61):
        s = ticks[t]
        assert s["trail"] == "True" and s["phase"] == "Clear" and int(s["triangles"]) == 0
        assert s["hp"] == ticks[30]["hp"] and int(s["thunder"]) == 1
    assert float(ticks[61]["hp"]) == 1 and ticks[61]["trail"] == "False"
    hit = ticks[90 * 30]
    assert hit["phase"] == "Contact" and hit["thunder"] == "2"
    assert abs(float(hit["hp"]) - (cap * .92 - per_tick)) < .003
    for image in ("Boundary", "PlayFlash", "PlayContact", "PlaySparks", "PlayTrail", "Scheduled"):
        assert (SHOTS / "Storm" / (image + ".png")).is_file()
    playback = (PROOF / "StormPlayback.txt").read_text().splitlines()
    assert playback[-1] == "Finished with 0 failures" and sum(l.startswith("PASS ") for l in playback) == 9
    print(len(samples), "storm observations including four frozen samples and one scheduled hit.")


def motion():
    terraces_and_keys()
    creature_travel()
    creatures = {g["id"] for g in table("Guardians")}
    actors = set(ROSTER).union(creatures)
    assert len(creatures) == 9 and len(actors) == 25
    supports, rest, stairs = (rows(k) for k in ("Supports", "Rest", "Stairs"))
    assert len(supports) == 25 and {s["actor"] for s in supports} == actors
    assert len(rest) == 744 and len(stairs) == 1184
    assert max_abs(rest, "gapMm") < .05
    assert max_abs(stairs, "stanceGapMm") < .05 and max_abs(stairs, "staffGapMm") < .05
    shadows = rows("Shadows")
    assert {s["actor"] for s in shadows} == actors and len(shadows) == 25
    for s in shadows:
        assert s["castMode"] == "On" and min(int(s[k]) for k in
            ("attackMaskPx", "idleMaskPx", "changedPx", "visibleDarkenedPx")) > 0
        assert (SHOTS / "Shadows" / (s["actor"] + ".png")).is_file()
    summaries = []
    for profile in supports:
        g = profile["actor"]
        samples = [r for r in rest if r["actor"] == g]
        assert Counter(r["location"] for r in samples) == {
            key: 4 * (int(profile["supports"]) + int(profile["staffTips"])) for key in ("court", "step", "slope")}
        attack = next(r for r in shadows if r["actor"] == g)
        summary = dict(actor=g, supports=int(profile["supports"]), restSamples=len(samples),
                       maxRestGapMm=max_abs(samples, "gapMm"), attackFrame=int(attack["frame"]),
                       changedShadowPixels=int(attack["changedPx"]))
        if g in ROSTER:
            assert abs(speed(g) * .6 - float(profile["metresPerCycle"])) < 1e-5
            walk = [r for r in stairs if r["actor"] == g]
            assert Counter(r["clip"] for r in walk) == {"Run": 37, "BasicAttack": 37}
            if g == "Anubis":
                assert all(r["staffGapMm"] for r in walk if r["clip"] == "Run")
            if g not in MVP:
                receipt = read(CHECK / (g + "-releases.json"))
                assert receipt["playMode"] and receipt["consoleErrors"] == 0 and len(receipt["items"]) == 4
                assert all(r["fired"] == 1 for r in receipt["items"])
            summary["maxPlantedGapMm"] = max_abs(walk, "stanceGapMm")
            if int(profile["staffTips"]):
                summary["maxWalkingTipGapMm"] = max_abs(walk, "staffGapMm")
            # Independent intersection tests before and after Humanoid retargeting.
            for suffix in ("-inspection", "-skin"):
                clips = read(CHECK / (g + suffix + ".json"))
                assert set(clips) == set(CLIPS) and not any(c["groups"] for c in clips.values()), g
        summaries.append(summary)
    trials = rows("GameplayShadows")
    assert len(trials) == 6 and {(s["actor"], s["location"]) for s in trials} == set(
        product(("Athena", "Raijin"), ("Court", "Road", "Meadow")))
    assert all(int(s["changedPx"]) >= 500 and int(s["restoredDeltaPx"]) == 0 for s in trials)
    springs = rows("Springs")
    qualities = ("Budget", "Desktop")
    assert len(springs) == 64 and {(r["actor"], r["quality"], r["clip"]) for r in springs} == set(
        product(ROSTER, qualities, ("Run", "BasicAttack")))
    for r in springs:
        high = r["quality"] == "Desktop"
        assert int(r["simulatedJoints"]) == (8 if high else 4) + (r["actor"] == "Neith")
        assert int(r["integrations"]) == (60 if high else 24)
        assert float(r["anchoredDriftMm"]) == float(r["restoredDriftMm"]) == 0
        assert float(r["capeDeg"]) > 0
    flags = rows("Pennants")
    assert len(flags) == 24 and len({(s["x"],s["z"],s["quality"]) for s in flags}) == 24
    assert all(float(s["maxHemTravelMm"]) > 0 and abs(float(s["maxSuspensionGapMm"])) < .05 for s in flags)
    casts = rows("Releases")
    assert len(casts) == 128 and {(r["champion"], r["preset"], int(r["slot"])) for r in casts} == set(
        product(ROSTER, qualities, range(4)))
    assert all(r["pass"] == "True" and int(r["leakedAfterReset"]) == 0 for r in casts)
    assert max_abs(casts, "releaseOriginMm") < .05
    assert max_abs(casts, "rightDrumErrorMm") < .5 and max_abs(casts, "leftDrumErrorMm") < .5
    storm_trace()
    visible = rows("ViewBounds")
    assert len(visible) == 31 and sum(v["size"] == "11.2" for v in visible) == 30
    assert all(int(v["changedPixels"]) == 0 for v in visible if v["size"] == "11.2")
    assert all(int(v["changedPixels"]) == int(v["lodDiff"]) for v in visible)
    write_json(PROOF / "Contacts.json", summaries)
    print(len(rest), "rest contacts,", len(stairs), "moving poses,", len(shadows), "shadow comparisons,",
          len(springs), "spring sequences,", len(flags), "flag sequences,", len(casts), "release trials.")


def counters(samples, fixed):
    # The Frame Debugger provides the independent count for the quiet cameras.
    # There is no live debugger capture in the running battle. Keep its SRP
    # flush proxy and actual dynamic counts separate even when reporting sums.
    def values(key):
        return [int(s[key]) for s in samples]

    def summarize(prefix, seq):
        return {prefix + "Mean": round(sum(seq) / len(seq), 3), prefix + "Peak": max(seq)}

    assert all(v == 0 for k in ("instancedBatches", "staticBatches") for v in values(k))
    srp, dynamic = values("srpFlushes"), values("dynamicBatches")
    assert min(srp) > 0 and min(values("triangles")) > 0
    if fixed:
        assert max(dynamic) == 0
    return {
        **summarize("Triangles", values("triangles")),
        **summarize("Draws", values("drawCalls" if fixed else "draws")),
        **summarize("SRP", srp),
        **summarize("Dynamic", dynamic),
        **summarize("Batches", [a + b for a, b in zip(srp, dynamic)]),
        **summarize("Shadows", values("shadowCasters")),
    }


def profile_pair(tier, old):
    fixed = [read(PROOF / directory / (name + ".json")) for directory, name in
             (("Before", old), ("After", tier))]
    current = read(DEST / "Placements.json")
    assert fixed[1]["activeTriangles"] == current["activeTriangles"]
    assert fixed[0]["activeTriangles"] == before(DEST / "Placements.json")["activeTriangles"]
    for key in ("engine", "gpu", "api", "scene", "threading", "configuredRenderScale", "practice"):
        assert fixed[0][key] == fixed[1][key], (key, tier)
    for sample, name in zip(fixed, (old, tier)):
        assert sample["pipeline"] == name + "_RPAsset" and sample["srpBatcher"]
        assert (sample["width"], sample["height"], sample["warmups"], sample["samples"]) == (1920,1080,8,16)
        assert len(sample["views"]) == 11
    for left, right in zip(*(s["views"] for s in fixed)):
        assert left["name"] == right["name"] and left["orthoSize"] == right["orthoSize"]
        for camera in (left, right):
            assert camera["debuggerFrames"] == 1 and len(camera["frames"]) == 16
            assert all(s["srpFlushes"] == camera["srpBatches"] for s in camera["frames"])
        yield "Fixed", left["name"], left["frames"], right["frames"]
    crowd = [rows("Before/" + old + "Crowd"), rows("After/" + tier + "Crowd")]
    for group, name in zip(crowd, (old, tier)):
        assert len(group) == 600 and all(r["pipeline"] == name + "_RPAsset" for r in group)
    for location in ("Spawn", "Greek", "Japanese", "Inca", "Egyptian"):
        left, right = [[r for r in sample if r["location"] == location] for sample in crowd]
        for side in (left, right):
            assert [int(r["sample"]) for r in side] == list(range(1, 121))
            if location != "Spawn":
                assert max(int(r["activeModels"]) for r in side) == 13
                assert int(side[-1]["starts"]) > 0 and int(side[-1]["damageEvents"]) > 0
        assert [s["seconds"] for s in left] == [s["seconds"] for s in right]
        assert all(left[-1][k] == right[-1][k] for k in ("starts", "damageEvents"))
        yield "Practice", location, left, right


def event_counts(directory, tier):
    # The Play Mode tier name may be filtered to Standalone. The active URP
    # asset must correspond to the requested pipeline in both independent runs.
    events = rows(directory + "/" + tier + "Events")
    stream = rows(directory + "/" + tier + "Crowd")
    frames = {(r["location"],r["sample"]): r for r in stream}
    assert len(events) == 10 and len(frames) == 600
    keys = set(product(("Spawn","Greek","Japanese","Inca","Egyptian"), ("30","78")))
    for r in events:
        pair = r["location"],r["sample"]
        keys.remove(pair)
        frame = frames[pair]
        assert r["pipeline"] == frame["pipeline"] == tier + "_RPAsset"
        assert all(r[key] == frame[key] for key in ("seconds", "starts", "damageEvents")), (tier,r,frame)
        if r["location"] != "Spawn":
            assert int(r["actors"]) == int(frame["activeModels"]) == 13
        counts = dict(field.split("=") for field in r["otherEvents"].split())
        assert r["debuggerSRP"] == counts["SRPBatch"] == r["profilerSRP"], (tier,r)
        assert int(counts["SRPBatch"]) > 0
        # The grouped particle events marked DynamicGeometry in the debugger
        # are not the Dynamic Batches Count profiler statistic.
        for event, column in (("DynamicBatch","debuggerDynamic"),("StaticBatch","staticBatches"),
                              ("InstancedMesh","instanced"),("HybridBatch","hybrid")):
            assert r[column] == counts.get(event, "0")
        yield dict(tier=tier, view=r["location"], sample=r["sample"], seconds=r["seconds"],
                   actors=r["actors"], starts=r["starts"], damage=r["damageEvents"],
                   uninterruptedSRP=frame["srpFlushes"], replaySRP=r["profilerSRP"], debuggerSRP=r["debuggerSRP"],
                   uninterruptedDynamic=frame["dynamicBatches"], replayDynamic=r["profilerDynamic"],
                   dynamicGeometry=counts.get("DynamicGeometry","0"),instancedMesh=r["instanced"])
    assert not keys


def replays():
    records=[]
    for directory, profiles in (("Before",("Mobile","PC")),("After",PRESETS)):
        for tier in profiles:
            records.extend(dict(build=directory,**event) for event in event_counts(directory,tier))
    assert len(records)==50
    with (PROOF / "CameraEvents.csv").open("w",newline="") as f:
        writer=csv.DictWriter(f,records[0],lineterminator="\n")
        writer.writeheader()
        writer.writerows(records)
    print(len(records), "populated Frame Debugger views checked independently of the continuous counters.")


def compare():
    results = []
    for tier, reference in PRESETS.items():
        for method, site, left, right in profile_pair(tier, reference):
            baseline, actual = (counters(f, method == "Fixed") for f in (left, right))
            # Never pool regions, presets, stress scenes or individual metrics.
            regressed = [k for k in actual if k.startswith(("Batches", "Draws")) and actual[k] > baseline[k]]
            result = dict(tier=tier, baseline=reference, method=method, view=site, samples=len(right),
                          batchSource="FrameDebugger" if method == "Fixed" else "SRPFlush+Dynamic",
                          budget="pass" if not regressed else "exceeded " + " ".join(regressed))
            for key in actual:
                result["before" + key] = baseline[key]
                result["after" + key] = actual[key]
            results.append(result)
    assert len(results) == 48
    with (PROOF / "Performance.csv").open("w", newline="") as f:
        writer = csv.DictWriter(f, results[0], lineterminator="\n")
        writer.writeheader()
        writer.writerows(results)
    excess = [(v["tier"], v["view"], v["budget"]) for v in results if v["budget"] != "pass"]
    assert not excess, excess
    print("48 comparisons passed across 3 renderers, 11 fixed cameras and 5 populated runs each.")


if __name__ == "__main__":
    for step in sys.argv[1:] or ["scope", "motion", "surface", "compare", "replays"]:
        {"scope": scope, "motion": motion, "surface": surface_fit, "compare": compare, "replays": replays}[step]()

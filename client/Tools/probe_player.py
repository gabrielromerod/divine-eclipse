"""Measure the real Menu → Arena additive load in an isolated, instrumented macOS player.

The generated player runs scripted inputs on a disposable account. It has a
different application identifier and cannot be used as a distribution build.
"""
import argparse
import csv
from hashlib import sha256
import json
from math import ceil
import os
from pathlib import Path
import shutil
from statistics import mean
import subprocess as sp

root = Path(__file__).resolve().parents[2]
relative = Path("client/Divine Eclipse")
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("unity", type=Path)
parser.add_argument("--trials", type=int, default=3, choices=range(1, 11))
args = parser.parse_args()
if not args.unity.is_file():
    parser.error("Supply the Unity executable")
revision = sp.check_output(["git", "rev-parse", "HEAD"], cwd=root, text=True).strip()
print("Measuring the committed Unity project at", revision, flush=True)
folder = root / "art/.scratch/journey/player" / revision[:12]
project = folder / relative
binary = project / "Build/Journey/Divine Eclipse.app/Contents/MacOS/Journey Probe"
driver = Path(__file__).with_name("PlayerProbe.cs")
tag = sha256(driver.read_bytes() + Path(__file__).read_bytes()).hexdigest()
out = folder / tag[:10]
out.mkdir(parents=True, exist_ok=True)
assets = project / "Assets"
if not assets.exists():
    archive = folder / "project.tar"
    with archive.open("wb") as stream:
        sp.run(["git", "archive", revision, str(relative)], cwd=root, stdout=stream, check=True)
    sp.run(["tar", "-xf", str(archive)], cwd=folder, check=True)

marker = folder / "compiled"
compiler = sha256(driver.read_bytes() + b"hook-v1").hexdigest()
if not marker.is_file() or marker.read_text() != compiler or not binary.exists():
    settings = project / "ProjectSettings/ProjectSettings.asset"
    settings.write_text(settings.read_text().replace("productName: Divine Eclipse", "productName: Journey Probe")
                        .replace("Standalone: com.Unity-Technologies.URP-Blank", "Standalone: com.divineeclipse.probe"))
    assert "Standalone: com.divineeclipse.probe" in settings.read_text()
    # Expose the same pre-boot test hook as the Editor fixture in this copy only.
    menu = assets / "Scripts/Menu/MenuController.cs"
    text = menu.read_text().replace("#if UNITY_EDITOR\n", "#if UNITY_EDITOR || UNITY_STANDALONE_OSX\n")
    assert text.count("#if UNITY_EDITOR || UNITY_STANDALONE_OSX") == 2
    menu.write_text(text)
    shutil.copyfile(driver, menu.with_name(driver.name))
    sp.run([args.unity, "-batchmode", "-quit", "-projectPath", project,
            "-buildTarget", "StandaloneOSX", "-executeMethod", "DivineEclipse.Tools.JourneyBuild.Mac",
            "-logFile", out / "compile.log"], check=True)
    assert binary.is_file()
    marker.write_text(compiler)

def measure(rows):
    values = sorted(float(row["frameMs"]) for row in rows)
    return dict(frames=len(values), elapsedMs=float(rows[-1]["elapsedMs"]), meanMs=round(mean(values), 3),
                p50Ms=values[ceil(len(values)*.5)-1], p95Ms=values[ceil(len(values)*.95)-1],
                maxMs=values[-1], over16ms=sum(x > 1000/60 for x in values),
                over33ms=sum(x > 1000/30 for x in values))

print("Captures", out, flush=True)
summary = dict(source=revision, probe=tag, results=[], notes=[
    "Instrumented macOS build. Uncapped Mobile URP preset, no network, zero-delay mock and in-memory account.",
    "Fresh process per trial. Files and shaders may be cached. Includes rendering and script overhead.",
    "Intervals between independent end-of-frame samples. Field includes the transition into the first playable frames.",
    "No device FPS measurement. Counts above 16 and 33 ms use exact 60 Hz and 30 Hz thresholds."
])
for trial in range(1, args.trials+1):
    base = out / ("mac-player-"+str(trial))
    if not base.with_suffix(".txt").exists():
        sp.run([binary, "-screen-fullscreen", "0",
                "-screen-width", "1280", "-screen-height", "720", "-logFile", base.with_suffix(".log")],
               env=dict(os.environ, JOURNEY_PROBE=str(base)), stdout=sp.DEVNULL, timeout=90, check=True)
    state = base.with_suffix(".txt").read_text().splitlines()
    assert state[-1] == "PASS" and "Metal" in state[0]
    log = base.with_suffix(".log").read_text(errors="replace")
    for error in ["Skipping draw calls", "requires a ComputeBuffer", "Exception:", "Shader error"]:
        if error in log:
            raise RuntimeError(f"{base.name}: {error}")
    captures = [base.name+"-"+tier+".jpg" for tier in ("Mobile", "Web", "Desktop", "return")]
    assert all((out / file).stat().st_size > 10000 for file in captures)
    with base.with_suffix(".csv").open() as handle:
        frames = list(csv.DictReader(handle))
    stages = {stage: [row for row in frames if row["stage"] == stage] for stage in ("preload", "handoff", "field")}
    placed = [int(row["placed"]) for row in stages["handoff"]]
    assert len(stages["field"]) == 300 and max(placed) == 20 and placed == sorted(placed)
    entry = dict(name=base.name, platform=state[0], captures=captures, skippedDraws=False,
                  **{k: measure(v) for k,v in stages.items()})
    print(entry["name"], entry["handoff"], flush=True)
    summary["results"].append(entry)
(out / "mac-player.json").write_text(json.dumps(summary, indent=2)+"\n")

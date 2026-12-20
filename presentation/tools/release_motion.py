"""A controller-preserving import for the ten-clip game. Work in a disposable checkout only."""
import argparse
import gzip
import hashlib
import json
import os
import re
import subprocess
import tarfile
from pathlib import Path

P = Path(__file__).resolve().parents[1]
OUT = P / "locomotion"
BASE = "e9b781b428edb181f2e0c29baf7561a868ee7bf9"
REFERENCE = json.loads((OUT / "checks/package.json").read_text())
REVIEW = OUT / REFERENCE["package"]
PACKAGE = OUT / "divine-eclipse-release.unitypackage"
ROOT = P / ".work/release-audit"
SEAL = ROOT / "package-import.json"
GAME = ROOT / "client/Divine Eclipse"
ITEMS = {a["guid"]: a for a in REFERENCE["assets"] if not a["path"].endswith(".controller")}
CONTROLLERS = [a["path"] for a in REFERENCE["assets"] if a["path"].endswith(".controller")]
ENTRY = "DivineEclipse.Art.ArtPipeline.ValidateImport"
assert len(CONTROLLERS) == 16 and len(ITEMS) == 56
assert all(s.startswith("Assets/Art/Characters/") and ".." not in s for s in CONTROLLERS)
assert not ROOT.is_symlink() and ROOT.resolve().is_relative_to(P)
assert GAME.resolve().is_relative_to(ROOT)


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def guid(meta):
    return re.search(rb"(?m)^guid: ([a-f0-9]{32})", meta.read_bytes()).group(1).decode()


def build():
    """Keep Unity's own serialized files and GUIDs. Exclude all preview controllers."""
    assert digest(REVIEW) == REFERENCE["sha256"]
    with tarfile.open(REVIEW, "r:gz") as src, PACKAGE.open("wb") as raw, \
            gzip.GzipFile(filename="", mode="wb", mtime=0, fileobj=raw) as stream, \
            tarfile.open(fileobj=stream, mode="w", format=tarfile.USTAR_FORMAT) as dst:
        for entry in src.getmembers():
            group, key = entry.name.split("/")
            if group not in ITEMS:
                continue
            assert entry.isfile() and key in {"asset", "asset.meta", "preview.png", "pathname"}
            entry.mtime = 0
            entry.uid = entry.gid = 0
            entry.uname = entry.gname = ""
            dst.addfile(entry, src.extractfile(entry))
    package_check()


def package_check():
    with tarfile.open(PACKAGE, "r:gz") as package:
        members = package.getmembers()
        assert len(members) == len({e.name for e in members})
        assert all(e.isfile() and re.fullmatch(r"[a-f0-9]{32}/(?:asset|asset[.]meta|pathname|preview[.]png)", e.name)
                   for e in members)
        assert {x.name.split("/")[0] for x in members} == set(ITEMS)
        for group, row in ITEMS.items():
            raw_meta = package.extractfile(group + "/asset.meta").read()
            assert re.search(rb"(?m)^guid: ([a-f0-9]{32})", raw_meta).group(1).decode() == group
            assert package.extractfile(group + "/pathname").read().decode().strip() == row["path"]
            assert hashlib.sha256(package.extractfile(group + "/asset").read()).hexdigest() == row["sha256"]
    print(PACKAGE.name, len(ITEMS), "assets,", len(CONTROLLERS), "controllers excluded", flush=True)


def state():
    return {item: digest(GAME / item) for path in CONTROLLERS for item in [path, path + ".meta"]}


def stage():
    package_check()
    if GAME.exists():
        raise SystemExit("The screening checkout exists. Run --import-assets, --validate or --check.")
    ROOT.mkdir(exist_ok=True, parents=True)
    paths = ["client/Divine Eclipse/" + part for part in ["Packages", "ProjectSettings", "Assets"]]
    with subprocess.Popen(["git", "archive", BASE, *paths], cwd=P.parent, stdout=subprocess.PIPE) as command:
        subprocess.run(["tar", "-xf", "-", "-C", str(ROOT)], stdin=command.stdout, check=True)
        assert command.wait() == 0
    seen = {}
    for meta in (GAME / "Assets").rglob("*.meta"):
        if meta.is_file() and not meta.name.startswith("._"):
            key = guid(meta)
            if key in ITEMS:
                assert key not in seen
                seen[key] = meta.relative_to(GAME).as_posix()
    assert len(seen) == 40
    for group, row in ITEMS.items():
        if group in seen:
            assert seen[group] == row["path"] + ".meta"
        else:
            assert row["path"].endswith("_Anim_Walk.anim") and not (GAME / row["path"]).exists()
    (ROOT / "controllers.json").write_text(json.dumps(state(), indent=2) + "\n")
    print("Clean release with", len(seen), "matching GUIDs and 16 new Walk paths", flush=True)


def sealed_archive():
    """Tie validation to the exact archive passed to the editor."""
    package_check()
    return {"base": BASE, "package": PACKAGE.name, "sha256": digest(PACKAGE)}


def require_import(archive):
    if not SEAL.is_file() or json.loads(SEAL.read_text()) != archive:
        raise SystemExit("Missing or different import record. Stage a clean copy and import before validating.")


def batch(editor, importing):
    archive = sealed_archive()
    if not importing:
        require_import(archive)
    assert state() == json.loads((ROOT / "controllers.json").read_text())
    log = ROOT / ("package.log" if importing else "validation.log")
    if log.exists() and ("DIVINE_ECLIPSE_IMPORT_OK" in log.read_text(errors="replace") or
                         importing and all((GAME / a["path"]).exists() and digest(GAME / a["path"]) == a["sha256"]
                                           for a in ITEMS.values())):
        raise SystemExit("This phase already ran successfully. Continue with the next check.")
    cmd = [editor, "-batchmode", "-quit", "-projectPath", str(GAME), "-logFile", str(log),
           "-job-worker-count", "3", "-buildTarget", "osxuniversal"]
    cmd += ["-importPackage", str(PACKAGE)] if importing else ["-executeMethod", ENTRY]
    with log.with_suffix(".out").open("wb") as out:
        subprocess.run(cmd, cwd=GAME, stdout=out, stderr=subprocess.STDOUT, check=True)
    if importing:
        assert archive == sealed_archive()
        check(True)
        SEAL.write_text(json.dumps(archive, indent=2) + "\n")
    else:
        check(False)


def check(import_only):
    archive = sealed_archive()
    if not import_only:
        require_import(archive)
    assert state() == json.loads((ROOT / "controllers.json").read_text())
    for group, row in ITEMS.items():
        path = GAME / row["path"]
        assert guid(Path(str(path) + ".meta")) == group, row["path"]
        assert digest(path) == row["sha256"], row["path"]
    print("Verified all 56 imported assets and 16 untouched controllers.", flush=True)
    if import_only:
        return
    report = json.loads((ROOT / "art/evidence/Practice/ImportReview.json").read_text())
    assert report["clips"] == 160 and report["releases"] == 48 and report["missingScripts"] == 0
    assert len(report["instances"]) == 16 and report["trainingEnabled"]
    for actor in report["instances"]:
        assert actor["human"] and actor["valid"] and not actor["rootMotion"]
        assert len(actor["played"]) == 10
    text = (ROOT / "validation.log").read_text(errors="replace")
    message = re.search(r"DIVINE_ECLIPSE_IMPORT_OK [^\r\n]+", text)
    assert message
    details = {**archive,
               "included": sorted(ITEMS), "assetIndex": "package.json", "imported": len(ITEMS),
               "existingGUIDs": 40, "standaloneWalks": 16, "controllersPreserved": state(),
               "entryPoint": ENTRY, "result": message.group(0), "validation": report}
    (OUT / "checks/release-import.json").write_text(json.dumps(details, indent=2) + "\n")
    print(details["result"])
    contact_sheet(report)


def contact_sheet(report):
    """Show the complete camera view of each real prefab under the Mobile preset."""
    from PIL import Image, ImageDraw, ImageFont
    face = P / "tools/type/sourcesans3.ttf"
    title = ImageFont.truetype(str(P / "tools/type/cinzel.ttf"), 39)
    row = ImageFont.truetype(str(face), 26)
    sub = ImageFont.truetype(str(face), 21)
    page = Image.new("RGB", (1616, 1892), "#0a0b0f")
    draw = ImageDraw.Draw(page)
    draw.text((24, 18), "DIVINE ECLIPSE", font=title, fill="#f7ead1")
    draw.text((1592, 42), "UNITY     /     ARENA MVP     /     MOBILE PRESET", font=sub, anchor="rm", fill="#e1b66d")
    roster = ["Zeus", "Poseidon", "Athena", "Ares", "Ra", "Anubis", "Horus", "Neith",
            "Inti", "Pachamama", "Viracocha", "Supay", "Amaterasu", "Susanoo", "Tsukuyomi", "Raijin"]
    instances = {a["god"]: a for a in report["instances"]}
    for index, name in enumerate(roster):
        actor = instances[name]
        x, y = 24 + index % 4 * 396, 86 + index // 4 * 442
        with Image.open(ROOT / actor["render"]) as picture:
            assert picture.size == (512, 512)
            page.paste(picture.convert("RGB").resize((380, 380), Image.Resampling.LANCZOS), (x, y))
        draw.text((x, y+402), name, font=row, anchor="lm", fill="#f7ead1")
        draw.text((x+380, y+402), f'{actor["triangles"]:,} triangles', font=sub, anchor="rm", fill="#b4b6ba")
    draw.text((24, 1856), f'Unity {report["unity"]}     /     {BASE[:8]}     /     Idle pose from each import check',
              font=sub, anchor="lm", fill="#e1b66d")
    page.save(OUT / "checks/release-arena.jpg", quality=94, subsampling=0)


if __name__ == "__main__":
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--editor", default=os.getenv("UNITY_EDITOR",
                    "/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity"))
    op = cli.add_mutually_exclusive_group(required=True)
    for name in ["build", "stage", "import-assets", "validate", "check"]:
        op.add_argument("--" + name, action="store_true")
    args = cli.parse_args()
    if args.build:
        build()
    elif args.stage:
        stage()
    elif args.check:
        check(False)
    else:
        batch(args.editor, args.import_assets)

"""Build the offline Unity handoff from approved paths in the current commit."""
from hashlib import file_digest, sha256
import json
import os
from pathlib import Path
import posixpath
import re
import subprocess
from tempfile import TemporaryDirectory
from zipfile import ZipFile, ZipInfo, ZIP_DEFLATED, ZIP_STORED


P = Path(__file__).resolve().parents[1]
TARGET = P / "output/Divine-Eclipse-Motion.zip"
ROOT = "Divine Eclipse Motion/"
START = """DIVINE ECLIPSE
Unity motion review

Extract the whole ZIP and keep locomotion/ and site/ together. Open
locomotion/index.html in a browser. Choose a champion and Run or Walk.
Use Play or step with the left and right arrows. Home and End show the
first and closing poses. No server or internet connection is required.

Choose one package from locomotion/ for a clean copy of the game.
In Unity 6000.7.0f1, use Assets > Import Package > Custom Package and
review the replacement list before importing.

divine-eclipse-release.unitypackage    Current game
56 assets. Keeps the existing controllers. Select any of the 16 standalone
Walk clips in the Project window to preview it.

divine-eclipse-motion.unitypackage     Animator preview
72 assets. Includes the same 56 plus 16 replacement controllers with
Walk states. Use a separate project copy. The current game validator
expects ten states per controller.

Current gameplay selects Run even at slower speeds. Neither package
selects Walk automatically.

See locomotion/README.md for measurements and import evidence. Links to
source code, build instructions and films/*-actions.txt require the full
repository. SHA256SUMS lists checksums for every other file in this kit.
"""


def inputs():
    motion = """README.md eye-review.md index.html before-after.png running-pose-history.png
    zeus-comparison.png neith-comparison.png anubis-comparison.png
    divine-eclipse-motion.unitypackage divine-eclipse-release.unitypackage
    films/intro-capture.json films/tutorial-capture.json films/contact-sheet.jpg
    films/shot-index.json""".split()
    for clip in ("before-after", "motion-review", "films/intro", "films/tutorial"):
        motion.extend([clip + ".mp4", clip + ".vtt"])
    for god in ("Zeus Poseidon Ares Athena Ra Horus Neith Anubis Inti Pachamama Viracocha "
                "Supay Amaterasu Susanoo Tsukuyomi Raijin").split():
        motion.extend([f"frames/{god}-Run.jpg", f"frames/{god}-Walk.jpg", f"unity/{god}.jpg"])
    checks = """arena-before.csv arena.csv blender.json blends.csv ferrules.csv fingers.csv
    frames.json package.json release-arena.jpg release-import.json skin.json totals.json
    unity.csv web-build.json""".split()
    motion.extend("checks/" + name for name in checks)
    files = {"locomotion/" + name for name in motion}
    files.add("site/assets/eclipse.svg")
    for font in ("cinzel", "sourcesans3"):
        files.update([f"site/fonts/{font}.woff2", f"site/fonts/{font}-OFL.txt"])
    return files


def git(*args):
    return subprocess.check_output(["git", *args], cwd=P,
                                   env={**os.environ, "GIT_NO_LAZY_FETCH": "1", "GIT_ALLOW_PROTOCOL": ""})


def committed_files():
    # Resolve once. Worktree edits, the staging area and untracked files never enter the ZIP.
    files = inputs()
    blobs = {}
    for entry in git("ls-tree", "-r", "HEAD", "--", *sorted(files)).decode().splitlines():
        mode, kind, oid, path = entry.split()
        if mode == "100644" and kind == "blob":
            blobs[path] = oid
    if set(blobs) != files:
        raise ValueError(f"Missing or unexpected committed files: {sorted(files ^ set(blobs))}")
    yield "Start here.txt", START.encode()
    for path, oid in sorted(blobs.items()):
        yield path, git("cat-file", "blob", oid)


def add(archive, name, data):
    if not data:
        raise ValueError(f"Empty file: {name}")
    item = ZipInfo(ROOT + name)  # Fixed timestamp, regular files, no host paths.
    item.create_system = 3
    item.external_attr = 0o100644 << 16
    store = name.endswith((".unitypackage", ".png", ".woff2"))
    archive.writestr(item, data, compress_type=ZIP_STORED if store else ZIP_DEFLATED)


def verify(archive, sums, manifest):
    def read(name):
        return archive.read(ROOT + "locomotion/" + name)

    if archive.namelist() != [ROOT + name for name in [*sums, "SHA256SUMS"]]:
        raise ValueError("Archive membership changed")
    # Reading each member through EOF verifies its CRC as well as the SHA-256 below.
    if archive.read(ROOT + "SHA256SUMS") != manifest:
        raise ValueError("Invalid checksum list")
    for name, expected in sums.items():
        with archive.open(ROOT + name) as entry:
            if file_digest(entry, "sha256").hexdigest() != expected:
                raise ValueError(f"Corrupt archive member: {name}")
    preview = json.loads(read("checks/package.json"))
    release = json.loads(read("checks/release-import.json"))
    for report in (release, preview):
        if sums["locomotion/" + report["package"]] != report["sha256"]:
            raise ValueError(f"Unity package disagrees with report: {report['package']}")
    assets = preview["assets"]
    common = {row["guid"] for row in assets if not row["path"].endswith(".controller")}
    if len(assets) != 72 or len(common) != 56 or common != set(release["included"]):
        raise ValueError("Unexpected set of shared assets or preview controllers")
    html = read("index.html").decode()
    for ref in re.findall(r'(?:href="|src="|url\()([^")]+)', html):
        if not ref.startswith("#") and posixpath.normpath("locomotion/" + ref) not in sums:
            raise ValueError(f"Missing viewer resource: {ref}")


def main():
    TARGET.parent.mkdir(exist_ok=True)
    (P / ".work").mkdir(exist_ok=True)
    with TemporaryDirectory(prefix="motion-bundle-", dir=P / ".work") as scratch:
        result = Path(scratch) / TARGET.name
        sums = {}
        with ZipFile(result, "w") as archive:
            for path, data in committed_files():
                add(archive, path, data)
                sums[path] = sha256(data).hexdigest()
            manifest = "".join(f"{value}  {name}\n" for name, value in sums.items()).encode()
            add(archive, "SHA256SUMS", manifest)
        with ZipFile(result) as archive:
            verify(archive, sums, manifest)
        result.replace(TARGET)
    with TARGET.open("rb") as package:
        print(TARGET.name, len(sums) + 1, "files", TARGET.stat().st_size, "bytes",
              file_digest(package, "sha256").hexdigest())


if __name__ == "__main__":
    main()

"""Pack a screening copy from the approved public paths. Do not deploy it."""
from pathlib import Path
from hashlib import file_digest, sha256
from zipfile import ZipFile, ZipInfo, ZIP_STORED
import json

P = Path(__file__).resolve().parents[1]
out = P / "output"
out.mkdir(exist_ok=True)
root = "Divine Eclipse/"
destination = out / "Divine-Eclipse-Showcase.zip"
preview = """DIVINE ECLIPSE
War of the Pantheons

Start with site/media/the-pact.mp4. The film runs 2 minutes and 45 seconds.
The picture carries English subtitles. Use video/the-pact.srt if you need a
separate text track. The 4:5 edition shares the same timing.

The site includes the trailer, an edition with spoken descriptions, seven
game recordings and links to Devnet evidence. For full browser support,
open a terminal in this extracted directory and run

    python3 tools/screening.py site 8484

Then open http://127.0.0.1:8484/ in your browser. Press Control-C in the
terminal to close the preview. The game itself needs a separate local server.
All tokens in the demo are Devnet test tokens without monetary value.

The deck is in deck/. In PowerPoint, use the Notes pane. In a desktop PDF
reader, look for speaker-notes.txt in Attachments. The same file sits in
deck/ for phone readers. Keep deck/ beside site/
to preserve the closing slide's link. If the PDF reader blocks local media,
open the film directly. Online receipt links require internet access.
SHA256SUMS lists checksums for every other file in this folder.
"""
files = [p for p in (P / "site").rglob("*") if p.is_file()]
files += [P / p for p in ["tools/screening.py", "deck/divine-eclipse.pptx", "deck/divine-eclipse.pdf",
                          "deck/speaker-notes.txt",
                          "video/the-pact-social.mp4", "video/the-pact.srt"]]
assert len([f for f in files if f.suffix == ".mp4"]) == 10
assert len([f for f in files if f.suffix == ".html"]) == 4
allowed = {".html", ".js", ".css", ".mp4", ".webp", ".png", ".svg", ".jpg", ".vtt", ".srt", ".woff2",
           ".txt", ".pptx", ".pdf", ".py"}
for f in files:
    assert f.suffix in allowed and not f.is_symlink() and f.resolve().is_relative_to(P)
    assert not any(p.startswith(".") for p in f.relative_to(P).parts)
    assert f.suffix != ".txt" or f.name.endswith("-OFL.txt") or f == P/"deck/speaker-notes.txt"
    assert f.stat().st_size > 0
print_check = json.loads((P / "video/screening.json").read_text())["masters"]
print_check.append({"name": "the-pact-described.mp4",
                    "sha256": json.loads((P / "video/description/timing.json").read_text())["sha256"]})
for item in print_check:
    film, = [f for f in files if f.name == item["name"]]
    with film.open("rb") as src:
        assert file_digest(src, "sha256").hexdigest() == item["sha256"]
checksums = {}


def store(archive, name, data):
    item = ZipInfo(root + name)
    item.create_system = 3
    item.external_attr = 0o100644 << 16
    archive.writestr(item, data, compress_type=ZIP_STORED)
    checksums[name] = sha256(data).hexdigest()


temporary = destination.with_suffix(".tmp")
with ZipFile(temporary, "w", compression=ZIP_STORED) as archive:
    store(archive, "Start here.txt", preview.encode())
    for f in sorted(files):
        store(archive, f.relative_to(P).as_posix(), f.read_bytes())
    sums = "".join(f"{digest}  {name}\n" for name, digest in checksums.items())
    store(archive, "SHA256SUMS", sums.encode())
with ZipFile(temporary) as archive:
    assert len(archive.namelist()) == len(files) + 2 == len(checksums)
    for name, expected in checksums.items():
        with archive.open(root + name) as src:
            assert file_digest(src, "sha256").hexdigest() == expected, name
    assert root + "site/media/the-pact.mp4" in archive.namelist()
temporary.replace(destination)
with destination.open("rb") as package:
    print(destination.name, len(checksums), "files", file_digest(package, "sha256").hexdigest())

# A host should see index.html at its root and never receive the private workspace.
public = out / "Divine-Eclipse-Site.zip"
temporary = public.with_suffix(".tmp")
expected_site = {name.removeprefix("site/"): val for name, val in checksums.items() if name.startswith("site/")}
assert "index.html" in expected_site
with ZipFile(destination) as source, ZipFile(temporary, "w", compression=ZIP_STORED) as dist:
    for item in expected_site:
        member = ZipInfo(item)
        member.create_system = 3
        member.external_attr = 0o100644 << 16
        dist.writestr(member, source.read(root + "site/" + item), compress_type=ZIP_STORED)
with ZipFile(temporary) as dist:
    assert sorted(dist.namelist()) == sorted(expected_site)
    for name, expected in expected_site.items():
        with dist.open(name) as member:
            assert file_digest(member, "sha256").hexdigest() == expected, name
temporary.replace(public)
with public.open("rb") as package:
    print(public.name, len(expected_site), "files", file_digest(package, "sha256").hexdigest())

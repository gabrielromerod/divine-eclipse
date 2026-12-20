"""Finish the two WebGL inserts from local, camera-original VP9 recordings.

The committed H.264 selects are direct inputs to finish.py. No private rehearsal
database or browser capture is needed to recreate the trailer from those selects.
"""
import argparse
import hashlib
import json
import sqlite3
import subprocess
from pathlib import Path
from capture_record import rehearsal

P = Path(__file__).resolve().parents[1]
TRACK = P / "video/sources"
RUSHES = P / ".work/take2/output/playwright"
DB = P / ".work/web-screen/server/src/Divine.Api/late-stage.db"
TAKES = {
    # In point in seconds, length in frames. No speed changes or graphic overlays.
    "draft": ("selection", 0.0, 182),
    "zone": ("approach", 0.45, 180),
}


def digest(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest()


def export(key):
    source, start, frames = TAKES[key]
    src = RUSHES / (source + ".webm")
    out = TRACK / (key + "-web.mp4")
    temp = RUSHES / out.name
    subprocess.run(["ffmpeg", "-v", "error", "-nostdin", "-y", "-xerror", "-i", str(src),
                    "-ss", str(start), "-frames:v", str(frames), "-an", "-map", "0:v:0",
                    "-map_metadata", "-1", "-vf", "fps=30,setsar=1", "-c:v", "libx264",
                    "-preset", "medium", "-threads", "3", "-crf", "14", "-g", "60",
                    "-pix_fmt", "yuv420p", "-movflags", "+faststart", str(temp)], check=True)
    video, = json.loads(subprocess.check_output(["ffprobe", "-v", "error", "-of", "json", "-show_streams",
                                               str(temp)]))["streams"]
    assert video["width"] == 1536 and video["height"] == 864
    assert int(video["nb_frames"]) == frames and video["r_frame_rate"] == "30/1"
    temp.replace(out)
    info = {"source": src.name, "sourceSHA256": digest(src), "inSeconds": start,
            "frames": frames, "fps": 30, "file": out.name, "selectSHA256": digest(out)}
    (RUSHES / (key + ".json")).write_text(json.dumps(info, indent=2) + "\n")
    print(out.name, frames, "frames")


def check_shoot():
    """Retain only public production details. Never include session identifiers."""
    takes = [json.loads((RUSHES / (k + ".json")).read_text()) for k in TAKES]
    for item, spec in zip(takes, TAKES.values(), strict=True):
        assert (item["source"], item["inSeconds"], item["frames"]) == (spec[0]+".webm", spec[1], spec[2])
        assert item["selectSHA256"] == digest(TRACK / item["file"])
        assert item["sourceSHA256"] == digest(RUSHES / item["source"])
    audit = rehearsal(DB, expected_forfeits=0)
    with sqlite3.connect(DB.resolve().as_uri()+"?mode=ro&immutable=1", uri=True) as db:
        db.row_factory = sqlite3.Row
        room, = list(db.execute("select id, state, mode from room_snapshots"))
        assert room["mode"] == "simulated"
        payments = db.execute("select count(*) from chain_payments").fetchone()[0]
        transfers = db.execute("select count(*) from chain_transfers").fetchone()[0]
        assert not payments and not transfers
        bots = [dict(row) for row in db.execute(
            "select seat, difficulty, role, count(*) as decisions, max(step) as lastStep "
            "from bot_decisions where match_id=? group by seat, difficulty, role order by seat", (room["id"],))]
        assert len(bots) == 3
        tick = max(b["lastStep"] for b in bots)
        assert tick > 300 * 30, "The match must advance past the start of the eclipse."
    source = json.loads((P / "locomotion/checks/package.json").read_text())
    stills = {}
    for frame, stem in [("countdown", "place"), ("table", "results"), ("post", "settlement")]:
        src = RUSHES / (frame + ".png")
        public = TRACK / ("second-room-" + stem + ".png")
        public.write_bytes(src.read_bytes())
        stills[public.name] = digest(src)
    result = {**audit, "frames": stills, "scope": "Second isolated WebGL simulation. Separate from the earlier webgl.json rehearsal and Devnet.",
              "build": "../../locomotion/checks/web-build.json", "sourceRevision": source["base"],
              "motionPackageSHA256": source["sha256"], "mode": room["mode"], "clock": "system",
              "player": "Amaterasu", "ticksPerSecond": 30, "bots": bots, "paymentsOnChain": payments,
              "transfersOnChain": transfers, "clips": takes}
    (TRACK / "second-room.json").write_text(json.dumps(result, indent=2) + "\n")
    print("Two camera selects, three bots and zero chain payments.", audit["state"], audit["uniqueEventIds"], "events")


if __name__ == "__main__":
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("take", choices=[*TAKES, "verify"])
    key = cli.parse_args().take
    if key == "verify":
        check_shoot()
    else:
        export(key)

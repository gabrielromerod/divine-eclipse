"""Check the actual delivery files. Keep the small review record. Never ship render caches."""
import argparse
import hashlib
import json
import re
import subprocess
from pathlib import Path

import cv2 as cv
import numpy as np
import soundfile as sf
from PIL import Image, ImageDraw, ImageFont

from google_audio import LINES, SCRIPT, SPEAKERS, P
from film_cut import INTRO, PLAN, ROSTER, SHOTS, SIZES, END, TMP, media_file, srt

VIDEO = P / "video"
MEDIA = P / "site/media"
WORK = TMP / "audit"
WORK.mkdir(parents=True, exist_ok=True)
SESSION = VIDEO / "session"
FILMS = [MEDIA / "the-pact.mp4", VIDEO / "the-pact-social.mp4"]


def digest(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest()


def write(path, body):
    path.parent.mkdir(exist_ok=True, parents=True)
    path.write_text(json.dumps(body, ensure_ascii=False, indent=2) + "\n")


def streams(path):
    return json.loads(subprocess.check_output([
        "ffprobe", "-v", "error", "-of", "json", "-show_streams",
        "-show_entries", "format=duration,start_time,size:stream=width,height,r_frame_rate,nb_frames,"
        "sample_rate,duration,start_time,codec_name,codec_type,pix_fmt,color_space,channels", str(path)
    ]))["streams"]


def ingredients():
    takes = SCRIPT.split("**Take list**")[1].split(chr(96))[1].split()
    waves = json.loads((SESSION / "recordings.json").read_text())
    assert sorted(x.name for x in SESSION.glob("*.wav")) == sorted(waves)
    assert set(waves) == {i + ".wav" for i in takes + ["bronze", "thunder", "music1", "music2", "music3"]}
    assert all(f[:2] == line[0] for f, line in zip(takes, LINES, strict=True))
    for name, meta in waves.items():
        path = SESSION / name
        sound = sf.info(path)
        assert sound.samplerate == meta["rate"] and sound.frames == meta["frames"]
        assert sound.channels == meta["channels"] and meta["sha256"] == digest(path), name
    matching = {line[3] for line in LINES}
    assert matching == set(SPEAKERS) == set(ROSTER + ["Narrator"])
    assert len(set(SPEAKERS.values())) == 17
    text = (VIDEO / "the-pact.srt").read_text().strip().split("\n\n")
    captions = (MEDIA / "the-pact.vtt").read_text().strip().split("\n\n")
    assert captions.pop(0) == "WEBVTT"
    for num, (sub, caption) in enumerate(zip(text, captions, strict=True), 1):
        i, time, *words = sub.splitlines()
        assert int(i) == num and [time.replace(",", "."), *words] == caption.splitlines()
        assert len(words) in (1, 2) and len(max(words, key=len)) <= 42, words
    cues = srt()
    spoken = " ".join(" ".join(segment) for _, _, segment in cues if not segment[0].startswith("["))
    assert " ".join(row[4] for row in LINES) == spoken
    assert max(c[1] for c in cues) < END
    assert {s.key for s in SHOTS if s.key in ROSTER} == set(ROSTER)
    assert all(len(PLAN[key]) == 105 for key in ROSTER)
    assert all(s.info and "|" in s.info for s in SHOTS if s.kind == "game")
    assert len(SHOTS) == len(set(s.key for s in SHOTS)) and sum(map(len, SHOTS)) == END == 4950
    for shot in SHOTS:
        if shot.kind not in ("story", "game"):
            continue
        src = media_file(shot)
        assert src.is_file(), src
        if src.suffix == ".mp4":
            s = streams(src)[0]
            assert shot.start + len(shot) / 30 <= float(s["duration"]) + .016, shot.key
            if src != INTRO and src.parent == MEDIA:
                assert src.with_suffix(".vtt").is_file() and src.with_suffix(".webp").is_file()
    sheet = {
        "frames": END, "shots": len(SHOTS), "reveals": len(ROSTER), "secondsPerReveal": 3.5,
        "selectedLines": len(takes), "voices": len(SPEAKERS), "musicalRecordings": len(waves) - len(takes),
        "spokenWords": len(spoken.split()), "EnglishCues": len(cues), "scriptMatchesCaptions": True,
        "srtSHA256": digest(VIDEO / "the-pact.srt"), "vttSHA256": digest(MEDIA / "the-pact.vtt"),
        "guestFootage": [
            {"shot": shot.key, "atFrame": shot.pos, "inSeconds": shot.start, "frames": len(shot),
             "capture": media_file(shot).resolve().relative_to(P.parent).as_posix(),
             "mode": shot.info.split("|")[-1].strip() if shot.info else "Unity prologue",
             "sha256": digest(media_file(shot))}
            for shot in SHOTS if shot.kind in ("story", "game")
        ],
    }
    print({k: v for k, v in sheet.items() if k not in ("guestFootage", "srtSHA256", "vttSHA256")})
    return sheet


def loudness(path):
    # Decode once from the actual AAC track. The pre-encode limiter reading isn't the delivered peak.
    cmd = ["ffmpeg", "-hide_banner", "-nostdin", "-nostats", "-xerror", "-threads", "2", "-i", str(path),
           "-map", "0:a:0", "-af", "loudnorm=I=-14:TP=-1.5:LRA=10:print_format=json", "-f", "null", "-"]
    log = subprocess.run(cmd, text=True, stdout=subprocess.DEVNULL, stderr=subprocess.PIPE, check=True)
    # ffmpeg can append the muxer summary after the JSON on stderr.
    stats, _ = json.JSONDecoder().raw_decode(log.stderr[log.stderr.rindex("{"):])
    integrated = float(stats["input_i"])
    peak = float(stats["input_tp"])
    assert abs(integrated + 14) < .45 and peak < -1, (integrated, peak)
    return {"integratedLUFS": integrated, "truePeakDBTP": peak, "rangeLU": float(stats["input_lra"])}


def decoded(path, w, h):
    # One packed RGB thumbnail for each decoded frame, in presentation order.
    cmd = ["ffmpeg", "-v", "error", "-nostdin", "-xerror", "-threads", "2", "-filter_threads", "2"]
    if path.suffix == ".ffconcat":
        cmd += ["-f", "concat"]
    cmd += ["-i", str(path), "-map", "0:v:0", "-an", "-vf", f"scale={w}:{h}:flags=area",
            "-fps_mode", "passthrough", "-pix_fmt", "rgb24", "-f", "rawvideo", "pipe:1"]
    with subprocess.Popen(cmd, stdout=subprocess.PIPE) as job:
        for _ in range(END):
            data = job.stdout.read(w * h * 3)
            if len(data) != w * h * 3:
                raise ValueError("Incomplete delivery " + str(path))
            yield np.frombuffer(data, np.uint8).reshape(h, w, 3)
        assert not job.stdout.read(1), "Unexpected trailing frame"
        assert job.wait() == 0


def audit_cut(i, against_sources):
    w, h = SIZES[i]
    path = FILMS[i]
    video, audio = streams(path)
    assert video["codec_name"] == "h264" and video["pix_fmt"] == "yuv420p"
    assert (video["width"], video["height"]) == (w, h) and video["color_space"] == "bt709"
    assert int(video["nb_frames"]) == END and video["r_frame_rate"] == "30/1"
    assert audio["codec_name"] == "aac" and int(audio["sample_rate"]) == 48000 and audio["channels"] == 2
    assert all(abs(float(stream["duration"]) - 165) < .025 for stream in [audio, video])
    assert all(abs(float(stream["start_time"])) < .002 for stream in [audio, video])
    with path.open("rb") as f:
        header = f.read(512 * 1024)
        assert 0 < header.find(b"moov") < header.find(b"mdat")
    assert path.stat().st_size < 100 * 1024 * 1024
    root = WORK / path.stem
    root.mkdir(exist_ok=True)
    width, height = (320, 180) if i == 0 else (216, 270)
    images = decoded(path, width, height)
    if against_sources:
        ref = decoded(TMP / "editorial" / path.stem / "reel.ffconcat", width, height)
        review = zip(images, ref, strict=True)
    else:
        review = ((a, None) for a in images)
    stamps = {s.pos + int(.59 * len(s)): s for s in SHOTS}
    compiler = []
    black = []
    picked = []
    last = None
    current = 0
    largest = (0, 0)
    for n, (frame, master) in enumerate(review):
        if n in stamps:
            pic = Image.fromarray(frame)
            picked.append((stamps[n], pic))
        if master is not None:
            err = float(cv.absdiff(master, frame).mean())
            compiler.append(err)
        if frame.max() <= 16:
            black.append(n)
        if last is not None and float(cv.absdiff(last, frame).mean()) < .016:
            current += 1
            largest = max(largest, (current, n))
        else:
            current = 0
        last = frame
        # Five frames a second for the projection sheets, with no skipped time ranges.
        if n % 6 == 0:
            k = n // 6
            cols = 5 if i == 0 else 7
            pos = k % (cols * 5)
            if pos == 0:
                board = np.zeros((height*5, width*cols, 3), np.uint8)
            y, x = divmod(pos, cols)
            board[y*height:(y+1)*height, x*width:(x+1)*width] = frame
            if pos + 1 == cols*5 or n+6 >= END:
                Image.fromarray(board).save(root / f"{k//(cols*5):02}.jpg", quality=94)
    assert len(picked) == len(SHOTS)
    report = {"name": path.name, "sha256": digest(path), "bytes": path.stat().st_size,
              "video": video, "audio": audio, "moovBeforeMdat": True, "darkFrames": black,
              "longestNearStill": {"length": largest[0], "lastFrame": largest[1]}}
    if compiler:
        errors = np.asarray(compiler)
        estimate = {
            "framesChecked": len(errors), "thumbnail": [width, height],
            "meanAbsolute8BitError": round(float(np.mean(errors)), 4),
            "worstFrame": int(np.argmax(errors)), "worstFrameMean": round(float(np.max(errors)), 4),
        }
        report["comparedToLosslessEdit"] = estimate
        print(estimate, flush=True)
        assert estimate["framesChecked"] == END and estimate["worstFrameMean"] < 10
    report["levels"] = loudness(path)
    print(path.name, report["levels"], flush=True)
    write(root / "quality.json", report)
    return report, picked


def proof_sheet(wide, social):
    # A single page for each of the three acts, built from the two encoded delivery files.
    face = ImageFont.truetype(str(P / "tools/type/sourcesans3.ttf"), 21)
    for part, (a, b) in enumerate([(0, 15), (15, 115), (115, 165)], 1):
        both = [(s, x, y) for (s, x), (t, y) in zip(wide, social, strict=True)
                if s.key == t.key and 30 * a <= s.pos < 30 * b]
        cols = min(len(both), 3)
        rows = (len(both) + cols - 1) // cols
        canvas = Image.new("RGB", (20 + cols*486, 28 + rows*232), "#090a0d")
        draw = ImageDraw.Draw(canvas)
        for k, (s, x, y) in enumerate(both):
            col, row = k % cols, k // cols
            left, top = 20+col*486, 16+row*232
            canvas.paste(x, (left, top))
            canvas.paste(y.resize((144, 180), Image.Resampling.LANCZOS), (left+324, top))
            t = s.pos//30
            draw.text((left, top+186), f"{t//60:02}:{t%60:02}   {s.key}", font=face, fill="#f1cd88")
        canvas.save(VIDEO / f"act-{part}.jpg", quality=92, subsampling=0)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--ingredients", action="store_true", help="Check inputs without reading the masters")
    parser.add_argument("--compare", action="store_true", help="Compare every print frame to the lossless edit")
    args = parser.parse_args()
    checks = ingredients()
    if not args.ingredients:
        results, picks = zip(*[audit_cut(i, args.compare) for i in range(2)])
        proof_sheet(*picks)
        checks["masters"] = results
        write(VIDEO / "screening.json", checks)

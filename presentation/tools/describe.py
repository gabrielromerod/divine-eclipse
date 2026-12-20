"""Optional extended audio description. Pause at edit marks, then resume frame for frame.

The two primary trailers never use these interruptions. The accessible copy has its own
captions and narration, and includes the entire story, shot sequence and score.
"""
import argparse
import json
import math
import re
import shutil
import subprocess
from pathlib import Path
from hashlib import sha256

import numpy as np
import soundfile as sf
from scipy import signal, ndimage

from google_audio import P, DESCRIPTIONS, AUDIO, SCRIPT
from readthrough import select
from soundstage import R, stamp, fade, norm, biq, db

TMP = P / ".work/described"
SRC = P / "video/description"
MEDIA = P / "site/media"
MOVIE = MEDIA / "the-pact-described.mp4"
VTT = MOVIE.with_suffix(".vtt")
TMP.mkdir(parents=True, exist_ok=True)
FRAME = R // 30
assert len(DESCRIPTIONS) == 23 and R == 48000


def chosen():
    takes = SCRIPT.split("**Description takes**")[1].split(chr(96))[1].split()
    assert len(takes) == len(DESCRIPTIONS)
    for take, (index, stop, words, note) in zip(takes, DESCRIPTIONS, strict=True):
        assert take.startswith("ad" + index) and len(take) == 5
        yield take, int(stop), words.replace("U S D C", "USDC")


def install():
    SRC.mkdir(parents=True, exist_ok=True)
    checksums = {}
    for take, _, _ in chosen():
        name = take + ".wav"
        dest = SRC / name
        shutil.copyfile(AUDIO / name, dest)
        checksums[name] = sha256(dest.read_bytes()).hexdigest()
    (SRC / "takes.json").write_text(json.dumps(checksums, indent=2) + "\n")


def make_voice(name, manifest):
    src = SRC / (name + ".wav")
    assert manifest[src.name] == sha256(src.read_bytes()).hexdigest()
    voice, original = sf.read(src, dtype="float32")
    assert original == 24000 and voice.ndim == 1
    x = signal.resample_poly(select(voice, original), 2, 1)
    x = biq(x, "highpass", 78)
    # Keep a dry, distinct voice in the centre. Tame sibilants, retain the breath.
    x = norm(x, -20)
    bright = biq(x, "highpass", 5400)
    level = np.sqrt(np.maximum(0, ndimage.uniform_filter1d(bright**2, R // 80)))
    x -= bright * np.clip(7 * (level - .032), 0, .32)
    envelope = np.sqrt(np.maximum(0, ndimage.uniform_filter1d(x**2, R // 14)))
    x /= np.maximum(1, envelope / .114)**.4
    return np.tanh(norm(fade(x, .01, .018), -17.65))


def to_seconds(tc):
    return sum(float(n) * z for n, z in zip(tc.split(":"), (3600, 60, 1)))


def phrase_split(words):
    # Use the spoken pause where possible. The three longer sentences straddle two cues.
    for marker in (" a champion in red", " and Athena agree", " just under one point"):
        if marker in words:
            a, b = words.split(marker, 1)
            return [a, marker.strip() + b]
    return re.split(r"(?<=[.!?]) ", words)


def linebreak(words):
    # Balance the widths and keep proper names, numbers and noun phrases intact.
    for marker in (" outlines a black sun", " beside sixteen portraits", " split a contract evenly",
                   " zero point four", " Zeus stands alone", " zero point zero five",
                   " from the mirror", " the drums of", " in a simulation", " breaks Zeus",
                   " the allies face", " less than his ticket", " that leaving",
                   " whose face", " the gold rim"):
        if len(words) > 41 and marker in words:
            words = words.replace(marker, "\n" + marker[1:], 1)
            break
    assert all(len(line) <= 41 for line in words.splitlines()), words
    return words


def align(words, x, start, dur):
    sentences = phrase_split(words)
    # A short RMS valley closest to the approximate phrase time pins each subtitle break.
    power = np.log10(1e-8 + np.mean(x[:(len(x)//480)*480].reshape(-1,480)**2, axis=1))
    power = ndimage.uniform_filter1d(power, 5)
    marks = [0.]
    for i in range(1, len(sentences)):
        estimate = len(" ".join(sentences[:i])) / len(words) * len(x) / R
        mid = np.arange(len(power)) / 100
        feasible = (mid >= marks[-1] + .8) & (mid <= len(x)/R - .8 * (len(sentences)-i))
        cost = np.where(feasible, np.clip(power, -6, 0) + 5*(mid-estimate)**2, np.inf)
        assert np.isfinite(cost.min()), words
        marks.append(round(.20 + np.argmin(cost)/100, 3))
    marks.append(dur)
    return [(start+marks[j], start+marks[j+1], "<v Description>" + linebreak(sentence) + "</v>")
            for j, sentence in enumerate(sentences)]


def write_tracks(inserts, described):
    cues = list(described)
    for span in (MEDIA / "the-pact.vtt").read_text().strip().split("\n\n")[1:]:
        tc, content = span.split("\n", 1)
        a, b = map(to_seconds, tc.split(" --> "))
        assert not any(a < k/30 < b for k, _ in inserts), (tc, content)
        offset = sum(length for k, length in inserts if k/30 <= a) / 30
        cues.append((a+offset, b+offset, content))
    lines = ["WEBVTT"]
    prev = 0
    for a, b, words in sorted(cues):
        assert b > a and a >= prev - .0006, (prev, a, b, words)
        assert len(words.splitlines()) <= 2, words
        lines.append(f"{stamp(a, '.')} --> {stamp(b, '.')}\n{words}")
        prev = b
    VTT.write_text("\n\n".join(lines) + "\n")
    # The primary dialogue is burned into the picture. Present only *new* subtitles
    # in the active native track, plus a complete download for external players.
    extra = [lines[0]] + [item for item in lines[1:] if "<v Description>" in item]
    assert len(extra) == len(described) + 1
    (MEDIA / "the-pact-description-cues.vtt").write_text("\n\n".join(extra) + "\n")
    return len(cues)


def render_sound():
    mix, rate = sf.read(P / ".work/mix/master.wav", dtype="float32")
    assert rate == R and mix.shape == (4950*FRAME, 2)
    total = 0
    last = 0
    inserts, marks, notes = [], [], []
    manifest = json.loads((SRC / "takes.json").read_text())
    with sf.SoundFile(TMP / "extended.wav", "w", samplerate=R, channels=2, subtype="PCM_24") as f:
        for take, stop, words in chosen():
            assert stop > last and stop < 4950
            cut = stop * FRAME
            x = make_voice(take, manifest)
            delay = math.ceil((len(x) + R * .48) / FRAME)
            a = (stop+total) / 30
            dur = delay / 30
            marks.extend(align(words, x, a, dur))
            notes.append({"take": take, "pauseBeforeFrame": stop, "holdFrames": delay,
                          "starts": round(a, 3), "ends": round(a+dur, 3)})
            # Tight ramps at the two sample boundaries prevent clicks. Decay the space of
            # the preceding score behind the introduction without repeating its words.
            part = fade(mix[last*FRAME:cut].copy(), .012, .009 if stop == 4140 else .048)
            f.write(part)
            bed = np.zeros((delay*FRAME, 2), dtype="float32")
            room = biq(mix[max(0,cut-R//3):cut][::-1], "lowpass", 380)
            bed[:len(room)] += fade(room, .012, .298) * .27
            pos = round(.20*R)
            bed[pos:pos+len(x)] += x[:,None]
            f.write(bed)
            inserts.append((stop, delay))
            last = stop
            total += delay
        f.write(fade(mix[last*FRAME:].copy(), .015, 0))
    count = write_tracks(inserts, marks)
    report = {"fps": 30, "originalFrames": 4950, "additionalFrames": total, "captionCues": count,
              "durationSeconds": round((4950+total)/30, 3), "interruptions": notes}
    (TMP / "timing.json").write_text(json.dumps(report, indent=2) + "\n")
    print("Extended audio", len(marks), "description cues,", report["durationSeconds"], "seconds")
    return report


def encode(report):
    # Keep the original cadence exactly. Each sum term extends just the previous frame.
    count = report["originalFrames"] + report["additionalFrames"]
    ticks = "".join("+%d*gte(N,%d)" % (q["holdFrames"], q["pauseBeforeFrame"])
                    for q in report["interruptions"])
    filters = (f"settb=1/30,setpts='N{ticks}',fps=30,"
               "scale=1280:720:flags=lanczos+accurate_rnd,format=yuv420p,setsar=1")
    out = TMP / "described.mp4"
    assert (MEDIA / "the-pact.mp4").is_file()
    cmd = ["ffmpeg", "-y", "-v", "error", "-nostdin", "-xerror", "-threads", "3", "-filter_threads", "2",
           "-i", str(MEDIA / "the-pact.mp4"), "-i", str(TMP / "extended.wav"),
           "-map", "0:v:0", "-map", "1:a:0", "-vf", filters, "-c:v", "libx264", "-preset", "medium",
           "-threads", "5", "-pix_fmt", "yuv420p", "-crf", "17", "-maxrate", "2900k", "-bufsize", "5800k",
           "-g", "60", "-color_range", "tv", "-color_primaries", "bt709", "-color_trc", "bt709",
           "-colorspace", "bt709", "-c:a", "aac", "-ar", "48000", "-ac", "2", "-b:a", "192k",
           "-map_metadata", "-1", "-map_chapters", "-1", "-movflags", "+faststart",
           "-metadata", "title=Divine Eclipse | The Pact with extended audio description", str(out)]
    subprocess.run(cmd, check=True)
    info = json.loads(subprocess.check_output(["ffprobe", "-v", "error", "-show_streams",
                                              "-of", "json", str(out)]))["streams"]
    assert int(info[0]["nb_frames"]) == count
    assert abs(float(info[1]["duration"])-count/30) < .023
    assert out.stat().st_size < 100*1024**2
    from review_film import loudness, digest
    report.update(levels=loudness(out), bytes=out.stat().st_size, sha256=digest(out),
                  captionsSHA256=digest(VTT))
    out.replace(MOVIE)
    (SRC / "timing.json").write_text(json.dumps(report, indent=2) + "\n")
    print("Described player", report["bytes"], "bytes,", report["levels"])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--install", action="store_true", help="Copy the chosen studio WAVs to video/description")
    parser.add_argument("--audio-only", action="store_true", help="Prepare VTT and the mix before the print")
    args = parser.parse_args()
    if args.install:
        install()
    report = render_sound()
    if not args.audio_only:
        encode(report)

"""Check image cadence, audio returns and captions in the delivered extended edition."""
import json
import subprocess

import numpy as np

from describe import MEDIA, SRC, VTT, MOVIE, to_seconds
from review_film import digest, streams


def decode(path, video):
    args = ["ffmpeg", "-nostdin", "-xerror", "-v", "error", "-filter_threads", "2", "-threads", "2", "-i", str(path)]
    if video:
        args += ["-an", "-vf", "scale=160:90:flags=area", "-fps_mode", "passthrough",
                 "-f", "rawvideo", "-pix_fmt", "gray", "pipe:1"]
        with subprocess.Popen(args, stdout=subprocess.PIPE) as proc:
            while data := proc.stdout.read(160 * 90):
                assert len(data) == 160 * 90
                yield np.frombuffer(data, dtype="uint8").astype(np.int16)
            assert proc.wait() == 0
    else:
        # One frame spans exactly 800 samples at 24 kHz.
        args += ["-vn", "-ac", "1", "-ar", "24000", "-f", "f32le", "pipe:1"]
        yield np.frombuffer(subprocess.check_output(args), np.float32)


def cues(path):
    spans = path.read_text().strip().split("\n\n")
    assert spans[0] == "WEBVTT"
    out = []
    last = 0
    for item in spans[1:]:
        timing, words = item.split("\n", 1)
        a, b = (round(to_seconds(t), 3) for t in timing.split(" --> "))
        assert a >= last and b > a
        out.append((a, b, words))
        last = b
    return out


def main():
    info = json.loads((SRC / "timing.json").read_text())
    src = MEDIA / "the-pact.mp4"
    assert info["sha256"] == digest(MOVIE) and info["captionsSHA256"] == digest(VTT)
    timings = {row["pauseBeforeFrame"]: row["holdFrames"] for row in info["interruptions"]}
    assert len(timings) == 23
    v, a = streams(MOVIE)
    assert v["r_frame_rate"] == "30/1" and int(v["nb_frames"]) == 8757
    assert (v["width"], v["height"]) == (1280, 720)
    assert abs(float(a["duration"]) - 291.9) < .025
    with MOVIE.open("rb") as f:
        head = f.read(512 * 1024)
        assert 0 < head.find(b"moov") < head.find(b"mdat")
    intro = cues(src.with_suffix(".vtt"))
    new = cues(MEDIA / "the-pact-description-cues.vtt")
    all_cues = cues(VTT)
    assert len(intro) == len(new) == 44 and len(all_cues) == 88
    assert [item for item in all_cues if item[2].startswith("<v Description>")] == new
    assert all(any(c["starts"] <= x and y <= c["ends"] for c in info["interruptions"]) for x, y, _ in new)
    shifted = [item for item in all_cues if item not in new]
    for (left, right, text), (start, end, other) in zip(intro, shifted, strict=True):
        delta = sum(n for frame, n in timings.items() if frame / 30 <= left) / 30
        assert text == other and max(abs(start - left - delta), abs(end - right - delta)) <= .0006
    print("All 88 caption cues are in their windows.", flush=True)
    original = decode(src, True)
    extended = decode(MOVIE, True)
    residuals = []
    for i in range(4950):
        image = next(original)
        for _ in range(timings.get(i + 1, 0) + 1):
            residuals.append(float(np.mean(np.abs(image - next(extended)))))
    assert next(original, None) is None and next(extended, None) is None
    assert len(residuals) == 8757 and max(residuals) < 7, (int(np.argmax(residuals)), max(residuals))
    print("Every displayed frame follows the 23 hold points.", flush=True)
    dry = next(decode(src, False))
    wet = next(decode(MOVIE, False))
    correlations = []
    last, offset = 0, 0
    for frame, delay in list(timings.items()) + [(4950, 0)]:
        # Exclude fades and encoder padding at each cut.
        x = dry[last * 800 + 1440:frame * 800 - 1440]
        y = wet[(last + offset) * 800 + 1440:(frame + offset) * 800 - 1440]
        assert len(y) == len(x) > 0
        if float(np.max(np.abs(x))) > .0001:
            correlations.append(float(np.corrcoef(x, y)[0, 1]))
        last, offset = frame, offset + delay
    assert min(correlations) > .90 and len(correlations) >= 23, correlations
    results = {"original": digest(src), "described": info["sha256"], "extendedFramesCompared": len(residuals),
               "thumbnail": [160, 90], "meanAbsoluteLumaError": round(float(np.mean(residuals)), 5),
               "worstFrameMean": round(max(residuals), 5), "checkedAudioSpans": len(correlations),
               "minimumMonoCorrelation": round(min(correlations), 5), "captionsChecked": len(all_cues),
               "nativeDescriptionCues": len(new), "pauses": len(timings)}
    (SRC / "review.json").write_text(json.dumps(results, indent=2) + "\n")
    print(results)


if __name__ == "__main__":
    main()

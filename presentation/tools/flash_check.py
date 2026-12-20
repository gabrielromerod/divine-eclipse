"""Review rapid reversals in the delivered video. This screen cannot certify safety.

At 192 x 144, a 64 x 48 moving window approximates the 341 x 256 region on
a 1024 x 768 reference display in the W3C guidance for SC 2.3.1. Scan every
frame and every overlapping second, even across edits. Measure luminance
turns from the last extreme, rather than just adjacent samples.
"""
from collections import deque
import json
from pathlib import Path
import subprocess
import sys

import cv2 as cv
import numpy as np

P = Path(__file__).resolve().parents[1]
MEDIA = P / "site/media"
Z = np.arange(256, dtype=np.float32) / 255
LINEAR = np.where(Z <= .04045, Z / 12.92, ((Z + .055) / 1.055) ** 2.4)
cv.setNumThreads(1)


def scan(file):
    meta = json.loads(subprocess.check_output(["ffprobe", "-v", "error", "-select_streams", "v:0",
        "-show_entries", "stream=width,height,r_frame_rate,nb_frames", "-of", "json", str(file)]))["streams"][0]
    if "nb_frames" not in meta:
        meta["nb_frames"] = subprocess.check_output(["ffprobe", "-v", "error", "-select_streams", "v:0",
            "-count_packets", "-show_entries", "stream=nb_read_packets", "-of", "csv=p=0", str(file)]).strip()
    assert meta["r_frame_rate"] == "30/1"
    fit = min(192 / meta["width"], 144 / meta["height"])
    w, h = round(meta["width"]*fit), round(meta["height"]*fit)
    window = (64, 48)
    turns = np.zeros((h, w), np.int16)
    red_turns = turns.copy()
    history = deque()
    seconds = {}
    top = [(0, 0), (0, 0), (0, 0)]
    cmd = ["ffmpeg", "-v", "error", "-xerror", "-nostdin", "-threads", "2", "-filter_threads", "1", "-i", str(file),
           "-an", "-vf", f"scale={w}:{h}:flags=area", "-fps_mode", "passthrough", "-pix_fmt", "rgb24", "-f", "rawvideo", "-"]
    with subprocess.Popen(cmd, stdout=subprocess.PIPE) as proc:
        for frame in range(int(meta["nb_frames"])):
            data = proc.stdout.read(w * h * 3)
            assert len(data) == w * h * 3
            red, green, blue = LINEAR[np.frombuffer(data, np.uint8).reshape(h, w, 3)].transpose(2, 0, 1)
            y = .2126 * red + .7152 * green + .0722 * blue
            # Conservative red flag. Include saturation even without the second chromaticity test.
            saturated = (red > 0) & (red >= .8 * (red + green + blue))
            if frame == 0:
                low = high = y
                direction = np.zeros((h, w), np.int8)
                was_red = saturated
                continue
            rise = (direction != 1) & (y - low >= .1) & (low < .8)
            fall = (direction != -1) & (high - y >= .1) & (y < .8)
            direction[rise] = 1
            direction[fall] = -1
            low = np.where(fall | rise, y, np.minimum(low, y))
            high = np.where(fall | rise, y, np.maximum(high, y))
            turn = rise | fall
            red_switch = saturated ^ was_red
            was_red = saturated
            turns += turn
            red_turns += red_switch
            history.append((turn, red_switch))
            if len(history) > 30:
                old, old_red = history.popleft()
                turns -= old
                red_turns -= old_red
            # Count pixels with at least 7 transitions, including parts of pairs at window edges.
            general, reds = turns >= 7, red_turns >= 7
            for n, mask in enumerate((general, reds, general | reds)):
                if not mask.any():
                    continue
                counts = cv.boxFilter(mask.astype("uint8"), cv.CV_32F, window, normalize=False,
                                      borderType=cv.BORDER_CONSTANT)
                v = float(counts.max()) / (window[0] * window[1])
                if n == 2 and v > seconds.get(frame // 30, (0, 0))[0]:
                    seconds[frame // 30] = (v, frame)
                if v > top[n][0]:
                    top[n] = (v, frame)
        assert not proc.stdout.read(1) and proc.wait() == 0
    result = {"file": file.name, "frames": int(meta["nb_frames"]), "raster": [w, h],
              "maxWindowFraction": {k: round(v[0], 6) for k, v in zip(["general", "redSwitch", "union"], top)},
              "inspectFrame": top[2][1],
              "reviewPeaks": [{"frame": f, "fraction": round(v, 6)}
                              for v, f in sorted(seconds.values(), reverse=True) if v >= .12]}
    print(result, flush=True)
    return result


if __name__ == "__main__":
    files = sorted(MEDIA.glob("*.mp4")) + [P / "video/the-pact-social.mp4"]
    if len(sys.argv) > 1:
        files = [Path(a) for a in sys.argv[1:]]
    rows = [scan(p) for p in files]
    if len(sys.argv) == 1:
        assert len(rows) == 10
        (P / "video/rapid-changes.json").write_text(json.dumps(rows, indent=2) + "\n")
    assert max(r["maxWindowFraction"]["union"] for r in rows) < .25, "Inspect the affected edit"

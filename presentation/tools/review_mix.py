"""Compare the delivered stereo prints with the mix and check dialogue in mono."""
import json
import subprocess
from pathlib import Path

import numpy as np
import soundfile as sf
from scipy.signal import butter, sosfilt

P = Path(__file__).resolve().parents[1]
MIX = P / ".work/mix"
RATE = 48000
BAND = butter(3, (250, 5000), btype="bandpass", fs=RATE, output="sos")


def speech_band(x):
    return sosfilt(BAND, x.mean(axis=1)).reshape(-1, 960)


def windows():
    rows = []
    with sf.SoundFile(MIX / "dialogue.wav") as voices, sf.SoundFile(MIX / "score.wav") as score, \
            sf.SoundFile(MIX / "effects.wav") as effects:
        for start, end, cue, speaker, _ in json.loads((MIX / "voices.json").read_text()):
            count = round((end - start) * 50) * 960
            for bus in voices, score, effects:
                assert bus.samplerate == RATE
                bus.seek(round(start * RATE))
            voice = speech_band(voices.read(count, dtype="float32"))
            bed = speech_band(score.read(count, dtype="float32") + effects.read(count, dtype="float32"))
            energy = np.mean(voice ** 2, axis=1)
            active = energy >= energy.max() * .01
            assert np.count_nonzero(active) >= 8
            snr = 10 * np.log10(energy[active].mean() / np.mean(bed[active] ** 2))
            rows.append({"line": cue, "speaker": speaker, "voiceAboveScoreAndFXdB": round(float(snr), 2)})
    assert len(rows) == 37
    return rows


def compare(film):
    cmd = ["ffmpeg", "-v", "error", "-nostdin", "-xerror", "-threads", "2", "-i", str(film),
           "-vn", "-ac", "2", "-ar", str(RATE), "-f", "f32le", "pipe:1"]
    with sf.SoundFile(MIX / "master.wav") as master, subprocess.Popen(cmd, stdout=subprocess.PIPE) as proc:
        levels, peak, checked = [], 0., 0
        for chunk in master.blocks(blocksize=RATE, dtype="float32"):
            samples = np.frombuffer(proc.stdout.read(chunk.size * 4), np.float32).reshape(-1, 2)
            assert samples.shape == chunk.shape
            peak = max(peak, float(np.abs(samples).max()))
            for src, out in zip(chunk.T, samples.T, strict=True):
                if np.max(np.abs(src)) > .01:
                    levels.append(float(np.corrcoef(src, out)[0, 1]))
            checked += len(samples)
        tail = len(proc.stdout.read()) // 8
        assert proc.wait() == 0 and tail < 1024
        assert peak < 1 and checked == 165 * RATE and min(levels) > .92
    return {"print": film.name, "sampleFrames": checked, "maxAbsSample": round(peak, 6),
            "minimumOneSecondChannelCorrelation": round(min(levels), 5)}


if __name__ == "__main__":
    lines = windows()
    minimum = min(lines, key=lambda row: row["voiceAboveScoreAndFXdB"])
    print("Lowest foreground ratio", minimum, flush=True)
    prints = [compare(f) for f in (P / "site/media/the-pact.mp4", P / "video/the-pact-social.mp4")]
    print(prints)
    out = {"bandHz": [250, 5000], "format": "Mono stems before the final limiter, 20 ms blocks within 20 dB of each line peak.",
           "lines": lines, "stereo": prints}
    (P / "video/mix-review.json").write_text(json.dumps(out, indent=2) + "\n")

"""Check the presentation timestamp of every frame and audio packet, independent of playback speed."""
from fractions import Fraction
from hashlib import file_digest
import json
from pathlib import Path
import subprocess


ROOT = Path(__file__).resolve().parents[1]


def verify(name, frames):
    path = ROOT / name
    data = json.loads(subprocess.check_output([
        "ffprobe", "-v", "error", "-of", "json", "-show_entries",
        "stream=index,codec_type,time_base,duration_ts,start_pts,nb_frames,sample_rate:"
        "packet=stream_index,pts,duration:packet_side_data=skip_samples,discard_padding",
        str(path)
    ]))
    with path.open("rb") as f:
        report = {"name": name, "sha256": file_digest(f, "sha256").hexdigest()}
    expected = Fraction(frames, 30)
    assert sorted(s["codec_type"] for s in data["streams"]) == ["audio", "video"]
    for stream in data["streams"]:
        # B-frames may occur in a different order in the file and on screen.
        packets = sorted((p for p in data["packets"] if p["stream_index"] == stream["index"]),
                         key=lambda p: p["pts"])
        tick = Fraction(stream["time_base"])
        assert len(packets) == int(stream["nb_frames"])
        assert stream["start_pts"] == 0 and stream["duration_ts"] * tick == expected
        for a, b in zip(packets, packets[1:]):
            assert a["duration"] > 0 and a["pts"] + a["duration"] == b["pts"], (name, a, b)
        end = (packets[-1]["pts"] + packets[-1]["duration"]) * tick
        assert end == expected
        if stream["codec_type"] == "video":
            assert len(packets) == frames and packets[0]["pts"] == 0
            assert all(p["duration"] * tick == Fraction(1, 30) for p in packets)
            report.update(frames=frames, frameSeconds="1/30")
        else:
            # FFprobe reports a negative timestamp for AAC priming and a trimmed final duration.
            rate = int(stream["sample_rate"])
            skip = sum(d.get("skip_samples", 0) for d in packets[0].get("side_data_list", []))
            assert rate == 48000 and packets[0]["pts"] * tick + Fraction(skip, rate) == 0
            report.update(audioPackets=len(packets), primingSamples=skip, audioSamples=int(rate * end))
    return dict(report, seconds=float(expected), gaps=0, overlaps=0)


if __name__ == "__main__":
    results = [verify("site/media/the-pact.mp4", 4950),
               verify("video/the-pact-social.mp4", 4950),
               verify("site/media/the-pact-described.mp4", 8757)]
    (ROOT / "video/sources/media-timing.json").write_text(json.dumps(results, indent=2) + "\n")
    for result in results:
        print(result["name"], result["frames"], "video frames,", result["audioPackets"],
              "audio packets, contiguous through", result["seconds"], "seconds")

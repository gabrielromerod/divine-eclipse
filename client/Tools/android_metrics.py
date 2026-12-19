"""Capture the Unity SurfaceView's actual presentation times, memory and battery temperature."""
from __future__ import annotations

import re
import shlex
from math import ceil
from time import monotonic_ns, time

PACKAGE = "com.divineeclipse.game"


def layers(text):
    """AOSP switched from raw names to RequestedLayerState descriptions. Ignore background surfaces."""
    for line in text.splitlines():
        if ("SurfaceView" not in line or PACKAGE+"/" not in line or "Background" in line):
            continue
        key = line.strip().split("{", 1)[-1]
        yield re.split(r" (?:parentId|relativeParentId|z|layerStack)=", key)[0].rstrip("}")


def present_ns(text):
    """FrameTracker columns are desired, actual and ready. Ignore default and pending fences."""
    times = set()
    for row in text.splitlines()[1:]:
        triplet = row.split()
        if len(triplet) == 3 and triplet[1].isdecimal():
            value = int(triplet[1])
            if 0 < value < (1 << 63)-1:
                times.add(value)
    return sorted(times)


def memory_kib(data):
    m = re.search(r"(?:TOTAL PSS:\s*|^\s*TOTAL\s+)([\d,]+)", data, re.M)
    if m:
        return int(m[1].replace(",", ""))


def battery_deci_c(data):
    m = re.search(r"^\s*temperature:\s*(-?\d+)\s*$", data, re.M)
    if m:
        return int(m[1])


def summary(samples):
    deltas = []
    gaps = 0
    previous = set()
    last = None
    for sample in samples:
        stamps = sample["presentNs"]
        if not stamps:
            previous = set()
            gaps += 1
            continue
        # Add intervals between consecutive presents, only once. Never bridge a truncated ring buffer.
        if last is not None and not previous.intersection(stamps):
            gaps += 1
        for a, b in zip(stamps, stamps[1:]):
            if last is None or b > last:
                deltas.append(b - a)
        previous = set(stamps)
        last = max(last or 0, stamps[-1])
    pss = [s["pssKiB"] for s in samples if s.get("pssKiB") is not None]
    battery = [s["batteryDeciC"] for s in samples if s.get("batteryDeciC") is not None]
    return {
        "framesWithInterval": len(deltas),
        "secondsObserved": round(sum(deltas)/1e9, 3),
        "missingOrDisjointWindows": gaps,
        "meanPresentedFPS": round(len(deltas)*1e9/sum(deltas), 2) if deltas else None,
        "p95FrameMs": round(sorted(deltas)[ceil(len(deltas)*0.95)-1]/1e6, 2) if deltas else None,
        "peakPssKiB": max(pss, default=None),
        "batteryCelsius": [min(battery)/10, max(battery)/10] if battery else None,
        "memorySamples": len(pss),
        "temperatureSamples": len(battery),
    }


class Monitor:
    """Call at least once per second. Pass a serial-scoped adb shell function."""
    def __init__(self, shell):
        self.run = shell
        self.layer = None
        self.last = 0
        self.next_sensors = 0

    def measure(self):
        when = monotonic_ns()

        def read(key):
            return present_ns(self.run("dumpsys SurfaceFlinger --latency " + shlex.quote(key)))

        stamps = read(self.layer) if self.layer else []
        if not stamps or stamps[-1] <= self.last:
            options = list(layers(self.run("dumpsys SurfaceFlinger --list")))
            for key in sorted(options, key=lambda k: "BLAST" not in k):
                candidate = read(key)
                if candidate and candidate[-1] > self.last:
                    self.layer, stamps = key, candidate
                    break
            else:
                stamps = []
        if stamps:
            self.last = stamps[-1]
        entry = {"utcMillis": round(time()*1000), "presentNs": stamps}
        if when >= self.next_sensors:
            entry["batteryDeciC"] = battery_deci_c(self.run("dumpsys battery"))
            entry["pssKiB"] = memory_kib(self.run("dumpsys meminfo -s "+PACKAGE))
            self.next_sensors = when+5_000_000_000
        return entry

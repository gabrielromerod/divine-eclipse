"""The Android release parser must reject missing, stale and non-Unity frame data."""
from unittest import TestCase
from android_metrics import PACKAGE, battery_deci_c, layers, memory_kib, present_ns, summary


class StatsTest(TestCase):
    def test_surface(self):
        key = f"c3cc3 SurfaceView[{PACKAGE}/Activity](BLAST)#11"
        other = "SurfaceView[other.game/Activity]#4"
        wrapped = f"RequestedLayerState{{{key} parentId=10 z=1}}"
        rows = [key, wrapped, f"Background for {key}", other]
        self.assertEqual(list(layers("\n".join(rows))), [key, key])
        source = "16666666\n0 0 0\n0 9223372036854775807 1\n1 33 2\n1 33 2\n1 25 0\n"
        self.assertEqual(present_ns(source), [25, 33])

    def test_windowing(self):
        sample = lambda *ns: {"presentNs": [n*1_000_000 for n in ns]}
        rows = [sample(100,120,140), sample(120,140,160), sample(1800,1820), sample()]
        report = summary(rows)
        self.assertEqual(report["framesWithInterval"], 4)
        self.assertEqual(report["missingOrDisjointWindows"], 2)
        self.assertEqual(report["secondsObserved"], 0.08)
        self.assertEqual(report["meanPresentedFPS"], 50)
        self.assertEqual(report["p95FrameMs"], 20)
        self.assertIsNone(summary([])["meanPresentedFPS"])

    def test_sensors(self):
        self.assertEqual(memory_kib("TOTAL PSS:   543671  TOTAL RSS: 673632"), 543671)
        self.assertEqual(memory_kib("  TOTAL  1,123  1,099  0"), 1123)
        self.assertEqual(battery_deci_c("   temperature: 323"), 323)
        self.assertIsNone(battery_deci_c("unavailable"))
        self.assertIsNone(memory_kib("TOTAL RSS: 673632"))
        report = summary([{"presentNs": [], "batteryDeciC": 323, "pssKiB": 532118}])
        self.assertEqual(report["batteryCelsius"], [32.3, 32.3])
        self.assertEqual(report["peakPssKiB"], 532118)
        self.assertIsNone(report["meanPresentedFPS"])

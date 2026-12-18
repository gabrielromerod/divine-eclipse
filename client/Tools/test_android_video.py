"""Exercise host video lifetimes. No ADB, phone, scrcpy or network access."""
from pathlib import Path
from tempfile import TemporaryDirectory
from unittest import TestCase
from unittest.mock import Mock, patch
import subprocess

from android_host_video import HostRecording


class VideoTests(TestCase):
    def setUp(self):
        root = TemporaryDirectory()
        self.addCleanup(root.cleanup)
        self.device = Mock(virtual=False, adb=["adb"])
        self.device.focus.return_value = True
        self.rec = HostRecording(self.device, Path(root.name))
        self.enterContext(patch("android_host_video.shutil.which",return_value="scrcpy"))
        self.enterContext(patch("android_host_video.sleep"))
        self.spawn = self.enterContext(patch("android_host_video.subprocess.Popen"))
        self.child = self.spawn.return_value
        self.child.poll.return_value = None
        self.child.wait.return_value = 0

    def test_long_recording_is_one_passive_session(self):
        self.rec.start()
        self.assertTrue({"--no-control","--no-audio","--no-clipboard-autosync","--no-playback"} <=
                        set(self.spawn.call_args.args[0]))
        for _ in range(1200):
            self.rec.rotate()
        self.spawn.assert_called_once()
        self.rec.path.write_bytes(bytes(2048))
        self.rec.stop()
        self.rec.stop()
        self.assertEqual((1, []), (self.rec.n, self.rec.failures))

    def test_no_first_frame_and_retry_do_not_tear_down_controller(self):
        self.rec.start()
        missing = self.rec.path
        self.rec.stop()
        self.assertEqual(0, self.rec.n)
        self.assertEqual("incomplete file", self.rec.failures[0]["reason"])
        self.rec.start()
        self.assertNotEqual(missing, self.rec.path)
        self.rec.path.write_bytes(bytes(2048))
        self.rec.stop()
        self.assertEqual(1, self.rec.n)

    def test_early_exit_and_timeout_do_not_count(self):
        self.rec.start()
        self.child.poll.return_value = 1
        self.rec.rotate()
        self.assertIsNone(self.rec.pipe)
        self.child.poll.return_value = None
        self.rec.start()
        self.child.wait.side_effect = [subprocess.TimeoutExpired("scrcpy", 12),0]
        self.rec.stop()
        self.child.terminate.assert_called_once()
        self.assertEqual((0, 2), (self.rec.n, len(self.rec.failures)))

    def test_no_recording_outside_game(self):
        self.device.focus.return_value = False
        with self.assertRaises(RuntimeError):
            self.rec.start()
        self.spawn.assert_not_called()

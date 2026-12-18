"""Receive game video only. ADB remains under android_run.py's exclusive control."""
import os
import shutil
import signal
import subprocess
from time import sleep

from android_target import require


class HostRecording:
    """Unlike screenrecord, the host recorder can cover a whole match without rotation."""
    def __init__(self, device, folder):
        self.d = device
        self.folder = folder
        self.pipe = None
        self.n = 0
        self.attempt = 0
        self.failures = []

    def failed(self, reason):
        self.failures.append({"attempt": self.attempt, "reason": reason})
        print("Recording unavailable:", reason, "Game connection retained.", flush=True)

    def start(self):
        require(not self.pipe and self.d.focus(), "Open the game first")
        self.attempt += 1
        binary = shutil.which("scrcpy")
        if not binary or self.d.virtual:
            self.failed("host recorder unavailable")
            return
        self.path = self.folder/f"unreviewed-{self.attempt:03}.mp4"
        if self.path.exists():
            self.failed("recording path occupied")
            return
        args = [binary, "--select-usb", "--no-control", "--no-clipboard-autosync",
                "--no-playback", "--no-audio", "--no-window", "--no-power-on", "--max-fps=30",
                "--video-codec=h264", "--video-bit-rate=5M", "--record="+str(self.path)]
        try:
            self.pipe = subprocess.Popen(args, env={**os.environ,"ADB":self.d.adb[0]},
                stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL,stdin=subprocess.DEVNULL)
        except OSError:
            self.failed("host recorder launch failed")
            return
        sleep(.25)
        self.rotate()

    def rotate(self):
        if self.pipe and self.pipe.poll() is not None:
            self.pipe = None
            self.failed("recorder stopped early")

    def stop(self):
        if not self.pipe:
            return
        proc, self.pipe = self.pipe, None
        if proc.poll() is not None:
            self.failed("recorder stopped early")
            return
        proc.send_signal(signal.SIGINT)
        try:
            code = proc.wait(timeout=12)
        except subprocess.TimeoutExpired:
            proc.terminate()
            try:
                proc.wait(timeout=5)
            except subprocess.TimeoutExpired:
                proc.kill()
                proc.wait()
            self.failed("recorder did not finalize")
            return
        try:
            complete = code == 0 and self.path.is_file() and self.path.stat().st_size > 1000
        except OSError:
            complete = False
        if complete:
            self.n += 1
        else:
            self.failed("incomplete file")

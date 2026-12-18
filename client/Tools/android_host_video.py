"""Receive game video only. ADB remains under android_run.py's exclusive control."""
import os
import shutil
import signal
import subprocess
from time import monotonic, sleep

from android_target import require


class HostRecording:
    def __init__(self, device, folder):
        self.d = device
        self.folder = folder
        self.pipe = None
        self.n = 0

    def start(self):
        require(not self.pipe and self.d.focus(), "Open the game first")
        binary = shutil.which("scrcpy")
        require(binary and not self.d.virtual, "Install scrcpy for the physical capture")
        self.path = self.folder/f"unreviewed-{self.n+1:03}.mp4"
        require(not self.path.exists(), "Choose a fresh segment")
        args = [binary, "--select-usb", "--no-control", "--no-clipboard-autosync",
                "--no-playback", "--no-audio", "--no-window", "--no-power-on", "--max-fps=30",
                "--video-codec=h264", "--video-bit-rate=5M", "--record="+str(self.path)]
        self.started = monotonic()
        self.pipe = subprocess.Popen(args,env={**os.environ,"ADB":self.d.adb[0]},
            stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL,stdin=subprocess.DEVNULL)
        sleep(.25)
        require(self.pipe.poll() is None, "Recorder failed to start")

    def rotate(self):
        if self.pipe:
            require(self.pipe.poll() is None,"Host recorder ended early")
            if monotonic()-self.started >= 150:
                self.stop()
                self.start()

    def stop(self):
        if not self.pipe:
            return
        proc,self.pipe = self.pipe,None
        if proc.poll() is None:
            proc.send_signal(signal.SIGINT)
        try:
            code = proc.wait(timeout=12)
        except subprocess.TimeoutExpired:
            proc.terminate()
            proc.wait(timeout=5)
            raise RuntimeError("Check the last video segment")
        require(code==0 and self.path.is_file() and self.path.stat().st_size>1000, "Invalid game capture")
        self.n += 1

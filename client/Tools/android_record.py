"""Game-only QA capture. Use a private staging directory. Review media before publishing."""
from __future__ import annotations

from hashlib import sha256
import subprocess
from time import monotonic
import secrets
import shlex

from android_target import require


class Recording:
    """Rotate inside Android's three-minute time limit. Stop immediately on focus change."""
    def __init__(self, device, folder):
        self.d = device
        self.folder = folder
        self.pipe = None
        self.started = 0
        self.n = 0

    def start(self):
        require(self.pipe is None and self.d.focus(), "Open Divine Eclipse first")
        self.remote = "/data/local/tmp/de-"+secrets.token_hex(12)+".mp4"
        command = ("echo $$; exec screenrecord --time-limit 165 --bit-rate 5000000 "+self.remote)
        self.pipe = subprocess.Popen([*self.d.adb, "shell",command],stdout=subprocess.PIPE,
                                     stderr=subprocess.DEVNULL,stdin=subprocess.DEVNULL)
        pid = self.pipe.stdout.readline().strip()
        require(pid.isdigit() and int(pid)>1,"Missing screenrecord PID")
        self.pid = int(pid)
        self.started = monotonic()

    def stop(self):
        if self.pipe is None:
            return
        pipe, self.pipe = self.pipe, None
        if pipe.poll() is None:
            # Confirm that this PID still owns our randomly named output before signaling it.
            path = shlex.quote(self.remote)
            self.d.shell(f"if tr '\\0' ' ' </proc/{self.pid}/cmdline |grep -Fq {path}; then kill -2 {self.pid}; fi")
        require(pipe.wait(timeout=12)==0, "Screen recorder did not finish")
        self.n += 1
        dest = self.folder/f"unreviewed-{self.n:03}.mp4"
        self.d.call("pull",self.remote,str(dest),timeout=50)
        local = sha256(dest.read_bytes()).hexdigest()
        require(local==self.d.shell("sha256sum "+self.remote).split()[0], "Incomplete recording")
        self.d.shell("rm -f "+shlex.quote(self.remote))
        require(dest.stat().st_size>1000, "Empty recording")

    def rotate(self):
        if self.pipe is None:
            return
        if monotonic()-self.started>=150:
            self.stop()
            self.start()
        else:
            require(self.pipe.poll() is None,"Screen recorder ended early")

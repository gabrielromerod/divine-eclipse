"""One ADB target per QA run. The only application controlled here is Divine Eclipse."""
from __future__ import annotations

import argparse
from contextlib import contextmanager
import fcntl
from hashlib import sha256
import json
from pathlib import Path
import os
import re
import shlex
import subprocess
import tempfile

from android_metrics import PACKAGE


def require(value, reason):
    if not value:
        raise RuntimeError(reason)


def test_args():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("target", choices=["baseline","handset","D01", "D02", "D03", "D04", "D05", "D06", "virtual"])
    parser.add_argument("folder", type=Path, help="New private evidence folder outside the repository")
    parser.add_argument("--install", type=Path, help="Install a verified release APK if this build is missing")
    parser.add_argument("--launch", action="store_true")
    parser.add_argument("--secure-origin", help="D04 or handset rehearsal. HTTPS player gateway without a trailing slash")
    parser.add_argument("--adb", default=os.environ.get("ADB","adb"))
    return parser.parse_args()


class Device:
    def __init__(self, args):
        self.virtual = args.target == "virtual"
        self.adb = [args.adb, "-s", "emulator-5566"] if self.virtual else [args.adb, "-d"]
        if self.virtual:
            require(self.call("emu","avd","name").splitlines()[0]=="Divine_QA", "Use the isolated QA emulator")
        else:
            require(self.shell("getprop ro.product.model")=="MNA-LX9", "Unexpected USB phone")
        require((self.shell("getprop ro.kernel.qemu")=="1")==self.virtual, "Wrong device class")
        require(self.shell("getprop sys.boot_completed")=="1", "Device has not finished booting")
        require("arm64-v8a" in self.shell("getprop ro.product.cpu.abilist"), "ARM64 required")
        require(int(self.shell("getprop ro.build.version.sdk"))>=26, "Android 8.0 or newer required")

    def call(self,*args,raw=False,timeout=15):
        p = subprocess.run([*self.adb,*args],capture_output=True,timeout=timeout,stdin=subprocess.DEVNULL)
        require(p.returncode==0, "ADB call failed. Check authorization and device state")
        return p.stdout if raw else p.stdout.decode(errors="replace").strip()

    def shell(self,command):
        return self.call("shell",command)

    def focus(self):
        focus = self.shell("dumpsys window | grep -m 1 'mCurrentFocus=' || true")
        return bool(re.search(r"(?:^|\s)"+re.escape(PACKAGE)+r"/[A-Za-z0-9.]+[}\s]",focus))

    def installed(self):
        path = self.shell(f"pm path {PACKAGE} || true")
        if not path:
            return ""
        require(re.fullmatch(r"package:/data/app/[^\r\n]+/base\.apk",path), "Unexpected package path or split APK")
        return self.shell("sha256sum "+shlex.quote(path[8:])).split()[0]

    def prepare(self, args):
        report = json.loads((Path(__file__).resolve().parents[2]/"art/evidence/online/android/build.json").read_text())
        expected = report["sha256"]
        require(report["signatureVerified"] and report["package"]==PACKAGE and report["architecture"]=="arm64-v8a",
                "Build report does not match")
        installed = self.installed()
        if args.target == "baseline":
            # The original scanned ARM64 APK is only for a first install. Never downgrade an existing release.
            expected = "22536873b52521c1cee0f893c730ff496fa62b9a91957769be85b699aef064f8"
            require(not installed or installed == expected, "A different version is already installed")
        if installed!=expected and args.install:
            require(sha256(args.install.read_bytes()).hexdigest()==expected,"APK checksum failed")
            # -r keeps local data. Never uninstall or allow a downgrade or mismatched signing key.
            require("Success" in self.call("install","-r",str(args.install),timeout=180), "Installation failed")
        require(self.installed()==expected,"Install the current APK first")
        return expected

    def launch(self):
        activity = self.shell(f"cmd package resolve-activity --brief {PACKAGE}").splitlines()[-1]
        require(re.fullmatch(re.escape(PACKAGE)+r"/[A-Za-z0-9.]+",activity),"Launcher mismatch")
        self.shell("am start -n "+activity)

    def mapped(self, port=5199):
        records = [line.split() for line in self.call("reverse","--list").splitlines()]
        rows = [p for p in records if len(p)>=2 and p[-2]=="tcp:5199"]
        require(not rows or (len(rows)==1 and rows[0][-1]==f"tcp:{port}"), "Port mapping conflict")
        return bool(rows)

    def reverse(self, port=5199):
        require(port is not None, "Do not forward D04 over USB")
        if self.mapped(port):
            return False
        self.call("reverse","--no-rebind","tcp:5199",f"tcp:{port}")
        require(self.mapped(port), "Lost game mapping")
        return True

    @contextmanager
    def connected(self, port=5199):
        before = self.shell("settings get global stay_on_while_plugged_in")
        require(before.isdecimal() or before=="null","Unknown display setting")
        usb = int(before) if before!="null" else 0
        if port is None:
            require(not self.virtual and not self.mapped(None), "Use a physical phone without USB forwarding for remote access")
        changed = port is not None and self.reverse(port)
        try:
            if not self.virtual:
                # A wired Huawei can expose the debugger on USB while charging as AC.
                battery = self.shell("dumpsys battery")
                require(re.search(r"(?m)^\s*(?:USB|AC) powered: true\s*$",battery), "Connect the charging cable")
                self.shell(f"settings put global stay_on_while_plugged_in {usb|3}")
            yield
        finally:
            if not self.virtual:
                cmd = "delete global stay_on_while_plugged_in" if before=="null" else "put global stay_on_while_plugged_in "+before
                self.shell("settings "+cmd)
            if changed and self.mapped(port):
                self.call("reverse","--remove","tcp:5199")


@contextmanager
def exclusive():
    p = Path(tempfile.gettempdir())/"divine-eclipse-adb.lock"
    fd = os.open(p, os.O_RDWR|os.O_CREAT|os.O_NOFOLLOW,0o600)
    try:
        fcntl.flock(fd,fcntl.LOCK_EX|fcntl.LOCK_NB)
        yield
    finally:
        os.close(fd)

"""One device, one control loop. All money operations and wallet prompts are outside this tool."""
from contextlib import ExitStack, closing
from pathlib import Path
from time import monotonic, time, sleep
import sys
import hashlib
import re
import json
import os
import select

from android_target import Device, exclusive, require, test_args
from android_metrics import Monitor, summary
from android_record import Recording
from android_relay import UsbRelay, outage


def run(args):
    folder = args.folder.resolve()
    require(Path(__file__).resolve().parents[2] not in folder.parents and not folder.exists(),
            "Use a new private output folder outside the repo")
    os.umask(0o077)
    device = Device(args)
    apk = device.prepare(args)
    folder.mkdir(mode=0o700)
    stats = Monitor(device.shell)
    film = Recording(device, folder)
    info = {"scenario":args.target, "physical":not device.virtual, "apkSha256":apk, "startUtcMillis":round(time()*1000)}
    samples = []
    next_poll = 0
    with ExitStack() as stack:
        relay = stack.enter_context(closing(UsbRelay())) if args.target in {"D04", "virtual"} else None
        port = relay.port if relay else 5199
        stack.enter_context(device.connected(port))
        if args.launch:
            device.launch()
        print("Connected", args.target, apk[:12], flush=True)
        with (folder/"events.jsonl").open("x", buffering=1) as log:
            def note(event, **fields):
                log.write(json.dumps({"utcMillis":round(time()*1000), "event":event, **fields})+"\n")
            def sample():
                result = stats.measure()
                samples.append(result)
                log.write(json.dumps(result)+"\n")

            enabled = False
            try:
                while True:
                    if (enabled or film.pipe) and monotonic()>=next_poll:
                        next_poll = monotonic()+0.75
                        if not device.focus():
                            film.stop()
                            enabled = False
                            note("focus lost")
                            print("Capture stopped. Return to Divine Eclipse before resuming.",flush=True)
                        else:
                            film.rotate()
                            if enabled:
                                sample()
                    if not select.select([sys.stdin],[],[],0.25)[0]:
                        continue
                    text = sys.stdin.readline()
                    if not text or text.strip()=="quit":
                        break
                    parts = text.split()
                    if not parts:
                        continue
                    op, rest = parts[0],parts[1:]
                    if op=="stop":
                        film.stop()
                        enabled = False
                    elif op=="status":
                        print(json.dumps({"reverse": device.mapped(port), **summary(samples)}), flush=True)
                    elif op=="restore":
                        # Unity can shut down ADB on build exit. Never replace a different mapping.
                        print("Restored" if device.reverse(port) else "Already mapped",flush=True)
                    elif not device.focus():
                        print("Game must be in the foreground",flush=True)
                        continue
                    elif op=="measure":
                        enabled = True
                    elif op=="record":
                        film.start()
                        enabled = True
                    elif op=="shot" and len(rest)==1 and re.fullmatch("[A-Za-z0-9-]{1,42}",rest[0]):
                        shot = device.call("exec-out","screencap","-p",raw=True)
                        require(device.focus() and shot.startswith(b"\x89PNG"),"Unverified capture")
                        with (folder/(rest[0]+".png")).open("xb") as out:
                            out.write(shot)
                        note("capture",name=rest[0],sha256=hashlib.sha256(shot).hexdigest())
                    elif op in {"tap","swipe"} and len(rest)==(2 if op=="tap" else 5) and all(
                            re.fullmatch("[0-9]{1,4}",n) for n in rest):
                        device.shell("input "+op+" "+" ".join(rest))
                    elif op=="outage" and relay and len(rest)==1 and rest[0].isdecimal() and 2<=int(rest[0])<=30:
                        with outage(device, relay):
                            note("cut",airplane=not device.virtual)
                            deadline = monotonic()+int(rest[0])
                            while monotonic()<deadline:
                                require(device.focus(),"Focus changed")
                                film.rotate()
                                if enabled:
                                    sample()
                                sleep(0.6)
                        note("restored")
                    else:
                        print("Use measure, record, shot NAME, tap X Y, swipe X Y X Y MS, outage SEC, stop, status, restore, quit",
                              flush=True)
                        continue
                    note(op)
                    print("done",op,flush=True)
            finally:
                film.stop()
                info.update(endUtcMillis=round(time()*1000), report=summary(samples), segments=film.n)
                (folder/"capture.json").write_text(json.dumps(info, indent=2)+"\n")
                print(json.dumps(info),flush=True)


if __name__=="__main__":
    with exclusive():
        run(test_args())

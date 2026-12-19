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
from android_host_video import HostRecording
from android_training import advance, ACTIONS
from android_relay import UsbRelay, outage, secure_gateway
from android_preflight import check_admission, REHEARSALS

ALIASES = {"virtual":"androidridge", "baseline":"ridgeold", "handset":"ridgetrial",
           "D03":"ridgecross", "D04":"ridgereturn", "D05":"ridgeexit"}


def use_gateway(args, evidence=None):
    remote = args.target=="D04" or (args.target=="handset" and args.secure_origin is not None)
    config = None
    if remote:
        config = secure_gateway(args.secure_origin)
    else:
        require(args.secure_origin is None,"Secure origin is restricted to D04 and phone rehearsals")
    admission = check_admission(args.target, config)
    if evidence is not None and admission:
        evidence["admission"] = admission
    return remote


def allow_outage(target, remote, relay):
    return (target=="D04" and remote and relay is None) or (not remote and relay is not None)


def enter_endpoint(device, args, remote, relay):
    """Use only after focusing the game's server field. Never accept typed input from the controller."""
    require(device.focus(), "Game must be in the foreground")
    if remote:
        require(use_gateway(args) and relay is None and not device.mapped(None), "Invalid remote route")
        address = args.secure_origin
    else:
        require(not args.secure_origin,"Wrong phone route")
        if args.target in REHEARSALS:
            require(args.target=="handset" and relay is not None and device.mapped(relay.port),
                    "Missing handset relay")
        else:
            require(args.target!="D04" and relay is None and not use_gateway(args) and
                    device.mapped(5199), "Missing direct phone route")
        address = "http://127.0.0.1:5199"
    device.shell("input keyevent KEYCODE_MOVE_END")
    require(device.focus(), "Focus changed")
    device.shell("input keyevent " + " ".join(["KEYCODE_DEL"]*96))
    require(device.focus(), "Focus changed")
    device.shell("input text "+address)


def run(args):
    folder = args.folder.resolve()
    require(Path(__file__).resolve().parents[2] not in folder.parents and not folder.exists(),
            "Use a new private output folder outside the repo")
    admission = {}
    remote = use_gateway(args, admission)
    os.umask(0o077)
    device = Device(args)
    apk = device.prepare(args)
    folder.mkdir(mode=0o700)
    stats = Monitor(device.shell)
    film = (Recording if device.virtual or device.shell("command -v screenrecord || true") else HostRecording)(device,folder)
    info = {**admission, "scenario":args.target, "physical":not device.virtual, "apkSha256":apk, "startUtcMillis":round(time()*1000)}
    samples = []
    next_poll = 0
    with ExitStack() as stack:
        relay = stack.enter_context(closing(UsbRelay())) if not remote and args.target in {"virtual", "handset"} else None
        port = None if remote else relay.port if relay else 5199
        info["route"] = "https-wss" if remote else "usb"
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

            def capture(name):
                require(device.focus(),"Focus changed")
                shot = device.call("exec-out","screencap","-p",raw=True)
                require(device.focus() and shot.startswith(b"\x89PNG"),"Unverified capture")
                if (folder/(name+".png")).exists():
                    name += "-"+str(round(time()*1000))
                with (folder/(name+".png")).open("xb") as out:
                    out.write(shot)
                note("capture",name=name,sha256=hashlib.sha256(shot).hexdigest())
                return shot

            enabled = False

            def watch():
                nonlocal next_poll, enabled
                if not (enabled or film.pipe) or monotonic()<next_poll:
                    return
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

            try:
                while True:
                    watch()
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
                    elif op=="restore" and not remote:
                        # Unity can shut down ADB on build exit. Never replace a different mapping.
                        print("Restored" if device.reverse(port) else "Already mapped",flush=True)
                    elif not device.focus():
                        print("Game must be in the foreground",flush=True)
                        continue
                    elif not rest and ((op=="endpoint" and remote) or (op=="loopback" and not remote)):
                        enter_endpoint(device,args,remote,relay)
                    elif op=="latency" and args.target=="handset" and relay is not None and not rest:
                        relay.delay_next_response()
                    elif op=="delayexit" and args.target=="handset" and relay is not None and not rest:
                        relay.delay_next_exit()
                    elif op=="measure":
                        enabled = True
                    elif op=="record":
                        film.start()
                        enabled = True
                    elif op=="shot" and len(rest)==1 and re.fullmatch("[A-Za-z0-9-]{1,42}",rest[0]):
                        capture(rest[0])
                    elif op=="lesson" and args.target in {"baseline","handset"} and rest and not enabled and not film.pipe and all(
                            n.isdecimal() and int(n) in ACTIONS for n in rest):
                        advance(device,capture,map(int,rest))
                    elif op=="pause" and len(rest)==1 and rest[0].isdigit() and 0<int(rest[0])<=3000:
                        deadline = monotonic()+int(rest[0])/1000
                        while monotonic()<deadline:
                            watch()
                            sleep(max(0,min(0.2,deadline-monotonic())))
                    elif op=="alias" and args.target in ALIASES and not rest:
                        device.shell("input text "+ALIASES[args.target])
                    elif op in {"tap","swipe"} and len(rest)==(2 if op=="tap" else 5) and all(
                            re.fullmatch("[0-9]{1,4}",n) for n in rest):
                        device.shell("input "+op+" "+" ".join(rest))
                    elif op=="outage" and allow_outage(args.target,remote,relay) and len(rest)==1 and rest[0].isdecimal() and 2<=int(rest[0])<=30:
                        if remote:
                            require(use_gateway(args), "D04 needs the secure gateway")
                        with outage(device, relay, airplane=remote):
                            note("cut",airplane=remote)
                            deadline = monotonic()+int(rest[0])
                            capture_at = monotonic()+1.25
                            while monotonic()<deadline:
                                require(device.focus(),"Focus changed")
                                if capture_at and monotonic()>=capture_at:
                                    capture("Cut-"+str(round(time()*1000)))
                                    capture_at = None
                                film.rotate()
                                if enabled:
                                    sample()
                                sleep(0.6)
                        note("restored")
                    else:
                        print("Use measure, record, shot NAME, alias (simulation), latency or delayexit (local handset), endpoint, loopback, lesson N, pause MS, tap X Y, swipe X Y X Y MS, outage SEC, stop, status, restore, quit",
                              flush=True)
                        continue
                    note(op)
                    print("done",op,flush=True)
            finally:
                film.stop()
                info.update(endUtcMillis=round(time()*1000), report=summary(samples), segments=film.n)
                if relay is not None and relay.exit_window:
                    info["exitDelay"] = dict(relay.exit_window)
                if isinstance(film, HostRecording):
                    info["recordingFailures"] = film.failures
                (folder/"capture.json").write_text(json.dumps(info, indent=2)+"\n")
                print(json.dumps(info),flush=True)


if __name__=="__main__":
    with exclusive():
        run(test_args())

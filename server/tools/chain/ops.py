"""Exclusive maintenance lease shared with the private .NET sender. macOS and Linux only."""
import fcntl
import os
from pathlib import Path
import sys
import re
from supply_gate import allow

here = Path(__file__).resolve().parent
os.umask(0o077)
if len(sys.argv) not in {3, 4} or sys.argv[1] not in {"deployment", "supply"} or sys.argv[2] not in {"check", "plan", "run", "verify"}:
    raise SystemExit("Choose deployment or supply and check, plan, run or verify")
supply = sys.argv[1] == "supply"
if (supply and (len(sys.argv) != 4 or not re.fullmatch(r"bots-first|A09|A1[0-5]|D0[126]|W0[12]", sys.argv[3]))) or (not supply and len(sys.argv) != 3):
    raise SystemExit("Use a known supply batch only for supply")
if not (here / (sys.argv[1]+".mjs")).is_file():
    raise SystemExit("Missing operation")
secrets = here.parents[1] / "secrets"
if secrets.is_symlink() or not secrets.is_dir() or secrets.stat().st_mode & 0o077:
    raise SystemExit("Private test directory required")
lock = os.open(secrets/"sender.lock", os.O_CREAT | os.O_RDWR | os.O_NOFOLLOW, 0o600)
try:
    fcntl.flock(lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
except BlockingIOError:
    raise SystemExit("A sender already holds the lease")
if supply and sys.argv[2] != "verify" and not allow(secrets, sys.argv[3]):
    raise SystemExit("Review incomplete receipts, pending rooms or unknown database format before funding")
os.set_inheritable(lock, True)
os.chdir(here)
os.execvpe("node", ["node", sys.argv[1]+".mjs", *sys.argv[2:]], {
    "PATH": os.environ["PATH"], "DE_LEASE": str(lock),
})

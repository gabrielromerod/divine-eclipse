"""Encode and check complete UI frames from the signed-off release. No cropping or overlays."""
import argparse
import io
import json
from hashlib import sha256
import subprocess
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
REVISION = "e9b781b4"
BROWSER = "art/evidence/online/blitz/browser"
SHOTS = {
    "w01": {
        "results": "ResultsFinal", "settlement": "Settlement", "entry": "Entry4",
        "paid": "Paid", "allies": "Allies", "balance": "Balance", "links": "Links",
        "tick": "Tick", "agreed": "Agreed",
    },
    "w02": {
        "entry": "Entry6", "cancel": "Cancel", "refund": "Refund", "transactions": "Transactions",
    },
    "": {
        "connect": "Login", "connecting": "Connecting", "session": "Profile", "wallet": "WalletReady",
        "request": "W01Request", "signing": "W01Signing", "close": "M2Closed",
    },
}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--release", type=Path, help="Matching release checkout if Git is unavailable")
    parser.add_argument("--check", action="store_true", help="Verify every file without replacing photos")
    parser.add_argument("--ref", default=REVISION, help="Compare with this local release revision")
    args = parser.parse_args()

    def read(src):
        if args.release:
            return (args.release / src).read_bytes()
        return subprocess.check_output(["git", "show", f"{args.ref}:{src}"], cwd=ROOT.parent)

    docs = [read("docs/" + name + ".md").decode() for name in ["devnet-evidence", "handoff-presentation"]]
    records = {}
    for room, names in SHOTS.items():
        if room:
            evidence = json.loads((ROOT / "video/sources" / (room + ".json")).read_text())
            assert all(url in docs[0] for url in evidence["proof"].values())
            assert all(evidence["proof"][k] in docs[1] for k in ("ticket", "settlement"))
        for label, suffix in names.items():
            src = f"{BROWSER}/{room.upper()}{suffix}.jpg"
            name = f"{room}-{label}" if room else label
            dest = ROOT / "site" / "media" / f"proof-{name}.webp"
            data = read(src)
            encoded = io.BytesIO()
            with Image.open(io.BytesIO(data)) as capture:
                assert capture.size == (1280, 720), src
                capture.convert("RGB").save(encoded, format="WEBP", quality=95, method=5)
            if not args.check:
                dest.write_bytes(encoded.getvalue())
            assert dest.read_bytes() == encoded.getvalue(), src
            records[dest.name] = {"path": src, "sourceSHA256": sha256(data).hexdigest(),
                                  "webpSHA256": sha256(encoded.getvalue()).hexdigest()}
    index = ROOT / "video/sources/captures.json"
    if args.check and index.exists():
        assert records == json.loads(index.read_text())["reencoded"]
    if not args.check:
        index.write_text(json.dumps({"revision": args.ref, "reencoded": records}, indent=2) + "\n")
    print(len(records), "unretouched frames verified against release captures and both evidence documents")


if __name__ == "__main__":
    main()

"""Exports the client's combat tuning and arena layout to JSON the server loads.

Run from the repository root: python server/tools/export_combat_data.py
The Unity asset stays the single source of truth for numbers.
"""
import json, pathlib, re, sys

root = pathlib.Path(__file__).resolve().parents[2]
arena = root / "client/Divine Eclipse/Assets/Art/Environment/Arena"
out = root / "server/data"
BOOLS = {"self", "group"}

def packed(text):
    """Unity stores some int arrays as little-endian hex ending in 'i'."""
    raw = bytes.fromhex(text[:-1])
    return [int.from_bytes(raw[i:i + 4], "little", signed=True) for i in range(0, len(raw), 4)]

def fix(node):
    if isinstance(node, str) and re.fullmatch(r"[0-9a-f]+i", node):
        return packed(node)
    if isinstance(node, dict):
        return {k: (bool(v) if k in BOOLS else fix(v)) for k, v in node.items()}
    if isinstance(node, list):
        return [fix(v) for v in node]
    return node

if "--layout-only" not in sys.argv:
    import yaml
    text = (arena / "DE_Practice.asset").read_text(encoding="utf-8")
    body = "\n".join(l for l in text.splitlines() if not l.startswith(("%", "---")))
    doc = yaml.safe_load(body)["MonoBehaviour"]
    # Online preparation is shorter than practice. MatchTiming is authoritative.
    doc["climate"]["preparation"] = 120
    for key in ("combat", "climate", "progression"):
        (out / f"{key}.json").write_text(json.dumps(fix(doc[key]), indent=1), encoding="utf-8")
layout = json.loads((arena / "DE_Eclipse_Layout.json").read_text(encoding="utf-8"))
(out / "layout.json").write_text(json.dumps(layout), encoding="utf-8")
print("exported", [p.name for p in out.glob("*.json")])

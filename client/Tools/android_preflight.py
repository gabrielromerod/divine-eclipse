"""Preflight for QA. This module has no access to wallet keys or the ADB session."""
import http.client
import json
import os
from pathlib import Path
import subprocess

from android_target import require

RULES = {
    "rulesVersion":"2026-12-17-online", "roomSize":4, "ticket":2_000_000,
    "checkpointSeconds":30, "preparationSeconds":120, "combatEndSeconds":900,
    "suddenDeathSeconds":60, "altarSeconds":15, "altarTick":50_000, "tickCap":8,
    "fundingSeconds":60, "reconnectSeconds":60, "maxLagMs":200,
}
REHEARSALS = {"virtual", "handset", "baseline"}


def unique_fields(pairs):
    result = dict(pairs)
    require(len(result)==len(pairs), "Duplicate config field")
    return result


def read_config(conn):
    """Direct connection, no redirect, authentication or proxy environment."""
    try:
        conn.request("GET", "/config")
        response = conn.getresponse()
        require(response.status==200, "Player gateway unavailable")
        data = response.read(65_537)
        require(len(data)<=65_536, "Unexpected configuration size")
        cfg = json.loads(data.decode("utf-8"), object_pairs_hook=unique_fields)
        require(isinstance(cfg,dict), "Invalid game configuration")
        modes = cfg.get("modes")
        require(isinstance(modes,list) and "simulated" in modes and
                cfg.get("ticket")==RULES["ticket"] and cfg.get("rulesVersion")==RULES["rulesVersion"]
                and cfg.get("cluster") in (None,"devnet"), "Wrong game gateway")
        return cfg
    except (ValueError, RecursionError, OSError, http.client.HTTPException):
        raise RuntimeError("Cannot read game configuration") from None
    finally:
        conn.close()


def admission_policy(target):
    # The server checks its own private marker and returns only the public deployment pins.
    policy = Path(__file__).resolve().parents[2]/"server/tools/chain/phone-policy.mjs"
    result = subprocess.run(["node",str(policy),target], env={"PATH":os.environ["PATH"]},
                            stdin=subprocess.DEVNULL, capture_output=True, timeout=8)
    require(result.returncode==0,"Phone scenario or isolated Devnet wallet not ready")
    return json.loads(result.stdout)


def check_admission(target, remote_config):
    if target in REHEARSALS:
        return None
    require((target=="D04")==(remote_config is not None),"Wrong phone route")
    cfg = remote_config if remote_config is not None else read_config(
        http.client.HTTPConnection("127.0.0.1",5199,timeout=4))
    require(cfg.get("ledger")=="magicblock","This scenario needs a MagicBlock server")
    require(all(type(cfg.get(k)) is type(v) and cfg[k]==v for k,v in RULES.items()),
            "Game rules differ from the approved match settings")
    policy = admission_policy(target)
    modes = cfg.get("modes")
    require(modes in (["simulated"],["simulated","solana"],["solana","simulated"])
            and policy["mode"] in modes,"Scenario mode unavailable")
    if "solana" in modes:
        require(cfg.get("cluster")=="devnet" and
                all(cfg.get(k)==policy[k] for k in ("program","treasury","mint")),
                "Unexpected Devnet deployment")
    else:
        # Simulated-only servers do not publish token accounts.
        require(all(cfg.get(k) is None for k in ("cluster","mint","treasury")) and
                cfg.get("program") in ("",policy["program"]),"Unexpected simulated deployment")
    return {**RULES,"mode":policy["mode"],"ledger":"magicblock","program":cfg["program"]}

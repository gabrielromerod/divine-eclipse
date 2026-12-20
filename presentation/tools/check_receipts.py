"""Reconcile W01 or W02 offline from Git. Token amounts use integer test USDC base units."""

import argparse
import json
import os
from pathlib import Path
import re
import subprocess


ROOT = Path(__file__).resolve().parents[2]
BLITZ = "art/evidence/online/blitz"
EXPLORER = "https://explorer.solana.com/tx/"
ROLLUP = "?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app"
DEVNET = "?cluster=devnet"
REVISIONS = {"W01": "44703aa4", "W02": "0b6c5f63"}


def require(condition, message):
    if not condition:
        raise ValueError(message)


def git(*args):
    # A partial clone must fail locally if it lacks an evidence blob.
    return subprocess.check_output(
        ["git", *args], cwd=ROOT, text=True, stderr=subprocess.PIPE,
        env={**os.environ, "GIT_NO_LAZY_FETCH": "1", "GIT_ALLOW_PROTOCOL": ""},
    ).strip()


def unique(rows, field, count):
    index = {row[field]: row for row in rows}
    require(len(rows) == len(index) == count and all(index), f"Expected {count} unique {field} values")
    return index


def check_links(proof, document, deposits, checkpoint_count):
    section = re.split(r"(?m)^#{1,3} ", document.split(f"### {proof['batch']} ", 1)[1], maxsplit=1)[0]
    rows = re.findall(r"(?m)^\| `([^`]+)` \| (.+)$", section)
    ops = unique(proof["ops"], "id", 6 if proof["batch"] == "W02" else 56)
    require([key for key, _ in rows] == list(ops), "Receipt table and operation list disagree")
    checkpoints = {f"checkpoint:{i+1}" for i in range(checkpoint_count)}
    base = {"open", "delegate", "settle"} | {f"deposit:{i}" for i in deposits}
    require(base | checkpoints | {"return"} <= ops.keys(), "Missing receipt operation")
    signatures = set()
    base_count = 0
    for key, row in rows:
        op = ops[key]
        paired = key in checkpoints or key == "return"
        require(paired == ("commit" in op), "Missing or unexpected base commitment")
        require(paired or key in base or re.fullmatch(r"write:\d+", key), "Unknown receipt operation")
        urls = [op["url"]]
        suffix = DEVNET if key in base else ROLLUP
        require(op["url"] == EXPLORER + op["signature"] + suffix, "Wrong transaction link or cluster")
        if paired:
            urls.append(op["commit"])
        require(re.findall(r"\]\(([^)]+)\)", row) == urls, f"Evidence link mismatch for {key}")
        for url in urls:
            signature = url[len(EXPLORER):].split("?")[0]
            require(re.fullmatch(r"[1-9A-HJ-NP-Za-km-z]{87,88}", signature), "Invalid receipt signature")
            require(url == EXPLORER + signature + suffix, "Unexpected Explorer destination")
            require(signature not in signatures, "Duplicate transaction signature")
            signatures.add(signature)
            base_count += int(suffix == DEVNET)
            suffix = DEVNET  # Paired checkpoint and return receipts commit to the base chain.
    require(base_count == proof["finalizedBaseTransactions"] == len(base) + checkpoint_count + 1,
            "Wrong finalized transaction count")
    # The narrative repeats the browser ticket, delegation, return and settlement.
    narrative = section.split("| Operation |", 1)[0]
    for key in (f"deposit:{deposits[0]}", "delegate", "return", "settle"):
        require(f"]({ops[key]['url']})" in narrative, f"Missing or wrong summary link for {key}")
    return ops, base_count


def check_balances(proof, before, after, deltas, inputs, outputs):
    require(before["slot"] == deltas["beforeSlot"] < deltas["afterSlot"] == after["slot"], "Wrong snapshots")
    start, end = (unique(s["wallets"], "name", 6) for s in (before, after))
    changes = unique(deltas["checks"], "role", 6)
    unique(deltas["checks"], "account", 6)
    wallets = unique(before["wallets"], "wallet", 6)
    require(wallets.keys() >= inputs.keys() and start["browser"]["wallet"] == proof["browser"]
            and start["treasury"]["wallet"] == proof["treasury"], "Wallet role mismatch")
    for role, change in changes.items():
        old, new = start[role], end[role]
        wallet = old["wallet"]
        require(wallet == new["wallet"] and old["account"] == change["account"] == new["account"],
                "Token account mismatch")
        ticket = inputs[wallet]["amount"] if wallet in inputs else 0
        credit = outputs[wallet]["amount"] if wallet in outputs else 0
        if role == "treasury":
            credit = proof["reserve"]
        require(change["ticket"] == ticket and change["credit"] == credit, "Token movement mismatch")
        require(old["testUsdcBaseUnits"] == change["before"] and new["testUsdcBaseUnits"] == change["after"]
                and change["after"] - change["before"] == change["change"] == credit - ticket,
                "Balance mismatch")
    require(sum(c["change"] for c in changes.values()) == deltas["totalChange"] == 0, "Nonzero token change")
    return start["browser"]["lamports"] - end["browser"]["lamports"]


def reconcile(batch, proof, before, after, deltas, document):
    room, journal = proof["roomInfo"], proof["journal"]
    refund = batch == "W02"
    match, state, final = ("m6", "Cancelled", "cancel") if refund else ("m4", "Settled", "settle:payout")
    checkpoints, balances, event_count = (0, 2, 2) if refund else (14, 15, 53)
    deposits = [1] if refund else [0, 1, 2, 3]
    require(proof["batch"] == deltas["batch"] == batch and proof["id"] == match, "Wrong room")
    require(proof["cluster"] == deltas["cluster"] == before["cluster"] == after["cluster"] == "devnet"
            and proof["mode"] == "solana" and proof["currency"] == "test USDC", "Wrong network or currency")
    require(all(proof[k] == before[k] == after[k] for k in ("mint", "program")), "Asset mismatch")
    require(proof["state"] == state and room["closed"] and room["delegated"] and room["cancelled"] == refund,
            "Unexpected delegation or closure status")
    require(journal["owned"] and journal["sealed"] and journal["root"] == room["root"],
            "Returned ledger mismatch")
    events = unique(proof["events"], "id", event_count)
    require(all(key.startswith(match + ":") for key in events) and proof["events"][-1]["id"] == f"{match}:{final}",
            "Wrong room or missing closing event")
    require(len(events) == journal["sequence"] and journal["index"] == checkpoints + 1, "Journal length mismatch")
    require(proof["accountsAtZero"] == balances and proof["unallocated"] == 0, "Unreconciled ledger balances")
    ops, base_count = check_links(proof, document, deposits, checkpoints)

    inputs = unique(proof["payments"], "wallet", len(deposits))
    outputs = unique(proof["settled"], "wallet", len(deposits))
    unique(proof["settled"], "transfer_id", len(deposits))
    results = unique(proof["results"], "wallet", 4)
    require(inputs.keys() == outputs.keys() <= results.keys() and proof["browser"] == next(iter(inputs)),
            "Payer or recipient mismatch")
    require(all(row["stake"] == 0 for row in results.values()), "Unexpected armor stake")
    paid = [outputs[wallet]["amount"] for wallet in inputs]
    reserve = proof["reserve"]
    require(reserve == room["reserve"], "Reserve mismatch")
    require(room["received"] == [2_000_000 if i in deposits else 0 for i in range(4)], "Wrong deposits")
    if refund:
        require(room["received"] == room["amounts"] and paid == [2_000_000] and reserve == 0,
                "Expected one full ticket refund")
        require(all(r["place"] == 0 and (w in inputs or r["payout"] == 0) for w, r in results.items()),
                "Unexpected winner or extra payment in cancelled room")
    else:
        metrics = proof["metrics"]
        require(inputs.keys() == {proof["browser"], *proof["bots"]} and len(proof["bots"]) == 3,
                "Expected one player and three bots")
        require(paid == room["amounts"] == metrics["credits"] == metrics["received"], "Seat credits disagree")
        require(metrics["verifiedBaseSignatures"] == base_count and metrics["programRoot"] == journal["root"]
                and metrics["events"] == len(events) and metrics["checkpoints"] == checkpoints
                and metrics["unallocated"] == 0 and metrics["reserve"] == metrics["ledgerReserve"] == reserve,
                "Replay metrics disagree")
    for seat, (wallet, payment) in zip(deposits, inputs.items()):
        require(f"{match}:join:{wallet}" in events and payment["amount"] == room["received"][seat]
                and payment["signature"] == ops[f"deposit:{seat}"]["signature"], "Ticket mismatch")
        transfer = outputs[wallet]
        require(transfer["status"] == "paid" and transfer["signature"] == ops["settle"]["signature"]
                and transfer["transfer_id"] == f"{match}:payout:{wallet}"
                and transfer["amount"] == results[wallet]["payout"] > 0, "Payout mismatch")

    fee = check_balances(proof, before, after, deltas, inputs, outputs)
    pot = sum(room["received"])
    require(pot == proof["pot"] == sum(paid) + reserve, "Pot does not close")
    summary = {
        "match": batch, "cluster": "devnet", "unit": "test USDC base unit",
        "events": len(events), "checkpoints": checkpoints, "zeroBalances": balances,
        "baseTransactions": base_count, "ticket": room["received"][deposits[0]], "pot": pot, "treasury": reserve,
        "residual": pot - sum(paid) - reserve,
        "proof": {"ticket": ops[f"deposit:{deposits[0]}"]["url"], "delegation": ops["delegate"]["url"],
                  "return": ops["return"]["url"], "confirmation": ops["return"]["commit"],
                  "settlement": ops["settle"]["url"]},
    }
    if refund:
        summary.update(refundedWallets=len(outputs), refund=paid[0], role="browser",
                       net=paid[0] - pot, browserFeeLamports=fee)
    else:
        seats = []
        for place, champion in enumerate(("Ra", "Zeus", "Pachamama", "Susanoo"), 1):
            result = proof["results"][place - 1]
            wallet = result["wallet"]
            require(result["place"] == place and result["champion"] == champion
                    and (wallet == proof["browser"]) == (champion == "Zeus"), "Unexpected standings")
            seats.append({"place": place, "champion": champion, "role": "browser" if place == 2 else "bot",
                          "payout": result["payout"], "net": result["payout"] - inputs[wallet]["amount"]})
        summary.update(paidWallets=len(outputs), payouts=sum(paid), seats=seats)
    return summary


def reject_fraction(_):
    raise ValueError("Expected integer base units")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--w02", action="store_true", help="Check the W02 funding refund instead of W01")
    parser.add_argument("--ref", help="Local Git revision (defaults to the first verified release for each room)")
    args = parser.parse_args()
    batch = "W02" if args.w02 else "W01"
    revision = args.ref or REVISIONS[batch]
    try:
        ref = git("rev-parse", "--verify", "--end-of-options", revision + "^{commit}")
        records = [json.loads(git("show", f"{ref}:{BLITZ}/{batch}-{name}.json"),
                              parse_float=reject_fraction, parse_constant=reject_fraction)
                   for name in ("proof", "before", "after", "deltas")]
        summary = reconcile(batch, *records, git("show", f"{ref}:docs/devnet-evidence.md"))
    except (OSError, subprocess.CalledProcessError):
        parser.error(f"Cannot read local {batch} evidence at the selected revision.")
    except (AttributeError, IndexError, KeyError, TypeError, ValueError) as exc:
        parser.error(f"{batch} reconciliation failed: {exc}")
    print(json.dumps(summary, separators=(",", ":")))


if __name__ == "__main__":
    main()

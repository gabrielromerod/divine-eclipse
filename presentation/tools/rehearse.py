"""Run the private screening Mac's existing builds on loopback. No builds or downloads."""
import argparse
from contextlib import ExitStack
from hashlib import sha256
from http.client import HTTPConnection, HTTPException
import json
import os
from pathlib import Path
import shutil
import signal
import socket
import subprocess
import sys
import time

P = Path(__file__).resolve().parents[1]
COPY = P / ".work/release-audit"
SITE = P / "site"
PLAYER = COPY / "client/Divine Eclipse/Build/JourneyWeb"
API = COPY / "server/src/Divine.Api"
BINARY = Path("bin/Debug/net10.0/Divine.Api.dll")
GATEWAY = COPY / "server/tools/online/gateway.mjs"
HOST = "127.0.0.1"
API_PORT, GAME_PORT, SITE_PORT = 8498, 8174, 8484


def require(ok, message):
    if not ok:
        raise SystemExit(message)


def existing(ports):
    occupied = []
    for number in ports:
        try:
            with socket.create_connection((HOST, number), timeout=.5):
                occupied.append(number)
        except ConnectionRefusedError:
            pass
    require((API_PORT in occupied) == (GAME_PORT in occupied),
            f"Only one game service is present on {occupied}. Check it before restarting.")
    if GAME_PORT in occupied:
        request(API_PORT, "/config")
        request(GAME_PORT, "/config")
        request(GAME_PORT, "/")
    if SITE_PORT in occupied:
        request(SITE_PORT, "/")
    return occupied


def check_files():
    for path in (COPY/"web-evidence/web-build.json", API/BINARY, GATEWAY, PLAYER/"index.html"):
        require(path.is_file(), "Missing screening file " + str(path.relative_to(P)) +
                ". See the Mac setup in site/evidence.html#demo for other checkouts.")
    report = json.loads((COPY/"web-evidence/web-build.json").read_text())
    require(report["result"] == "Succeeded" and not report["errors"], "Check the WebGL build first.")
    proof = json.loads((P/"video/sources/release-preview.json").read_text())
    require(report == proof["engineBuild"], "This screening Mac has a different build report.")
    # Unity stores the characters and animation clips in the data file, outside the wasm binary.
    files = [API/BINARY, GATEWAY, PLAYER/"index.html", *(PLAYER/"Build").iterdir()]
    hashes = {f.name: sha256(f.read_bytes()).hexdigest() for f in files if f.is_file() and not f.name.startswith(".")}
    expected = {item["file"]: item["sha256"] for item in proof["buildFiles"]}
    require(len(expected) == len(proof["buildFiles"]) and hashes == expected,
            "The WebGL files or simulated server differ from the screened copy.")
    # An empty file bounds the server's parent lookup in this private copy.
    boundary = COPY / ".env"
    require(boundary.is_file() and not boundary.stat().st_size, "Missing the empty screening boundary.")
    for folder in (COPY/"server", API.parent, API, API/BINARY.parent):
        require(not (folder/".env").exists(), "Use the isolated screening copy with no server secrets.")


def request(port, path):
    conn = HTTPConnection(HOST, port, timeout=3)
    try:
        conn.request("GET", path)
        response = conn.getresponse()
        require(response.status == 200, f"Local {path} failed with HTTP {response.status}.")
        data = response.read()
        if path == "/config":
            info = json.loads(data)
            require(info["walletMode"] == "simulated" and info["ledger"] == "local"
                    and info["modes"] == ["simulated"], "Expected a local, simulation-only API.")
        else:
            expected = (SITE if port == SITE_PORT else PLAYER) / "index.html"
            require(data == expected.read_bytes(), f"Check the home page on port {port}.")
    finally:
        conn.close()


def close(process):
    if process.poll() is None:
        process.terminate()
        try:
            process.wait(timeout=8)
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait()


def start(stack, cmd, cwd, number, path, **settings):
    env = dict(HOME=os.environ["HOME"], LANG="en_US.UTF-8", PATH="/usr/bin:/bin", **settings)
    log = stack.enter_context((COPY/f"loopback-{number}.log").open("wb"))
    process = subprocess.Popen(cmd, cwd=cwd, env=env, stdout=log, stderr=log, start_new_session=True)
    stack.callback(close, process)
    limit = time.monotonic()+35
    while process.poll() is None and time.monotonic()<limit:
        try:
            request(number, path)
            return process
        except (OSError, HTTPException):
            time.sleep(.2)
    raise SystemExit(f"Could not start port {number}. See .work/release-audit/loopback-{number}.log.")


def run():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--game-only", action="store_true", help="The site is already running separately on port 8484.")
    args = cli.parse_args()
    check_files()
    occupied = existing([API_PORT, GAME_PORT] + ([] if args.game_only else [SITE_PORT]))
    with ExitStack() as life:
        jobs = []
        if GAME_PORT not in occupied:
            dotnet = P/".work/runtime/dotnet"
            if not dotnet.is_file():
                dotnet = shutil.which("dotnet")
            node = shutil.which("node")
            require(dotnet and node, "This preview requires .NET 10 and Node 24.")
            jobs.append(start(life, [dotnet, BINARY], API, API_PORT, "/config",
                              DOTNET_CLI_HOME=str(P/".work/dotnet-cli"), DOTNET_CLI_TELEMETRY_OPTOUT="1",
                              DIVINE_HOST=HOST, DIVINE_PORT=str(API_PORT), ASPNETCORE_ENVIRONMENT="Development",
                              Database="Data Source=preview.db", Wallet="simulated", Ledger="local", Clock="system"))
            jobs.append(start(life, [node, GATEWAY, PLAYER], COPY, GAME_PORT, "/config",
                              DE_API_PORT=str(API_PORT), DE_GATEWAY_PORT=str(GAME_PORT)))
            request(GAME_PORT, "/")
        if not args.game_only:
            if SITE_PORT not in occupied:
                jobs.append(start(life, [sys.executable, P/"tools/screening.py", SITE, str(SITE_PORT)],
                                  P, SITE_PORT, "/"))
            print(f"Showcase  http://{HOST}:{SITE_PORT}/", flush=True)
        print(f"Simulated game  http://{HOST}:{GAME_PORT}/", flush=True)
        if not jobs:
            print("The preview is already running.")
            return
        print("Press Ctrl-C to close the services this launcher started.", flush=True)
        while all(job.poll() is None for job in jobs):
            time.sleep(.5)
        raise SystemExit("One preview process stopped. Closing its companions.")


if __name__ == "__main__":
    signal.signal(signal.SIGTERM, lambda *args: sys.exit(0))
    try:
        run()
    except KeyboardInterrupt:
        pass

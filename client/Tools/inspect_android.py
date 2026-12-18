"""Verify a Unity APK, its build report and the actual packaged Android policy."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess
import zipfile


def check(apk, sdk, report, log):
    tools = sdk / "build-tools" / "36.0.0"
    def run(name, *args):
        return subprocess.check_output([tools / name, *args], text=True)

    doc = json.loads(report.read_text())
    if doc["platform"] != "Android" or doc["result"] != "Succeeded" or doc["errors"]:
        raise ValueError("Failed Android build")
    if doc["sha256"] != hashlib.sha256(apk.read_bytes()).hexdigest():
        raise ValueError("Build report and APK disagree")
    if doc["scenes"] != [f"Assets/Scenes/{n}.unity" for n in ("Menu", "SunTrial", "Arena_MVP")]:
        raise ValueError("Wrong scenes")
    errors = re.findall(r"^(?:.*: error CS\d+|Shader error|Error importing|Asset import failed|"
                        r"Failed to import|Unhandled Exception|[\w.]+Exception:).*$",
                        log.read_text(errors="replace"), re.M | re.I)
    if errors:
        raise ValueError(f"{len(errors)} import or runtime errors in the build log")

    signature = run("apksigner", "verify", "--verbose", apk)
    manifest = run("aapt2", "dump", "xmltree", apk, "--file", "AndroidManifest.xml")
    package = run("aapt2", "dump", "badging", apk)
    table = run("aapt2", "dump", "resources", apk)
    entry = re.search(r"resource (0x[0-9a-f]+) xml/divine_network_security\s+\(\) \(file\) (\S+)", table)
    if not entry or not re.search(r"networkSecurityConfig[^\n]*=@"+entry[1], manifest):
        raise ValueError("Missing network policy binding")
    policy = run("aapt2", "dump", "xmltree", apk, "--file", entry[2])
    addresses = re.findall(r"T: '([^']+)'", policy)
    flags = re.findall(r"cleartextTrafficPermitted=(\w+)", policy)
    if flags != ["false", "true"] or policy.count("includeSubdomains=false") != 2 or (
        sorted(addresses) != ["127.0.0.1", "localhost"] or "includeSubdomains=true" in policy):
        raise ValueError("Unexpected cleartext exception")
    required = ['package="com.divineeclipse.game"', '"android.permission.INTERNET"', '"app.phantom"']
    if not all(x in manifest for x in required) or "native-code: 'arm64-v8a'" not in package:
        raise ValueError("Unexpected package metadata")
    for key in ("allowBackup", "usesCleartextTraffic"):
        if not re.search(key+r"\(.*?\)=false", manifest):
            raise ValueError("Check "+key)
    if "v2 scheme (APK Signature Scheme v2): true" not in signature:
        raise ValueError("Missing v2 signature")
    with zipfile.ZipFile(apk) as archive:
        if 'lib/arm64-v8a/libil2cpp.so' not in archive.namelist():
            raise ValueError("Missing IL2CPP runtime")
    doc["unityReportBytes"] = doc.pop("bytes")
    doc.update(apkBytes=apk.stat().st_size, signatureVerified=True, package="com.divineeclipse.game",
               architecture="arm64-v8a", scripting="IL2CPP", walletQuery="app.phantom",
               cleartextHosts=addresses, backupAllowed=False, deviceTested=False,
               minApi=int(re.search(r"minSdkVersion\(.*?\)=(\d+)",manifest)[1]),
               targetApi=int(re.search(r"targetSdkVersion\(.*?\)=(\d+)",manifest)[1]))
    return doc


if __name__ == "__main__":
    p = argparse.ArgumentParser(description=__doc__)
    for name in ("apk", "sdk", "report", "log"):
        p.add_argument(name, type=Path)
    print(json.dumps(check(**vars(p.parse_args())), indent=2))

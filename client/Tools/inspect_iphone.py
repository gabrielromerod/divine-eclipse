"""Validate Unity's iOS export and unsigned ARM64 Xcode product without reading provisioning credentials."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
import plistlib
import re
import subprocess


def digest(path):
    h = sha256()
    with path.open("rb") as f:
        while block := f.read(1024 * 1024):
            h.update(block)
    return h.hexdigest()


def inspect(report, log, project, xcode, product):
    build = json.loads(report.read_text())
    if build["result"] != "Succeeded" or build["platform"] != "iOS" or build["errors"]:
        raise ValueError("Unity build failed")
    source = project / "Unity-iPhone.xcodeproj/project.pbxproj"
    if digest(source) != build["sha256"]:
        raise ValueError("Generated Xcode project changed after export")
    scenes = ["Assets/Scenes/"+s+".unity" for s in ["Menu", "SunTrial", "Arena_MVP"]]
    unity = log.read_text(errors="replace")
    if (build["scenes"] != scenes or not set(scenes).issubset(re.findall(r"^Loaded scene '(Assets/Scenes/.*?\.unity)'", unity, re.M))
            or "Application will exit with return code 0" not in unity):
        raise ValueError("Scene or export failure")
    errors = re.findall(r"^(?:.*: error CS\d+|Shader error|Error importing|Asset import failed|"
                        r"Failed to import|Unhandled Exception|[\w.]+Exception:).*$", unity, re.M | re.I)
    if errors:
        raise ValueError("Unity import or compilation error")
    native = xcode.read_text(errors="replace")
    if "** BUILD SUCCEEDED **" not in native:
        raise ValueError("Native device build did not finish")
    info = plistlib.loads((product / "Info.plist").read_bytes())
    schemes = [v for u in info.get("CFBundleURLTypes", []) for v in u.get("CFBundleURLSchemes", [])]
    ats = info.get("NSAppTransportSecurity", {})
    if ("divineeclipse" not in schemes or info["CFBundleIdentifier"] != "com.divineeclipse.game" or
            any(ats.get(k) for k in ("NSAllowsArbitraryLoads", "NSAllowsArbitraryLoadsInWebContent", "NSExceptionDomains"))):
        raise ValueError("Wallet callback, package or transport mismatch")
    if (product / "embedded.mobileprovision").exists():
        raise ValueError("Expected an unsigned QA build")
    # Check what IL2CPP selected, since editor tests do not define UNITY_IOS player symbols.
    fragments = project / "Il2CppOutputProject/Source/il2cppOutput"
    sources = b"\n".join(p.read_bytes() for p in fragments.glob("DivineEclipse.Experience*.cpp"))
    operations = ("Login", "Receive", "SignMessage", "SignTicket", "Logout")
    if (b"WalletHost_Create_m" not in sources or b"PhantomSession__ctor_m" not in sources or
            any(("PhantomSession_"+op+"_m").encode() not in sources for op in operations) or
            b"SolanaWalletAdapter__ctor_m" in sources):
        raise ValueError("iPhone player does not select the reviewed Phantom return handler")
    metadata = Path("Data/Managed/Metadata/global-metadata.dat")
    if digest(product / metadata) != digest(project / metadata):
        raise ValueError("iPhone player metadata differs from the Unity export")
    hashes = {}
    for part in [product / info["CFBundleExecutable"], product / "Frameworks/UnityFramework.framework/UnityFramework"]:
        if subprocess.check_output(["lipo", "-archs", str(part)], text=True).strip() != "arm64":
            raise ValueError("Expected ARM64 binaries")
        hashes[part.name] = digest(part)
    return {"target": "generic/platform=iOS", "configuration": "Release", "build": "Succeeded",
            "engine": build["engine"], "xcode": subprocess.check_output(["xcodebuild", "-version"], text=True).splitlines()[0],
            "sdk": info["DTSDKName"], "bundle": info["CFBundleIdentifier"], "minOS": info["MinimumOSVersion"],
            "applicationCallback": "divineeclipse", "unrestrictedTransport": False, "binaryHashes": hashes,
            "unityWarnings": build["warnings"], "importOrCompilerErrors": 0, "codeSigningAllowed": False,
            "walletAdapter": "PhantomSession", "compiledReturnMethods": list(operations),
            "unityMetadataSha256": digest(project / metadata),
            "provisioned": False, "installed": False, "deviceTested": False}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for k in ("report", "log", "project", "xcode", "product"):
        parser.add_argument(k, type=Path)
    print(json.dumps(inspect(**vars(parser.parse_args())), indent=2))

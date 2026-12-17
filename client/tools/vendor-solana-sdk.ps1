# Installs the Solana Unity SDK into the Unity project as an embedded package, reproducibly.
# Run from the repository root:  powershell -File client/tools/vendor-solana-sdk.ps1
# Pass -Target <folder> to install somewhere else (for a dry run).
# Close Unity first. To update the SDK, change $Commit, run this, open Unity and test the wallet screens.

param([string]$Target = (Join-Path $PSScriptRoot "..\Divine Eclipse\Packages\com.solana.unity_sdk"))

$Repo = "https://github.com/magicblock-labs/Solana.Unity-SDK.git"
$Commit = "bd0d30f648ed2368c0775e8c2eecd578eb6e4999"   # main when package.json said 1.3.0 (no v1.3.0 tag exists)
$Work = Join-Path ([IO.Path]::GetTempPath()) ("solana-sdk-" + [guid]::NewGuid().ToString("N"))

git clone --quiet $Repo $Work
git -C $Work checkout --quiet $Commit
if (Test-Path $Target) { Remove-Item $Target -Recurse -Force }
robocopy $Work $Target /E /XD .git docs Tests "Samples~" /NFL /NDL /NJH /NJS /NP | Out-Null

# The SDK embeds UniTask with an editor-only task tracker that uses TreeView classes Unity 6000.7 removed,
# so the whole project fails to compile. The tracker is a debugging window only; the runtime is unaffected.
$Tracker = Join-Path $Target "Runtime\Plugins\UniTask\Editor"
Remove-Item $Tracker -Recurse -Force
Remove-Item "$Tracker.meta" -Force -ErrorAction SilentlyContinue

Remove-Item $Work -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "Solana Unity SDK $Commit installed at $Target"

# Reads the phone's Unity log while you press "Conectar con Phantom".
# Usage (phone on USB, USB debugging on):  .\client\tools\phone-log.ps1
# It clears the old log, then shows only the lines about the game, the wallet and Phantom.
$adb = Get-ChildItem "C:\Program Files\Unity\Hub\Editor\*\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
if (-not $adb) { Write-Host "adb not found. Install the Android module in Unity Hub."; exit 1 }
& $adb devices
& $adb logcat -c
Write-Host "Now press the Phantom button on the phone. Ctrl+C to stop."
& $adb logcat -v time Unity:V ActivityManager:I AndroidRuntime:E *:S | Select-String -Pattern "Unity|phantom|wallet|Wallet|Solana|MWA|mobilewalletadapter|Exception|FATAL|divineeclipse"

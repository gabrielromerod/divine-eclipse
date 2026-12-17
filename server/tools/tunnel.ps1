# Opens an ngrok tunnel to the game server. The token is read from server/tunnel.env
# (git-ignored) and passed to ngrok through its environment, never printed.
$root = Split-Path $PSScriptRoot -Parent
$file = Join-Path $root "tunnel.env"
$line = Get-Content $file -ErrorAction SilentlyContinue | Where-Object { $_ -match "^NGROK_AUTHTOKEN=" } | Select-Object -First 1
$token = if ($line) { $line.Substring("NGROK_AUTHTOKEN=".Length).Trim() } else { "" }
if (-not $token) { Write-Host "Pega tu token en $file (NGROK_AUTHTOKEN=...) y vuelve a ejecutar."; exit 1 }
$env:NGROK_AUTHTOKEN = $token
# Own minimal config so an ngrok.yml written by a newer ngrok does not break this one.
$config = Join-Path $env:TEMP "divine-ngrok.yml"
Set-Content -Path $config -Value 'version: "2"'
ngrok http 5199 --config $config

# Publish only the player gateway. Never expose the private game API directly.
param([string] $WebBuild)
$entry = Join-Path $PSScriptRoot "online/tunnel.mjs"
if ($WebBuild) { node $entry $WebBuild } else { node $entry }
exit $LASTEXITCODE

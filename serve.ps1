# Publishes the game, then serves it at http://localhost:8000 until stopped with Ctrl+C.
Push-Location $PSScriptRoot
try {
    dotnet publish src/Beacon.Web -c Release
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    dotnet run --project tools/Beacon.DevServer
    exit $LASTEXITCODE
}
finally {
    Pop-Location
}

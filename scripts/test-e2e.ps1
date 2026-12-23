$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$savedData=$env:DEVACADEMY_DATA_DIRECTORY
$savedTestCode=$env:DEVACADEMY_TEST_PAIRING_CODE
$started=$false
$testExit=1
try {
    $env:DEVACADEMY_DATA_DIRECTORY='data/phase01-browser-smoke'
    . (Join-Path $PSScriptRoot 'start.ps1') -Quiet
    $started=$true
    $ready=$false
    for ($attempt=0; $attempt -lt 30; $attempt++) {
        try {
            $health=Invoke-RestMethod 'http://127.0.0.1:3000/api/v1/health/live' -TimeoutSec 2
            if ($health.status -eq 'ok') { $ready=$true; break }
        }
        catch { Start-Sleep -Milliseconds 500 }
    }
    if (-not $ready) { throw 'Project services did not become ready for browser tests.' }
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'web.ps1') 'test:e2e'
    $testExit=$LASTEXITCODE
}
finally {
    if ($started) {
        & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'stop.ps1')
        if ($LASTEXITCODE -ne 0) { throw 'Project-owned service cleanup failed.' }
    }
    $env:DEVACADEMY_DATA_DIRECTORY=$savedData
    $env:DEVACADEMY_TEST_PAIRING_CODE=$savedTestCode
}
exit $testExit

$ErrorActionPreference='Stop'
$statePath=Join-Path $PSScriptRoot '../data/runtime/services.json'
if (-not (Test-Path -LiteralPath $statePath)) { Write-Output 'No recorded DevAcademy services.'; exit 0 }
$services=Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json
foreach ($service in $services) {
    if ($service.name -notin @('api','web')) { throw 'Invalid service ownership record.' }
    $ownedProcess=Get-Process -Id $service.id -ErrorAction SilentlyContinue
    if (-not $ownedProcess) { continue }
    if ($ownedProcess.StartTime.ToUniversalTime().Ticks -ne ([datetime]$service.startedAtUtc).ToUniversalTime().Ticks) { throw 'PID was reused; refusing to stop another process.' }
    & "$env:SystemRoot\System32\taskkill.exe" /PID $service.id /T /F | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Could not stop a recorded project service.' }
}
Remove-Item -LiteralPath $statePath
Write-Output 'Stopped only recorded DevAcademy process trees; application data preserved.'

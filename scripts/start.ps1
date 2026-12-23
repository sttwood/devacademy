[CmdletBinding()]
param([switch]$Quiet)
$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$runtimeDirectory = Join-Path $projectRoot 'data/runtime'
New-Item -ItemType Directory -Path $runtimeDirectory -Force | Out-Null
$statePath = Join-Path $runtimeDirectory 'services.json'
if (Test-Path -LiteralPath $statePath) { throw 'A service record exists. Use scripts/stop.ps1 to verify and stop project services first.' }
$ports = @([Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners() | ForEach-Object Port)
if ($ports -contains 3000 -or $ports -contains 5100) { throw 'Port3000 or5100 is occupied. No existing process was stopped.' }
$assembly = Join-Path $projectRoot 'src/DevAcademy.Api/bin/Debug/net10.0/DevAcademy.Api.dll'
if (-not (Test-Path -LiteralPath $assembly)) { throw 'Build the backend before starting.' }
if (-not (Test-Path -LiteralPath (Join-Path $projectRoot 'apps/web/.next/BUILD_ID'))) { throw 'Build the frontend before starting.' }
$rng=[Security.Cryptography.RandomNumberGenerator]::Create()
$bytes=New-Object byte[] 24
try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
$pairingCode=[Convert]::ToBase64String($bytes)
$savedCode=$env:DEVACADEMY_PAIRING_CODE
$savedTelemetry=$env:DOTNET_CLI_TELEMETRY_OPTOUT
$savedCert=$env:DOTNET_GENERATE_ASPNET_CERTIFICATE
$started=New-Object 'System.Collections.Generic.List[object]'
try {
    $env:DEVACADEMY_PAIRING_CODE=$pairingCode
    $env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
    $env:DOTNET_GENERATE_ASPNET_CERTIFICATE='false'
    $api=Start-Process -FilePath 'dotnet' -ArgumentList @(('"'+$assembly+'"')) -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $runtimeDirectory 'api.stdout.log') -RedirectStandardError (Join-Path $runtimeDirectory 'api.stderr.log')
    $started.Add([pscustomobject]@{name='api';id=$api.Id;startedAtUtc=$api.StartTime.ToUniversalTime().ToString('o')})
    $env:DEVACADEMY_PAIRING_CODE=$savedCode
    $web=Start-Process -FilePath 'powershell' -ArgumentList @('-NoProfile','-ExecutionPolicy','Bypass','-File',('"'+(Join-Path $PSScriptRoot 'web.ps1')+'"'),'start') -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $runtimeDirectory 'web.stdout.log') -RedirectStandardError (Join-Path $runtimeDirectory 'web.stderr.log')
    $started.Add([pscustomobject]@{name='web';id=$web.Id;startedAtUtc=$web.StartTime.ToUniversalTime().ToString('o')})
    $started.ToArray() | ConvertTo-Json | Set-Content -LiteralPath $statePath -Encoding UTF8
    if (-not $Quiet) { Write-Host 'Open http://127.0.0.1:3000/settings'; Write-Host 'One-time pairing code (expires after five minutes; do not save or share):'; Write-Host $pairingCode }
    # Automated tests inherit the secret only through this process, never a file or CLI argument.
    if ($Quiet) { [Environment]::SetEnvironmentVariable('DEVACADEMY_TEST_PAIRING_CODE',$pairingCode,'Process') }
}
catch {
    foreach ($service in $started) {
        $ownedProcess=Get-Process -Id $service.id -ErrorAction SilentlyContinue
        if ($ownedProcess -and $ownedProcess.StartTime.ToUniversalTime().ToString('o') -eq $service.startedAtUtc) { & "$env:SystemRoot\System32\taskkill.exe" /PID $service.id /T /F | Out-Null }
    }
    throw
}
finally { $env:DEVACADEMY_PAIRING_CODE=$savedCode; $env:DOTNET_CLI_TELEMETRY_OPTOUT=$savedTelemetry; $env:DOTNET_GENERATE_ASPNET_CERTIFICATE=$savedCert; $pairingCode=$null }

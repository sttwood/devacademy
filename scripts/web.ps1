[CmdletBinding()]
param([Parameter(Mandatory=$true)][ValidateSet('install','format','format:write','lint','typecheck','test','build','dev','start','test:e2e','audit','browser:install')][string]$Command)
$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$nodeVersion = & fnm exec --using 24.24.0 node --version
if ($LASTEXITCODE -ne 0 -or $nodeVersion.Trim() -ne 'v24.24.0') { throw 'Project Node 24.24.0 is required.' }
$npmVersion = & fnm exec --using 24.24.0 npm.cmd --version
if ($LASTEXITCODE -ne 0 -or $npmVersion.Trim() -ne '11.21.3') { throw 'Verified npm 11.21.3 is required.' }
$savedTelemetry = $env:NEXT_TELEMETRY_DISABLED
$savedBrowsers = $env:PLAYWRIGHT_BROWSERS_PATH
try {
    $env:NEXT_TELEMETRY_DISABLED = '1'
    $env:PLAYWRIGHT_BROWSERS_PATH = Join-Path $projectRoot 'data/playwright'
    Push-Location (Join-Path $projectRoot 'apps/web')
    if ($Command -eq 'install') { & fnm exec --using 24.24.0 npm.cmd install --cache (Join-Path $projectRoot 'data/npm-cache') }
    elseif ($Command -eq 'audit') { & fnm exec --using 24.24.0 npm.cmd audit }
    elseif ($Command -eq 'browser:install') { & fnm exec --using 24.24.0 npm.cmd exec -- playwright install chromium }
    else { & fnm exec --using 24.24.0 npm.cmd run $Command }
    $commandExitCode = $LASTEXITCODE
}
finally { Pop-Location; $env:NEXT_TELEMETRY_DISABLED = $savedTelemetry; $env:PLAYWRIGHT_BROWSERS_PATH = $savedBrowsers }
exit $commandExitCode

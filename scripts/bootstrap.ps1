[CmdletBinding()]
param([switch]$SkipBrowser)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if ((& dotnet --version).Trim() -ne '10.0.405') { throw 'SDK10.0.405 is required.' }
$env:DOTNET_CLI_HOME=Join-Path $projectRoot 'data/dotnet-home'
$env:NUGET_PACKAGES=Join-Path $projectRoot 'data/nuget-packages'
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH='0'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE='false'
Push-Location $projectRoot
try {
    & powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 install
    if ($LASTEXITCODE -ne 0) { throw 'Frontend dependency installation failed.' }
    & dotnet restore DevAcademy.slnx --locked-mode --disable-parallel
    if ($LASTEXITCODE -ne 0) { throw 'Backend locked restore failed.' }
    & dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'Local tool restore failed.' }
    if (-not $SkipBrowser) {
        & powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 'browser:install'
        if ($LASTEXITCODE -ne 0) { throw 'Project-local browser installation failed.' }
    }
    Write-Output 'Project dependencies installed. Run scripts/validate.ps1 before scripts/start.ps1.'
}
finally { Pop-Location }

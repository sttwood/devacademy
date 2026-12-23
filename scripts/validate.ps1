$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$env:DOTNET_CLI_HOME=Join-Path $projectRoot 'data/dotnet-home'
$env:NUGET_PACKAGES=Join-Path $projectRoot 'data/nuget-packages'
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH='0'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE='false'
Push-Location $projectRoot
try {
    foreach ($check in @('format','lint','typecheck','test','build')) {
        & powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 $check
        if ($LASTEXITCODE -ne 0) { throw "Frontend $check failed." }
    }
    & dotnet restore DevAcademy.slnx --locked-mode --disable-parallel
    if ($LASTEXITCODE -ne 0) { throw 'Backend restore failed.' }
    & dotnet format DevAcademy.slnx --verify-no-changes --no-restore
    if ($LASTEXITCODE -ne 0) { throw 'Backend formatting failed.' }
    & dotnet build DevAcademy.slnx --no-restore --disable-build-servers -m:1 -p:UseSharedCompilation=false
    if ($LASTEXITCODE -ne 0) { throw 'Backend build failed.' }
    & dotnet test DevAcademy.slnx --no-build --no-restore -m:1
    if ($LASTEXITCODE -ne 0) { throw 'Backend tests failed.' }
}
finally { Pop-Location }

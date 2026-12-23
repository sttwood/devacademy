[CmdletBinding()]
param(
    [switch]$FunctionsOnly,
    [switch]$SkipSmoke,
    [string]$OutputDirectory = ''
)

$ErrorActionPreference = 'Stop'

function Get-VersionStatus([string]$Actual, [string]$Expected) {
    if ([string]::IsNullOrWhiteSpace($Actual)) { return 'BLOCKED' }
    if ($Actual.Trim().TrimStart('v') -eq $Expected) { return 'PASS' }
    return 'FAIL'
}

function Get-ResourceStatus($Available, [double]$Minimum) {
    if ($null -eq $Available) { return 'BLOCKED' }
    if ([double]$Available -lt $Minimum) { return 'WARN' }
    return 'PASS'
}

function Get-PortStatus([int]$Port, $ListeningPorts) {
    if ($null -eq $ListeningPorts) { return 'BLOCKED' }
    if ($ListeningPorts -contains $Port) { return 'WARN' }
    return 'PASS'
}

function Get-ImageStatus($RepoDigests, [string]$ExpectedDigest) {
    if ($null -eq $RepoDigests) { return 'BLOCKED' }
    if (@($RepoDigests | Where-Object { $_ -eq "mcr.microsoft.com/mssql/server@$ExpectedDigest" }).Count -eq 1) { return 'PASS' }
    return 'WARN'
}

function Get-DockerReadinessStatus($Info) {
    if ($null -eq $Info -or [string]::IsNullOrWhiteSpace($Info.ServerVersion) -or @($Info.ServerErrors | Where-Object { $_ }).Count -gt 0 -or $Info.NCPU -le 0 -or $Info.MemTotal -le 0) { return 'BLOCKED' }
    if ($Info.OSType -ne 'linux' -or $Info.Architecture -notin @('x86_64', 'amd64')) { return 'FAIL' }
    return 'PASS'
}

function Invoke-AuditProcess([string]$FilePath, [string[]]$Arguments, [int]$TimeoutSeconds = 30) {
    $process = New-Object System.Diagnostics.Process
    $info = New-Object System.Diagnostics.ProcessStartInfo
    $info.FileName = $FilePath
    # Arguments never pass through a shell; quote for the Windows native argument parser.
    $info.Arguments = ($Arguments | ForEach-Object { '"' + ($_ -replace '(\\*)"', '$1$1\"' -replace '(\\+)$', '$1$1') + '"' }) -join ' '
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $process.StartInfo = $info
    try {
        if (-not $process.Start()) { throw 'Could not start the audit process.' }
        $stdoutTask = $process.StandardOutput.ReadToEndAsync()
        $stderrTask = $process.StandardError.ReadToEndAsync()
        if (-not $process.WaitForExit($TimeoutSeconds * 1000)) {
            # Only the process created here and its descendants are eligible for cleanup.
            & "$env:SystemRoot\System32\taskkill.exe" /PID $process.Id /T /F 2>&1 | Out-Null
            return [pscustomobject]@{ ExitCode = -1; Output = 'Audit process timed out; its process tree was terminated.' }
        }
        $stdout = $stdoutTask.GetAwaiter().GetResult()
        $stderr = $stderrTask.GetAwaiter().GetResult()
        return [pscustomobject]@{ ExitCode = $process.ExitCode; Output = ($stdout + $stderr).Trim(); StandardOutput = $stdout.Trim(); StandardError = $stderr.Trim() }
    }
    catch { return [pscustomobject]@{ ExitCode = -1; Output = $_.Exception.Message } }
    finally { $process.Dispose() }
}

if ($FunctionsOnly) { return }

if ([string]::IsNullOrWhiteSpace($OutputDirectory)) { $OutputDirectory = Join-Path $PSScriptRoot '../docs/environment/evidence' }
$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$checks = New-Object 'System.Collections.Generic.List[object]'
function Add-Check([string]$Id, [string]$Status, $Observed, [string]$Note = '') {
    $checks.Add([pscustomobject]@{ id = $Id; status = $Status; observed = $Observed; note = $Note })
    Write-Host "$Status $Id : $($Observed | ConvertTo-Json -Compress -Depth 6)"
}

Add-Check 'shell.current' 'PASS' $PSVersionTable.PSVersion.ToString() 'Audit supports Windows PowerShell 5.1 and PowerShell 7; it does not edit profiles.'
$pwsh = Get-Command pwsh -ErrorAction SilentlyContinue
if ($pwsh) {
    $result = Invoke-AuditProcess $pwsh.Source @('-NoProfile', '-Command', '$PSVersionTable.PSVersion.ToString()')
    Add-Check 'shell.pwsh7' $(if ($result.ExitCode -eq 0 -and $result.Output -match '^7\.') { 'PASS' } else { 'BLOCKED' }) $result.Output
}
else { Add-Check 'shell.pwsh7' 'BLOCKED' 'Not found in this session PATH.' 'Installation in a different location is not ruled out.' }

try {
    $cpu = Get-CimInstance Win32_Processor | Select-Object Name, NumberOfCores, NumberOfLogicalProcessors
    Add-Check 'hardware.cpu' 'PASS' $cpu
}
catch { Add-Check 'hardware.cpu' 'BLOCKED' $_.Exception.Message }
try {
    $os = Get-CimInstance Win32_OperatingSystem
    $memory = [pscustomobject]@{ totalGiB = [math]::Round($os.TotalVisibleMemorySize / 1MB, 2); freeGiB = [math]::Round($os.FreePhysicalMemory / 1MB, 2); os = $os.Caption; architecture = $os.OSArchitecture }
    Add-Check 'hardware.memory' (Get-ResourceStatus $memory.freeGiB 4) $memory 'Planning budget: 4 GiB free for native learning; optional SQL/runner need additional headroom. This is a planning threshold, not a vendor minimum.'
}
catch { Add-Check 'hardware.memory' 'BLOCKED' $_.Exception.Message }
try {
    $drive = New-Object IO.DriveInfo ([IO.Path]::GetPathRoot($projectRoot))
    $disk = [pscustomobject]@{ drive = $drive.Name; freeGiB = [math]::Round($drive.AvailableFreeSpace / 1GB, 2); totalGiB = [math]::Round($drive.TotalSize / 1GB, 2) }
    Add-Check 'hardware.workspaceDisk' (Get-ResourceStatus $disk.freeGiB 10) $disk '10 GiB free is a preliminary native-development budget; Docker storage location is checked only when daemon access is available.'
}
catch { Add-Check 'hardware.workspaceDisk' 'BLOCKED' $_.Exception.Message }

try {
    $listeners = @([Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners())
    $ports = @($listeners | ForEach-Object { $_.Port })
    foreach ($port in @(3000, 5100, 5101, 14333, 18883, 1883, 9001)) {
        Add-Check "port.$port" (Get-PortStatus $port $ports) $(if ($ports -contains $port) { 'Listening' } else { 'No listener observed' }) 'Snapshot only; no port is reserved, opened, or stopped. Proposed: web3000/API5100/private broker5101/SQL14333/MQTT18883. Ports1883/9001 are collision observations only.'
    }
}
catch { Add-Check 'ports' 'BLOCKED' $_.Exception.Message }

foreach ($command in @('git', 'dotnet', 'fnm', 'docker', 'code')) {
    Add-Check "tool.$command" $(if (Get-Command $command -ErrorAction SilentlyContinue) { 'PASS' } else { 'BLOCKED' }) $(if (Get-Command $command -ErrorAction SilentlyContinue) { 'Available' } else { 'Not found' })
}
$dotnetVersion = Invoke-AuditProcess 'dotnet' @('--version')
Add-Check 'dotnet.sdk' (Get-VersionStatus $(if ($dotnetVersion.ExitCode -eq 0) { $dotnetVersion.Output } else { '' }) '10.0.405') $dotnetVersion.Output
$sdks = Invoke-AuditProcess 'dotnet' @('--list-sdks')
Add-Check 'dotnet.installedSdks' $(if ($sdks.ExitCode -eq 0) { 'PASS' } else { 'BLOCKED' }) $sdks.Output
$runtimes = Invoke-AuditProcess 'dotnet' @('--list-runtimes')
Add-Check 'dotnet.aspnetRuntime' $(if ($runtimes.ExitCode -eq 0 -and $runtimes.Output -match 'Microsoft.AspNetCore.App 10\.') { 'PASS' } else { 'BLOCKED' }) $runtimes.Output
$fnmList = Invoke-AuditProcess 'fnm' @('list')
Add-Check 'node.fnmInstalled' $(if ($fnmList.ExitCode -eq 0) { 'PASS' } else { 'BLOCKED' }) $fnmList.Output
$targetNode = Invoke-AuditProcess 'fnm' @('exec', '--using', '24.24.0', 'node', '--version')
Add-Check 'node.target' (Get-VersionStatus $(if ($targetNode.ExitCode -eq 0) { $targetNode.Output } else { '' }) '24.24.0') $targetNode.Output 'fnm exec is process-scoped; default version and global PATH are unchanged.'
$targetNpm = Invoke-AuditProcess 'fnm' @('exec', '--using', '24.24.0', 'npm.cmd', '--version')
Add-Check 'node.npm' $(if ($targetNpm.ExitCode -eq 0) { 'PASS' } else { 'BLOCKED' }) $targetNpm.Output 'Windows npm.cmd is used explicitly. Framework dependencies are not installed or tested.'
$nodeSmoke = Invoke-AuditProcess 'fnm' @('exec', '--using', '24.24.0', 'node', '-e', 'if (process.versions.node !== "24.24.0" || [1,2,3].map(x=>x*x).join(",") !== "1,4,9") process.exit(1); console.log("DEVACADEMY_NODE24_SMOKE_OK")')
Add-Check 'node.smoke' $(if ($nodeSmoke.ExitCode -eq 0 -and $nodeSmoke.Output -eq 'DEVACADEMY_NODE24_SMOKE_OK') { 'PASS' } else { 'FAIL' }) $nodeSmoke.Output
$git = Invoke-AuditProcess 'git' @('--version')
Add-Check 'git.version' $(if ($git.ExitCode -eq 0) { 'PASS' } else { 'BLOCKED' }) $git.Output
$requiredExtensions = @('ms-dotnettools.csdevkit', 'ms-dotnettools.csharp', 'ms-dotnettools.vscode-dotnet-runtime', 'ms-mssql.mssql', 'ms-mssql.sql-bindings-vscode')
try {
    $extensionDirectories = @(Get-ChildItem -LiteralPath (Join-Path $env:USERPROFILE '.vscode/extensions') -Directory -ErrorAction Stop | Select-Object -ExpandProperty Name)
    foreach ($extension in $requiredExtensions) {
        $installed = @($extensionDirectories | Where-Object { $_ -match ('^' + [regex]::Escape($extension) + '-\d') }).Count -gt 0
        Add-Check "extension.$extension" $(if ($installed) { 'PASS' } else { 'BLOCKED' }) $(if ($installed) { 'Installed version directory present' } else { 'No matching installed directory' }) 'Read-only VS Code extension directory inventory; activation and enabled state are not verified. No reinstall.'
    }
}
catch {
    foreach ($extension in $requiredExtensions) { Add-Check "extension.$extension" 'BLOCKED' $_.Exception.Message }
}

$compose = Invoke-AuditProcess 'docker' @('compose', 'version', '--short')
Add-Check 'docker.composeVersion' $(if ($compose.ExitCode -eq 0) { 'PASS' } else { 'BLOCKED' }) $compose.Output
$dockerReady = $false
foreach ($context in @('default', 'desktop-linux')) {
    $infoResult = Invoke-AuditProcess 'docker' @('--context', $context, 'info', '--format', '{{json .}}') 15
    if ($infoResult.ExitCode -ne 0) { Add-Check "docker.$context" 'BLOCKED' $infoResult.Output; continue }
    try {
        $info = $infoResult.StandardOutput | ConvertFrom-Json
        $readiness = Get-DockerReadinessStatus $info
        if ($readiness -ne 'PASS') {
            Add-Check "docker.$context" $readiness $(if ($infoResult.StandardError) { $infoResult.StandardError } else { 'Daemon did not report a compatible Linux x64 engine and nonzero resources.' })
            continue
        }
        $resources = $info | Select-Object ServerVersion, OSType, Architecture, NCPU, MemTotal, Containers, Images, Driver
        Add-Check "docker.$context" 'PASS' $resources 'Read-only daemon inspection; no context switch or resource mutation.'
        $dockerReady = $true
        $imageResult = Invoke-AuditProcess 'docker' @('--context', $context, 'image', 'inspect', 'mcr.microsoft.com/mssql/server:2022-latest', '--format', '{{json .RepoDigests}}')
        $digests = $null
        if ($imageResult.ExitCode -eq 0) { $digests = @($imageResult.Output | ConvertFrom-Json) }
        Add-Check 'docker.sqlImage' (Get-ImageStatus $digests 'sha256:aa8b3d8c1fcfbc2613c30c9f47df4cdb83cca7d1af3793809be23d9268dc8aff') $(if ($imageResult.ExitCode -eq 0) { $digests } else { $imageResult.Output }) 'Only inspect the locally cached image; never pull.'
        break
    }
    catch { Add-Check "docker.$context.parse" 'BLOCKED' $_.Exception.Message }
}
if (-not $dockerReady) {
    Add-Check 'docker.resources' 'BLOCKED' 'Neither default nor desktop-linux daemon endpoint responded.'
    Add-Check 'docker.sqlImage' 'BLOCKED' 'Image metadata cannot be inspected without the daemon.' 'The user-supplied digest is recorded as supplied, not independently verified.'
}
Add-Check 'sql.connectivity' 'BLOCKED' 'Deferred by Phase 00 boundary: no SQL container creation or startup.'

$temporaryRoot = Join-Path $projectRoot ('data/environment-validation/' + [guid]::NewGuid().ToString('N'))
$savedEnvironment = @{}
$temporaryVariables = @('DOTNET_CLI_HOME', 'DOTNET_SKIP_FIRST_TIME_EXPERIENCE', 'DOTNET_CLI_TELEMETRY_OPTOUT', 'DOTNET_NOLOGO', 'NUGET_PACKAGES')
try {
    New-Item -ItemType Directory -Path $temporaryRoot -Force | Out-Null
    # Compose parses this fixture only. It never creates a network, volume, service, or container.
    $composeFixture = @'
name: devacademy-phase00-validation
services:
  sql-lab:
    image: mcr.microsoft.com/mssql/server:2022-latest
    profiles: [sql-lab]
    ports: ["127.0.0.1:14333:1433"]
    networks: [devacademy-lab]
    volumes: ["devacademy-sql:/var/opt/mssql"]
    mem_limit: 2g
    cpus: 1.0
    pids_limit: 128
networks:
  devacademy-lab:
    internal: true
volumes:
  devacademy-sql:
'@
    $fixturePath = Join-Path $temporaryRoot 'compose-validation.yml'
    Set-Content -LiteralPath $fixturePath -Value $composeFixture -Encoding UTF8
    $composeConfig = Invoke-AuditProcess 'docker' @('compose', '-f', $fixturePath, '--profile', 'sql-lab', 'config', '--quiet')
    Add-Check 'docker.composeSyntax' $(if ($composeConfig.ExitCode -eq 0) { 'PASS' } else { 'BLOCKED' }) $(if ($composeConfig.ExitCode -eq 0) { 'Profile/network/volume/localhost/resource syntax accepted.' } else { $composeConfig.Output }) 'Configuration parsing does not verify runtime limits or SQL readiness; this fixture is not production infrastructure config.'

    if ($SkipSmoke) { Add-Check 'dotnet.smoke' 'BLOCKED' 'Skipped explicitly with -SkipSmoke.' }
    else {
        foreach ($name in $temporaryVariables) { $savedEnvironment[$name] = [Environment]::GetEnvironmentVariable($name, 'Process') }
        [Environment]::SetEnvironmentVariable('DOTNET_CLI_HOME', $temporaryRoot, 'Process')
        [Environment]::SetEnvironmentVariable('DOTNET_SKIP_FIRST_TIME_EXPERIENCE', '1', 'Process')
        [Environment]::SetEnvironmentVariable('DOTNET_CLI_TELEMETRY_OPTOUT', '1', 'Process')
        [Environment]::SetEnvironmentVariable('DOTNET_NOLOGO', '1', 'Process')
        [Environment]::SetEnvironmentVariable('NUGET_PACKAGES', (Join-Path $temporaryRoot 'packages'), 'Process')
        $project = '<Project Sdk="Microsoft.NET.Sdk.Web"><PropertyGroup><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><EnableNETAnalyzers>true</EnableNETAnalyzers><TreatWarningsAsErrors>true</TreatWarningsAsErrors></PropertyGroup></Project>'
        $source = @'
using Microsoft.AspNetCore.Builder;
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = Array.Empty<string>() });
await using var application = builder.Build();
Console.WriteLine("DEVACADEMY_NET10_ASPNET_SMOKE_OK");
'@
        $projectPath = Join-Path $temporaryRoot 'EnvironmentSmoke.csproj'
        $nugetPath = Join-Path $temporaryRoot 'NuGet.Config'
        Set-Content -LiteralPath $projectPath -Value $project -Encoding UTF8
        Set-Content -LiteralPath (Join-Path $temporaryRoot 'Program.cs') -Value $source -Encoding UTF8
        Set-Content -LiteralPath $nugetPath -Value '<configuration><packageSources><clear /></packageSources></configuration>' -Encoding UTF8
        $outputPath = Join-Path $temporaryRoot 'out'
        $build = Invoke-AuditProcess 'dotnet' @('build', $projectPath, '--configfile', $nugetPath, '--disable-build-servers', '--nologo', '-p:UseSharedCompilation=false', '-nodeReuse:false', '-o', $outputPath) 45
        Add-Check 'dotnet.compilation' $(if ($build.ExitCode -eq 0) { 'PASS' } else { 'FAIL' }) $build.Output 'Disposable Web SDK project; package sources cleared, no added packages, warnings treated as errors.'
        if ($build.ExitCode -eq 0) {
            $run = Invoke-AuditProcess 'dotnet' @((Join-Path $outputPath 'EnvironmentSmoke.dll'))
            Add-Check 'dotnet.smoke' $(if ($run.ExitCode -eq 0 -and $run.Output -match 'DEVACADEMY_NET10_ASPNET_SMOKE_OK') { 'PASS' } else { 'FAIL' }) $run.Output 'Builds the ASP.NET pipeline and disposes it without listening on any port. HTTP interoperability remains untested.'
        }
        else { Add-Check 'dotnet.smoke' 'BLOCKED' 'Compilation did not succeed.' }
    }
}
finally {
    foreach ($name in $savedEnvironment.Keys) { [Environment]::SetEnvironmentVariable($name, $savedEnvironment[$name], 'Process') }
    $resolvedTemporaryRoot = [IO.Path]::GetFullPath($temporaryRoot)
    $allowedPrefix = [IO.Path]::GetFullPath((Join-Path $projectRoot 'data/environment-validation')) + [IO.Path]::DirectorySeparatorChar
    if (-not $resolvedTemporaryRoot.StartsWith($allowedPrefix, [StringComparison]::OrdinalIgnoreCase)) { throw 'Refusing cleanup outside the dedicated audit workspace.' }
    if (Test-Path -LiteralPath $resolvedTemporaryRoot) { Remove-Item -LiteralPath $resolvedTemporaryRoot -Recurse -Force }
}

$summary = [ordered]@{}
foreach ($status in @('PASS', 'WARN', 'BLOCKED', 'FAIL')) { $summary[$status] = @($checks | Where-Object status -eq $status).Count }
$report = [ordered]@{ schemaVersion = 1; auditedAtUtc = [DateTime]::UtcNow.ToString('o'); scope = 'Phase 00 only'; summary = $summary; checks = @($checks.ToArray()); mutations = @('Unique temporary audit files created and removed', 'Optional uniquely named JSON report only'); notPerformed = @('Software installation', 'Image pull', 'Container startup', 'Global settings change', 'SQL connectivity test', 'Application scaffold') }
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$reportPath = Join-Path $OutputDirectory ('environment-' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ') + '.json')
if (Test-Path -LiteralPath $reportPath) { throw 'Refusing to overwrite an existing audit report.' }
$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $reportPath -Encoding UTF8
Write-Output "Report: $reportPath"
Write-Output ($summary | ConvertTo-Json -Compress)
if ($summary['FAIL'] -gt 0 -or $summary['BLOCKED'] -gt 0) { exit 2 }
if ($summary['WARN'] -gt 0) { exit 1 }
exit 0

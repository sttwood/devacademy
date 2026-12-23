$ErrorActionPreference = 'Stop'
$scriptPath = Join-Path $PSScriptRoot '../../scripts/validate-environment.ps1'
if (-not (Test-Path -LiteralPath $scriptPath)) { throw 'Audit implementation is missing.' }
. $scriptPath -FunctionsOnly
$script:Passed = 0
function Assert-Equal($Actual, $Expected, [string]$Name) {
    if ($Actual -ne $Expected) { throw "$Name : expected '$Expected', received '$Actual'." }
    $script:Passed++
    Write-Output "PASS $Name"
}
& powershell -NoProfile -ExecutionPolicy Bypass -File $scriptPath -FunctionsOnly
Assert-Equal $LASTEXITCODE 0 'should load through the documented Windows PowerShell file entry point'
Assert-Equal (Get-VersionStatus 'v24.24.0' '24.24.0') 'PASS' 'should accept the exact project Node version'
Assert-Equal (Get-VersionStatus 'v20.12.0' '24.24.0') 'FAIL' 'should reject the compatibility default as the project runtime'
Assert-Equal (Get-VersionStatus '' '24.24.0') 'BLOCKED' 'should distinguish unavailable output from a mismatch'
Assert-Equal (Get-ResourceStatus 0.7 4) 'WARN' 'should warn when free RAM is below the planned minimum'
Assert-Equal (Get-ResourceStatus 4 4) 'PASS' 'should accept the minimum resource boundary'
Assert-Equal (Get-ResourceStatus $null 4) 'BLOCKED' 'should not treat an inaccessible resource as zero capacity'
Assert-Equal (Get-PortStatus 14333 @(3000, 5100)) 'PASS' 'should report an unused proposed port'
Assert-Equal (Get-PortStatus 3000 @(3000, 5100)) 'WARN' 'should flag a listening port without stopping its owner'
Assert-Equal (Get-PortStatus 3000 $null) 'BLOCKED' 'should not report a free port when enumeration failed'
Assert-Equal (Get-ImageStatus @('mcr.microsoft.com/mssql/server@sha256:expected') 'sha256:expected') 'PASS' 'should match the exact local image digest'
Assert-Equal (Get-ImageStatus @('mcr.microsoft.com/mssql/server@sha256:other') 'sha256:expected') 'WARN' 'should reject another locally tagged image digest'
Assert-Equal (Get-ImageStatus @() 'sha256:expected') 'WARN' 'should distinguish a missing digest from a successful inspection'
Assert-Equal (Get-ImageStatus $null 'sha256:expected') 'BLOCKED' 'should not verify an inaccessible image'
Assert-Equal (Get-DockerReadinessStatus ([pscustomobject]@{ ServerVersion=''; ServerErrors=@('missing pipe'); NCPU=0; MemTotal=0; OSType='' })) 'BLOCKED' 'should reject a zero-exit Docker info result containing server errors'
Assert-Equal (Get-DockerReadinessStatus ([pscustomobject]@{ ServerVersion='26.1.1'; ServerErrors=@(); NCPU=4; MemTotal=8GB; OSType='linux'; Architecture='x86_64' })) 'PASS' 'should accept a responding Linux x64 engine'
Assert-Equal (Get-DockerReadinessStatus ([pscustomobject]@{ ServerVersion='26.1.1'; ServerErrors=$null; NCPU=4; MemTotal=8GB; OSType='linux'; Architecture='x86_64' })) 'PASS' 'should accept a healthy Docker response whose server error list is null'
Assert-Equal (Get-DockerReadinessStatus ([pscustomobject]@{ ServerVersion='26.1.1'; ServerErrors=@(); NCPU=4; MemTotal=8GB; OSType='windows'; Architecture='amd64' })) 'FAIL' 'should reject an incompatible Windows-container engine'
Write-Output "$script:Passed tests passed."

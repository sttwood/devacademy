$ErrorActionPreference = 'Stop'
$scriptPath = Join-Path $PSScriptRoot '../../scripts/validate-blueprint.ps1'
if (-not (Test-Path -LiteralPath $scriptPath)) { throw 'Blueprint validator implementation is missing.' }
. $scriptPath -FunctionsOnly
$script:Passed = 0
function Assert-Count($Actual, [int]$Expected, [string]$Name) {
    if (@($Actual).Count -ne $Expected) { throw "$Name : expected $Expected errors, received $(@($Actual).Count)." }
    $script:Passed++
    Write-Output "PASS $Name"
}
$first = [pscustomobject]@{ id='A'; dependencies='' }
$second = [pscustomobject]@{ id='B'; dependencies='A' }
Assert-Count @(Get-RequirementGraphErrors @($first,$second)) 0 'should accept an acyclic prerequisite graph'
Assert-Count @(Get-RequirementGraphErrors @($first,$first)) 1 'should reject duplicate requirement identifiers'
Assert-Count @(Get-RequirementGraphErrors @([pscustomobject]@{ id='A'; dependencies='Missing' })) 1 'should reject unknown prerequisites'
Assert-Count @(Get-RequirementGraphErrors @([pscustomobject]@{ id='A'; dependencies='A' })) 1 'should reject a self dependency'
Assert-Count @(Get-RequirementGraphErrors @([pscustomobject]@{ id='A'; dependencies='B' },[pscustomobject]@{ id='B'; dependencies='A' })) 1 'should reject a multi-node cycle'
Assert-Count @(Get-RequirementGraphErrors @($first,$second,[pscustomobject]@{ id='C'; dependencies='A;B' })) 0 'should accept shared prerequisites without reporting a cycle'
Write-Output "$script:Passed tests passed."

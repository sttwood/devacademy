[CmdletBinding()]
param([switch]$FunctionsOnly)

$ErrorActionPreference = 'Stop'

function Get-RequirementGraphErrors([object[]]$Requirements) {
    $nodes = @{}
    $graphProblems = New-Object 'System.Collections.Generic.List[string]'
    foreach ($row in $Requirements) {
        if ($nodes.ContainsKey($row.id)) { $graphProblems.Add("Duplicate requirement: $($row.id)"); continue }
        $nodes[$row.id] = @($row.dependencies -split '[;,\s]+' | Where-Object { $_ })
    }
    foreach ($id in $nodes.Keys) {
        foreach ($dependency in $nodes[$id]) {
            if (-not $nodes.ContainsKey($dependency)) { $graphProblems.Add("Unknown prerequisite: $id -> $dependency") }
        }
    }
    $colors = @{}
    function Visit-RequirementNode([string]$Id) {
        if ($colors[$Id] -eq 'gray') { $graphProblems.Add("Dependency cycle: $Id"); return }
        if ($colors[$Id] -eq 'black') { return }
        $colors[$Id] = 'gray'
        foreach ($dependency in $nodes[$Id]) {
            if ($nodes.ContainsKey($dependency)) { Visit-RequirementNode $dependency }
        }
        $colors[$Id] = 'black'
    }
    foreach ($id in $nodes.Keys) { Visit-RequirementNode $id }
    return $graphProblems.ToArray()
}

if ($FunctionsOnly) { return }

$projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$script:Failures = New-Object 'System.Collections.Generic.List[string]'
$script:Passed = 0
function Check([bool]$Condition, [string]$Name) {
    if ($Condition) { $script:Passed++; Write-Output "PASS $Name" }
    else { $script:Failures.Add($Name); Write-Output "FAIL $Name" }
}

$requirements = @(Import-Csv -LiteralPath (Join-Path $projectRoot 'docs/requirements/requirements.csv'))
$trace = @(Import-Csv -LiteralPath (Join-Path $projectRoot 'docs/requirements/traceability.csv'))
$roadmap = [IO.File]::ReadAllText((Join-Path $projectRoot 'ROADMAP.md'))
Check ($requirements.Count -eq 219) 'Phase 00 source baseline contains 219 requirements'
Check ($trace.Count -eq $requirements.Count) 'Traceability has one row per requirement'
$graphErrors = @(Get-RequirementGraphErrors $requirements)
Check ($graphErrors.Count -eq 0) 'Requirement IDs/dependencies are unique, resolvable, and acyclic'
foreach ($problem in $graphErrors) { Write-Output $problem }
Check (@($trace | Group-Object requirement_id | Where-Object Count -ne 1).Count -eq 0) 'Traceability requirement keys are unique'
Check (@($requirements | Where-Object { $_.id -notin $trace.requirement_id }).Count -eq 0) 'Every requirement has traceability'
Check (@($trace | Where-Object { $_.requirement_id -notin $requirements.id }).Count -eq 0) 'Traceability has no unknown requirement'
Check (@($requirements | Where-Object { $_.status -ne 'Planned' }).Count -eq 0) 'Catalog does not claim implemented acceptance'
Check (@($trace | Where-Object { $_.status -ne 'Planned' }).Count -eq 0) 'Planned tests are not represented as passed'
$requiredColumns = @('id','kind','priority','title','source','requirement','acceptance_criteria','risk_id','exclusion','status')
$missingFields = @($requirements | Where-Object { $row = $_; @($requiredColumns | Where-Object { [string]::IsNullOrWhiteSpace($row.$_) }).Count -gt 0 })
Check ($missingFields.Count -eq 0) 'Required catalog fields have content'
Check (@($requirements | Where-Object priority -notin @('P0','P1','P2','Optional')).Count -eq 0) 'All priorities belong to the approved four groups'
$missingDesigns = @($trace | Where-Object { -not (Test-Path -LiteralPath (Join-Path $projectRoot $_.design_file) -PathType Leaf) })
Check ($missingDesigns.Count -eq 0) 'All traceability design paths exist'
foreach ($path in @($missingDesigns.design_file | Sort-Object -Unique)) { Write-Output "Missing design: $path" }
Check (@($trace | Where-Object { $_.planned_test_id -ne ('T-' + $_.requirement_id) }).Count -eq 0) 'Every requirement has its distinct planned test identifier'
$unknownTasks = @($trace.task_id | Sort-Object -Unique | Where-Object { $roadmap -notmatch ('\b' + [regex]::Escape($_) + '\b') })
Check ($unknownTasks.Count -eq 0) 'All traced task IDs are defined in ROADMAP.md'
foreach ($task in $unknownTasks) { Write-Output "Undefined task: $task" }

foreach ($inventory in @(
    @{Name='exercise types'; Start=41; End=57; Count=17},
    @{Name='visualizers'; Start=58; End=82; Count=25},
    @{Name='core modules'; Start=83; End=94; Count=12},
    @{Name='optional tracks'; Start=95; End=105; Count=11},
    @{Name='optional runners'; Start=106; End=108; Count=3},
    @{Name='business scenarios'; Start=109; End=154; Count=46},
    @{Name='portfolio milestones'; Start=155; End=174; Count=20}
)) {
    $expectedIds = @($inventory.Start..$inventory.End | ForEach-Object { 'DA-FR-{0:d3}' -f $_ })
    Check (@($expectedIds | Where-Object { $_ -in $requirements.id }).Count -eq $inventory.Count) "Source inventory: $($inventory.Name)"
}

$markdownFiles = @(Get-ChildItem -LiteralPath $projectRoot -Recurse -File -Filter '*.md' | Where-Object { $_.FullName -notmatch '[\\/](\.git|data|node_modules)[\\/]' -and $_.Name -ne 'CLAUDE.local.md' })
$brokenLinks = New-Object 'System.Collections.Generic.List[string]'
foreach ($file in $markdownFiles) {
    $body = [IO.File]::ReadAllText($file.FullName)
    foreach ($match in [regex]::Matches($body, '\[[^\]]*\]\(<?([^\s)>]+)>?\)')) {
        $link = $match.Groups[1].Value
        if ($link -match '^(https?:|mailto:|#)') { continue }
        $relativePath = [Uri]::UnescapeDataString(($link -split '#')[0])
        if (-not $relativePath) { continue }
        $target = [IO.Path]::GetFullPath((Join-Path $file.DirectoryName $relativePath))
        if (-not (Test-Path -LiteralPath $target)) { $brokenLinks.Add("$($file.Name): $link") }
    }
}
Check ($brokenLinks.Count -eq 0) 'Local Markdown file links resolve (anchors and online links excluded)'
foreach ($link in $brokenLinks) { Write-Output "Broken link: $link" }

$svgFiles = @(Get-ChildItem -LiteralPath (Join-Path $projectRoot 'assets') -Recurse -File -Filter '*.svg')
Check ($svgFiles.Count -ge 4) 'Architecture and three wireframe SVG blueprints exist'
foreach ($file in $svgFiles) {
    $settings = New-Object Xml.XmlReaderSettings
    $settings.DtdProcessing = [Xml.DtdProcessing]::Prohibit
    $settings.XmlResolver = $null
    $reader = $null
    try {
        $reader = [Xml.XmlReader]::Create($file.FullName, $settings)
        $document = New-Object Xml.XmlDocument
        $document.XmlResolver = $null
        $document.Load($reader)
        Check ($null -ne $document.SelectSingleNode('/*[local-name()="svg"]/*[local-name()="title"]') -and $null -ne $document.SelectSingleNode('/*[local-name()="svg"]/*[local-name()="desc"]')) "SVG XML/title/description: $($file.Name)"
    }
    catch { Check $false "SVG parse: $($file.Name): $($_.Exception.Message)" }
    finally { if ($reader) { $reader.Dispose() } }
}
$mermaid = @(Get-ChildItem -LiteralPath (Join-Path $projectRoot 'assets') -Recurse -File -Filter '*.mmd')
Check ($mermaid.Count -ge 10) 'Ten Mermaid architecture/ERD/flow/journey source diagrams exist'
foreach ($file in $mermaid) {
    $firstLine = ([IO.File]::ReadAllText($file.FullName).Trim() -split '\r?\n')[0]
    Check ($firstLine -match '^(flowchart|graph|sequenceDiagram|erDiagram|journey)\b') "Mermaid source header: $($file.Name) (not render validation)"
}

$scripts = @(Get-ChildItem -LiteralPath (Join-Path $projectRoot 'scripts') -File -Filter '*.ps1') + @(Get-ChildItem -LiteralPath (Join-Path $projectRoot 'tests/phase00') -File -Filter '*.ps1')
foreach ($file in $scripts) {
    $tokens = $null
    $parseErrors = $null
    [Management.Automation.Language.Parser]::ParseFile($file.FullName, [ref]$tokens, [ref]$parseErrors) | Out-Null
    Check (@($parseErrors).Count -eq 0) "PowerShell syntax: $($file.Name)"
}
Check (@(Get-Content -LiteralPath (Join-Path $projectRoot 'AGENTS.md')).Count -lt 200) 'AGENTS.md is under 200 lines'
Check (([IO.File]::ReadAllText((Join-Path $projectRoot '.node-version'))).Trim() -eq '24.24.0') 'Existing project Node target is preserved'
$sdk = [IO.File]::ReadAllText((Join-Path $projectRoot 'global.json')) | ConvertFrom-Json
Check ($sdk.sdk.version -eq '10.0.405' -and $sdk.sdk.rollForward -eq 'latestPatch') 'Existing SDK target/roll-forward is preserved'
Check ((Get-FileHash -LiteralPath (Join-Path $projectRoot 'docs/requirements/master-prompt.md') -Algorithm SHA256).Hash -eq '4F39024A0A9E496F09BB973BE94EF14F271B1FCC251A9F122DBB5141B6088AC3') 'Master Prompt archive matches the original attachment bytes'
$forbiddenScaffolds = @('package.json','docker-compose.yml','apps/web','src/DevAcademy.Api','scripts/bootstrap.ps1','scripts/bootstrap.sh')
Check (@($forbiddenScaffolds | Where-Object { Test-Path -LiteralPath (Join-Path $projectRoot $_) }).Count -eq 0) 'Phase 00 has no production application or infrastructure scaffold'
$auditTemporaryDirectory = Join-Path $projectRoot 'data/environment-validation'
Check ((-not (Test-Path -LiteralPath $auditTemporaryDirectory)) -or @(Get-ChildItem -LiteralPath $auditTemporaryDirectory -Force).Count -eq 0) 'Audit disposable projects are cleaned up'

Write-Output "$script:Passed checks passed; $($script:Failures.Count) failed."
if ($script:Failures.Count -gt 0) { exit 1 }
exit 0

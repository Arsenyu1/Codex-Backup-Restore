[CmdletBinding()]
param([string]$Root = $PSScriptRoot)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$utf8 = [Text.UTF8Encoding]::new($true)
$plain = [Text.UTF8Encoding]::new($false)
$pattern = '(?m)^::PAYLOAD ([A-Za-z0-9+/=]+)\r?$'
$nl = [string][char]10

function Replace-Required([string]$s,[string]$old,[string]$new) {
    if (-not $s.Contains($old)) { throw "Engine patch fragment not found: $old" }
    return $s.Replace($old,$new)
}
function Read-Entry($zip,[string]$name) {
    $entry = $zip.GetEntry($name)
    if (-not $entry) { throw "Missing embedded entry: $name" }
    $reader = [IO.StreamReader]::new($entry.Open(),[Text.Encoding]::UTF8,$true)
    try { return $reader.ReadToEnd() } finally { $reader.Dispose() }
}
function Write-Entry($zip,[string]$name,[string]$value,[Text.Encoding]$encoding) {
    $entry = $zip.GetEntry($name)
    if ($entry) { $entry.Delete() }
    $writer = [IO.StreamWriter]::new($zip.CreateEntry($name).Open(),$encoding)
    try { $writer.Write($value) } finally { $writer.Dispose() }
}
function Edit-Payload([string]$launcher,[scriptblock]$edit) {
    $m = [regex]::Match($launcher,$pattern)
    if (-not $m.Success) { throw 'Embedded ZIP not found.' }
    $bytes = [Convert]::FromBase64String($m.Groups[1].Value)
    $stream = [IO.MemoryStream]::new()
    $stream.Write($bytes,0,$bytes.Length)
    $stream.Position = 0
    $zip = [IO.Compression.ZipArchive]::new($stream,[IO.Compression.ZipArchiveMode]::Update,$true)
    try { & $edit $zip } finally { $zip.Dispose() }
    try { $encoded = [Convert]::ToBase64String($stream.ToArray()) } finally { $stream.Dispose() }
    return $launcher.Substring(0,$m.Groups[1].Index) + $encoded + $launcher.Substring($m.Groups[1].Index+$m.Groups[1].Length)
}

$patch = {
    param($zip)
    $s = (Read-Entry $zip 'Restore.ps1').Replace(([string][char]13 + [char]10),$nl)
    $s = Replace-Required $s "'history.jsonl','session_index.jsonl','.codex-global-state.json','.codex-global-state.json.bak'" "'history.jsonl','session_index.jsonl'"
    $s = Replace-Required $s '$_.ProcessName -ieq ''codex'' -or ($_.ProcessName -ieq ''ChatGPT'' -and $_.Path -match ''OpenAI\.Codex'')' '$_.ProcessName -ieq ''codex'' -or $_.ProcessName -ieq ''ChatGPT'''
    $s = Replace-Required $s 'function Verify-Backup([string]$homePath,$manifest) {' @'
function Assert-Json([string]$raw,[string]$label) {
    if ([string]::IsNullOrWhiteSpace($raw)) { throw "Empty JSON: $label" }
    try { $null = ConvertFrom-Json -InputObject ('{"data":' + $raw + '}') -ErrorAction Stop }
    catch { throw "Invalid JSON: $label" }
}
function Verify-ProfileJson([string]$homePath) {
    $count = 0
    $lines = 0
    foreach ($item in Get-ChildItem -LiteralPath $homePath -Force -File -Recurse) {
        $relative = $item.FullName.Substring($homePath.TrimEnd('\').Length).TrimStart('\')
        if ($relative -match '^(worktrees|attachments|codex-remote-attachments|generated_images|visualizations)\\') { continue }
        if ($item.Extension -ieq '.json' -or $item.Name -ieq '.codex-global-state.json.bak') {
            Assert-Json ([IO.File]::ReadAllText($item.FullName,$utf8)) $relative
            $count++
        } elseif ($item.Extension -ieq '.jsonl') {
            $number = 0
            foreach ($line in [IO.File]::ReadLines($item.FullName,$utf8)) {
                $number++
                if ([string]::IsNullOrWhiteSpace($line)) { continue }
                Assert-Json $line "$relative line $number"
                $lines++
            }
        }
    }
    Write-Host "JSON files checked: $count; JSONL records checked: $lines"
}
function Verify-Backup([string]$homePath,$manifest) {
'@
    $start = $s.IndexOf('    $s = New-Object WindowsSqlite((Join-Path $incoming ''.codex-global-state.sqlite''),$false)')
    if ($start -lt 0) { throw 'Rewrite-Profile start missing.' }
    $end = $s.IndexOf($nl + '}', $start)
    if ($end -lt 0) { throw 'Rewrite-Profile end missing.' }
    $block = @'
    # Restore project registrations only; keep machine-specific settings from the current installation.
    $incomingGlobal = Join-Path $incoming '.codex-global-state.sqlite'
    $destGlobal = Join-Path $Profile '.codex-global-state.sqlite'
    $keys = "('local-projects','project-order','app-server-project-id-by-legacy-project-id-by-host','thread-project-assignments','projectless-thread-ids')"
    $sourceSettings = New-Object WindowsSqlite($incomingGlobal,$true)
    try {
        $rows = $sourceSettings.Query("SELECT scope,key,value FROM settings WHERE scope='global' AND key IN $keys;")
        foreach ($r in $rows) { Assert-Json $r[2] $r[1] }
    } finally { $sourceSettings.Dispose() }
    if (Test-Path -LiteralPath $destGlobal -PathType Leaf) {
        $fresh = Join-Path $incoming 'fresh-global.sqlite'
        [WindowsSqlite]::Snapshot($destGlobal,$fresh)
        foreach ($name in @('.codex-global-state.sqlite','.codex-global-state.sqlite-wal','.codex-global-state.sqlite-shm','.codex-global-state.sqlite-journal')) {
            $p = Join-Path $incoming $name
            if (Test-Path -LiteralPath $p) { Remove-Item -LiteralPath $p -Force }
        }
        Move-Item -LiteralPath $fresh -Destination $incomingGlobal
    }
    $s = New-Object WindowsSqlite($incomingGlobal,$false)
    try {
        $s.Execute('BEGIN;')
        if (Test-Path -LiteralPath $destGlobal -PathType Leaf) {
            $s.Execute("DELETE FROM settings WHERE scope='global' AND key IN $keys;")
        } else {
            $s.Execute("DELETE FROM settings WHERE scope<>'global' OR key NOT IN $keys;")
        }
        foreach ($r in $rows) {
            $v = Remap-Text $r[2]
            Assert-Json $v $r[1]
            $s.Execute('INSERT OR REPLACE INTO settings(scope,key,value) VALUES (' + (Q $r[0]) + ',' + (Q $r[1]) + ',' + (Q $v) + ')')
        }
        $s.Execute('COMMIT;')
        $s.Check()
    } finally { $s.Dispose() }
    foreach ($name in @('.codex-global-state.json','.codex-global-state.json.bak')) {
        $p = Join-Path $incoming $name
        if (Test-Path -LiteralPath $p -PathType Leaf) { Remove-Item -LiteralPath $p -Force }
    }
    Write-Host 'Retained current global JSON; imported project registrations only.'
'@
    $s = $s.Substring(0,$start) + $block + $s.Substring($end)
    $s = Replace-Required $s 'Verify-Backup $profileData $manifest' ('Verify-Backup $profileData $manifest' + $nl + 'Verify-ProfileJson $profileData')
    $s = Replace-Required $s 'Verify-Backup $incoming $manifest' ('Verify-Backup $incoming $manifest' + $nl + 'Verify-ProfileJson $incoming')
    Write-Entry $zip 'Restore.ps1' $s $utf8
}
$path = Join-Path $Root 'desktop\EnginePackage.bat'
$outer = [IO.File]::ReadAllText($path)
$outer = Edit-Payload $outer {
    param($zip)
    $inner = Read-Entry $zip 'Restore.template'
    $inner = Edit-Payload $inner $patch
    Write-Entry $zip 'Restore.template' $inner $plain
    $backup = Read-Entry $zip 'Backup.ps1'
    $backup = $backup.Replace('$_.ProcessName -ieq ''codex'' -or ($_.ProcessName -ieq ''ChatGPT'' -and $_.Path -match ''OpenAI\.Codex'')', '$_.ProcessName -ieq ''codex'' -or $_.ProcessName -ieq ''ChatGPT''')
    Write-Entry $zip 'Backup.ps1' $backup $utf8
}
[IO.File]::WriteAllText($path,$outer,[Text.Encoding]::ASCII)
Write-Host 'Engine updated: selective global state restoration and JSON validation.'

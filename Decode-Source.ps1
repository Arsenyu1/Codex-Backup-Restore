[CmdletBinding()]
param([string]$Root = $PSScriptRoot)
$ErrorActionPreference = 'Stop'

function Expand-GzipBase64([string]$Source, [string]$Destination) {
    $encoded = (Get-Content -LiteralPath $Source -Raw).Trim()
    $bytes = [Convert]::FromBase64String($encoded)
    $input = [IO.MemoryStream]::new($bytes)
    $gzip = [IO.Compression.GzipStream]::new($input, [IO.Compression.CompressionMode]::Decompress)
    $output = [IO.File]::Create($Destination)
    try { $gzip.CopyTo($output) }
    finally { $output.Dispose(); $gzip.Dispose(); $input.Dispose() }
}

$programPath = Join-Path $Root 'desktop\Program.cs'
Expand-GzipBase64 (Join-Path $Root 'desktop\Program.cs.gz.b64') $programPath
$program = Get-Content -LiteralPath $programPath -Raw
if (-not $program.Contains('stack = new FlowLayoutPanel')) { throw 'CreatePageStack source fragment was not found.' }
$program = $program.Replace('stack = new FlowLayoutPanel', 'var pageStack = new FlowLayoutPanel')
$program = $program.Replace('scroll.Controls.Add(stack);', 'stack = pageStack;' + [Environment]::NewLine + '        scroll.Controls.Add(pageStack);')
$program = $program.Replace('stack.Width = Math.Max(690, scroll.ClientSize.Width - 52);', 'pageStack.Width = Math.Max(690, scroll.ClientSize.Width - 52);')
$program = $program.Replace('Enabled ? TextColor : TextMuted', 'Enabled ? TextColor : Color.FromArgb(145, 161, 183)')
Set-Content -LiteralPath $programPath -Value $program -NoNewline -Encoding utf8

$iconEncoded = (Get-Content -LiteralPath (Join-Path $Root 'desktop\Assets\Codex.ico.b64') -Raw).Trim()
[IO.File]::WriteAllBytes((Join-Path $Root 'desktop\Assets\Codex.ico'), [Convert]::FromBase64String($iconEncoded))
Write-Host 'Desktop source files decoded and prepared.' -ForegroundColor Green
& (Join-Path $Root 'Fix-Desktop.ps1') -Root $Root

& (Join-Path $Root 'Update-Engine.ps1') -Root $Root

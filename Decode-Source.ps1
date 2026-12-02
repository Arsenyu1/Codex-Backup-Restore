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

Expand-GzipBase64 (Join-Path $Root 'desktop\Program.cs.gz.b64') (Join-Path $Root 'desktop\Program.cs')
Expand-GzipBase64 (Join-Path $Root 'desktop\EnginePackage.bat.gz.b64') (Join-Path $Root 'desktop\EnginePackage.bat')
$iconEncoded = (Get-Content -LiteralPath (Join-Path $Root 'desktop\Assets\Codex.ico.b64') -Raw).Trim()
[IO.File]::WriteAllBytes((Join-Path $Root 'desktop\Assets\Codex.ico'), [Convert]::FromBase64String($iconEncoded))
Write-Host 'Desktop source files decoded.' -ForegroundColor Green
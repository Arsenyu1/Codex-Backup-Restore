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
$old = @'
        stack = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Location = new Point(26, 10), BackColor = AppBg, Margin = Padding.Empty };
        scroll.Controls.Add(stack);
        void ResizeStack()
        {
            stack.Width = Math.Max(690, scroll.ClientSize.Width - 52);
        }
'@
$new = @'
        var pageStack = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Location = new Point(26, 10), BackColor = AppBg, Margin = Padding.Empty };
        stack = pageStack;
        scroll.Controls.Add(pageStack);
        void ResizeStack()
        {
            pageStack.Width = Math.Max(690, scroll.ClientSize.Width - 52);
        }
'@
if (-not $program.Contains($old)) { throw 'Expected CreatePageStack source fragment was not found.' }
$program = $program.Replace($old, $new)
$program = $program.Replace('Enabled ? TextColor : TextMuted', 'Enabled ? TextColor : Color.FromArgb(145, 161, 183)')
Set-Content -LiteralPath $programPath -Value $program -NoNewline -Encoding utf8

$iconEncoded = (Get-Content -LiteralPath (Join-Path $Root 'desktop\Assets\Codex.ico.b64') -Raw).Trim()
[IO.File]::WriteAllBytes((Join-Path $Root 'desktop\Assets\Codex.ico'), [Convert]::FromBase64String($iconEncoded))
Write-Host 'Desktop source files decoded and prepared.' -ForegroundColor Green
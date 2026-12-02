[CmdletBinding()]
param([string]$Root = $PSScriptRoot)
$ErrorActionPreference = 'Stop'
$path = Join-Path $Root 'desktop\Program.cs'
$s = [IO.File]::ReadAllText($path)
function Replace-Exact([string]$old,[string]$new) {
    if (-not $script:s.Contains($old)) { throw "Required patch fragment not found: $old" }
    $script:s = $script:s.Replace($old,$new)
}
function Remove-Section([string]$start,[string]$end) {
    $a=$script:s.IndexOf($start); if ($a -lt 0) { throw "Missing $start" }
    $b=$script:s.IndexOf($end,$a+1); if ($b -lt 0) { throw "Missing $end" }
    $script:s=$script:s.Remove($a,$b-$a)
}
Replace-Exact 'internal sealed class MainForm : Form' 'internal sealed partial class MainForm : Form'
Replace-Exact 'private const string AppVersion = "1.2.0";' 'private const string AppVersion = "1.2.1";'
Replace-Exact 'private static void Main()' 'private static int Main(string[] args)'
Replace-Exact '        Application.Run(new MainForm());' @'
        if (args.Length == 2 && args[0] == "--self-test")
        {
            try { using var form = new MainForm(true); form.RunUiSelfTest(args[1]); return 0; }
            catch (Exception ex) { File.WriteAllText(args[1], ex.ToString()); return 1; }
        }
        Application.Run(new MainForm());
        return 0;
'@
Replace-Exact 'public MainForm()' 'public MainForm(bool testMode = false)'
Replace-Exact '        MinimumSize = new Size(1050, 720);' @'
        AutoScaleMode = AutoScaleMode.None;
        MinimumSize = new Size(920, 600);
'@
Replace-Exact '        ClientSize = new Size(1240, 820);' @'
        var area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0,0,1280,900);
        ClientSize = new Size(Math.Min(1240, Math.Max(920,area.Width-40)), Math.Min(820,Math.Max(600,area.Height-70)));
'@
Replace-Exact '        Shown += async (_, _) => await RefreshProfileAsync();' '        if (!testMode) Shown += async (_, _) => await RefreshProfileAsync();'
Remove-Section '    private void BuildShell()' '    private Control StatCard('
Replace-Exact '        var icon = MakeLabel(symbol, 14, Color.FromArgb(128, 174, 255), true); icon.Location = new Point(width - 36, 15); card.Controls.Add(icon);' '        var icon = MakeLabel(symbol, 14, Color.FromArgb(128, 174, 255), true); icon.Location = new Point(width - 36, 12); icon.Anchor = AnchorStyles.Top | AnchorStyles.Right; card.Controls.Add(icon);'
Replace-Exact '        var h = MakeLabel(title, 12, TextMain, true); h.Location = new Point(18, 40); card.Controls.Add(h);' '        var h = MakeLabel(title, 11, TextMain, true); h.AutoSize = false; h.Location = new Point(18, 38); h.Size = new Size(width - 36, 46); h.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; card.Controls.Add(h);'
Replace-Exact 'd.Location = new Point(18, 67); d.MaximumSize = new Size(width - 36, 36); d.AutoSize = true;' 'd.Location = new Point(18, 87); d.AutoSize = false; d.Size = new Size(width - 36, 38); d.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;'
Replace-Exact 'Location = new Point(18, 112), TextAlignLeft = true' 'Location = new Point(18, 134), TextAlignLeft = true'
Replace-Exact 'var card = new RoundedPanel { Size = new Size(width, 158)' 'var card = new RoundedPanel { Size = new Size(width, 186)'
Replace-Exact 'var card = new RoundedPanel { Height = 132, Width = width' 'var card = new RoundedPanel { Height = 162, Width = width'
Replace-Exact 'd.MaximumSize = new Size(width - 42, 38); d.AutoSize = true;' 'd.AutoSize = false; d.Size = new Size(width - 42, 62); d.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;'
Replace-Exact 'n.Location = new Point(21, 101); card.Controls.Add(n);' 'n.AutoSize = false; n.Location = new Point(21, 116); n.Size = new Size(width - 42, 38); n.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; card.Controls.Add(n);'
Replace-Exact 'Size = new Size(Math.Max(360, card.Width - 174), 34)' 'Size = new Size(Math.Max(220, card.Width - 174), 34)'
Replace-Exact 'Location = new Point(18, 0), Anchor = AnchorStyles.Bottom | AnchorStyles.Left' 'Location = new Point(18, 434), Anchor = AnchorStyles.Bottom | AnchorStyles.Left'
Replace-Exact 'Size = new Size(stack.Width - 32, 400)' 'Size = new Size(stack.Width - 32, 380)'
Replace-Exact '        if (currentPage == "overview") ShowPage("overview");' '        lastProfile = info; UpdateOverview();'
Replace-Exact '        footerStatus.Text = "Поиск профиля Codex…";' @'
        if (scanning || isBusy) return;
        scanning = true;
        try {
        footerStatus.Text = "Поиск профиля Codex…";
'@
Replace-Exact '        lastProfile = info; UpdateOverview();' @'
        lastProfile = info; UpdateOverview();
        } catch (Exception ex) { footerStatus.Text = "Ошибка поиска профиля"; AddLog(ex.Message,"ERROR"); }
        finally { scanning = false; }
'@
Replace-Exact 'if (!string.IsNullOrWhiteSpace(backupProfile.Text) || backupProfile.IsHandleCreated) backupProfile.Text = info.Path ?? DefaultProfilePath();' 'if (backupProfile.IsHandleCreated && (string.IsNullOrWhiteSpace(backupProfile.Text) || backupProfile.Text == DefaultProfilePath())) backupProfile.Text = info.Path ?? DefaultProfilePath();'
Replace-Exact 'if (restoreProfile.IsHandleCreated) restoreProfile.Text = info.Path ?? DefaultProfilePath();' 'if (restoreProfile.IsHandleCreated && (string.IsNullOrWhiteSpace(restoreProfile.Text) || restoreProfile.Text == DefaultProfilePath())) restoreProfile.Text = info.Path ?? DefaultProfilePath();'
Replace-Exact '        progress.Visible = busy;' '        isBusy = busy; foreach (var nav in navButtons) nav.Enabled = !busy; progress.Visible = busy;'
Replace-Exact '        if (confirmRestore) await process.StandardInput.WriteLineAsync("RESTORE");' '        if (confirmRestore) await process.StandardInput.WriteLineAsync("RESTORE"); process.StandardInput.Close();'
Replace-Exact '        string actualHash = await Task.Run(() => ComputeSha256(archive));' @'
        if (isBusy) return;
        string actualHash;
        SetBusy(true, "Вычисление SHA-256…");
        try { actualHash = await Task.Run(() => ComputeSha256(archive)); }
        catch (Exception ex) { MessageBox.Show(this,ex.Message,"Не удалось прочитать архив",MessageBoxButtons.OK,MessageBoxIcon.Error); return; }
        finally { SetBusy(false,"Готово к работе"); }
'@
Replace-Exact '        var form = new RoundedPanel { Height = 292' '        var form = new RoundedPanel { Height = 292'
Replace-Exact 'var start = PrimaryButton("▣   Создать резервную копию", 224' 'var start = PrimaryButton("▣   Создать резервную копию", 290'
Replace-Exact 'var start = PrimaryButton("↻   Восстановить окружение", 224' 'var start = PrimaryButton("↻   Восстановить окружение", 290'
[IO.File]::WriteAllText($path,$s,[Text.UTF8Encoding]::new($false))

using System.Diagnostics;
using System.Windows.Forms;

namespace CodexBackupRestore;

internal sealed partial class MainForm
{
    private static bool IsCodexProcess(Process p, int session)
    {
        try {
            return p.SessionId == session && !p.HasExited &&
                (p.ProcessName.Equals("codex", StringComparison.OrdinalIgnoreCase) ||
                 p.ProcessName.Equals("ChatGPT", StringComparison.OrdinalIgnoreCase));
        } catch { return false; }
    }

    private static int[] CodexProcessIds()
    {
        using var self = Process.GetCurrentProcess();
        int session = self.SessionId;
        var ids = new List<int>();
        foreach (var p in Process.GetProcesses()) {
            using (p) { if (IsCodexProcess(p, session)) ids.Add(p.Id); }
        }
        return ids.ToArray();
    }

    private async Task CloseCodexAsync()
    {
        if (isBusy || scanning) return;
        if (CodexProcessIds().Length == 0) {
            MessageBox.Show(this, "Codex и ChatGPT уже закрыты.", "Codex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UpdateOverview(); return;
        }
        if (MessageBox.Show(this, "Сохраните работу и завершите активные задания. Закрыть Codex и ChatGPT в текущем сеансе Windows?",
            "Закрытие приложений", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        SetBusy(true, "Закрытие Codex / ChatGPT…");
        try {
            using var self = Process.GetCurrentProcess();
            int session = self.SessionId;
            foreach (int id in CodexProcessIds()) {
                try { using var p = Process.GetProcessById(id); if (IsCodexProcess(p, session)) p.CloseMainWindow(); }
                catch (ArgumentException) { }
                catch (InvalidOperationException) { }
                catch (System.ComponentModel.Win32Exception) { }
            }
            for (int i = 0; i < 20 && CodexProcessIds().Length != 0; i++) await Task.Delay(500);
            if (CodexProcessIds().Length != 0 &&
                MessageBox.Show(this, "Некоторые процессы остались активными. Принудительное завершение может прервать задания или потерять несохранённые данные. Завершить их?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes) {
                foreach (int id in CodexProcessIds()) {
                    try { using var p = Process.GetProcessById(id); if (IsCodexProcess(p, session)) p.Kill(); }
                    catch (ArgumentException) { }
                    catch (InvalidOperationException) { }
                    catch (System.ComponentModel.Win32Exception) { }
                }
                for (int i = 0; i < 20 && CodexProcessIds().Length != 0; i++) await Task.Delay(500);
            }
            int remaining = CodexProcessIds().Length;
            AddLog(remaining == 0 ? "Codex / ChatGPT закрыты." : $"Осталось процессов: {remaining}. Резервное копирование или восстановление пока не запускайте.", remaining == 0 ? "INFO" : "ERROR");
            MessageBox.Show(this, remaining == 0 ? "Codex и ChatGPT закрыты." : $"Осталось процессов: {remaining}. Закройте их вручную.",
                "Закрытие приложений", MessageBoxButtons.OK, remaining == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        } catch (Exception ex) {
            AddLog("Не удалось закрыть приложения: " + ex.Message, "ERROR");
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        } finally {
            SetBusy(false, "Готово к работе"); UpdateOverview();
        }
    }
}

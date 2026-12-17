using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace CodexBackupRestore;

internal sealed partial class MainForm
{
    private const string TelegramUrl = "https://t.me/pearwine";
    private readonly Dictionary<string, Panel> pages = new();
    private ProfileInfo? lastProfile;
    private bool scanning;

    private void BuildShell()
    {
        var shell = new TableLayoutPanel {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = AppBg,
            Padding = Padding.Empty, Margin = Padding.Empty
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            BackColor = AppBg, Margin = Padding.Empty, Padding = Padding.Empty };
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 98));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        var header = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = AppBg };
        pageTitle.AutoSize = false; pageTitle.Location = new Point(24, 12);
        pageTitle.Size = new Size(430, 42); pageTitle.AutoEllipsis = true;
        pageTitle.Font = new Font("Segoe UI", 19f, FontStyle.Bold);
        pageSubtitle.AutoSize = false; pageSubtitle.Location = new Point(25, 58);
        pageSubtitle.Height = 30; pageSubtitle.AutoEllipsis = true;
        headerStatus.Size = new Size(206, 34); headerStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        headerStatus.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        header.Controls.Add(pageTitle); header.Controls.Add(pageSubtitle); header.Controls.Add(headerStatus);
        void SizeHeader()
        {
            headerStatus.Location = new Point(Math.Max(0, header.ClientSize.Width - 230), 16);
            pageTitle.Width = Math.Max(120, headerStatus.Left - pageTitle.Left - 8);
            pageSubtitle.Width = Math.Max(100, header.ClientSize.Width - 50);
        }
        header.Resize += (_, _) => SizeHeader();

        var footer = new Panel { Dock = DockStyle.Fill, BackColor = SidebarBg, Margin = Padding.Empty };
        footerStatus.AutoSize = false; footerStatus.AutoEllipsis = true;
        footerStatus.Location = new Point(18, 8); footerStatus.Height = 24;
        footer.Controls.Add(footerStatus); footer.Controls.Add(progress);
        void SizeFooter()
        {
            progress.Location = new Point(Math.Max(18, footer.ClientSize.Width - progress.Width - 16), 19);
            footerStatus.Width = Math.Max(100, footer.ClientSize.Width - 210);
        }
        footer.Resize += (_, _) => SizeFooter();
        contentHost.Margin = Padding.Empty;
        main.Controls.Add(header, 0, 0);
        main.Controls.Add(contentHost, 0, 1);
        main.Controls.Add(footer, 0, 2);
        shell.Controls.Add(BuildSidebar(), 0, 0);
        shell.Controls.Add(main, 1, 0);
        Controls.Add(shell);
        PerformLayout(); shell.PerformLayout(); main.PerformLayout();
        SizeHeader(); SizeFooter();
        ShowPage("overview");
    }

    private Panel BuildSidebar()
    {
        var sidebar = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = SidebarBg, Padding = new Padding(15, 16, 15, 14) };
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty, BackColor = SidebarBg };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 83));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        var brand = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = SidebarBg };
        var mark = new RoundedPanel { Location = new Point(1, 3), Size = new Size(42, 42), Radius = 10, Fill = Accent, Stroke = Accent };
        var symbol = MakeLabel("◈", 20, Color.White, true);
        symbol.AutoSize = false; symbol.Dock = DockStyle.Fill; symbol.TextAlign = ContentAlignment.MiddleCenter;
        mark.Controls.Add(symbol); brand.Controls.Add(mark);
        var title = MakeLabel("CODEX BACKUP", 11.5f, TextMain, true); title.Location = new Point(51, 2); brand.Controls.Add(title);
        var subtitle = MakeLabel("DESKTOP EDITION", 8, TextMuted, true); subtitle.Location = new Point(52, 26); brand.Controls.Add(subtitle);
        var line = new Panel { BackColor = Border, Location = new Point(0, 65), Width = 220, Height = 1 }; brand.Controls.Add(line);
        grid.Controls.Add(brand, 0, 0);

        var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = false, AutoScroll = true, Margin = Padding.Empty, BackColor = SidebarBg };
        AddNav(nav, "overview", "⌂", "Обзор");
        AddNav(nav, "backup", "▣", "Резервная копия");
        AddNav(nav, "restore", "↻", "Восстановление");
        AddNav(nav, "verify", "✓", "Проверка архива");
        AddNav(nav, "activity", "≡", "Журнал операций");
        grid.Controls.Add(nav, 0, 1);

        var bottom = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = SidebarBg };
        bottom.Controls.Add(new Panel { BackColor = Border, Location = new Point(0, 0), Width = 220, Height = 1 });
        var credit = MakeLabel("Создатель: ArsNet", 11f, TextMain, true);
        credit.Location = new Point(0, 13); bottom.Controls.Add(credit);
        var telegram = new LinkLabel { Text = "Telegram · @pearwine", AutoSize = true, LinkColor = Accent, ActiveLinkColor = Green,
            VisitedLinkColor = Accent, Font = new Font("Segoe UI", 9.5f), Location = new Point(0, 41), BackColor = SidebarBg, Cursor = Cursors.Hand };
        telegram.LinkClicked += (_, _) => {
            try { Process.Start(new ProcessStartInfo(TelegramUrl) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show(this, TelegramUrl + "\n" + ex.Message, "Telegram", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        };
        bottom.Controls.Add(telegram);
        var version = MakeLabel("VERSION " + AppVersion, 8.5f, TextMuted, true); version.Location = new Point(0, 78); bottom.Controls.Add(version);
        var local = MakeLabel("LOCAL-FIRST  ·  WINDOWS", 7.5f, TextMuted); local.Location = new Point(0, 102); bottom.Controls.Add(local);
        grid.Controls.Add(bottom, 0, 2);
        sidebar.Controls.Add(grid);
        return sidebar;
    }

    private void AddNav(FlowLayoutPanel host, string key, string symbol, string title)
    {
        var button = new UiButton {
            Text = symbol + "  " + title, Size = new Size(218, 44), Margin = new Padding(0, 0, 0, 7),
            FillColor = key == currentPage ? Color.FromArgb(27,48,81) : SidebarBg,
            HoverColor = Color.FromArgb(26,39,60), TextColor = key == currentPage ? Color.White : TextMuted,
            BorderColor = key == currentPage ? Color.FromArgb(47,91,157) : SidebarBg,
            TextAlignLeft = true, Radius = 8, Font = new Font("Segoe UI", 10f, FontStyle.Regular),
            Padding = new Padding(10,0,0,0), Tag = key
        };
        button.Click += (_, _) => ShowPage(key);
        navButtons.Add(button); host.Controls.Add(button);
    }

    private Panel CreatePageStack(out FlowLayoutPanel stack)
    {
        var scroll = new Panel { Dock = DockStyle.Fill, BackColor = AppBg, AutoScroll = true, Margin = Padding.Empty };
        var pageStack = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false,
            AutoSize = false, Location = new Point(22, 8), BackColor = AppBg, Margin = Padding.Empty,
            Padding = Padding.Empty, Size = new Size(Math.Max(570, contentHost.ClientSize.Width - 62), 1) };
        stack = pageStack;
        scroll.Controls.Add(pageStack);
        bool resizing = false;
        void ResizeStack()
        {
            if (resizing) return;
            resizing = true;
            try {
                int width = Math.Max(570, scroll.ClientSize.Width - 62);
                pageStack.SuspendLayout();
                pageStack.Width = width;
                int height = 0;
                foreach (Control child in pageStack.Controls) {
                    child.Width = Math.Max(1, width - child.Margin.Horizontal);
                    height += child.Height + child.Margin.Vertical;
                }
                pageStack.Height = Math.Max(1, height + 10);
                pageStack.ResumeLayout(true);
                scroll.AutoScrollMinSize = new Size(width + 44, height + 36);
            } finally { resizing = false; }
        }
        scroll.Resize += (_, _) => ResizeStack();
        pageStack.ControlAdded += (_, _) => ResizeStack();
        pageStack.ControlRemoved += (_, _) => ResizeStack();
        contentHost.Controls.Add(scroll);
        ResizeStack();
        return scroll;
    }

    private void BuildOverviewPage()
    {
        var scroll = CreatePageStack(out var stack);
        var hero = new RoundedPanel { Height = 154, Radius = 14, Fill = Color.FromArgb(17,35,62), Stroke = Color.FromArgb(36,68,111), Margin = new Padding(0,0,0,14), Width = stack.Width };
        var tag = MakeLabel("PORTABLE WORKSPACE  /  LOCAL BACKUP", 8, Color.FromArgb(128,174,255), true);
        tag.Location = new Point(20,14); hero.Controls.Add(tag);
        var title = MakeLabel("Ваша среда Codex. Под контролем.", 17f, TextMain, true);
        title.AutoSize = false; title.Location = new Point(19,40); title.Height = 40; title.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        title.Width = Math.Max(200, hero.Width - 40); hero.Controls.Add(title);
        var desc = MakeLabel("Автоматический поиск профиля, перенос проектов и проверка резервных копий.", 10, Color.FromArgb(180,197,219));
        desc.AutoSize = false; desc.Location = new Point(20,86); desc.Size = new Size(Math.Max(200,hero.Width-185),54);
        desc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; hero.Controls.Add(desc);
        var refresh = PrimaryButton("Обновить", 128, 36, Math.Max(20,hero.Width-150), 98);
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right; refresh.Click += async (_, _) => await RefreshProfileAsync(); hero.Controls.Add(refresh);
        stack.Controls.Add(hero);

        var stats = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, Height = 222, Width = stack.Width, BackColor = AppBg, Margin = new Padding(0,0,0,14) };
        stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
        stats.RowStyles.Add(new RowStyle(SizeType.Percent,50)); stats.RowStyles.Add(new RowStyle(SizeType.Percent,50));
        var info = StatCard("ПРОФИЛЬ CODEX", "Поиск…", "Автоматическое обнаружение", 260, "◈", overviewProfileValue);
        var db = StatCard("БАЗЫ ДАННЫХ", "—", "SQLite в профиле", 260, "▤", overviewDbValue);
        var changed = StatCard("ПОСЛЕДНЕЕ ИЗМЕНЕНИЕ", "—", "Время обновления", 260, "◷", overviewUpdatedValue);
        var running = StatCard("CODEX DESKTOP", "—", "Состояние процесса", 260, "●", overviewCodexValue);
        var cells = new[] {info,db,changed,running};
        for (int i=0;i<cells.Length;i++) { cells[i].Dock = DockStyle.Fill; cells[i].Margin = new Padding(i%2==0?0:6,i<2?0:6,i%2==0?6:0,i<2?6:0); stats.Controls.Add(cells[i],i%2,i/2); }
        stack.Controls.Add(stats);

        var actions = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Width = stack.Width, Height = 186, BackColor = AppBg, Margin = new Padding(0,0,0,14) };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); actions.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        var backup = ActionCard("01  /  BACKUP","Создать резервную копию","Сохранить локальные чаты и проекты.","Создать копию",Accent,Math.Max(260,stack.Width/2-8),()=>ShowPage("backup"));
        var restore = ActionCard("02  /  RESTORE","Восстановить окружение","Перенести архив на новый компьютер.","Восстановить",Green,Math.Max(260,stack.Width/2-8),()=>ShowPage("restore"));
        backup.Dock = DockStyle.Fill; backup.Margin = new Padding(0,0,6,0); restore.Dock = DockStyle.Fill; restore.Margin = new Padding(6,0,0,0);
        actions.Controls.Add(backup,0,0); actions.Controls.Add(restore,1,0); stack.Controls.Add(actions);
        var profile = new RoundedPanel { Height = 122, Radius = 13, Fill = Surface, Stroke = Border, Width = stack.Width, Margin = new Padding(0,0,0,8) };
        var profileTitle = MakeLabel("РАСПОЛОЖЕНИЕ ПРОФИЛЯ",8,TextMuted,true); profileTitle.Location = new Point(20,14); profile.Controls.Add(profileTitle);
        overviewProfilePath.AutoSize = false; overviewProfilePath.MaximumSize = Size.Empty;
        overviewProfilePath.Location = new Point(20,38); overviewProfilePath.Size = new Size(Math.Max(100,profile.Width-40),32);
        overviewProfilePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; overviewProfilePath.AutoEllipsis = true; profile.Controls.Add(overviewProfilePath);
        var openFolder = PrimaryButton("Открыть папку",145,34,20,77);
        openFolder.Click += (_, _) => { if (!string.IsNullOrWhiteSpace(detectedProfile) && Directory.Exists(detectedProfile)) Process.Start(new ProcessStartInfo("explorer.exe") { Arguments = "\"" + detectedProfile + "\"", UseShellExecute = true }); };
        profile.Controls.Add(openFolder);
        var closeCodex = PrimaryButton("Закрыть Codex / ChatGPT", 220, 34, 178, 77);
        closeCodex.Click += async (_, _) => await CloseCodexAsync();
        profile.Controls.Add(closeCodex); stack.Controls.Add(profile);
        UpdateOverview();
    }

    private void UpdateOverview()
    {
        var info = lastProfile;
        overviewProfileValue.Text = info == null ? "Поиск…" : info.Found ? "Профиль найден" : "Не найден";
        overviewProfileValue.ForeColor = info?.Found == true ? Green : Amber;
        overviewProfilePath.Text = info?.Path ?? info?.Message ?? "Выполняется обнаружение локального профиля.";
        overviewDbValue.Text = info?.Found == true ? info.DatabaseCount.ToString() : "—";
        overviewUpdatedValue.Text = info?.LastWrite?.ToString("dd.MM.yyyy HH:mm") ?? "—";
        bool running = CodexProcessIds().Length != 0;
        overviewCodexValue.Text = running ? "Запущен" : "Закрыт";
        overviewCodexValue.ForeColor = running ? Amber : Green;
    }

    private void ShowPage(string page)
    {
        if (isBusy && page != currentPage) return;
        currentPage = page;
        foreach (var b in navButtons) {
            bool selected = Equals(b.Tag,page);
            b.FillColor = selected ? Color.FromArgb(27,48,81) : SidebarBg;
            b.BorderColor = selected ? Color.FromArgb(47,91,157) : SidebarBg;
            b.TextColor = selected ? Color.White : TextMuted; b.Invalidate();
        }
        (pageTitle.Text,pageSubtitle.Text) = page switch {
            "backup" => ("Резервная копия","Создание переносимого архива Codex и рабочих каталогов"),
            "restore" => ("Восстановление","Перенос чатов, проектов и связей на этот компьютер"),
            "verify" => ("Проверка архива","SHA-256, структура ZIP, SQLite, JSON и JSONL"),
            "activity" => ("Журнал операций","Локальная история действий программы"),
            _ => ("Обзор","Состояние локального рабочего пространства Codex")
        };
        contentHost.SuspendLayout();
        try {
            contentHost.Controls.Clear();
            if (pages.TryGetValue(page,out var existing)) { contentHost.Controls.Add(existing); }
            else {
                switch (page) {
                    case "backup": BuildBackupPage(); break;
                    case "restore": BuildRestorePage(); break;
                    case "verify": BuildVerifyPage(); break;
                    case "activity": BuildActivityPage(); break;
                    default: BuildOverviewPage(); break;
                }
                pages[page] = (Panel)contentHost.Controls[0];
            }
            if (page == "overview") UpdateOverview();
            if (page == "activity") activityBox.Lines = activity.ToArray();
        } finally { contentHost.ResumeLayout(true); }
    }

    internal void RunUiSelfTest(string report)
    {
        Show();
        Application.DoEvents();
        foreach (var size in new[] {new Size(1240,820),new Size(1050,720),new Size(960,650)}) {
            ClientSize = size;
            foreach (var key in new[] {"overview","backup","restore","verify","activity","overview"}) {
                ShowPage(key); PerformLayout(); Application.DoEvents();
                if (contentHost.Width < 400 || contentHost.Height < 300 || contentHost.Controls.Count != 1)
                    throw new InvalidOperationException("Content layout failed: "+key+" "+size);
                var scroll = (Panel)contentHost.Controls[0];
                var stack = (FlowLayoutPanel)scroll.Controls[0];
                if (stack.Width < 500 || stack.Height < 100 || stack.Controls.Count == 0)
                    throw new InvalidOperationException("Empty page: "+key);
                foreach(Control item in stack.Controls) {
                    if (!item.Visible || item.Width < 500 || item.Height < 70 || item.Bottom > stack.Height)
                        throw new InvalidOperationException("Invalid card bounds: "+key+" "+item.Bounds);
                }
                foreach (var nav in navButtons) {
                    int width = TextRenderer.MeasureText(nav.Text,nav.Font).Width + nav.Padding.Left;
                    if (width > nav.Width) throw new InvalidOperationException("Clipped navigation: "+nav.Text);
                }
                if (key == "overview" && !FindAllButtons(stack).Any(b => b.Enabled && b.Visible && b.Text.Contains("Закрыть Codex")))
                    throw new InvalidOperationException("Close Codex action unavailable.");
                if (key == "backup" || key == "restore" || key == "verify") {
                    if (!FindAllButtons(stack).Any(b => b.Enabled && b.Visible && (b.Text.Contains("Создать резервную копию") || b.Text.Contains("Восстановить окружение") || b.Text.Contains("Проверить архив"))))
                        throw new InvalidOperationException("Action unavailable: "+key);
                }
            }
        }
        SetBusy(true,"test"); SetBusy(false,"test");
        if (isBusy) throw new InvalidOperationException("Busy state not cleared.");
        lastProfile = new ProfileInfo(@"C:\Synthetic\.codex", 2, DateTime.Now, "Synthetic test");
        ShowPage("overview"); UpdateOverview();
        if (overviewProfileValue.Text != "Профиль найден" || overviewDbValue.Text != "2")
            throw new InvalidOperationException("Overview refresh failed.");
        string work = CreateWorkDirectory("SelfTest");
        try { ExtractEngine(work); } finally { TryDeleteDirectory(work); }
        File.WriteAllText(report,"PASS: 5 pages, 3 window sizes, navigation, action buttons, busy state, overview update, embedded engine extraction.");
        Hide();
    }
}

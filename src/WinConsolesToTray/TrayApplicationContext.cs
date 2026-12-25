// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WinConsolesToTray
{
    /// <summary>
    /// The heart of the app: one tray icon per console app plus a manager icon,
    /// a timer that updates states/icons, and the menus.
    /// </summary>
    internal sealed class TrayApplicationContext : ApplicationContext
    {
        private const int MaxTooltip = 63;

        private readonly AppSettings _settings;
        private readonly List<AppEntry> _entries = new List<AppEntry>();
        private readonly NotifyIcon _managerIcon;
        private readonly ContextMenuStrip _managerMenu;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Control _invoker;
        private readonly Icon _appIcon;
        private MainForm _mainForm;
        private bool _blink;
        private bool _exiting;
        private bool _autorunCached;
        private DateTime _autorunCheckedUtc = DateTime.MinValue;

        /// <param name="addPath">A file or folder from the Explorer menu to add right away (or null).</param>
        public TrayApplicationContext(bool launchedAtStartup, string addPath)
        {
            // leftovers of a previous run (only one copy runs, so nobody else uses the folder)
            AppTempFolder.Cleanup();

            if (SynchronizationContext.Current == null)
            {
                SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            }

            _invoker = new Control();
            IntPtr forceHandle = _invoker.Handle; // creates the window used for cross-thread calls
            ConsoleAccess.Initialize();

            _settings = SettingsStore.Load();
            _appIcon = LoadAppIcon();

            _managerMenu = new ContextMenuStrip();
            _managerMenu.Opening += ManagerMenu_Opening;
            _managerIcon = new NotifyIcon
            {
                Icon = _appIcon,
                Text = Program.AppName,
                ContextMenuStrip = _managerMenu
            };
            _managerIcon.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ToggleManager();
                }
            };

            foreach (AppConfig cfg in _settings.Apps)
            {
                AddEntry(cfg);
            }

            UpdateManagerIconVisibility();

            _timer = new System.Windows.Forms.Timer { Interval = 500 };
            _timer.Tick += Timer_Tick;
            _timer.Start();

            SingleInstance.Listen(() => _invoker.BeginInvoke(new Action(OnSecondCopyStarted)));
            WebViewHost.Sampled += (s, e) =>
            {
                foreach (AppEntry entry in _entries)
                {
                    if (entry.Form != null && !entry.Form.IsDisposed)
                    {
                        entry.Form.UpdateWebStats();
                    }
                }
            };
            SystemEvents.SessionEnding += SystemEvents_SessionEnding;

            foreach (AppEntry e in _entries)
            {
                if (e.Runner.Config.Autostart || (_settings.RestoreRunningApps && e.Runner.Config.WasRunning))
                {
                    e.Runner.Start();
                }
            }

            if (addPath != null)
            {
                _invoker.BeginInvoke(new Action(() => AddFromExplorer(addPath)));
            }
            else if (_settings.OpenWindowOnStart || (!launchedAtStartup && _entries.Count == 0))
            {
                _invoker.BeginInvoke(new Action(ShowManager));
            }
        }

        public AppSettings Settings
        {
            get { return _settings; }
        }

        public Icon AppIcon
        {
            get { return _appIcon; }
        }

        public IEnumerable<ConsoleRunner> Runners
        {
            get
            {
                foreach (AppEntry e in _entries)
                {
                    yield return e.Runner;
                }
            }
        }

        // =====================================================================
        // Entries
        // =====================================================================

        private sealed class AppEntry
        {
            public ConsoleRunner Runner;
            public NotifyIcon Icon;
            public ContextMenuStrip Menu;
            public ConsoleForm Form;
            public Icon CurrentIcon;
            public IntPtr CurrentHIcon;
            public string RenderKey;
            public string Tooltip;
            public RunnerState LastState;
            public readonly TrayToggle Toggle = new TrayToggle();
        }

        private readonly TrayToggle _managerToggle = new TrayToggle();

        private AppEntry AddEntry(AppConfig cfg)
        {
            var entry = new AppEntry();
            entry.Runner = new ConsoleRunner(cfg, _settings);
            entry.LastState = entry.Runner.State;
            entry.Menu = new ContextMenuStrip();
            entry.Menu.Opening += (s, e) =>
            {
                BuildAppMenu(entry);
                e.Cancel = false;
            };
            entry.Icon = new NotifyIcon { ContextMenuStrip = entry.Menu, Text = Truncate(entry.Runner.DisplayName) };
            entry.Icon.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ToggleConsole(entry);
                }
            };
            entry.Icon.BalloonTipClicked += (s, e) => ShowConsole(entry);
            entry.Runner.StateChanged += (s, e) => UpdateIcon(entry);
            _entries.Add(entry);
            UpdateIcon(entry);
            return entry;
        }

        private AppEntry Find(ConsoleRunner runner)
        {
            return _entries.Find(e => e.Runner == runner);
        }

        public ConsoleRunner AddApp(AppConfig cfg, bool start)
        {
            return AddApp(cfg, start, -1);
        }

        /// <param name="index">Position in the list (-1 = at the end).</param>
        private ConsoleRunner AddApp(AppConfig cfg, bool start, int index)
        {
            AppEntry entry = AddEntry(cfg);
            if (index >= 0 && index < _entries.Count - 1)
            {
                _entries.Remove(entry);
                _entries.Insert(index, entry);
                _settings.Apps.Insert(index, cfg);
                ReorderIcons();
            }
            else
            {
                _settings.Apps.Add(cfg);
            }

            SaveSettings();
            UpdateManagerIconVisibility();
            if (start)
            {
                entry.Runner.Start();
            }

            return entry.Runner;
        }

        public void UpdateApp(ConsoleRunner runner, AppConfig cfg, IWin32Window owner)
        {
            AppEntry entry = Find(runner);
            if (entry == null)
            {
                return;
            }

            AppConfig old = runner.Config;
            bool startChanged = old.Command != cfg.Command || old.Arguments != cfg.Arguments || old.WorkingDirectory != cfg.WorkingDirectory
                || old.Shell != cfg.Shell || old.Mode != cfg.Mode || old.Encoding != cfg.Encoding || old.ExtraDirectives != cfg.ExtraDirectives || old.Script != cfg.Script || old.FixedFolder != cfg.FixedFolder;
            int index = _settings.Apps.IndexOf(old);
            if (index >= 0)
            {
                _settings.Apps[index] = cfg;
            }

            runner.UpdateConfig(cfg);
            entry.RenderKey = null;
            UpdateIcon(entry);
            UpdateManagerIconVisibility();
            SaveSettings();
            if (entry.Form != null && !entry.Form.IsDisposed)
            {
                entry.Form.ReloadFromRunner();
            }

            if (startChanged && runner.IsRunning)
            {
                DialogResult r = MessageBox.Show(owner, "Restart \"" + runner.DisplayName + "\" now to apply the new settings?",
                    Program.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r == DialogResult.Yes)
                {
                    runner.Restart();
                }
            }
        }

        public void RemoveApp(ConsoleRunner runner, IWin32Window owner)
        {
            AppEntry entry = Find(runner);
            if (entry == null)
            {
                return;
            }

            string q = runner.IsRunning
                ? "\"" + runner.DisplayName + "\" is running. Stop it and remove it from the list?"
                : "Remove \"" + runner.DisplayName + "\" from the list? (The script file is not deleted.)";
            if (MessageBox.Show(owner, q, Program.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            DisposeEntry(entry);
            _entries.Remove(entry);
            _settings.Apps.Remove(runner.Config);
            SaveSettings();
            UpdateManagerIconVisibility();
        }

        public void MoveApp(ConsoleRunner runner, int delta)
        {
            AppEntry entry = Find(runner);
            if (entry != null)
            {
                MoveAppTo(runner, _entries.IndexOf(entry) + delta);
            }
        }

        /// <summary>Moves an app to a position in the list (clamped to the first/last place).</summary>
        public void MoveAppTo(ConsoleRunner runner, int index)
        {
            AppEntry entry = Find(runner);
            if (entry == null)
            {
                return;
            }

            int i = _entries.IndexOf(entry);
            int j = Math.Max(0, Math.Min(_entries.Count - 1, index));
            if (i == j)
            {
                return;
            }

            _entries.RemoveAt(i);
            _entries.Insert(j, entry);
            _settings.Apps.Remove(runner.Config);
            _settings.Apps.Insert(j, runner.Config);
            SaveSettings();

            // Fast clicks on Move up/down: re-add the tray icons once, after the clicks stop.
            _reorderFrom = Math.Min(_reorderFrom, Math.Min(i, j));
            if (_reorderTimer == null)
            {
                _reorderTimer = new System.Windows.Forms.Timer { Interval = 700 };
                _reorderTimer.Tick += (s, e) =>
                {
                    _reorderTimer.Stop();
                    int from = _reorderFrom;
                    _reorderFrom = int.MaxValue;
                    ReorderIcons(from);
                };
            }

            _reorderTimer.Stop();
            _reorderTimer.Start();
        }

        private System.Windows.Forms.Timer _reorderTimer;
        private int _reorderFrom = int.MaxValue;

        private void ReorderIcons()
        {
            ReorderIcons(0);
        }

        /// <summary>
        /// Tray icons appear in the order they were shown, so hide and show again the icons
        /// from the first moved position to the end. Icons before it are not touched.
        /// </summary>
        private void ReorderIcons(int from)
        {
            from = Math.Max(0, from);
            for (int k = from; k < _entries.Count; k++)
            {
                _entries[k].Icon.Visible = false;
            }

            for (int k = from; k < _entries.Count; k++)
            {
                _entries[k].Icon.Visible = ShouldShowIcon(_entries[k].Runner);
            }
        }

        public void SetShell(ConsoleRunner runner, ShellKind shell)
        {
            AppConfig cfg = runner.Config.Clone();
            cfg.Shell = shell;
            int index = _settings.Apps.IndexOf(runner.Config);
            if (index >= 0)
            {
                _settings.Apps[index] = cfg;
            }

            runner.UpdateConfig(cfg);
            SaveSettings();
            if (runner.IsRunning)
            {
                runner.Restart();
            }
        }

        public void SaveSettings()
        {
            SettingsStore.Save(_settings);
        }

        private void DisposeEntry(AppEntry entry)
        {
            if (entry.Form != null && !entry.Form.IsDisposed)
            {
                entry.Form.Detach();
                entry.Form.Dispose();
            }

            entry.Runner.Dispose();
            entry.Icon.Visible = false;
            entry.Icon.Dispose();
            entry.Menu.Dispose();
            ReleaseIcon(entry);
        }

        private static void ReleaseIcon(AppEntry entry)
        {
            if (entry.CurrentIcon != null)
            {
                entry.CurrentIcon.Dispose();
                NativeMethods.DestroyIcon(entry.CurrentHIcon);
                entry.CurrentIcon = null;
                entry.CurrentHIcon = IntPtr.Zero;
            }
        }

        // =====================================================================
        // Windows
        // =====================================================================

        /// <summary>Another copy was started: it may have passed files from the Explorer menu.</summary>
        private void OnSecondCopyStarted()
        {
            List<string> paths = AddRequests.TakeAll();
            if (paths.Count == 0)
            {
                ShowManager();
                return;
            }

            foreach (string p in paths)
            {
                AddFromExplorer(p);
            }
        }

        /// <summary>"Add to WinConsolesToTray" from Explorer: opens the Add dialog for the file or folder.</summary>
        public void AddFromExplorer(string path)
        {
            if (_exiting)
            {
                return;
            }

            ShowManager();
            if (!File.Exists(path) && !Directory.Exists(path))
            {
                MessageBox.Show(_mainForm, "Not found:\n" + path, Program.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _mainForm.ShowAppsPage();
            NewApp(_mainForm, path);
            _mainForm.RefreshList();
        }

        public void ShowManager()
        {
            if (_exiting)
            {
                return;
            }

            if (_mainForm == null || _mainForm.IsDisposed)
            {
                _mainForm = new MainForm(this);
                new TaskbarDoubleClick(_mainForm);
            }

            _mainForm.Show();
            if (_mainForm.WindowState == FormWindowState.Minimized)
            {
                // restores to maximized if the window was maximized before
                NativeMethods.ShowWindow(_mainForm.Handle, NativeMethods.SW_RESTORE);
            }

            _mainForm.Activate();
        }

        public void ShowConsole(ConsoleRunner runner)
        {
            AppEntry entry = Find(runner);
            if (entry != null)
            {
                ShowConsole(entry);
            }
        }

        private Rectangle _arrangeFrame;
        private Rectangle _arrangedMain;

        /// <summary>
        /// Shows the windows of all started apps and the main window at the same time, without overlapping.
        /// Windows of stopped apps take part only if they are already open.
        /// </summary>
        public void ArrangeWindows(ArrangeArea where)
        {
            ShowManager();
            if (_mainForm == null || _mainForm.IsDisposed)
            {
                return;
            }

            // Arranging makes the main window smaller. If it was not moved since then, its "place" is still
            // the place it had before, so a second click does not shrink everything again.
            if (_arrangeFrame.IsEmpty || _mainForm.WindowState != FormWindowState.Normal || _mainForm.Bounds != _arrangedMain)
            {
                _arrangeFrame = WindowTiler.VisibleBounds(_mainForm);
            }

            Screen current = Screen.FromControl(_mainForm);
            var areas = new List<Rectangle>();
            if (where == ArrangeArea.MainWindow)
            {
                areas.Add(_arrangeFrame);
            }
            else
            {
                areas.Add(current.WorkingArea);
                if (where == ArrangeArea.AllDisplays)
                {
                    areas.AddRange(Screen.AllScreens
                        .Where(s => s.DeviceName != current.DeviceName)
                        .Select(s => s.WorkingArea)
                        .OrderByDescending(a => (long)a.Width * a.Height));
                }
            }

            var forms = new List<Form> { _mainForm };
            foreach (AppEntry entry in _entries.ToList())
            {
                bool started = entry.Runner.IsRunning || entry.Runner.State == RunnerState.RestartPending;
                bool open = entry.Form != null && !entry.Form.IsDisposed && entry.Form.Visible;
                if (started || open)
                {
                    ShowConsole(entry);
                    forms.Add(entry.Form);
                }
            }

            var min = new Size(300, 180);

            // On displays, a console window with opened web pages gets more space: console + 1 page = 2 shares.
            // In the main window's place all windows are equal, because the space is small.
            List<int> weights = forms
                .Select(f => where != ArrangeArea.MainWindow && f is ConsoleForm ? ((ConsoleForm)f).OpenWindowCount : 1)
                .ToList();
            int[] displays = WindowTiler.Distribute(areas, weights);
            for (int a = 0; a < areas.Count; a++)
            {
                List<int> here = Enumerable.Range(0, forms.Count).Where(i => displays[i] == a).ToList();
                List<Rectangle> cells = where == ArrangeArea.MainWindow
                    ? WindowTiler.Grid(areas[a], here.Count, min)
                    : WindowTiler.Weighted(areas[a], here.Select(i => weights[i]).ToList(), min);
                for (int k = 0; k < here.Count; k++)
                {
                    WindowTiler.Place(forms[here[k]], cells[k], min);
                }
            }

            _arrangedMain = _mainForm.Bounds;
            _mainForm.Activate();
        }

        private void ShowConsole(AppEntry entry)
        {
            if (entry.Form == null || entry.Form.IsDisposed)
            {
                entry.Form = new ConsoleForm(entry.Runner, this);
                new TaskbarDoubleClick(entry.Form);
            }

            entry.Form.Show();
            if (entry.Form.WindowState == FormWindowState.Minimized)
            {
                // restores to maximized if the window was maximized before
                NativeMethods.ShowWindow(entry.Form.Handle, NativeMethods.SW_RESTORE);
            }

            entry.Form.Activate();
        }

        /// <summary>Click on an app's tray icon: open its console window, or hide it to the tray when it is in front.</summary>
        private void ToggleConsole(AppEntry entry)
        {
            if (entry.Toggle.IsBounce())
            {
                return;
            }

            if (entry.Toggle.IsInFront(entry.Form))
            {
                entry.Form.Hide();
            }
            else
            {
                ShowConsole(entry);
                entry.Toggle.Watch(entry.Form);
            }
        }

        /// <summary>Click on the WinConsolesToTray tray icon: open the manager window, or hide it to the tray when it is in front.</summary>
        private void ToggleManager()
        {
            if (_managerToggle.IsBounce())
            {
                return;
            }

            if (_managerToggle.IsInFront(_mainForm))
            {
                _mainForm.Hide();
            }
            else
            {
                ShowManager();
                _managerToggle.Watch(_mainForm);
            }
        }

        public void EditApp(ConsoleRunner runner, IWin32Window owner)
        {
            using (var f = new AppEditForm(runner.Config.Clone(), false))
            {
                if (f.ShowDialog(owner) == DialogResult.OK)
                {
                    UpdateApp(runner, f.Result, owner);
                }
            }
        }

        public void NewApp(IWin32Window owner, string commandOrNull)
        {
            var cfg = new AppConfig();
            if (!string.IsNullOrEmpty(commandOrNull) && Directory.Exists(commandOrNull))
            {
                // a folder: fixed-folder console (e.g. platform-tools for adb)
                cfg.FixedFolder = true;
                cfg.WorkingDirectory = commandOrNull;
                cfg.Name = Path.GetFileName(commandOrNull.TrimEnd('\\'));
            }
            else if (!string.IsNullOrEmpty(commandOrNull))
            {
                // "C:\dir\web.bat" -> Working directory "C:\dir", Command "web.bat"
                string wd, command;
                CommandBuilder.SplitFileIntoFolderAndCommand(commandOrNull, null, out wd, out command);
                cfg.WorkingDirectory = wd;
                cfg.Command = command;
                cfg.Name = Path.GetFileNameWithoutExtension(commandOrNull);
            }

            using (var f = new AppEditForm(cfg, true))
            {
                if (f.ShowDialog(owner) == DialogResult.OK)
                {
                    ConsoleRunner r = AddApp(f.Result, f.StartNow);
                    if (f.StartNow)
                    {
                        ShowConsole(r);
                    }
                }
            }
        }

        /// <summary>
        /// Opens the settings dialog with a copy of the app (new id, name + " (copy)").
        /// OK adds the copy right below the original.
        /// </summary>
        public ConsoleRunner CloneApp(ConsoleRunner source, IWin32Window owner)
        {
            AppEntry sourceEntry = Find(source);
            if (sourceEntry == null)
            {
                return null;
            }

            AppConfig cfg = source.Config.Clone();
            cfg.Id = Guid.NewGuid().ToString("N");
            cfg.Name = (string.IsNullOrWhiteSpace(cfg.Name) ? source.DisplayName : cfg.Name) + " (copy)";
            cfg.WasRunning = false;

            using (var f = new AppEditForm(cfg, true))
            {
                f.Text = "Clone \u2014 " + source.DisplayName;
                if (f.ShowDialog(owner) != DialogResult.OK)
                {
                    return null;
                }

                ConsoleRunner r = AddApp(f.Result, f.StartNow, _entries.IndexOf(sourceEntry) + 1);
                if (f.StartNow)
                {
                    ShowConsole(r);
                }

                return r;
            }
        }

        // =====================================================================
        // Timer / icons
        // =====================================================================

        /// <summary>Tray icon size at the taskbar's current DPI; checked every tick so scaling changes are followed.</summary>
        private int _trayIconSize;

        private int _tickCount;

        /// <summary>CPU/RAM of web pages, for the manager table (zero if the app has no open page).</summary>
        public ProcessUsage WebUsage(ConsoleRunner runner)
        {
            AppEntry entry = Find(runner);
            return entry != null && entry.Form != null && !entry.Form.IsDisposed ? entry.Form.WebUsage() : new ProcessUsage();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _blink = !_blink;
            if (++_tickCount % 4 == 0)
            {
                // every 2 s; does nothing until a web tab was opened
                WebViewHost.SampleAsync();
            }

            _trayIconSize = TrayIconRenderer.CurrentTrayIconSize();
            DateTime now = DateTime.UtcNow;
            foreach (AppEntry entry in _entries.ToArray())
            {
                entry.Runner.Tick(now);
                UpdateIcon(entry);
                Notify(entry);
            }

            if (_mainForm != null && !_mainForm.IsDisposed && _mainForm.Visible)
            {
                _mainForm.RefreshList();
            }
        }

        private void UpdateIcon(AppEntry entry)
        {
            ConsoleRunner r = entry.Runner;
            if (!ShouldShowIcon(r))
            {
                if (entry.Icon.Visible)
                {
                    entry.Icon.Visible = false;
                    UpdateManagerIconVisibility();
                }

                return;
            }

            int size = _trayIconSize > 0 ? _trayIconSize : TrayIconRenderer.CurrentTrayIconSize();
            RunnerState state = r.State;
            bool alive = r.IsRunning;
            int cpuKey = alive ? (int)Math.Round(r.CpuPercent * 2) : 0;
            bool frame = state == RunnerState.WaitingInput && (r.WaitingFor.TotalSeconds > 15 || _blink);
            string label = r.EffectiveLabel;
            string key = size + "|" + label + "|" + state + "|" + cpuKey + "|" + frame;
            if (key != entry.RenderKey)
            {
                using (Bitmap bmp = TrayIconRenderer.Render(size, label, state, r.CpuPercent, frame))
                {
                    IntPtr h = bmp.GetHicon();
                    Icon icon = Icon.FromHandle(h);
                    entry.Icon.Icon = icon;
                    ReleaseIcon(entry);
                    entry.CurrentIcon = icon;
                    entry.CurrentHIcon = h;
                }

                entry.RenderKey = key;
            }

            string tip = r.DisplayName + "\n" + r.StateText + (alive && !(state == RunnerState.Paused) ? " · CPU " + r.CpuPercent.ToString("0.0") + "%" : "");
            tip = Truncate(tip);
            if (tip != entry.Tooltip)
            {
                entry.Icon.Text = tip;
                entry.Tooltip = tip;
            }

            if (!entry.Icon.Visible)
            {
                entry.Icon.Visible = true;
                UpdateManagerIconVisibility();
            }
        }

        private void Notify(AppEntry entry)
        {
            RunnerState now = entry.Runner.State;
            RunnerState before = entry.LastState;
            entry.LastState = now;
            if (now == before || !entry.Runner.Config.ShowTrayIcon)
            {
                return;
            }

            bool consoleVisible = entry.Form != null && !entry.Form.IsDisposed && entry.Form.Visible;
            if (now == RunnerState.WaitingInput && _settings.NotifyOnInput && !consoleVisible && !string.IsNullOrWhiteSpace(entry.Runner.Config.Command))
            {
                string prompt = entry.Runner.PendingLine.Trim();
                entry.Icon.ShowBalloonTip(4000, entry.Runner.DisplayName + " is waiting for input",
                    prompt.Length > 0 ? prompt : "Click to open the console.", ToolTipIcon.Info);
            }
            else if ((now == RunnerState.Failed || now == RunnerState.RestartPending) && _settings.NotifyOnCrash)
            {
                entry.Icon.ShowBalloonTip(5000, entry.Runner.DisplayName + " stopped with an error",
                    entry.Runner.StateText, ToolTipIcon.Error);
            }
        }

        /// <summary>
        /// Apps that were never started have no icon. Apps stopped by the user have one only if
        /// "Show tray icons of stopped apps" is on. Completed and failed apps keep their icon.
        /// </summary>
        private bool ShouldShowIcon(ConsoleRunner r)
        {
            if (!r.Config.ShowTrayIcon)
            {
                return false;
            }

            RunnerState state = r.State;
            if (state == RunnerState.NotStarted)
            {
                return false;
            }

            return state != RunnerState.Stopped || _settings.ShowStoppedIcons;
        }

        public void SetShowStoppedIcons(bool show)
        {
            _settings.ShowStoppedIcons = show;
            SaveSettings();
            foreach (AppEntry e in _entries)
            {
                UpdateIcon(e);
            }

            UpdateManagerIconVisibility();
        }

        private void UpdateManagerIconVisibility()
        {
            if (_managerIcon == null || _exiting)
            {
                return;
            }

            bool anyAppIcon = _entries.Exists(e => e.Icon.Visible);
            bool show = _settings.ShowManagerIcon || !anyAppIcon;
            if (_managerIcon.Visible != show)
            {
                _managerIcon.Visible = show;
            }
        }

        public void SetManagerIconVisible(bool visible)
        {
            _settings.ShowManagerIcon = visible;
            SaveSettings();
            UpdateManagerIconVisibility();
        }

        private static string Truncate(string s)
        {
            return s.Length <= MaxTooltip ? s : s.Substring(0, MaxTooltip - 1) + "…";
        }

        private static Icon LoadAppIcon()
        {
            try
            {
                Icon icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (icon != null)
                {
                    return new Icon(icon, SystemInformation.SmallIconSize);
                }
            }
            catch (Exception)
            {
                // fall through
            }

            return SystemIcons.Application;
        }

        // =====================================================================
        // Menus
        // =====================================================================

        private static ToolStripMenuItem Item(string text, Action action, bool enabled = true, bool isChecked = false)
        {
            var item = new ToolStripMenuItem(text) { Enabled = enabled, Checked = isChecked };
            if (action != null)
            {
                item.Click += (s, e) => action();
            }

            return item;
        }

        private void BuildAppMenu(AppEntry entry)
        {
            ConsoleRunner r = entry.Runner;
            ContextMenuStrip m = entry.Menu;
            m.Items.Clear();
            bool running = r.IsRunning;
            bool paused = r.State == RunnerState.Paused;

            var header = Item(r.DisplayName + "  —  " + r.StateText + (running ? ", CPU " + r.CpuPercent.ToString("0.0") + "%" : ""), null, false);
            m.Items.Add(header);
            m.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem show = Item("Show console", () => ShowConsole(entry));
            show.Font = new Font(show.Font, FontStyle.Bold);
            m.Items.Add(show);
            if (running && !r.IsCaptured)
            {
                m.Items.Add(Item(r.IsWindowShown ? "Hide real console window" : "Show real console window", () => r.ShowRealWindow(!r.IsWindowShown)));
            }

            m.Items.Add(new ToolStripSeparator());
            if (running)
            {
                m.Items.Add(Item(paused ? "Resume" : "Pause", r.TogglePause));
                m.Items.Add(Item("Stop", r.Stop));
                m.Items.Add(Item("Restart", r.Restart));
                m.Items.Add(Item("Send Ctrl+C", () => r.SendCtrlC(), !paused));
                if (r.State == RunnerState.WaitingInput)
                {
                    m.Items.Add(Item("Send Enter", () => r.SendLine("")));
                }
            }
            else
            {
                m.Items.Add(Item("Start", r.Start));
                if (r.State == RunnerState.RestartPending)
                {
                    m.Items.Add(Item("Cancel restart", r.Stop));
                }
            }

            // custom buttons / text boxes from directives
            ScriptDirectives d = r.Directives;
            if (d.Buttons.Count > 0 || d.TextBoxes.Count > 0)
            {
                m.Items.Add(new ToolStripSeparator());
                foreach (ButtonSpec b in d.Buttons)
                {
                    ButtonSpec button = b;
                    m.Items.Add(Item(button.Caption, () => ButtonActions.Execute(button, r, null)));
                }

                foreach (TextBoxSpec t in d.TextBoxes)
                {
                    string value = t.Value;
                    m.Items.Add(Item((string.IsNullOrEmpty(t.Caption) ? "" : t.Caption + ": ") + value + "   (copy)", () => ButtonActions.CopyText(value)));
                }
            }

            if (r.DetectedUrls.Count > 0)
            {
                var links = new ToolStripMenuItem("Links found in output");
                foreach (string u in r.DetectedUrls)
                {
                    string url = u;
                    var sub = new ToolStripMenuItem(url);
                    if (ButtonActions.CanOpen(url))
                    {
                        sub.DropDownItems.Add(Item("Open in a tab of the console window", () =>
                        {
                            ShowConsole(entry);
                            entry.Form.OpenLinkInside(url);
                        }));
                        sub.DropDownItems.Add(Item("Open in system browser", () => ButtonActions.Open(url)));
                    }

                    sub.DropDownItems.Add(Item("Copy", () => ButtonActions.CopyText(url)));
                    links.DropDownItems.Add(sub);
                }

                links.DropDownItems.Add(new ToolStripSeparator());
                links.DropDownItems.Add(Item("Clear list", r.ClearDetectedUrls));
                m.Items.Add(new ToolStripSeparator());
                m.Items.Add(links);
            }

            m.Items.Add(new ToolStripSeparator());
            var shell = new ToolStripMenuItem("Shell");
            ShellKind current = r.Config.Shell;
            shell.DropDownItems.Add(Item("Auto (" + CommandBuilder.EffectiveShell(WithShell(r.Config, ShellKind.Auto), r.Directives) + ")", () => SetShell(r, ShellKind.Auto), true, current == ShellKind.Auto));
            shell.DropDownItems.Add(Item("cmd", () => SetShell(r, ShellKind.Cmd), true, current == ShellKind.Cmd));
            shell.DropDownItems.Add(Item("Windows PowerShell", () => SetShell(r, ShellKind.PowerShell), true, current == ShellKind.PowerShell));
            shell.DropDownItems.Add(Item("PowerShell 7 (pwsh)", () => SetShell(r, ShellKind.Pwsh), true, current == ShellKind.Pwsh));
            shell.DropDownItems.Add(Item("Direct (exe, no shell)", () => SetShell(r, ShellKind.Direct), true, current == ShellKind.Direct));
            m.Items.Add(shell);

            var more = new ToolStripMenuItem("More");
            string script = CommandBuilder.ResolveScriptPath(r.Config);
            if (CommandBuilder.IsInlineScript(r.Config))
            {
                more.DropDownItems.Add(Item("Edit built-in script\u2026", () => EditApp(r, null)));
            }
            else
            {
                more.DropDownItems.Add(Item("Edit script in Notepad", () => ButtonActions.EditFile(script), script != null));
            }

            more.DropDownItems.Add(Item("Open working folder", () => ButtonActions.OpenFolder(ButtonActions.WorkingFolder(r))));
            more.DropDownItems.Add(Item("Open log file", () => ButtonActions.EditFile(r.LogPath), File.Exists(r.LogPath)));
            more.DropDownItems.Add(Item("Copy command line", () => ButtonActions.CopyText(r.CommandLine), r.CommandLine.Length > 0));
            m.Items.Add(more);
            m.Items.Add(Item("Settings…", () => EditApp(r, null)));
            m.Items.Add(Item("Clone…", () => CloneApp(r, null)));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(Item("Manager…", ShowManager));
            m.Items.Add(Item("Exit " + Program.AppName, ExitApplication));
        }

        private static AppConfig WithShell(AppConfig cfg, ShellKind shell)
        {
            AppConfig c = cfg.Clone();
            c.Shell = shell;
            return c;
        }

        private void ManagerMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            ContextMenuStrip m = _managerMenu;
            m.Items.Clear();
            ToolStripMenuItem open = Item("Open manager", ShowManager);
            open.Font = new Font(open.Font, FontStyle.Bold);
            m.Items.Add(open);
            m.Items.Add(Item("Add app…", () => NewApp(null, null)));
            m.Items.Add(new ToolStripSeparator());

            foreach (AppEntry entry in _entries)
            {
                AppEntry en = entry;
                var sub = new ToolStripMenuItem(en.Runner.DisplayName + "  —  " + en.Runner.StateText);
                sub.DropDownItems.Add(Item("Show console", () => ShowConsole(en)));
                sub.DropDownItems.Add(en.Runner.IsRunning ? Item("Stop", en.Runner.Stop) : Item("Start", en.Runner.Start));
                sub.DropDownItems.Add(Item("Restart", en.Runner.Restart));
                m.Items.Add(sub);
            }

            if (_entries.Count > 0)
            {
                m.Items.Add(new ToolStripSeparator());
                m.Items.Add(Item("Start all\u2026", () => ConfirmAll(true)));
                m.Items.Add(Item("Stop all\u2026", () => ConfirmAll(false)));
                m.Items.Add(new ToolStripSeparator());
            }

            if ((DateTime.UtcNow - _autorunCheckedUtc).TotalSeconds > 30)
            {
                try
                {
                    _autorunCached = StartupManager.IsEnabled();
                }
                catch (Exception)
                {
                    _autorunCached = false;
                }

                _autorunCheckedUtc = DateTime.UtcNow;
            }

            bool autorun = _autorunCached;
            m.Items.Add(Item("Start with Windows", () => SetAutorun(!autorun, null), true, autorun));
            if (!StartupManager.IsElevated)
            {
                m.Items.Add(Item("Restart as administrator", RestartElevated));
            }

            m.Items.Add(Item("Open settings folder", () => ButtonActions.OpenFolder(SettingsStore.Folder)));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(Item("Exit", ExitApplication));
            e.Cancel = false;
        }

        /// <summary>Menus cannot be held down like the manager buttons, so they ask first.</summary>
        private void ConfirmAll(bool start)
        {
            int count = _entries.FindAll(e => e.Runner.IsRunning != start).Count;
            if (count == 0)
            {
                return;
            }

            string q = (start ? "Start " : "Stop ") + count + " app(s)?";
            if (MessageBox.Show(q, Program.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                if (start)
                {
                    StartAll();
                }
                else
                {
                    StopAll();
                }
            }
        }

        public void StartAll()
        {
            foreach (AppEntry e in _entries)
            {
                e.Runner.Start();
            }
        }

        public void StopAll()
        {
            foreach (AppEntry e in _entries)
            {
                e.Runner.Stop();
            }
        }

        public bool SetAutorun(bool enable, IWin32Window owner)
        {
            _autorunCheckedUtc = DateTime.MinValue;
            try
            {
                if (enable)
                {
                    StartupManager.Enable();
                }
                else
                {
                    StartupManager.Disable();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, ex.Message, Program.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        public void RestartElevated()
        {
            int running = _entries.FindAll(e => e.Runner.IsRunning).Count;
            if (running > 0 && MessageBox.Show(
                    running + " app(s) are running. They will be stopped and started again as administrator" +
                    (_settings.RestoreRunningApps ? "." : " only if \"Restore apps that were running\" is on.") + "\n\nContinue?",
                    Program.AppName, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
            {
                return;
            }

            RememberRunning();
            SaveSettings();
            if (StartupManager.RestartElevated())
            {
                Shutdown();
            }
        }

        // =====================================================================
        // Exit
        // =====================================================================

        private void RememberRunning()
        {
            foreach (AppEntry e in _entries)
            {
                e.Runner.Config.WasRunning = e.Runner.IsRunning || e.Runner.State == RunnerState.RestartPending;
            }
        }

        private void SystemEvents_SessionEnding(object sender, SessionEndingEventArgs e)
        {
            RememberRunning();
            SaveSettings();
        }

        public void ExitApplication()
        {
            ExitApplication(true);
        }

        /// <param name="confirm">false when the user already confirmed (e.g. held the close button).</param>
        public void ExitApplication(bool confirm)
        {
            int running = _entries.FindAll(e => e.Runner.IsRunning).Count;
            if (confirm && running > 0 && _settings.ConfirmExit)
            {
                DialogResult r = MessageBox.Show(
                    running + " app(s) are still running. Exiting " + Program.AppName + " stops them.\n\nExit?",
                    Program.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (r != DialogResult.Yes)
                {
                    return;
                }
            }

            RememberRunning();
            SaveSettings();
            Shutdown();
        }

        private void Shutdown()
        {
            if (_exiting)
            {
                return;
            }

            _exiting = true;
            _timer.Stop();
            SystemEvents.SessionEnding -= SystemEvents_SessionEnding;
            SingleInstance.Stop();
            AppTempFolder.Cleanup();
            foreach (AppEntry e in _entries)
            {
                DisposeEntry(e);
            }

            _entries.Clear();
            _managerIcon.Visible = false;
            if (_mainForm != null && !_mainForm.IsDisposed)
            {
                _mainForm.Dispose();
            }

            ExitThread();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (!_exiting)
                {
                    RememberRunning();
                    SaveSettings();
                    Shutdown();
                }

                _timer.Dispose();
                _managerIcon.Dispose();
                _managerMenu.Dispose();
                _invoker.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}

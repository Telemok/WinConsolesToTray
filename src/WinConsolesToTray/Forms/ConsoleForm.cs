// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>
    /// Console view of one app: output, input line with history, control buttons and the app's custom buttons.
    /// Closing the window only hides it; the app keeps running.
    /// </summary>
    public partial class ConsoleForm : Form
    {
        private static readonly Color StdOutColor = Color.Gainsboro;
        private static readonly Color StdErrColor = Color.FromArgb(255, 120, 120);
        private static readonly Color InputColor = Color.FromArgb(110, 200, 255);
        private static readonly Color InfoColor = Color.FromArgb(140, 140, 140);

        private readonly ConsoleRunner _runner;
        private readonly TrayApplicationContext _context;
        private bool _needsFullRender = true;
        private bool _updatingShell;
        private string _buttonsKey;
        private int _historyCount = -1;
        private bool _historyShown = true;

        /// <summary>Up/Down position in the history: -1 = the line being typed, 0 = newest command.</summary>
        private int _historyIndex = -1;
        private string _draft = "";

        public ConsoleForm()
        {
            // for the Visual Studio designer
            InitializeComponent();
        }

        internal ConsoleForm(ConsoleRunner runner, TrayApplicationContext context)
            : this()
        {
            _runner = runner;
            _context = context;
            Icon = context.AppIcon;
            _runner.OutputReceived += Runner_OutputReceived;
            _runner.StateChanged += Runner_StateChanged;
            _runner.ScreenChanged += Runner_ScreenChanged;
            _runner.OutputCleared += Runner_OutputCleared;
            ReloadFromRunner();
            SetSideBySide(runner.Config.SideBySide);

            // X: short click = hide (the app keeps running), hold 1.5 s = stop the app and close the window
            _closeHold = new CloseButtonHold(this, Color.FromArgb(210, 40, 40), Hide, StopAndClose);
        }

        private CloseButtonHold _closeHold;

        private void StopAndClose()
        {
            if (_runner.IsRunning || _runner.State == RunnerState.RestartPending)
            {
                _runner.Stop();
            }

            Hide();
        }

        /// <summary>Unsubscribes from the runner (call before Dispose).</summary>
        public void Detach()
        {
            if (_closeHold != null)
            {
                _closeHold.Dispose();
                _closeHold = null;
            }

            CloseAllWebTabs();

            if (_runner != null)
            {
                _runner.OutputReceived -= Runner_OutputReceived;
                _runner.StateChanged -= Runner_StateChanged;
                _runner.ScreenChanged -= Runner_ScreenChanged;
                _runner.OutputCleared -= Runner_OutputCleared;
            }
        }

        /// <summary>Settings changed: refresh title, buttons, shell box.</summary>
        public void ReloadFromRunner()
        {
            if (_runner == null)
            {
                return;
            }

            Text = _runner.DisplayName + " — " + Program.AppName;
            _buttonsKey = null;
            UpdateState();
        }

        // =====================================================================
        // Output
        // =====================================================================

        private void Runner_OutputReceived(object sender, OutputChunk chunk)
        {
            if (!Visible || !_runner.IsCaptured)
            {
                _needsFullRender = true;
                return;
            }

            if (rtbOutput.TextLength > _runner.Settings.MaxConsoleChars * 1.3)
            {
                RenderAll();
                return;
            }

            AppendChunk(chunk);
            ScrollIfNeeded();
        }

        private void Runner_OutputCleared(object sender, EventArgs e)
        {
            rtbOutput.Clear();
            _needsFullRender = false;
            _buttonsKey = null;
        }

        private void Runner_ScreenChanged(object sender, EventArgs e)
        {
            if (Visible && !_runner.IsCaptured)
            {
                RenderAll();
            }
            else
            {
                _needsFullRender = true;
            }
        }

        private static Color ColorOf(OutputKind kind)
        {
            switch (kind)
            {
                case OutputKind.StdErr: return StdErrColor;
                case OutputKind.Input: return InputColor;
                case OutputKind.Info: return InfoColor;
                default: return StdOutColor;
            }
        }

        private void AppendChunk(OutputChunk chunk)
        {
            Color fore;
            Color back;
            AnsiPalette.Colors(chunk.Style, ColorOf(chunk.Kind), rtbOutput.BackColor, out fore, out back);
            AppendColored(chunk.Text, fore, back);
        }

        private void AppendColored(string text, Color color)
        {
            AppendColored(text, color, rtbOutput.BackColor);
        }

        private void AppendColored(string text, Color color, Color back)
        {
            rtbOutput.SelectionStart = rtbOutput.TextLength;
            rtbOutput.SelectionLength = 0;
            rtbOutput.SelectionColor = color;
            rtbOutput.SelectionBackColor = back;
            rtbOutput.AppendText(text);
        }

        private void ScrollIfNeeded()
        {
            if (tsbAutoScroll.Checked)
            {
                rtbOutput.SelectionStart = rtbOutput.TextLength;
                rtbOutput.ScrollToCaret();
            }
        }

        private void RenderAll()
        {
            _needsFullRender = false;
            NativeMethods.SendMessage(rtbOutput.Handle, NativeMethods.WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            try
            {
                rtbOutput.Clear();
                if (_runner.IsCaptured || !_runner.IsRunning)
                {
                    foreach (OutputChunk c in _runner.Buffer)
                    {
                        AppendChunk(c);
                    }
                }

                if (!_runner.IsCaptured && _runner.IsRunning)
                {
                    foreach (OutputChunk c in _runner.ScreenChunks)
                    {
                        AppendChunk(c);
                    }
                }
            }
            finally
            {
                NativeMethods.SendMessage(rtbOutput.Handle, NativeMethods.WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
                rtbOutput.Invalidate();
            }

            ScrollIfNeeded();
        }

        // =====================================================================
        // State
        // =====================================================================

        private void Runner_StateChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                UpdateState();
            }
        }

        private void UpdateState()
        {
            bool running = _runner.IsRunning;
            RunnerState state = _runner.State;
            bool paused = state == RunnerState.Paused;

            tsbStart.Enabled = !running;
            tsbStop.Enabled = running || state == RunnerState.RestartPending;
            tsbRestart.Enabled = running;
            tsbPause.Enabled = running;
            tsbPause.Text = paused ? "▶ Resume" : "⏸ Pause";
            tsbPause.Checked = paused;
            tsbCtrlC.Enabled = running && !paused;
            tsbRealWindow.Visible = running && !_runner.IsCaptured;
            tsbRealWindow.Text = _runner.IsWindowShown ? "Hide real window" : "Show real window";
            btnEof.Enabled = running && _runner.IsCaptured;
            btnSend.Enabled = running && !paused;
            btnEnter.Enabled = running && !paused;

            lblState.Text = "● " + _runner.StateText;
            lblState.ForeColor = StatusTextColor(state);
            lblCpu.Text = running ? "CPU " + _runner.CpuPercent.ToString("0.0") + "% \u00B7 " + (_runner.MemoryBytes / (1024.0 * 1024.0)).ToString("0") + " MB" : "CPU –";
            lblPid.Text = running ? "PID " + _runner.ProcessId + (_runner.ActiveProcessCount > 1 ? "  (" + _runner.ActiveProcessCount + " proc.)" : "") : "PID –";
            string info = _runner.CurrentShell + ", " + (_runner.IsCaptured ? "captured" : "hidden window");
            if (_runner.StartedAt.HasValue)
            {
                info += ", started " + _runner.StartedAt.Value.ToString("HH:mm:ss");
            }

            if (_runner.Directives.Warnings.Count > 0)
            {
                info += "  ⚠ " + _runner.Directives.Warnings[0];
            }

            lblInfo.Text = info;

            _updatingShell = true;
            tscShell.SelectedIndex = (int)_runner.Config.Shell;
            _updatingShell = false;

            UpdateButtons();
            SyncLinkTabs();
            UpdateFolderWarning();
            UpdateHistory();
        }

        /// <summary>Fixed-folder console: yellow bar when the console left its folder.</summary>
        private void UpdateFolderWarning()
        {
            bool show = _runner.Config.FixedFolder && _runner.IsRunning && !_runner.IsInFixedFolder;
            if (show)
            {
                lblWarning.Text = "\u26A0 Current folder is " + _runner.CurrentFolder + ", not " + _runner.FixedFolder +
                    ". Commands typed here are not remembered and Up/Down history is off.";
            }

            // always set: Visible reads false while another tab is selected
            panelWarning.Visible = show;

            if (_runner.Config.FixedFolder)
            {
                lblInfo.Text = "Fixed folder: " + _runner.FixedFolder + (_runner.IsRunning ? "   (now: " + _runner.CurrentFolder + ")" : "");
            }
        }

        private static Color StatusTextColor(RunnerState state)
        {
            switch (state)
            {
                case RunnerState.Running: return Color.FromArgb(0, 140, 50);
                case RunnerState.Paused: return Color.FromArgb(180, 130, 0);
                case RunnerState.WaitingInput: return Color.FromArgb(0, 130, 180);
                case RunnerState.Failed:
                case RunnerState.RestartPending: return Color.FromArgb(200, 30, 30);
                default: return SystemColors.ControlText;
            }
        }

        /// <summary>Custom buttons and text boxes above the output (found links are tabs, see SyncLinkTabs).</summary>
        private void UpdateButtons()
        {
            ScriptDirectives d = _runner.Directives;
            string key = d.Buttons.Count + "|" + d.TextBoxes.Count;
            foreach (ButtonSpec b in d.Buttons)
            {
                key += "|" + b.Caption + b.Action + b.Value;
            }

            foreach (TextBoxSpec t in d.TextBoxes)
            {
                key += "|" + t.Caption + t.Value;
            }

            if (key == _buttonsKey)
            {
                return;
            }

            _buttonsKey = key;
            panelButtons.SuspendLayout();
            foreach (Control c in panelButtons.Controls.Cast<Control>().ToList())
            {
                if (c.ContextMenuStrip != null)
                {
                    c.ContextMenuStrip.Dispose();
                }

                c.Dispose();
            }

            panelButtons.Controls.Clear();
            foreach (ButtonSpec b in d.Buttons)
            {
                ButtonSpec spec = b;
                var btn = new Button { Text = spec.Caption, AutoSize = true, Margin = new Padding(3), UseVisualStyleBackColor = true };
                btn.Click += (s, e) => ButtonActions.Execute(spec, _runner, this);
                panelButtons.Controls.Add(btn);
            }

            foreach (TextBoxSpec t in d.TextBoxes)
            {
                string value = t.Value;
                if (!string.IsNullOrEmpty(t.Caption))
                {
                    panelButtons.Controls.Add(new Label { Text = t.Caption, AutoSize = true, Margin = new Padding(6, 9, 0, 3) });
                }

                panelButtons.Controls.Add(new TextBox { Text = value, ReadOnly = true, Width = Math.Max(120, TextRenderer.MeasureText(value, Font).Width + 16), Margin = new Padding(3, 6, 0, 3) });
                var copy = new Button { Text = "Copy", AutoSize = true, Margin = new Padding(2, 4, 6, 3), UseVisualStyleBackColor = true };
                copy.Click += (s, e) => ButtonActions.CopyText(value);
                panelButtons.Controls.Add(copy);
            }

            panelButtons.Visible = panelButtons.Controls.Count > 0;
            panelButtons.ResumeLayout(true);
        }

        // =====================================================================
        // Link tabs: every link found in the output gets a tab after "Console".
        // A tab is only a placeholder (no web view, no memory) until it is opened.
        // =====================================================================

        private readonly List<LinkTabPage> _linkTabs = new List<LinkTabPage>();

        /// <summary>The whole link as the tab caption (only very long links are shortened).</summary>
        private static string TabTitle(string url)
        {
            return url.Length > 64 ? url.Substring(0, 63) + "\u2026" : url;
        }

        /// <summary>Adds tabs for new links and removes unopened tabs whose link is gone ("Remove link", "Clear list").</summary>
        private void SyncLinkTabs()
        {
            var urls = new List<string>(_runner.DetectedUrls);
            foreach (string url in urls)
            {
                if (!_linkTabs.Exists(t => !t.IsCopy && t.Url == url))
                {
                    AddLinkTab(url, false);
                }
            }

            foreach (LinkTabPage tab in _linkTabs.ToArray())
            {
                if (!tab.IsCopy && !tab.IsLoaded && !urls.Contains(tab.Url))
                {
                    RemoveLinkTab(tab);
                }
            }

            UpdateLinkTabStates();
        }

        private LinkTabPage AddLinkTab(string url, bool isCopy)
        {
            var tab = new LinkTabPage(url, isCopy) { Text = TabTitle(url), ToolTipText = url };
            var placeholder = new LinkTabPanel { Dock = DockStyle.Fill, Url = url };
            placeholder.CopyClicked += (s, e) => ButtonActions.CopyText(tab.Url);
            placeholder.OpenHereClicked += (s, e) => OpenHere(tab);
            placeholder.OpenNewTabClicked += (s, e) => OpenInNewTab(tab.Url);
            placeholder.OpenSystemClicked += (s, e) => ButtonActions.Open(tab.Url);
            tab.Placeholder = placeholder;
            tab.Controls.Add(placeholder);

            // copies go right after the last tab of the same link
            int index = tabsMain.TabPages.Count;
            for (int i = tabsMain.TabPages.Count - 1; i > 0; i--)
            {
                var other = tabsMain.TabPages[i] as LinkTabPage;
                if (isCopy && other != null && other.Url == url)
                {
                    index = i + 1;
                    break;
                }
            }

            tabsMain.TabPages.Insert(index, tab);
            _linkTabs.Add(tab);
            return tab;
        }

        private void RemoveLinkTab(LinkTabPage tab)
        {
            UnloadTab(tab);
            _linkTabs.Remove(tab);
            tab.Controls.Add(tab.Placeholder); // it may be in the side-by-side table; it is disposed with the tab
            tabsMain.TabPages.Remove(tab);
            tab.Dispose();
        }

        /// <summary>"Open in a new tab" is available for a link that is already open in a tab.</summary>
        private void UpdateLinkTabStates()
        {
            foreach (LinkTabPage tab in _linkTabs)
            {
                if (tab.Placeholder != null)
                {
                    string url = tab.Url;
                    tab.Placeholder.CanOpenNewTab = _linkTabs.Exists(t => t.IsLoaded && t.Url == url);
                }
            }

            UpdateConsoleClose();
            LayoutTabLine();
            LayoutWindows();
            tabsMain.Invalidate();
        }

        /// <summary>The Console tab has an × (stop) while the console runs.</summary>
        private void UpdateConsoleClose()
        {
            bool show = _runner != null && (_runner.IsRunning || _runner.State == RunnerState.RestartPending);
            tabsMain.StopTab = tabConsole;
            tabsMain.ShowStop = show;
            string tip = show ? "\u00D7 stops the console; web tabs stay open" : "";
            if (tabConsole.ToolTipText != tip)
            {
                tabConsole.ToolTipText = tip;
            }
        }

        private void tabsMain_Resize(object sender, EventArgs e)
        {
            LayoutTabLine();
            LayoutWindows();
        }

        private void tabsMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            LayoutWindows();
        }

        // =====================================================================
        // Side by side: the console and every opened web page in one table row
        // =====================================================================

        private bool _sideBySide;

        private void SideBySide_Click(object sender, EventArgs e)
        {
            SetSideBySide(!_sideBySide);
            _runner.Config.SideBySide = _sideBySide;
            _context.SaveSettings();
        }

        private void SetSideBySide(bool on)
        {
            _sideBySide = on;
            chkSideBySide.Checked = on;
            tsbSideBySide.Checked = on;
            LayoutWindows();
        }

        /// <summary>
        /// Puts every window where it belongs: in its tab, or in the table (one column each, any number of them).
        /// A selected link that is not opened yet gets a column too, so that it can be opened from there.
        /// </summary>
        private void LayoutWindows()
        {
            if (!tabsMain.IsHandleCreated)
            {
                return;
            }

            var cells = new List<Control>();
            if (_sideBySide)
            {
                cells.Add(panelConsole);
                foreach (LinkTabPage tab in tabsMain.TabPages.OfType<LinkTabPage>().Where(t => _linkTabs.Contains(t)))
                {
                    if (tab.IsLoaded)
                    {
                        cells.Add(tab.Web);
                    }
                    else if (tab == tabsMain.SelectedTab)
                    {
                        cells.Add(tab.Placeholder);
                    }
                }
            }

            BringHome(panelConsole, tabConsole, cells);
            foreach (LinkTabPage tab in _linkTabs)
            {
                BringHome(tab.IsLoaded ? (Control)tab.Web : tab.Placeholder, tab, cells);
            }

            if (!_sideBySide)
            {
                tableWindows.Visible = false;
                return;
            }

            Rectangle area = tabsMain.DisplayRectangle;
            area.Offset(tabsMain.Location);
            tableWindows.Bounds = area;
            tableWindows.Visible = true;

            List<Control> current = tableWindows.Controls.Cast<Control>().OrderBy(c => tableWindows.GetColumn(c)).ToList();
            if (current.SequenceEqual(cells) && tableWindows.ColumnCount == cells.Count)
            {
                return;
            }

            tableWindows.SuspendLayout();
            tableWindows.ColumnStyles.Clear();
            tableWindows.ColumnCount = cells.Count;
            for (int i = 0; i < cells.Count; i++)
            {
                tableWindows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / cells.Count));
                cells[i].Margin = new Padding(i == 0 ? 0 : 4, 0, 0, 0);
                if (cells[i].Parent != tableWindows)
                {
                    tableWindows.Controls.Add(cells[i], i, 0);
                }
                else
                {
                    tableWindows.SetCellPosition(cells[i], new TableLayoutPanelCellPosition(i, 0));
                }
            }

            tableWindows.ResumeLayout(true);
        }

        private bool _inputLayout;

        /// <summary>Input line: one row, or the buttons under the text box when the console is narrow (side by side).</summary>
        private void panelInput_Layout(object sender, LayoutEventArgs e)
        {
            int width = panelInput.ClientSize.Width;
            if (_inputLayout || width < 60)
            {
                return;
            }

            _inputLayout = true;
            try
            {
                const int gap = 6;
                int height = btnSend.Height;
                int button = height * 88 / 26;
                bool twoRows = width - (3 * button) - (5 * gap) < 2 * button;
                int y = 5;
                if (twoRows)
                {
                    cboInput.SetBounds(gap, y + 1, width - (2 * gap), 0, BoundsSpecified.X | BoundsSpecified.Y | BoundsSpecified.Width);
                    y = cboInput.Bottom + 5;
                    button = Math.Min(button, (width - (4 * gap)) / 3);
                }
                else
                {
                    cboInput.SetBounds(gap, y + 1, width - (3 * button) - (5 * gap), 0, BoundsSpecified.X | BoundsSpecified.Y | BoundsSpecified.Width);
                }

                int x = width - (3 * button) - (3 * gap);
                foreach (Button b in new[] { btnSend, btnEnter, btnEof })
                {
                    b.SetBounds(x, y, button, height);
                    x += button + gap;
                }

                panelInput.Height = y + height + 5;
            }
            finally
            {
                _inputLayout = false;
            }
        }

        private static void BringHome(Control window, Control home, List<Control> cells)
        {
            if (window != null && !window.IsDisposed && window.Parent != home && !cells.Contains(window))
            {
                window.Margin = Padding.Empty;
                home.Controls.Add(window);
            }
        }

        private int TextWidth(string text)
        {
            return TextRenderer.MeasureText(text, tabsMain.Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
        }

        /// <summary>
        /// The "Side by side" and Settings buttons sit at the right end of the tab line, so the tabs must end before it:
        /// when there is not enough space the longest captions are shortened first.
        /// With too many tabs even for that, the buttons move to the toolbar of the Console tab.
        /// </summary>
        private void LayoutTabLine()
        {
            if (!tabsMain.IsHandleCreated || tabsMain.TabPages.Count == 0 || tabsMain.ClientSize.Width < 50)
            {
                return;
            }

            int lineHeight = tabsMain.DisplayRectangle.Top;
            btnSettings.Bounds = new Rectangle(tabsMain.Right - btnSettings.Width - 3, tabsMain.Top + 1, btnSettings.Width, Math.Max(16, lineHeight - 4));

            // every tab is this much wider than its text
            int extra = tabsMain.GetTabRect(0).Width - TextWidth(tabConsole.Text);
            chkSideBySide.Bounds = new Rectangle(btnSettings.Left - chkSideBySide.Width - 2, btnSettings.Top, chkSideBySide.Width, btnSettings.Height);
            int available = chkSideBySide.Left - tabsMain.Left - 8 - tabsMain.GetTabRect(0).Width;
            List<int> widths = _linkTabs.Select(t => TextWidth(TabTitle(t.Url))).ToList();

            int low = TextWidth("http://local\u2026");
            int high = widths.Count > 0 ? Math.Max(low, widths.Max()) : low;
            Func<int, bool> fits = limit => widths.Sum(w => Math.Min(w, limit) + extra) <= available;
            bool enough = fits(low);
            if (!enough)
            {
                high = low;
            }
            else if (!fits(high))
            {
                while (high - low > 1)
                {
                    int middle = (low + high) / 2;
                    if (fits(middle))
                    {
                        low = middle;
                    }
                    else
                    {
                        high = middle;
                    }
                }

                high = low;
            }

            foreach (LinkTabPage tab in _linkTabs)
            {
                string caption = ShortenTo(TabTitle(tab.Url), high);
                if (tab.Text != caption)
                {
                    tab.Text = caption;
                }
            }

            btnSettings.Visible = enough;
            tsbSettings.Visible = !enough;
            chkSideBySide.Visible = enough;
            tsbSideBySide.Visible = !enough;
        }

        private string ShortenTo(string text, int width)
        {
            if (TextWidth(text) <= width)
            {
                return text;
            }

            int length = text.Length - 1;
            while (length > 1 && TextWidth(text.Substring(0, length) + "\u2026") > width)
            {
                length--;
            }

            return text.Substring(0, length) + "\u2026";
        }

        /// <summary>Opens the link inside this tab (creates the web view).</summary>
        private void OpenHere(LinkTabPage tab)
        {
            if (!ButtonActions.CanOpen(tab.Url))
            {
                return;
            }

            if (!tab.IsLoaded)
            {
                var web = new WebTabPanel { Dock = DockStyle.Fill };
                web.NewTabRequested += (s, e) => OpenInNewTab(e.Url);
                web.TitleChanged += (s, e) => tab.ToolTipText = string.IsNullOrEmpty(web.Title) ? tab.Url : web.Title + "\n" + tab.Url;
                tab.Controls.Add(tab.Placeholder); // back from the side-by-side table, if it was there
                tab.Controls.Remove(tab.Placeholder);
                tab.Controls.Add(web);
                tab.Web = web;
                tabsMain.SelectedTab = tab;
                UpdateLinkTabStates();
                web.Open(tab.Url); // last: the panel is already in its final place
                return;
            }

            tabsMain.SelectedTab = tab;
            UpdateLinkTabStates();
        }

        /// <summary>Opens the link in one more tab (next to its other tabs).</summary>
        private void OpenInNewTab(string url)
        {
            if (string.IsNullOrEmpty(url) || !ButtonActions.CanOpen(url))
            {
                return;
            }

            OpenHere(AddLinkTab(url, true));
        }

        /// <summary>Frees the tab's web view; the tab becomes a placeholder again.</summary>
        private void UnloadTab(LinkTabPage tab)
        {
            if (!tab.IsLoaded)
            {
                return;
            }

            WebTabPanel web = tab.Web;
            tab.Web = null;
            if (web.Parent != null)
            {
                web.Parent.Controls.Remove(web);
            }

            web.Dispose();
            if (tab.Placeholder != null && !tab.Placeholder.IsDisposed)
            {
                tab.Controls.Add(tab.Placeholder);
            }
        }

        private void CloseAllWebTabs()
        {
            foreach (LinkTabPage tab in _linkTabs.ToArray())
            {
                UnloadTab(tab);
            }
        }

        /// <summary>
        /// ×: an opened link tab closes its page and stays as a grey tab (memory freed);
        /// an extra copy ("Open in a new tab") is removed. Grey tabs have no ×;
        /// "Remove link" in the tab's right-click menu removes them.
        /// </summary>
        private void CloseLinkTab(LinkTabPage tab)
        {
            int index = tabsMain.TabPages.IndexOf(tab);
            if (tab.IsCopy)
            {
                RemoveLinkTab(tab);
            }
            else if (tab.IsLoaded)
            {
                UnloadTab(tab);
            }
            else
            {
                return;
            }

            if (tabsMain.SelectedIndex < 0 && tabsMain.TabPages.Count > 0)
            {
                tabsMain.SelectedIndex = Math.Max(0, Math.Min(index, tabsMain.TabPages.Count) - 1);
            }

            UpdateLinkTabStates();
        }

        /// <summary>Right-click "Remove link" on a grey tab: forgets the link and removes its tab.</summary>
        private void RemoveLink(LinkTabPage tab)
        {
            _runner.RemoveDetectedUrl(tab.Url);
            RemoveLinkTab(tab);
            UpdateLinkTabStates();
        }

        /// <summary>CPU/RAM of the web pages open in this window (each page process counted once).</summary>
        public ProcessUsage WebUsage()
        {
            var pids = new List<int>();
            foreach (LinkTabPage tab in _linkTabs)
            {
                if (tab.IsLoaded)
                {
                    int pid = tab.Web.PageProcessId;
                    if (pid > 0)
                    {
                        pids.Add(pid);
                    }
                }
            }

            return ProcessStats.Get(pids);
        }

        /// <summary>The console and the opened web pages: windows with more of them get more space when arranged.</summary>
        public int OpenWindowCount
        {
            get { return 1 + _linkTabs.Count(t => t.IsLoaded); }
        }

        public bool HasOpenPages
        {
            get { return _linkTabs.Exists(t => t.IsLoaded); }
        }

        /// <summary>After each measurement: tab toolbars and the status bar.</summary>
        public void UpdateWebStats()
        {
            foreach (LinkTabPage tab in _linkTabs)
            {
                if (tab.IsLoaded)
                {
                    tab.Web.UpdateStats();
                }
            }

            string text = HasOpenPages ? "Web: " + WebUsage().Format() : "";
            if (lblWeb.Text != text)
            {
                lblWeb.Text = text;
            }
        }

        /// <summary>From the tray menu: show the link's tab and open it inside.</summary>
        public void OpenLinkInside(string url)
        {
            LinkTabPage tab = _linkTabs.Find(t => !t.IsCopy && t.Url == url) ?? AddLinkTab(url, false);
            OpenHere(tab);
        }

        private void tabsMain_CloseRequested(object sender, TabCloseEventArgs e)
        {
            if (e.Page == tabConsole)
            {
                tabsMain.SelectedTab = tabConsole;
                tabsMain.ShowStop = false;
                _runner.Stop();
                return;
            }

            var tab = e.Page as LinkTabPage;
            if (tab != null)
            {
                CloseLinkTab(tab);
            }
        }

        private void tabsMain_TabRightClicked(object sender, TabCloseEventArgs e)
        {
            var tab = e.Page as LinkTabPage;
            if (tab == null)
            {
                return;
            }

            string url = tab.Url;
            bool openable = ButtonActions.CanOpen(url);
            var menu = new ContextMenuStrip();
            menu.Items.Add("Copy link", null, (s, a) => ButtonActions.CopyText(tab.IsLoaded ? tab.Web.CurrentUrl : url));
            menu.Items.Add(tab.IsLoaded ? "Show" : "Open here", null, (s, a) => OpenHere(tab)).Enabled = openable;
            menu.Items.Add("Open in a new tab", null, (s, a) => OpenInNewTab(url)).Enabled = openable && _linkTabs.Exists(t => t.IsLoaded && t.Url == url);
            menu.Items.Add("Open in system browser", null, (s, a) => ButtonActions.Open(tab.IsLoaded ? tab.Web.CurrentUrl : url)).Enabled = openable;
            menu.Items.Add(new ToolStripSeparator());
            if (tab.IsCopy || tab.IsLoaded)
            {
                menu.Items.Add(tab.IsCopy ? "Close tab" : "Close page (free memory)", null, (s, a) => CloseLinkTab(tab));
            }
            else
            {
                menu.Items.Add("Remove link", null, (s, a) => RemoveLink(tab));
            }
            menu.Closed += (s, a) => BeginInvoke(new Action(menu.Dispose));
            menu.Show(tabsMain, tabsMain.PointToClient(Cursor.Position));
        }

        private void UpdateHistory()
        {
            bool available = _runner.HistoryAvailable;
            if (_runner.History.Items.Count == _historyCount && available == _historyShown)
            {
                return;
            }

            _historyCount = _runner.History.Items.Count;
            _historyShown = available;
            _historyIndex = -1;
            if (!available)
            {
                string typed = cboInput.Text;
                cboInput.Items.Clear();
                cboInput.Text = typed;
                return;
            }

            string current = cboInput.Text;
            cboInput.BeginUpdate();
            cboInput.Items.Clear();
            for (int i = _runner.History.Items.Count - 1; i >= 0; i--)
            {
                cboInput.Items.Add(_runner.History.Items[i]);
            }

            cboInput.EndUpdate();
            cboInput.Text = current;
        }

        // =====================================================================
        // Form events
        // =====================================================================

        private void ConsoleForm_Shown(object sender, EventArgs e)
        {
            LayoutTabLine();
            LayoutWindows();
            cboInput.Focus();
        }

        private void ConsoleForm_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible && _runner != null)
            {
                if (_needsFullRender || rtbOutput.TextLength == 0)
                {
                    RenderAll();
                }

                UpdateState();
            }
        }

        private void ConsoleForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }

        private void rtbOutput_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            try
            {
                ButtonActions.Open(e.LinkText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Program.AppName);
            }
        }

        // =====================================================================
        // Buttons
        // =====================================================================

        private void tsbStart_Click(object sender, EventArgs e)
        {
            _runner.Start();
        }

        private void tsbStop_Click(object sender, EventArgs e)
        {
            _runner.Stop();
        }

        private void tsbRestart_Click(object sender, EventArgs e)
        {
            _runner.Restart();
        }

        private void tsbPause_Click(object sender, EventArgs e)
        {
            _runner.TogglePause();
        }

        private void tsbCtrlC_Click(object sender, EventArgs e)
        {
            _runner.SendCtrlC();
        }

        private void tsbRealWindow_Click(object sender, EventArgs e)
        {
            if (!_runner.ShowRealWindow(!_runner.IsWindowShown))
            {
                MessageBox.Show(this,
                    "The console window was not found.\n\nIf Windows Terminal is your default terminal, set Settings > System > For developers > Terminal to \"Windows Console Host\".",
                    Program.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tsbClear_Click(object sender, EventArgs e)
        {
            _runner.ClearOutput();
        }

        private void tsbLog_Click(object sender, EventArgs e)
        {
            if (File.Exists(_runner.LogPath))
            {
                ButtonActions.EditFile(_runner.LogPath);
            }
            else
            {
                ButtonActions.OpenFolder(SettingsStore.LogsFolder);
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            _context.EditApp(_runner, this);
        }

        private void tsbSettings_Click(object sender, EventArgs e)
        {
            _context.EditApp(_runner, this);
        }

        private void tscShell_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updatingShell || _runner == null || tscShell.SelectedIndex < 0)
            {
                return;
            }

            var shell = (ShellKind)tscShell.SelectedIndex;
            if (shell != _runner.Config.Shell)
            {
                _context.SetShell(_runner, shell);
            }
        }

        private void SendCurrent()
        {
            string text = cboInput.Text;
            if (_runner.SendLine(text))
            {
                cboInput.Text = "";
                _historyIndex = -1;
                _draft = "";
                _historyCount = -1;
                UpdateHistory();
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendCurrent();
            cboInput.Focus();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            _runner.SendLine("");
            cboInput.Focus();
        }

        private void btnEof_Click(object sender, EventArgs e)
        {
            _runner.CloseInput();
            UpdateState();
        }

        private void btnBackToFolder_Click(object sender, EventArgs e)
        {
            _runner.GoToFixedFolder();
            cboInput.Focus();
        }

        /// <summary>Up = older command, Down = newer, like cmd.exe. Off when a fixed-folder console left its folder.</summary>
        private void NavigateHistory(int direction)
        {
            IList<string> items = _runner.History.Items;
            if (!_runner.HistoryAvailable)
            {
                System.Media.SystemSounds.Beep.Play();
                return;
            }

            if (items.Count == 0)
            {
                return;
            }

            if (_historyIndex == -1)
            {
                _draft = cboInput.Text;
            }

            int index = _historyIndex + direction;
            if (index >= items.Count)
            {
                index = items.Count - 1;
            }

            if (index < -1)
            {
                index = -1;
            }

            _historyIndex = index;
            cboInput.Text = index == -1 ? _draft : items[items.Count - 1 - index];
            cboInput.SelectionStart = cboInput.Text.Length;
            cboInput.SelectionLength = 0;
        }

        private void cboInput_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.Down) && !cboInput.DroppedDown && !e.Alt)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                NavigateHistory(e.KeyCode == Keys.Up ? 1 : -1);
                return;
            }

            if (e.KeyCode == Keys.Escape && !cboInput.DroppedDown)
            {
                _historyIndex = -1;
                cboInput.Text = "";
                return;
            }

            if (e.KeyCode == Keys.Enter && !cboInput.DroppedDown)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                SendCurrent();
            }
            else if (e.KeyCode == Keys.C && e.Control && cboInput.SelectionLength == 0)
            {
                e.SuppressKeyPress = true;
                _runner.SendCtrlC();
            }
        }
    }
}

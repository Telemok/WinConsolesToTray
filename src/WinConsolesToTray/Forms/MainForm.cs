// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>Manager window: the list of console apps and global settings.</summary>
    public partial class MainForm : Form
    {
        private readonly TrayApplicationContext _context;
        private List<string> _imageKeys;

        public MainForm()
        {
            // for the Visual Studio designer
            InitializeComponent();
        }

        internal MainForm(TrayApplicationContext context)
            : this()
        {
            _context = context;
            Icon = context.AppIcon;
            Text = Program.AppName + (StartupManager.IsElevated ? "  (administrator)" : "");
            lnkAdmin.Visible = !StartupManager.IsElevated;
            string version = Application.ProductVersion;
            int plus = version.IndexOf('+');
            lblVersion.Text = "Version " + (plus > 0 ? version.Substring(0, plus) : version);
            txtLicense.Text = LicenseText.Mit;
            foreach (LinkLabel link in CommunityLinks)
            {
                toolTipCommunity.SetToolTip(link, (string)link.Tag + "\nClick: open in the browser. Right-click: more actions.");
            }

            LayoutCommunityTab();
            LayoutAboutTab();
            LayoutWindowsTab();

            _closeHold = new CloseButtonHold(this, Color.FromArgb(210, 40, 40), Hide, () => _context.ExitApplication(false));
        }

        private ConsoleRunner Selected
        {
            get { return listApps.SelectedItems.Count > 0 ? listApps.SelectedItems[0].Tag as ConsoleRunner : null; }
        }

        private void MainForm_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible && _context != null)
            {
                LoadGlobalSettings();
                RefreshList();
            }
        }

        private void LoadGlobalSettings()
        {
            bool autorun = false;
            try
            {
                autorun = StartupManager.IsEnabled();
            }
            catch (Exception)
            {
                // ignore
            }

            chkAutorun.Checked = autorun;
            chkRestore.Checked = _context.Settings.RestoreRunningApps;
            chkShowOnStart.Checked = _context.Settings.OpenWindowOnStart;
            UpdateMenuStatus();
            UpdateFolderLinks();
            chkManagerIcon.Checked = _context.Settings.ShowManagerIcon;
            chkNotify.Checked = _context.Settings.NotifyOnInput && _context.Settings.NotifyOnCrash;
            chkStoppedIcons.Checked = _context.Settings.ShowStoppedIcons;
            chkColors.Checked = _context.Settings.AskAppsForColors;
            chkKeepOutput.Checked = _context.Settings.KeepPreviousOutput;
        }

        /// <summary>
        /// Updates rows in place (called by the tray timer twice per second).
        /// Only cells whose text really changed are touched, and the list is only frozen
        /// (BeginUpdate) when rows are added or removed - this avoids flicker.
        /// </summary>
        public void RefreshList()
        {
            var runners = new List<ConsoleRunner>(_context.Runners);
            UpdateImages(runners);

            bool structural = listApps.Items.Count != runners.Count;
            if (structural)
            {
                listApps.BeginUpdate();
            }

            try
            {
                while (listApps.Items.Count > runners.Count)
                {
                    listApps.Items.RemoveAt(listApps.Items.Count - 1);
                }

                for (int i = 0; i < runners.Count; i++)
                {
                    ConsoleRunner r = runners[i];
                    ProcessUsage web = _context.WebUsage(r);
                    bool hasWeb = web.MemoryBytes > 0;
                    string[] cells =
                    {
                        r.DisplayName,
                        r.EffectiveLabel.Replace("\n", " "),
                        r.StateText,
                        r.IsRunning ? r.CpuPercent.ToString("0.0") + "%" : "",
                        r.IsRunning && r.MemoryBytes > 0 ? (r.MemoryBytes / (1024.0 * 1024.0)).ToString("0") + " MB" : "",
                        hasWeb ? web.CpuPercent.ToString("0.0") + "%" : "",
                        hasWeb ? web.MemoryMB.ToString("0") + " MB" : "",
                        r.IsRunning ? r.ProcessId.ToString() : "",
                        r.CurrentShell.ToString(),
                        CommandColumn(r.Config)
                    };

                    ListViewItem item;
                    if (i < listApps.Items.Count)
                    {
                        item = listApps.Items[i];
                    }
                    else
                    {
                        item = new ListViewItem(cells[0]);
                        for (int c = 1; c < cells.Length; c++)
                        {
                            item.SubItems.Add(cells[c]);
                        }

                        listApps.Items.Add(item);
                    }

                    if (item.Tag != r)
                    {
                        item.Tag = r;
                    }

                    if (item.ImageIndex != i)
                    {
                        item.ImageIndex = i;
                    }

                    for (int c = 0; c < cells.Length; c++)
                    {
                        if (item.SubItems[c].Text != cells[c])
                        {
                            item.SubItems[c].Text = cells[c];
                        }
                    }
                }
            }
            finally
            {
                if (structural)
                {
                    listApps.EndUpdate();
                }
            }

            UpdateButtons();
            UpdateMoveButtons();
        }

        private static string CommandColumn(AppConfig c)
        {
            if (c.FixedFolder)
            {
                return "(folder console) " + CommandBuilder.FixedFolderPath(c);
            }

            if (CommandBuilder.IsInlineScript(c))
            {
                int lines = c.Script.Replace("\r", "").TrimEnd('\n').Split('\n').Length;
                return "(built-in script, " + lines + " line" + (lines == 1 ? "" : "s") + ")";
            }

            if (string.IsNullOrEmpty(c.Command))
            {
                return "(interactive)";
            }

            return c.Command + (string.IsNullOrEmpty(c.Arguments) ? "" : " " + c.Arguments);
        }

        /// <summary>Redraws only the small icons that changed (label, state or a 5% CPU step).</summary>
        private void UpdateImages(List<ConsoleRunner> runners)
        {
            var keys = new List<string>();
            foreach (ConsoleRunner r in runners)
            {
                keys.Add(r.EffectiveLabel + "|" + r.State + "|" + (int)(r.CpuPercent / 5));
            }

            if (_imageKeys == null || _imageKeys.Count != keys.Count)
            {
                imageList.Images.Clear();
                foreach (ConsoleRunner r in runners)
                {
                    using (Bitmap bmp = TrayIconRenderer.Render(16, r.EffectiveLabel, r.State, r.CpuPercent, true))
                    {
                        imageList.Images.Add(bmp);
                    }
                }

                _imageKeys = keys;
                return;
            }

            for (int i = 0; i < keys.Count; i++)
            {
                if (keys[i] == _imageKeys[i])
                {
                    continue;
                }

                ConsoleRunner r = runners[i];
                using (Bitmap bmp = TrayIconRenderer.Render(16, r.EffectiveLabel, r.State, r.CpuPercent, true))
                {
                    imageList.Images[i] = bmp;
                }

                _imageKeys[i] = keys[i];
                if (i < listApps.Items.Count)
                {
                    listApps.RedrawItems(i, i, true);
                }
            }
        }

        private void UpdateButtons()
        {
            ConsoleRunner r = Selected;
            bool has = r != null;
            bool running = has && r.IsRunning;
            tsbEdit.Enabled = has;
            tsbClone.Enabled = has;
            tsbRemove.Enabled = has;
            tsbStart.Enabled = has && !running;
            tsbStop.Enabled = running || (has && r.State == RunnerState.RestartPending);
            tsbRestart.Enabled = running;
            tsbPause.Enabled = running;
            tsbPause.Text = has && r.State == RunnerState.Paused ? "▶ Resume" : "⏸ Pause";
            tsbConsole.Enabled = has;
            tsbUp.Enabled = has && listApps.SelectedIndices[0] > 0;
            tsbDown.Enabled = has && listApps.SelectedIndices[0] < listApps.Items.Count - 1;
        }

        private void SelectRunner(ConsoleRunner runner)
        {
            foreach (ListViewItem item in listApps.Items)
            {
                if (item.Tag == runner)
                {
                    item.Selected = true;
                    item.Focused = true;
                    item.EnsureVisible();
                }
            }
        }

        // =====================================================================
        // Events
        // =====================================================================

        // =====================================================================
        // Close (X) button: short click = hide to the tray, hold 1.5 s = exit WinConsolesToTray
        // (see CloseButtonHold)
        // =====================================================================

        private CloseButtonHold _closeHold;

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }

        private void listApps_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void listApps_DoubleClick(object sender, EventArgs e)
        {
            if (Selected != null)
            {
                _context.ShowConsole(Selected);
            }
        }

        private void listApps_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.V && e.Control)
            {
                // Ctrl+V: add an app from a copied "C:\dir>command" line
                e.SuppressKeyPress = true;
                tsbAdd_Click(sender, EventArgs.Empty);
                return;
            }

            if (Selected == null)
            {
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                _context.ShowConsole(Selected);
            }
            else if (e.KeyCode == Keys.Delete)
            {
                _context.RemoveApp(Selected, this);
                RefreshList();
            }
            else if (e.KeyCode == Keys.F2)
            {
                _context.EditApp(Selected, this);
            }
            else if (e.KeyCode == Keys.D && e.Control)
            {
                e.SuppressKeyPress = true;
                CloneSelected();
            }
        }

        private void listApps_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void listApps_DragDrop(object sender, DragEventArgs e)
        {
            var files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null)
            {
                return;
            }

            foreach (string f in files)
            {
                if (File.Exists(f) || Directory.Exists(f))
                {
                    _context.NewApp(this, f);
                }
            }

            RefreshList();
        }

        private void tsbAdd_Click(object sender, EventArgs e)
        {
            _context.NewApp(this, null);
            RefreshList();
            if (listApps.Items.Count > 0)
            {
                listApps.Items[listApps.Items.Count - 1].Selected = true;
            }
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            if (Selected != null)
            {
                _context.EditApp(Selected, this);
                RefreshList();
            }
        }

        private void tsbClone_Click(object sender, EventArgs e)
        {
            CloneSelected();
        }

        private void CloneSelected()
        {
            if (Selected == null)
            {
                return;
            }

            ConsoleRunner copy = _context.CloneApp(Selected, this);
            _imageKeys = null;
            RefreshList();
            if (copy != null)
            {
                SelectRunner(copy);
            }
        }

        private void tsbRemove_Click(object sender, EventArgs e)
        {
            if (Selected != null)
            {
                _context.RemoveApp(Selected, this);
                RefreshList();
            }
        }

        private void tsbStart_Click(object sender, EventArgs e)
        {
            if (Selected != null)
            {
                Selected.Start();
            }
        }

        private void tsbStop_Click(object sender, EventArgs e)
        {
            if (Selected != null)
            {
                Selected.Stop();
            }
        }

        private void tsbRestart_Click(object sender, EventArgs e)
        {
            if (Selected != null)
            {
                Selected.Restart();
            }
        }

        private void tsbPause_Click(object sender, EventArgs e)
        {
            if (Selected != null)
            {
                Selected.TogglePause();
            }
        }

        private void tsbConsole_Click(object sender, EventArgs e)
        {
            if (Selected != null)
            {
                _context.ShowConsole(Selected);
            }
        }

        private void tsbUp_Click(object sender, EventArgs e)
        {
            MoveSelected(-1, ShiftDown);
        }

        private void tsbDown_Click(object sender, EventArgs e)
        {
            MoveSelected(1, ShiftDown);
        }

        private static bool ShiftDown
        {
            get { return (Control.ModifierKeys & Keys.Shift) == Keys.Shift; }
        }

        /// <param name="toEnd">Shift held: move to the top / to the bottom.</param>
        private void MoveSelected(int delta, bool toEnd)
        {
            ConsoleRunner r = Selected;
            if (r == null)
            {
                return;
            }

            if (toEnd)
            {
                _context.MoveAppTo(r, delta < 0 ? 0 : int.MaxValue);
            }
            else
            {
                _context.MoveApp(r, delta);
            }

            // only the rows whose icon changed are redrawn (see UpdateImages)
            RefreshList();
            SelectRunner(r);
        }

        private bool _moveToEndShown;

        /// <summary>While Shift is held, ▲/▼ become "move to top" / "move to bottom".</summary>
        private void UpdateMoveButtons()
        {
            bool shift = ShiftDown && ContainsFocus;
            if (shift == _moveToEndShown)
            {
                return;
            }

            _moveToEndShown = shift;
            tsbUp.Text = shift ? "▲▲" : "▲";
            tsbDown.Text = shift ? "▼▼" : "▼";
            tsbUp.ToolTipText = shift ? "Move to the top (Shift)" : "Move up (also changes the order of tray icons). Shift: to the top";
            tsbDown.ToolTipText = shift ? "Move to the bottom (Shift)" : "Move down. Shift: to the bottom";
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            UpdateMoveButtons();
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            UpdateMoveButtons();
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            UpdateMoveButtons();
        }

        private void tsbStartAll_HoldCompleted(object sender, EventArgs e)
        {
            _context.StartAll();
        }

        private void tsbStopAll_HoldCompleted(object sender, EventArgs e)
        {
            _context.StopAll();
        }

        private void chkAutorun_Click(object sender, EventArgs e)
        {
            _context.SetAutorun(chkAutorun.Checked, this);
            LoadGlobalSettings();
        }

        private void chkRestore_Click(object sender, EventArgs e)
        {
            _context.Settings.RestoreRunningApps = chkRestore.Checked;
            _context.SaveSettings();
        }

        private void chkManagerIcon_Click(object sender, EventArgs e)
        {
            _context.SetManagerIconVisible(chkManagerIcon.Checked);
        }

        private void chkNotify_Click(object sender, EventArgs e)
        {
            _context.Settings.NotifyOnInput = chkNotify.Checked;
            _context.Settings.NotifyOnCrash = chkNotify.Checked;
            _context.SaveSettings();
        }

        private void chkStoppedIcons_Click(object sender, EventArgs e)
        {
            _context.SetShowStoppedIcons(chkStoppedIcons.Checked);
        }

        private void chkColors_Click(object sender, EventArgs e)
        {
            _context.Settings.AskAppsForColors = chkColors.Checked;
            _context.SaveSettings();
        }

        private void chkKeepOutput_Click(object sender, EventArgs e)
        {
            _context.Settings.KeepPreviousOutput = chkKeepOutput.Checked;
            _context.SaveSettings();
        }

        private void chkShowOnStart_Click(object sender, EventArgs e)
        {
            _context.Settings.OpenWindowOnStart = chkShowOnStart.Checked;
            _context.SaveSettings();
        }

        private void lnkLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ButtonActions.Open(LicenseText.Url);
        }

        private LinkLabel[] CommunityLinks
        {
            get { return new[] { lnkPatreon, lnkTelegram, lnkWhatsApp, lnkReleases, lnkDiscussions }; }
        }

        private Label[] CommunityLabels
        {
            get { return new[] { lblPatreon, lblTelegram, lblWhatsApp, lblReleases, lblDiscussions }; }
        }

        /// <summary>Donate &amp; community tab: every link keeps its address in Tag. Left click opens it in the browser.</summary>
        private void lnkCommunity_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            string url = ((Control)sender).Tag as string;
            if (!string.IsNullOrEmpty(url))
            {
                ButtonActions.Open(url);
            }
        }

        private string _communityMenuUrl;

        private void ctxCommunity_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Control source = ctxCommunity.SourceControl;
            _communityMenuUrl = source != null ? source.Tag as string : null;
            if (string.IsNullOrEmpty(_communityMenuUrl))
            {
                e.Cancel = true;
                return;
            }

            tsmiCommunityUrl.Text = _communityMenuUrl;
        }

        private void tsmiCommunityCopy_Click(object sender, EventArgs e)
        {
            ButtonActions.CopyText(_communityMenuUrl);
        }

        private void tsmiCommunityOpen_Click(object sender, EventArgs e)
        {
            ButtonActions.Open(_communityMenuUrl);
        }

        /// <summary>
        /// Lays the tab out from top to bottom: the descriptions wrap at word boundaries to the tab's width,
        /// and the tab scrolls vertically when the window is too low.
        /// </summary>
        private void tabPageCommunity_Resize(object sender, EventArgs e)
        {
            LayoutCommunityTab();
        }

        private void LayoutCommunityTab()
        {
            TabPage page = tabPageCommunity;
            int left = lblCommunityIntro.Left;
            int width = Math.Max(150, page.ClientSize.Width - left - SystemInformation.VerticalScrollBarWidth - 8);
            int y = page.AutoScrollPosition.Y + 16;
            y = PlaceWrapped(lblCommunityIntro, y, width) + 20;
            LinkLabel[] links = CommunityLinks;
            Label[] labels = CommunityLabels;
            for (int i = 0; i < links.Length; i++)
            {
                y = PlaceWrapped(links[i], y, width) + 4;
                y = PlaceWrapped(labels[i], y, Math.Max(100, width - (labels[i].Left - left))) + 22;
            }
        }

        private void btnArrangeFrame_Click(object sender, EventArgs e)
        {
            _context.ArrangeWindows(ArrangeArea.MainWindow);
        }

        private void btnArrangeDisplay_Click(object sender, EventArgs e)
        {
            _context.ArrangeWindows(ArrangeArea.ThisDisplay);
        }

        private void btnArrangeAll_Click(object sender, EventArgs e)
        {
            _context.ArrangeWindows(ArrangeArea.AllDisplays);
        }

        private void tabPageWindows_Resize(object sender, EventArgs e)
        {
            LayoutWindowsTab();
        }

        /// <summary>Windows tab: the texts wrap to the tab's width, and the tab scrolls when needed.</summary>
        private void LayoutWindowsTab()
        {
            int width = Math.Max(150, tabPageWindows.ClientSize.Width - lblArrangeIntro.Left - SystemInformation.VerticalScrollBarWidth - 8);
            int y = PlaceWrapped(lblArrangeIntro, tabPageWindows.AutoScrollPosition.Y + 16, width) + 16;
            Button[] buttons = { btnArrangeFrame, btnArrangeDisplay, btnArrangeAll };
            Label[] labels = { lblArrangeFrame, lblArrangeDisplay, lblArrangeAll };
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Top = y;
                y = PlaceWrapped(labels[i], buttons[i].Bottom + 4, width) + 18;
            }
        }

        private void tabPageAbout_Resize(object sender, EventArgs e)
        {
            LayoutAboutTab();
        }

        /// <summary>About tab: the text wraps to the tab's width, the GitHub link goes under it, and the tab scrolls when needed.</summary>
        private void LayoutAboutTab()
        {
            TabPage page = tabPageAbout;
            int width = Math.Max(150, page.ClientSize.Width - lblAbout.Left - SystemInformation.VerticalScrollBarWidth - 8);
            int y = page.AutoScrollPosition.Y;
            lblAppName.Top = y + 12;
            lblVersion.Top = lblAppName.Bottom + 4;
            y = PlaceWrapped(lblAbout, lblVersion.Bottom + 13, width) + 10;
            lnkGitHub.Top = y;
        }

        /// <summary>Gives a label the height its text needs when wrapped at word boundaries to <paramref name="width"/>.</summary>
        private static int PlaceWrapped(Label label, int top, int width)
        {
            label.AutoSize = false;
            Size need = label.GetPreferredSize(new Size(width, 0));
            label.Bounds = new Rectangle(label.Left, top, Math.Min(width, need.Width), need.Height);
            return label.Bottom;
        }

        private void lnkGitHub_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ButtonActions.Open(LicenseText.RepositoryUrl);
        }

        /// <summary>Shows the Apps tab (e.g. before the Add dialog opened from Explorer).</summary>
        public void ShowAppsPage()
        {
            tabMain.SelectedTab = tabPageApps;
        }

        // =====================================================================
        // Explorer menu
        // =====================================================================

        private void UpdateMenuStatus()
        {
            string command;
            ExplorerMenuState state;
            try
            {
                state = ShellIntegration.GetState(out command);
            }
            catch (Exception ex)
            {
                lblMenuStatus.Text = "Cannot read the registry: " + ex.Message;
                return;
            }

            switch (state)
            {
                case ExplorerMenuState.RightClick:
                    lblMenuStatus.Text = "\u2714 Now: in the right-click menu.";
                    break;
                case ExplorerMenuState.ShiftRightClick:
                    lblMenuStatus.Text = "\u2714 Now: in the Shift+right-click menu.";
                    break;
                case ExplorerMenuState.Partial:
                    lblMenuStatus.Text = "\u26A0 Now: only some of the menu items are there (added by an older version). Add it again to get all of them.";
                    break;
                case ExplorerMenuState.OtherExe:
                    lblMenuStatus.Text = "\u26A0 Now: in the menu, but for another WinConsolesToTray.exe:\r\n" + command + "\r\nAdd it again to use this one.";
                    break;
                default:
                    lblMenuStatus.Text = "Now: not in the menu.";
                    break;
            }

            btnMenuRemove.Enabled = state != ExplorerMenuState.NotInstalled;
        }

        private void ChangeMenu(Action change)
        {
            try
            {
                change();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Program.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            UpdateMenuStatus();
        }

        private void btnMenuAdd_Click(object sender, EventArgs e)
        {
            ChangeMenu(() => ShellIntegration.Install(false));
        }

        private void btnMenuAddShift_Click(object sender, EventArgs e)
        {
            ChangeMenu(() => ShellIntegration.Install(true));
        }

        private void btnMenuRemove_Click(object sender, EventArgs e)
        {
            ChangeMenu(ShellIntegration.Remove);
        }

        private void btnMakeRegFiles_Click(object sender, EventArgs e)
        {
            try
            {
                string folder = ShellIntegration.WriteRegFiles();
                UpdateFolderLinks();
                ButtonActions.OpenFolder(folder);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Program.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lnkRegFolder_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenTempFolder();
        }

        // =====================================================================
        // Folder links (Settings tab and .reg section)
        // =====================================================================

        /// <summary>
        /// The temp folder exists only after something was written there (.reg files, requests from Explorer),
        /// so its links are enabled only then. Checked when a tab is opened and when the window gets focus.
        /// </summary>
        private void UpdateFolderLinks()
        {
            string exe = System.IO.Path.GetFileName(Application.ExecutablePath);
            lnkExeFolder.Text = "Open the folder of " + exe;
            bool tempExists = System.IO.Directory.Exists(AppTempFolder.Folder);
            string tempText = tempExists ? "Open temp folder (" + AppTempFolder.Folder + ")" : "Open temp folder (does not exist now)";
            if (lnkTempFolder.Text != tempText)
            {
                lnkTempFolder.Text = tempText;
                lnkRegFolder.Text = tempText;
            }

            lnkTempFolder.Enabled = tempExists;
            lnkRegFolder.Enabled = tempExists;
        }

        private void OpenTempFolder()
        {
            if (System.IO.Directory.Exists(AppTempFolder.Folder))
            {
                ButtonActions.OpenFolder(AppTempFolder.Folder);
            }

            UpdateFolderLinks();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_context == null)
            {
                return;
            }

            UpdateFolderLinks();
            if (tabMain.SelectedTab == tabPageExplorer)
            {
                UpdateMenuStatus();
            }
        }

        private void MainForm_Activated(object sender, EventArgs e)
        {
            if (_context != null)
            {
                UpdateFolderLinks();
            }
        }

        private void lnkExeFolder_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Explorer opens the folder with the exe selected
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", "/select,\"" + Application.ExecutablePath + "\"") { UseShellExecute = true });
        }

        private void lnkTempFolder_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenTempFolder();
        }

        private void lnkFolder_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ButtonActions.OpenFolder(SettingsStore.Folder);
        }

        private void lnkAdmin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _context.RestartElevated();
        }
    }
}

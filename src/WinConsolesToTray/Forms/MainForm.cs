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
                    string[] cells =
                    {
                        r.DisplayName,
                        r.EffectiveLabel.Replace("\n", " "),
                        r.StateText,
                        r.IsRunning ? r.CpuPercent.ToString("0.0") + "%" : "",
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
        // =====================================================================

        private const int WM_NCHITTEST = 0x0084;
        private const int WM_NCLBUTTONDOWN = 0x00A1;
        private const int WM_NCLBUTTONDBLCLK = 0x00A3;
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_CAPTURECHANGED = 0x0215;
        private const int HTCLOSE = 20;

        private HoldProgress _closeHold;
        private HoldOverlayForm _closeOverlay;
        private bool _closePressed;
        private bool _closeCompleted;

        protected override void WndProc(ref Message m)
        {
            if (_context != null)
            {
                if ((m.Msg == WM_NCLBUTTONDOWN || m.Msg == WM_NCLBUTTONDBLCLK) && m.WParam.ToInt64() == HTCLOSE)
                {
                    BeginCloseHold();
                    return;
                }

                if (_closePressed)
                {
                    if (m.Msg == WM_MOUSEMOVE)
                    {
                        if (IsOverCloseButton())
                        {
                            _closeHold.Press();
                        }
                        else
                        {
                            _closeHold.Pause();
                        }
                    }
                    else if (m.Msg == WM_LBUTTONUP)
                    {
                        EndCloseHold(true);
                        return;
                    }
                    else if (m.Msg == WM_CAPTURECHANGED)
                    {
                        EndCloseHold(false);
                    }
                }
            }

            base.WndProc(ref m);
        }

        private void BeginCloseHold()
        {
            if (_closeHold == null)
            {
                _closeHold = new HoldProgress();
                _closeHold.Changed += (s, e) =>
                {
                    if (_closeOverlay != null && _closeOverlay.Visible)
                    {
                        _closeOverlay.Invalidate();
                    }
                };
                _closeHold.Completed += (s, e) => _closeCompleted = true;
                _closeHold.Finished += CloseHold_Finished;
            }

            if (_closeOverlay == null || _closeOverlay.IsDisposed)
            {
                _closeOverlay = new HoldOverlayForm { Hold = _closeHold, ProgressColor = Color.FromArgb(210, 40, 40) };
            }

            _closePressed = true;
            _closeCompleted = false;
            Capture = true;
            _closeOverlay.Bounds = CloseButtonScreenRect();
            if (!_closeOverlay.Visible)
            {
                _closeOverlay.Show(this);
            }

            _closeHold.Press();
        }

        private void EndCloseHold(bool released)
        {
            if (!_closePressed)
            {
                return;
            }

            _closePressed = false;
            bool shortClick = released && !_closeCompleted && IsOverCloseButton();
            if (Capture)
            {
                Capture = false;
            }

            _closeHold.Release();
            if (shortClick)
            {
                // a normal click: just hide to the tray
                _closeOverlay.Hide();
                Hide();
            }
        }

        private void CloseHold_Finished(object sender, EventArgs e)
        {
            if (_closeOverlay != null && !_closeOverlay.IsDisposed)
            {
                _closeOverlay.Hide();
            }

            if (_closeCompleted)
            {
                _closeCompleted = false;
                _context.ExitApplication(false);
            }
        }

        private bool IsOverCloseButton()
        {
            Point p = Cursor.Position;
            var lParam = new IntPtr(((p.Y & 0xFFFF) << 16) | (p.X & 0xFFFF));
            return NativeMethods.SendMessage(Handle, WM_NCHITTEST, IntPtr.Zero, lParam).ToInt64() == HTCLOSE;
        }

        /// <summary>Screen rectangle of the title bar's X button.</summary>
        private Rectangle CloseButtonScreenRect()
        {
            NativeMethods.RECT window;
            NativeMethods.GetWindowRect(Handle, out window);
            try
            {
                NativeMethods.RECT buttons;
                if (NativeMethods.DwmGetWindowAttribute(Handle, NativeMethods.DWMWA_CAPTION_BUTTON_BOUNDS, out buttons, System.Runtime.InteropServices.Marshal.SizeOf(typeof(NativeMethods.RECT))) == 0
                    && buttons.Right > buttons.Left && buttons.Bottom > buttons.Top)
                {
                    int count = MinimizeBox || MaximizeBox ? 3 : 1;
                    int w = (buttons.Right - buttons.Left) / count;
                    return new Rectangle(window.Left + buttons.Right - w, window.Top + buttons.Top, w, buttons.Bottom - buttons.Top);
                }
            }
            catch (DllNotFoundException)
            {
                // no DWM
            }

            Size size = SystemInformation.CaptionButtonSize;
            int border = Math.Max(0, ((window.Right - window.Left) - ClientSize.Width) / 2);
            return new Rectangle(window.Right - border - size.Width, window.Top + border, size.Width, size.Height);
        }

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
            MoveSelected(-1);
        }

        private void tsbDown_Click(object sender, EventArgs e)
        {
            MoveSelected(1);
        }

        private void MoveSelected(int delta)
        {
            ConsoleRunner r = Selected;
            if (r == null)
            {
                return;
            }

            _context.MoveApp(r, delta);
            _imageKeys = null;
            RefreshList();
            SelectRunner(r);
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

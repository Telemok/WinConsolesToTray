// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>Add / edit one console app.</summary>
    public partial class AppEditForm : Form
    {
        private static readonly RunnerState[] PreviewStates =
        {
            RunnerState.Running, RunnerState.WaitingInput, RunnerState.Paused, RunnerState.Exited, RunnerState.Failed
        };

        private static readonly double[] PreviewCpu = { 0, 2, 25, 90 };

        private readonly AppConfig _config;
        private int _previewStep;
        private Bitmap _preview;

        public AppEditForm()
        {
            // for the Visual Studio designer
            InitializeComponent();
        }

        public AppEditForm(AppConfig config, bool isNew)
            : this()
        {
            _config = config;
            Text = isNew ? "Add console app" : "Settings — " + (string.IsNullOrEmpty(config.Name) ? config.Command : config.Name);
            chkStartNow.Visible = isNew;
            LoadFields();

            // A new, empty app: take "C:\dir>command" from the clipboard if it is there.
            if (isNew && string.IsNullOrWhiteSpace(config.Command) && string.IsNullOrWhiteSpace(config.WorkingDirectory) && FillFromClipboard(false))
            {
                Text = "Add console app \u2014 filled from the clipboard";
            }
        }

        /// <summary>The edited settings (after OK).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AppConfig Result { get; private set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool StartNow
        {
            get { return chkStartNow.Checked; }
        }

        private void LoadFields()
        {
            txtName.Text = _config.Name;
            txtCommand.Text = _config.Command;
            txtArguments.Text = _config.Arguments;
            txtWorkDir.Text = _config.WorkingDirectory;
            cboShell.SelectedIndex = (int)_config.Shell;
            cboMode.SelectedIndex = (int)_config.Mode;
            cboEncoding.Text = string.IsNullOrEmpty(_config.Encoding) ? "utf-8" : _config.Encoding;
            txtLabel.Text = _config.Label;
            chkAutostart.Checked = _config.Autostart;
            chkRestart.Checked = _config.RestartOnCrash;
            chkShowIcon.Checked = _config.ShowTrayIcon;
            chkFixedFolder.Checked = _config.FixedFolder;
            UpdateFixedFolderFields();
            txtDirectives.Text = (_config.ExtraDirectives ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n");
            txtScript.Text = (_config.Script ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n");
            if (!string.IsNullOrWhiteSpace(_config.ExtraDirectives) && string.IsNullOrWhiteSpace(_config.Script))
            {
                tabScript.SelectedTab = tabPageDirectives;
            }
            UpdateInfo();
        }

        private AppConfig ReadFields()
        {
            AppConfig c = _config.Clone();
            c.Name = txtName.Text.Trim();
            c.Command = txtCommand.Text.Trim();
            c.Arguments = txtArguments.Text.Trim();
            c.WorkingDirectory = txtWorkDir.Text.Trim();
            c.Shell = (ShellKind)Math.Max(0, cboShell.SelectedIndex);
            c.Mode = (RunMode)Math.Max(0, cboMode.SelectedIndex);
            c.Encoding = cboEncoding.Text.Trim();
            c.Label = txtLabel.Text;
            c.Autostart = chkAutostart.Checked;
            c.RestartOnCrash = chkRestart.Checked;
            c.ShowTrayIcon = chkShowIcon.Checked;
            c.FixedFolder = chkFixedFolder.Checked;
            c.ExtraDirectives = txtDirectives.Text.Replace("\r\n", "\n");
            c.Script = txtScript.Text.Replace("\r\n", "\n");
            return c;
        }

        /// <summary>Shows what will be started and what the script's directives say; redraws the preview.</summary>
        private void UpdateInfo()
        {
            if (_config == null)
            {
                return;
            }

            AppConfig c = ReadFields();
            ScriptDirectives d = ScriptDirectives.ForApp(c);
            var sb = new StringBuilder();
            string script = CommandBuilder.ResolveScriptPath(c);
            if (c.FixedFolder)
            {
                string folder = CommandBuilder.FixedFolderPath(c);
                sb.Append(folder.Length == 0 ? "\u26A0 Choose the tool folder in \"Working directory\". "
                    : !System.IO.Directory.Exists(folder) ? "\u26A0 Folder not found: " + folder + ". "
                    : "Fixed-folder console: cmd in " + folder + " (also first in PATH for this console). Up/Down: last 255 commands typed there. ");
            }
            else if (CommandBuilder.IsInlineScript(c))
            {
                sb.Append("Built-in script. ");
            }
            else if (c.Command.Length == 0)
            {
                sb.Append("Interactive shell (no command, no script). ");
            }
            else if (!string.IsNullOrWhiteSpace(c.Script))
            {
                sb.Append("\u26A0 The built-in script is not used because Command is set. ");
            }
            else if (script == null && (c.Command.EndsWith(".bat", StringComparison.OrdinalIgnoreCase) || c.Command.EndsWith(".ps1", StringComparison.OrdinalIgnoreCase) || c.Command.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase)))
            {
                sb.Append("⚠ File not found. ");
            }

            sb.Append("Runs with: " + CommandBuilder.EffectiveShell(c, d) + ", " + (CommandBuilder.EffectiveMode(c, d) == RunMode.Captured ? "captured" : "hidden window"));
            if (d.NeedsRealConsole && c.Mode == RunMode.Auto)
            {
                sb.Append(" (script uses timeout/choice)");
            }

            sb.Append(". Directives found: " + d.DirectiveCount);
            if (!string.IsNullOrEmpty(d.Label))
            {
                sb.Append(", label \"" + d.Label.Replace("\n", "\\n") + "\"");
            }

            if (d.Buttons.Count > 0)
            {
                sb.Append(", " + d.Buttons.Count + " button(s)");
            }

            if (d.TextBoxes.Count > 0)
            {
                sb.Append(", " + d.TextBoxes.Count + " text box(es)");
            }

            sb.Append('.');
            if (d.Warnings.Count > 0)
            {
                sb.Append("\n⚠ " + string.Join("; ", d.Warnings.ToArray()));
            }

            lblScriptInfo.Text = sb.ToString();

            string label = !string.IsNullOrWhiteSpace(c.Label)
                ? ScriptDirectives.UnescapeLabel(c.Label)
                : (!string.IsNullOrWhiteSpace(d.Label) ? d.Label : ConsoleRunner.AutoLabel(!string.IsNullOrWhiteSpace(c.Name) ? c.Name : (script != null ? Path.GetFileNameWithoutExtension(script) : c.Command)));
            RunnerState state = PreviewStates[_previewStep % PreviewStates.Length];
            double cpu = PreviewCpu[(_previewStep / PreviewStates.Length) % PreviewCpu.Length];
            int size = Math.Max(16, SystemInformation.SmallIconSize.Width);
            int zoom = Math.Max(1, (picPreview.ClientSize.Width - 4) / size);
            Bitmap old = _preview;
            _preview = TrayIconRenderer.RenderPreview(size, zoom, label, state, cpu);
            picPreview.Image = _preview;
            if (old != null)
            {
                old.Dispose();
            }

            toolTip.SetToolTip(picPreview, "Preview: " + state + ", CPU " + cpu + "%. Click for other states.");
        }

        /// <summary>Fills the folder and command from a copied prompt line. Returns false if the clipboard has none.</summary>
        private bool FillFromClipboard(bool showMessage)
        {
            string text = null;
            try
            {
                if (Clipboard.ContainsText())
                {
                    text = Clipboard.GetText();
                }
            }
            catch (Exception)
            {
                // clipboard busy
            }

            PromptLineParser.Result r;
            if (!PromptLineParser.TryParse(text, out r))
            {
                if (showMessage)
                {
                    MessageBox.Show(this,
                        "The clipboard has no line like\n\n    C:\\projects\\site>npx serve\n    PS C:\\projects\\site> npm run dev\n\nCopy the line (prompt and command) from a cmd or PowerShell window and try again.",
                        Program.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                return false;
            }

            string oldAutoName = AutoName(txtCommand.Text);
            txtWorkDir.Text = r.WorkingDirectory;
            txtCommand.Text = r.Command;
            txtArguments.Text = "";
            cboShell.SelectedIndex = r.Shell == ShellKind.PowerShell ? (int)ShellKind.PowerShell : (int)ShellKind.Auto;
            if (string.IsNullOrWhiteSpace(txtName.Text) || txtName.Text == oldAutoName)
            {
                txtName.Text = r.SuggestedName;
            }

            return true;
        }

        private static string AutoName(string command)
        {
            PromptLineParser.Result r = new PromptLineParser.Result { Command = command ?? "" };
            return r.SuggestedName;
        }

        private void btnFromClipboard_Click(object sender, EventArgs e)
        {
            FillFromClipboard(true);
        }

        private void chkFixedFolder_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFixedFolderFields();
            UpdateInfo();
        }

        /// <summary>A fixed-folder console needs only a name, a folder and a label.</summary>
        private void UpdateFixedFolderFields()
        {
            bool ff = chkFixedFolder.Checked;
            txtCommand.Enabled = !ff;
            btnBrowseCommand.Enabled = !ff;
            txtArguments.Enabled = !ff;
            cboShell.Enabled = !ff;
            cboMode.Enabled = !ff;
            txtScript.Enabled = !ff;
            btnFromClipboard.Enabled = !ff;
            lblWorkDir.Text = ff ? "Tool folder:" : "Working directory:";
        }

        private void AnyField_Changed(object sender, EventArgs e)
        {
            UpdateInfo();
        }

        private void picPreview_Click(object sender, EventArgs e)
        {
            _previewStep++;
            UpdateInfo();
        }

        private void btnBrowseCommand_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Choose a console app or script";
                dlg.Filter = "Scripts and programs (*.bat;*.cmd;*.ps1;*.exe)|*.bat;*.cmd;*.ps1;*.exe|All files (*.*)|*.*";
                string current = CommandBuilder.ResolveScriptPath(ReadFields());
                if (current != null)
                {
                    dlg.InitialDirectory = Path.GetDirectoryName(current);
                }

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    string wd, command;
                    CommandBuilder.SplitFileIntoFolderAndCommand(dlg.FileName, txtWorkDir.Text, out wd, out command);
                    txtWorkDir.Text = wd;
                    txtCommand.Text = command;
                    if (string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        txtName.Text = Path.GetFileNameWithoutExtension(dlg.FileName);
                    }
                }
            }
        }

        private void btnBrowseWorkDir_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.SelectedPath = txtWorkDir.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtWorkDir.Text = dlg.SelectedPath;
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            AppConfig c = ReadFields();
            if (c.FixedFolder && CommandBuilder.FixedFolderPath(c).Length == 0)
            {
                MessageBox.Show(this, "Choose the tool folder (Working directory) for the fixed-folder console.", Program.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtWorkDir.Focus();
                return;
            }

            if (c.FixedFolder && c.Name.Length == 0)
            {
                c.Name = System.IO.Path.GetFileName(CommandBuilder.FixedFolderPath(c));
            }

            if (c.Name.Length == 0)
            {
                string script = CommandBuilder.ResolveScriptPath(c);
                c.Name = script != null ? Path.GetFileNameWithoutExtension(script)
                    : c.Command.Length > 0 ? c.Command
                    : CommandBuilder.IsInlineScript(c) ? "Script"
                    : c.Shell == ShellKind.PowerShell || c.Shell == ShellKind.Pwsh ? "PowerShell" : "cmd";
            }

            Result = c;
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            picPreview.Image = null;
            if (_preview != null)
            {
                _preview.Dispose();
                _preview = null;
            }

            base.OnFormClosed(e);
        }
    }
}

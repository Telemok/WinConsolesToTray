// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

namespace WinConsolesToTray
{
    partial class AppEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnFromClipboard = new System.Windows.Forms.Button();
            this.lblCommand = new System.Windows.Forms.Label();
            this.txtCommand = new System.Windows.Forms.TextBox();
            this.btnBrowseCommand = new System.Windows.Forms.Button();
            this.lblArguments = new System.Windows.Forms.Label();
            this.txtArguments = new System.Windows.Forms.TextBox();
            this.lblWorkDir = new System.Windows.Forms.Label();
            this.txtWorkDir = new System.Windows.Forms.TextBox();
            this.btnBrowseWorkDir = new System.Windows.Forms.Button();
            this.lblShell = new System.Windows.Forms.Label();
            this.cboShell = new System.Windows.Forms.ComboBox();
            this.lblMode = new System.Windows.Forms.Label();
            this.cboMode = new System.Windows.Forms.ComboBox();
            this.lblEncoding = new System.Windows.Forms.Label();
            this.cboEncoding = new System.Windows.Forms.ComboBox();
            this.lblLabel = new System.Windows.Forms.Label();
            this.txtLabel = new System.Windows.Forms.TextBox();
            this.lblLabelHint = new System.Windows.Forms.Label();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.chkAutostart = new System.Windows.Forms.CheckBox();
            this.chkRestart = new System.Windows.Forms.CheckBox();
            this.chkShowIcon = new System.Windows.Forms.CheckBox();
            this.chkFixedFolder = new System.Windows.Forms.CheckBox();
            this.tabScript = new System.Windows.Forms.TabControl();
            this.tabPageScript = new System.Windows.Forms.TabPage();
            this.lblScriptHint = new System.Windows.Forms.Label();
            this.txtScript = new System.Windows.Forms.TextBox();
            this.tabPageDirectives = new System.Windows.Forms.TabPage();
            this.lblDirectives = new System.Windows.Forms.Label();
            this.txtDirectives = new System.Windows.Forms.TextBox();
            this.lblScriptInfo = new System.Windows.Forms.Label();
            this.chkStartNow = new System.Windows.Forms.CheckBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.tabScript.SuspendLayout();
            this.tabPageScript.SuspendLayout();
            this.tabPageDirectives.SuspendLayout();
            this.SuspendLayout();
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 15);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(42, 15);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            //
            // txtName
            //
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Location = new System.Drawing.Point(130, 12);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(398, 23);
            this.txtName.TabIndex = 1;
            this.toolTip.SetToolTip(this.txtName, "Shown in menus and tooltips. Empty = file name.");
            this.txtName.TextChanged += new System.EventHandler(this.AnyField_Changed);
            //
            // btnFromClipboard
            //
            this.btnFromClipboard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFromClipboard.Location = new System.Drawing.Point(534, 11);
            this.btnFromClipboard.Name = "btnFromClipboard";
            this.btnFromClipboard.Size = new System.Drawing.Size(94, 25);
            this.btnFromClipboard.TabIndex = 30;
            this.btnFromClipboard.Text = "From clipboard";
            this.toolTip.SetToolTip(this.btnFromClipboard, "Fill the folder and command from a line copied from cmd or PowerShell,\r\nfor example:  C:\\projects\\site>npx serve   or   PS C:\\projects\\site> npm run dev");
            this.btnFromClipboard.UseVisualStyleBackColor = true;
            this.btnFromClipboard.Click += new System.EventHandler(this.btnFromClipboard_Click);
            //
            // lblCommand
            //
            this.lblCommand.AutoSize = true;
            this.lblCommand.Location = new System.Drawing.Point(12, 45);
            this.lblCommand.Name = "lblCommand";
            this.lblCommand.Size = new System.Drawing.Size(67, 15);
            this.lblCommand.TabIndex = 2;
            this.lblCommand.Text = "Command:";
            //
            // txtCommand
            //
            this.txtCommand.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCommand.Location = new System.Drawing.Point(130, 42);
            this.txtCommand.Name = "txtCommand";
            this.txtCommand.PlaceholderText = "C:\\apps\\web.bat  or  npm run dev  (empty = interactive shell)";
            this.txtCommand.Size = new System.Drawing.Size(398, 23);
            this.txtCommand.TabIndex = 3;
            this.toolTip.SetToolTip(this.txtCommand, "A .bat / .cmd / .ps1 / .exe file, or a command line. Leave empty for an interactive cmd / PowerShell.");
            this.txtCommand.TextChanged += new System.EventHandler(this.AnyField_Changed);
            //
            // btnBrowseCommand
            //
            this.btnBrowseCommand.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseCommand.Location = new System.Drawing.Point(534, 41);
            this.btnBrowseCommand.Name = "btnBrowseCommand";
            this.btnBrowseCommand.Size = new System.Drawing.Size(94, 25);
            this.btnBrowseCommand.TabIndex = 4;
            this.btnBrowseCommand.Text = "Browse…";
            this.btnBrowseCommand.UseVisualStyleBackColor = true;
            this.btnBrowseCommand.Click += new System.EventHandler(this.btnBrowseCommand_Click);
            //
            // lblArguments
            //
            this.lblArguments.AutoSize = true;
            this.lblArguments.Location = new System.Drawing.Point(12, 75);
            this.lblArguments.Name = "lblArguments";
            this.lblArguments.Size = new System.Drawing.Size(69, 15);
            this.lblArguments.TabIndex = 5;
            this.lblArguments.Text = "Arguments:";
            //
            // txtArguments
            //
            this.txtArguments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtArguments.Location = new System.Drawing.Point(130, 72);
            this.txtArguments.Name = "txtArguments";
            this.txtArguments.Size = new System.Drawing.Size(498, 23);
            this.txtArguments.TabIndex = 6;
            this.txtArguments.TextChanged += new System.EventHandler(this.AnyField_Changed);
            //
            // lblWorkDir
            //
            this.lblWorkDir.AutoSize = true;
            this.lblWorkDir.Location = new System.Drawing.Point(12, 105);
            this.lblWorkDir.Name = "lblWorkDir";
            this.lblWorkDir.Size = new System.Drawing.Size(105, 15);
            this.lblWorkDir.TabIndex = 7;
            this.lblWorkDir.Text = "Working directory:";
            //
            // txtWorkDir
            //
            this.txtWorkDir.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtWorkDir.Location = new System.Drawing.Point(130, 102);
            this.txtWorkDir.Name = "txtWorkDir";
            this.txtWorkDir.PlaceholderText = "(empty = folder of the script)";
            this.txtWorkDir.Size = new System.Drawing.Size(398, 23);
            this.txtWorkDir.TabIndex = 8;
            this.txtWorkDir.TextChanged += new System.EventHandler(this.AnyField_Changed);
            //
            // btnBrowseWorkDir
            //
            this.btnBrowseWorkDir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseWorkDir.Location = new System.Drawing.Point(534, 101);
            this.btnBrowseWorkDir.Name = "btnBrowseWorkDir";
            this.btnBrowseWorkDir.Size = new System.Drawing.Size(94, 25);
            this.btnBrowseWorkDir.TabIndex = 9;
            this.btnBrowseWorkDir.Text = "Browse…";
            this.btnBrowseWorkDir.UseVisualStyleBackColor = true;
            this.btnBrowseWorkDir.Click += new System.EventHandler(this.btnBrowseWorkDir_Click);
            //
            // lblShell
            //
            this.lblShell.AutoSize = true;
            this.lblShell.Location = new System.Drawing.Point(12, 136);
            this.lblShell.Name = "lblShell";
            this.lblShell.Size = new System.Drawing.Size(35, 15);
            this.lblShell.TabIndex = 10;
            this.lblShell.Text = "Shell:";
            //
            // cboShell
            //
            this.cboShell.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShell.FormattingEnabled = true;
            this.cboShell.Items.AddRange(new object[] {
            "Auto (by file type)",
            "cmd",
            "Windows PowerShell",
            "PowerShell 7 (pwsh)",
            "Direct (exe, no shell)"});
            this.cboShell.Location = new System.Drawing.Point(130, 133);
            this.cboShell.Name = "cboShell";
            this.cboShell.Size = new System.Drawing.Size(160, 23);
            this.cboShell.TabIndex = 11;
            this.cboShell.SelectedIndexChanged += new System.EventHandler(this.AnyField_Changed);
            //
            // lblMode
            //
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(300, 136);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(60, 15);
            this.lblMode.TabIndex = 12;
            this.lblMode.Text = "Run mode:";
            //
            // cboMode
            //
            this.cboMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMode.FormattingEnabled = true;
            this.cboMode.Items.AddRange(new object[] {
            "Auto",
            "Captured (output in app)",
            "Hidden console window"});
            this.cboMode.Location = new System.Drawing.Point(368, 133);
            this.cboMode.Name = "cboMode";
            this.cboMode.Size = new System.Drawing.Size(160, 23);
            this.cboMode.TabIndex = 13;
            this.toolTip.SetToolTip(this.cboMode, "Captured: output and input go through WinConsolesToTray (log, links, prompts).\r\nHidden console window: a real console that is hidden; use it for apps that read keys directly (timeout, choice, menus).\r\nAuto: captured, or hidden window if the .bat uses timeout/choice.");
            this.cboMode.SelectedIndexChanged += new System.EventHandler(this.AnyField_Changed);
            //
            // lblEncoding
            //
            this.lblEncoding.AutoSize = true;
            this.lblEncoding.Location = new System.Drawing.Point(12, 166);
            this.lblEncoding.Name = "lblEncoding";
            this.lblEncoding.Size = new System.Drawing.Size(60, 15);
            this.lblEncoding.TabIndex = 14;
            this.lblEncoding.Text = "Encoding:";
            //
            // cboEncoding
            //
            this.cboEncoding.FormattingEnabled = true;
            this.cboEncoding.Items.AddRange(new object[] {
            "utf-8",
            "oem",
            "ansi",
            "866",
            "1251",
            "437"});
            this.cboEncoding.Location = new System.Drawing.Point(130, 163);
            this.cboEncoding.Name = "cboEncoding";
            this.cboEncoding.Size = new System.Drawing.Size(160, 23);
            this.cboEncoding.TabIndex = 15;
            this.toolTip.SetToolTip(this.cboEncoding, "Captured mode only. utf-8 works for most apps (cmd gets chcp 65001).\r\nUse oem if the output has wrong letters.");
            //
            // lblLabel
            //
            this.lblLabel.AutoSize = true;
            this.lblLabel.Location = new System.Drawing.Point(12, 196);
            this.lblLabel.Name = "lblLabel";
            this.lblLabel.Size = new System.Drawing.Size(85, 15);
            this.lblLabel.TabIndex = 16;
            this.lblLabel.Text = "Tray icon label:";
            //
            // txtLabel
            //
            this.txtLabel.Location = new System.Drawing.Point(130, 193);
            this.txtLabel.Name = "txtLabel";
            this.txtLabel.PlaceholderText = "WEB\\n8080";
            this.txtLabel.Size = new System.Drawing.Size(160, 23);
            this.txtLabel.TabIndex = 17;
            this.txtLabel.TextChanged += new System.EventHandler(this.AnyField_Changed);
            //
            // lblLabelHint
            //
            this.lblLabelHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblLabelHint.Location = new System.Drawing.Point(296, 190);
            this.lblLabelHint.Name = "lblLabelHint";
            this.lblLabelHint.Size = new System.Drawing.Size(232, 32);
            this.lblLabelHint.TabIndex = 18;
            this.lblLabelHint.Text = "\\n = new line. Up to 4 letters per line fit (Latin, Cyrillic, digits). Empty = from the script or the name.";
            //
            // picPreview
            //
            this.picPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picPreview.BackColor = System.Drawing.SystemColors.ControlDark;
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.Location = new System.Drawing.Point(534, 133);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(94, 94);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picPreview.TabIndex = 19;
            this.picPreview.TabStop = false;
            this.toolTip.SetToolTip(this.picPreview, "Tray icon preview (zoomed). Click to see other states.");
            this.picPreview.Click += new System.EventHandler(this.picPreview_Click);
            //
            // chkAutostart
            //
            this.chkAutostart.AutoSize = true;
            this.chkAutostart.Location = new System.Drawing.Point(130, 232);
            this.chkAutostart.Name = "chkAutostart";
            this.chkAutostart.Size = new System.Drawing.Size(203, 19);
            this.chkAutostart.TabIndex = 20;
            this.chkAutostart.Text = "Start when WinConsolesToTray starts";
            this.chkAutostart.UseVisualStyleBackColor = true;
            //
            // chkRestart
            //
            this.chkRestart.AutoSize = true;
            this.chkRestart.Location = new System.Drawing.Point(130, 256);
            this.chkRestart.Name = "chkRestart";
            this.chkRestart.Size = new System.Drawing.Size(232, 19);
            this.chkRestart.TabIndex = 21;
            this.chkRestart.Text = "Restart automatically if it fails (exit ≠ 0)";
            this.chkRestart.UseVisualStyleBackColor = true;
            //
            // chkShowIcon
            //
            this.chkShowIcon.AutoSize = true;
            this.chkShowIcon.Checked = true;
            this.chkShowIcon.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowIcon.Location = new System.Drawing.Point(400, 232);
            this.chkShowIcon.Name = "chkShowIcon";
            this.chkShowIcon.Size = new System.Drawing.Size(141, 19);
            this.chkShowIcon.TabIndex = 22;
            this.chkShowIcon.Text = "Own icon in the tray";
            this.chkShowIcon.UseVisualStyleBackColor = true;
            //
            // chkFixedFolder
            //
            this.chkFixedFolder.AutoSize = true;
            this.chkFixedFolder.Location = new System.Drawing.Point(400, 256);
            this.chkFixedFolder.Name = "chkFixedFolder";
            this.chkFixedFolder.Size = new System.Drawing.Size(140, 19);
            this.chkFixedFolder.TabIndex = 31;
            this.chkFixedFolder.Text = "Fixed-folder console";
            this.toolTip.SetToolTip(this.chkFixedFolder, "An interactive cmd that stays in the working directory, e.g. ...\\Android\\Sdk\\platform-tools,\r\nso you can type \"adb devices\" without adding the folder to PATH.\r\nUp/Down offers the last 255 commands typed in that folder.\r\nAfter \"cd\" to another folder, commands are not remembered and a warning is shown.");
            this.chkFixedFolder.UseVisualStyleBackColor = true;
            this.chkFixedFolder.CheckedChanged += new System.EventHandler(this.chkFixedFolder_CheckedChanged);
            //
            // tabScript
            //
            this.tabScript.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabScript.Controls.Add(this.tabPageScript);
            this.tabScript.Controls.Add(this.tabPageDirectives);
            this.tabScript.Location = new System.Drawing.Point(12, 282);
            this.tabScript.Name = "tabScript";
            this.tabScript.SelectedIndex = 0;
            this.tabScript.Size = new System.Drawing.Size(616, 210);
            this.tabScript.TabIndex = 23;
            //
            // tabPageScript
            //
            this.tabPageScript.Controls.Add(this.lblScriptHint);
            this.tabPageScript.Controls.Add(this.txtScript);
            this.tabPageScript.Location = new System.Drawing.Point(4, 24);
            this.tabPageScript.Name = "tabPageScript";
            this.tabPageScript.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageScript.Size = new System.Drawing.Size(608, 182);
            this.tabPageScript.TabIndex = 0;
            this.tabPageScript.Text = "Script (instead of a .bat file)";
            this.tabPageScript.UseVisualStyleBackColor = true;
            //
            // lblScriptHint
            //
            this.lblScriptHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScriptHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblScriptHint.Location = new System.Drawing.Point(6, 5);
            this.lblScriptHint.Name = "lblScriptHint";
            this.lblScriptHint.Size = new System.Drawing.Size(596, 18);
            this.lblScriptHint.TabIndex = 0;
            this.lblScriptHint.Text = "Runs when Command is empty. cmd by default; choose PowerShell above for a PowerShell script.";
            //
            // txtScript
            //
            this.txtScript.AcceptsReturn = true;
            this.txtScript.AcceptsTab = true;
            this.txtScript.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScript.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtScript.Location = new System.Drawing.Point(6, 26);
            this.txtScript.Multiline = true;
            this.txtScript.Name = "txtScript";
            this.txtScript.PlaceholderText = "@echo off\r\nrem WinConsolesToTray label \"WEB\\n8080\"\r\ncd /d C:\\projects\\site\r\nnpx serve -l 8080";
            this.txtScript.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtScript.Size = new System.Drawing.Size(596, 150);
            this.txtScript.TabIndex = 1;
            this.txtScript.WordWrap = false;
            this.txtScript.TextChanged += new System.EventHandler(this.AnyField_Changed);
            //
            // tabPageDirectives
            //
            this.tabPageDirectives.Controls.Add(this.lblDirectives);
            this.tabPageDirectives.Controls.Add(this.txtDirectives);
            this.tabPageDirectives.Location = new System.Drawing.Point(4, 24);
            this.tabPageDirectives.Name = "tabPageDirectives";
            this.tabPageDirectives.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDirectives.Size = new System.Drawing.Size(608, 182);
            this.tabPageDirectives.TabIndex = 1;
            this.tabPageDirectives.Text = "Extra directives";
            this.tabPageDirectives.UseVisualStyleBackColor = true;
            //
            // lblDirectives
            //
            this.lblDirectives.AutoSize = true;
            this.lblDirectives.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDirectives.Location = new System.Drawing.Point(6, 5);
            this.lblDirectives.Name = "lblDirectives";
            this.lblDirectives.Size = new System.Drawing.Size(445, 15);
            this.lblDirectives.TabIndex = 0;
            this.lblDirectives.Text = "One per line; same as \"rem WinConsolesToTray …\" lines in a script:";
            //
            // txtDirectives
            //
            this.txtDirectives.AcceptsReturn = true;
            this.txtDirectives.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDirectives.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDirectives.Location = new System.Drawing.Point(6, 26);
            this.txtDirectives.Multiline = true;
            this.txtDirectives.Name = "txtDirectives";
            this.txtDirectives.PlaceholderText = "button \"Open site\" open \"http://localhost:8080\"\r\nbutton \"Copy URL\" copy \"http://localhost:8080\"\r\ntextbox \"URL\" \"http://localhost:8080\"";
            this.txtDirectives.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDirectives.Size = new System.Drawing.Size(596, 150);
            this.txtDirectives.TabIndex = 1;
            this.txtDirectives.WordWrap = false;
            this.txtDirectives.TextChanged += new System.EventHandler(this.AnyField_Changed);
            //
            // lblScriptInfo
            //
            this.lblScriptInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScriptInfo.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblScriptInfo.Location = new System.Drawing.Point(12, 497);
            this.lblScriptInfo.Name = "lblScriptInfo";
            this.lblScriptInfo.Size = new System.Drawing.Size(616, 48);
            this.lblScriptInfo.TabIndex = 25;
            this.lblScriptInfo.Text = "…";
            //
            // chkStartNow
            //
            this.chkStartNow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkStartNow.AutoSize = true;
            this.chkStartNow.Location = new System.Drawing.Point(12, 559);
            this.chkStartNow.Name = "chkStartNow";
            this.chkStartNow.Size = new System.Drawing.Size(77, 19);
            this.chkStartNow.TabIndex = 26;
            this.chkStartNow.Text = "Start now";
            this.chkStartNow.UseVisualStyleBackColor = true;
            //
            // btnOK
            //
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(434, 555);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(94, 27);
            this.btnOK.TabIndex = 27;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(534, 555);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(94, 27);
            this.btnCancel.TabIndex = 28;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // AppEditForm
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(640, 594);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnFromClipboard);
            this.Controls.Add(this.lblCommand);
            this.Controls.Add(this.txtCommand);
            this.Controls.Add(this.btnBrowseCommand);
            this.Controls.Add(this.lblArguments);
            this.Controls.Add(this.txtArguments);
            this.Controls.Add(this.lblWorkDir);
            this.Controls.Add(this.txtWorkDir);
            this.Controls.Add(this.btnBrowseWorkDir);
            this.Controls.Add(this.lblShell);
            this.Controls.Add(this.cboShell);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.cboMode);
            this.Controls.Add(this.lblEncoding);
            this.Controls.Add(this.cboEncoding);
            this.Controls.Add(this.lblLabel);
            this.Controls.Add(this.txtLabel);
            this.Controls.Add(this.lblLabelHint);
            this.Controls.Add(this.picPreview);
            this.Controls.Add(this.chkAutostart);
            this.Controls.Add(this.chkRestart);
            this.Controls.Add(this.chkShowIcon);
            this.Controls.Add(this.chkFixedFolder);
            this.Controls.Add(this.tabScript);
            this.Controls.Add(this.lblScriptInfo);
            this.Controls.Add(this.chkStartNow);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(560, 600);
            this.Name = "AppEditForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Console app settings";
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.tabScript.ResumeLayout(false);
            this.tabPageScript.ResumeLayout(false);
            this.tabPageScript.PerformLayout();
            this.tabPageDirectives.ResumeLayout(false);
            this.tabPageDirectives.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnFromClipboard;
        private System.Windows.Forms.Label lblCommand;
        private System.Windows.Forms.TextBox txtCommand;
        private System.Windows.Forms.Button btnBrowseCommand;
        private System.Windows.Forms.Label lblArguments;
        private System.Windows.Forms.TextBox txtArguments;
        private System.Windows.Forms.Label lblWorkDir;
        private System.Windows.Forms.TextBox txtWorkDir;
        private System.Windows.Forms.Button btnBrowseWorkDir;
        private System.Windows.Forms.Label lblShell;
        private System.Windows.Forms.ComboBox cboShell;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.ComboBox cboMode;
        private System.Windows.Forms.Label lblEncoding;
        private System.Windows.Forms.ComboBox cboEncoding;
        private System.Windows.Forms.Label lblLabel;
        private System.Windows.Forms.TextBox txtLabel;
        private System.Windows.Forms.Label lblLabelHint;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.CheckBox chkAutostart;
        private System.Windows.Forms.CheckBox chkRestart;
        private System.Windows.Forms.CheckBox chkShowIcon;
        private System.Windows.Forms.CheckBox chkFixedFolder;
        private System.Windows.Forms.TabControl tabScript;
        private System.Windows.Forms.TabPage tabPageScript;
        private System.Windows.Forms.Label lblScriptHint;
        private System.Windows.Forms.TextBox txtScript;
        private System.Windows.Forms.TabPage tabPageDirectives;
        private System.Windows.Forms.Label lblDirectives;
        private System.Windows.Forms.TextBox txtDirectives;
        private System.Windows.Forms.Label lblScriptInfo;
        private System.Windows.Forms.CheckBox chkStartNow;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ToolTip toolTip;
    }
}

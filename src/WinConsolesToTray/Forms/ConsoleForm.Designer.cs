// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

namespace WinConsolesToTray
{
    partial class ConsoleForm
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
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tsbStart = new System.Windows.Forms.ToolStripButton();
            this.tsbStop = new System.Windows.Forms.ToolStripButton();
            this.tsbRestart = new System.Windows.Forms.ToolStripButton();
            this.tsbPause = new System.Windows.Forms.ToolStripButton();
            this.tsbCtrlC = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tslShell = new System.Windows.Forms.ToolStripLabel();
            this.tscShell = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbRealWindow = new System.Windows.Forms.ToolStripButton();
            this.tsbAutoScroll = new System.Windows.Forms.ToolStripButton();
            this.tsbClear = new System.Windows.Forms.ToolStripButton();
            this.tsbLog = new System.Windows.Forms.ToolStripButton();
            this.tsbSettings = new System.Windows.Forms.ToolStripButton();
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSettings = new System.Windows.Forms.Button();
            this.chkSideBySide = new System.Windows.Forms.CheckBox();
            this.tableWindows = new System.Windows.Forms.TableLayoutPanel();
            this.panelConsole = new System.Windows.Forms.Panel();
            this.tsbSideBySide = new System.Windows.Forms.ToolStripButton();
            this.tabsMain = new WinConsolesToTray.ClosableTabControl();
            this.tabConsole = new System.Windows.Forms.TabPage();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.panelWarning = new System.Windows.Forms.Panel();
            this.lblWarning = new System.Windows.Forms.Label();
            this.btnBackToFolder = new System.Windows.Forms.Button();
            this.panelInput = new System.Windows.Forms.Panel();
            this.cboInput = new System.Windows.Forms.ComboBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnEnter = new System.Windows.Forms.Button();
            this.btnEof = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblState = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCpu = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblPid = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblWeb = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip.SuspendLayout();
            this.tabsMain.SuspendLayout();
            this.tabConsole.SuspendLayout();
            this.panelConsole.SuspendLayout();
            this.panelWarning.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // toolStrip
            //
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbStart,
            this.tsbStop,
            this.tsbRestart,
            this.tsbPause,
            this.tsbCtrlC,
            this.toolStripSeparator1,
            this.tslShell,
            this.tscShell,
            this.toolStripSeparator2,
            this.tsbRealWindow,
            this.tsbAutoScroll,
            this.tsbClear,
            this.tsbLog,
            this.tsbSettings,
            this.tsbSideBySide});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(892, 25);
            this.toolStrip.TabIndex = 0;
            //
            // tsbStart
            //
            this.tsbStart.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbStart.Name = "tsbStart";
            this.tsbStart.Size = new System.Drawing.Size(48, 22);
            this.tsbStart.Text = "▶ Start";
            this.tsbStart.ToolTipText = "Start the app";
            this.tsbStart.Click += new System.EventHandler(this.tsbStart_Click);
            //
            // tsbStop
            //
            this.tsbStop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbStop.Name = "tsbStop";
            this.tsbStop.Size = new System.Drawing.Size(46, 22);
            this.tsbStop.Text = "■ Stop";
            this.tsbStop.ToolTipText = "Kill the app and all its child processes";
            this.tsbStop.Click += new System.EventHandler(this.tsbStop_Click);
            //
            // tsbRestart
            //
            this.tsbRestart.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRestart.Name = "tsbRestart";
            this.tsbRestart.Size = new System.Drawing.Size(60, 22);
            this.tsbRestart.Text = "↻ Restart";
            this.tsbRestart.Click += new System.EventHandler(this.tsbRestart_Click);
            //
            // tsbPause
            //
            this.tsbPause.CheckOnClick = false;
            this.tsbPause.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPause.Name = "tsbPause";
            this.tsbPause.Size = new System.Drawing.Size(56, 22);
            this.tsbPause.Text = "⏸ Pause";
            this.tsbPause.ToolTipText = "Suspend / resume all processes of the app";
            this.tsbPause.Click += new System.EventHandler(this.tsbPause_Click);
            //
            // tsbCtrlC
            //
            this.tsbCtrlC.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCtrlC.Name = "tsbCtrlC";
            this.tsbCtrlC.Size = new System.Drawing.Size(45, 22);
            this.tsbCtrlC.Text = "Ctrl+C";
            this.tsbCtrlC.ToolTipText = "Send Ctrl+C to the app";
            this.tsbCtrlC.Click += new System.EventHandler(this.tsbCtrlC_Click);
            //
            // toolStripSeparator1
            //
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            //
            // tslShell
            //
            this.tslShell.Name = "tslShell";
            this.tslShell.Size = new System.Drawing.Size(35, 22);
            this.tslShell.Text = "Shell:";
            //
            // tscShell
            //
            this.tscShell.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscShell.Items.AddRange(new object[] {
            "Auto",
            "cmd",
            "PowerShell",
            "pwsh",
            "Direct (exe)"});
            this.tscShell.Name = "tscShell";
            this.tscShell.Size = new System.Drawing.Size(110, 25);
            this.tscShell.ToolTipText = "Change the shell (the app restarts)";
            this.tscShell.SelectedIndexChanged += new System.EventHandler(this.tscShell_SelectedIndexChanged);
            //
            // toolStripSeparator2
            //
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            //
            // tsbRealWindow
            //
            this.tsbRealWindow.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRealWindow.Name = "tsbRealWindow";
            this.tsbRealWindow.Size = new System.Drawing.Size(110, 22);
            this.tsbRealWindow.Text = "Show real window";
            this.tsbRealWindow.ToolTipText = "Hidden-window mode: show or hide the real console window";
            this.tsbRealWindow.Click += new System.EventHandler(this.tsbRealWindow_Click);
            //
            // tsbAutoScroll
            //
            this.tsbAutoScroll.Checked = true;
            this.tsbAutoScroll.CheckOnClick = true;
            this.tsbAutoScroll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbAutoScroll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAutoScroll.Name = "tsbAutoScroll";
            this.tsbAutoScroll.Size = new System.Drawing.Size(69, 22);
            this.tsbAutoScroll.Text = "Auto-scroll";
            //
            // tsbClear
            //
            this.tsbClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClear.Name = "tsbClear";
            this.tsbClear.Size = new System.Drawing.Size(38, 22);
            this.tsbClear.Text = "Clear";
            this.tsbClear.Click += new System.EventHandler(this.tsbClear_Click);
            //
            // tsbLog
            //
            this.tsbLog.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLog.Name = "tsbLog";
            this.tsbLog.Size = new System.Drawing.Size(55, 22);
            this.tsbLog.Text = "Log file";
            this.tsbLog.Click += new System.EventHandler(this.tsbLog_Click);
            //
            // tsbSettings
            //
            this.tsbSettings.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSettings.Name = "tsbSettings";
            this.tsbSettings.Size = new System.Drawing.Size(62, 22);
            this.tsbSettings.Text = "Settings…";
            this.tsbSettings.Visible = false;
            this.tsbSettings.Click += new System.EventHandler(this.tsbSettings_Click);
            //
            // panelButtons
            //
            this.panelButtons.AutoSize = true;
            this.panelButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(0, 25);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(3);
            this.panelButtons.Size = new System.Drawing.Size(892, 6);
            this.panelButtons.TabIndex = 1;
            //
            // btnSettings
            //
            this.btnSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSettings.Location = new System.Drawing.Point(812, 1);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(84, 23);
            this.btnSettings.TabIndex = 1;
            this.btnSettings.Text = "Settings…";
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            //
            // chkSideBySide
            //
            this.chkSideBySide.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkSideBySide.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkSideBySide.AutoCheck = false;
            this.chkSideBySide.Location = new System.Drawing.Point(714, 1);
            this.chkSideBySide.Name = "chkSideBySide";
            this.chkSideBySide.Size = new System.Drawing.Size(94, 23);
            this.chkSideBySide.TabIndex = 2;
            this.chkSideBySide.Text = "Side by side";
            this.chkSideBySide.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkSideBySide.UseVisualStyleBackColor = true;
            this.chkSideBySide.Click += new System.EventHandler(this.SideBySide_Click);
            //
            // tableWindows
            //
            this.tableWindows.ColumnCount = 1;
            this.tableWindows.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableWindows.Location = new System.Drawing.Point(4, 24);
            this.tableWindows.Name = "tableWindows";
            this.tableWindows.RowCount = 1;
            this.tableWindows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableWindows.Size = new System.Drawing.Size(892, 490);
            this.tableWindows.TabIndex = 3;
            this.tableWindows.Visible = false;
            //
            // tsbSideBySide
            //
            this.tsbSideBySide.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbSideBySide.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSideBySide.Name = "tsbSideBySide";
            this.tsbSideBySide.Size = new System.Drawing.Size(76, 22);
            this.tsbSideBySide.Text = "Side by side";
            this.tsbSideBySide.Visible = false;
            this.tsbSideBySide.Click += new System.EventHandler(this.SideBySide_Click);
            //
            // tabsMain
            //
            this.tabsMain.Controls.Add(this.tabConsole);
            this.tabsMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabsMain.Location = new System.Drawing.Point(0, 0);
            this.tabsMain.Name = "tabsMain";
            this.tabsMain.SelectedIndex = 0;
            this.tabsMain.ShowToolTips = true;
            this.tabsMain.Size = new System.Drawing.Size(900, 518);
            this.tabsMain.TabIndex = 0;
            this.tabsMain.SelectedIndexChanged += new System.EventHandler(this.tabsMain_SelectedIndexChanged);
            this.tabsMain.Resize += new System.EventHandler(this.tabsMain_Resize);
            this.tabsMain.CloseRequested += new System.EventHandler<WinConsolesToTray.TabCloseEventArgs>(this.tabsMain_CloseRequested);
            this.tabsMain.TabRightClicked += new System.EventHandler<WinConsolesToTray.TabCloseEventArgs>(this.tabsMain_TabRightClicked);
            //
            // tabConsole
            //
            this.tabConsole.Controls.Add(this.panelConsole);
            this.tabConsole.Location = new System.Drawing.Point(4, 24);
            this.tabConsole.Name = "tabConsole";
            this.tabConsole.Size = new System.Drawing.Size(892, 490);
            this.tabConsole.TabIndex = 0;
            this.tabConsole.Text = "Console";
            this.tabConsole.BackColor = System.Drawing.SystemColors.Control;
            //
            // panelConsole
            //
            this.panelConsole.Controls.Add(this.rtbOutput);
            this.panelConsole.Controls.Add(this.panelButtons);
            this.panelConsole.Controls.Add(this.panelWarning);
            this.panelConsole.Controls.Add(this.panelInput);
            this.panelConsole.Controls.Add(this.toolStrip);
            this.panelConsole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelConsole.Location = new System.Drawing.Point(0, 0);
            this.panelConsole.Margin = new System.Windows.Forms.Padding(0);
            this.panelConsole.Name = "panelConsole";
            this.panelConsole.Size = new System.Drawing.Size(892, 490);
            this.panelConsole.TabIndex = 0;
            //
            // rtbOutput
            //
            this.rtbOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.rtbOutput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbOutput.DetectUrls = true;
            this.rtbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbOutput.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rtbOutput.ForeColor = System.Drawing.Color.Gainsboro;
            this.rtbOutput.HideSelection = false;
            this.rtbOutput.Location = new System.Drawing.Point(0, 31);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.ReadOnly = true;
            this.rtbOutput.Size = new System.Drawing.Size(892, 389);
            this.rtbOutput.TabIndex = 2;
            this.rtbOutput.Text = "";
            this.rtbOutput.WordWrap = false;
            this.rtbOutput.LinkClicked += new System.Windows.Forms.LinkClickedEventHandler(this.rtbOutput_LinkClicked);
            //
            // panelWarning
            //
            this.panelWarning.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(236)))), ((int)(((byte)(170)))));
            this.panelWarning.Controls.Add(this.lblWarning);
            this.panelWarning.Controls.Add(this.btnBackToFolder);
            this.panelWarning.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelWarning.Location = new System.Drawing.Point(0, 420);
            this.panelWarning.Name = "panelWarning";
            this.panelWarning.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.panelWarning.Size = new System.Drawing.Size(892, 34);
            this.panelWarning.TabIndex = 5;
            this.panelWarning.Visible = false;
            //
            // lblWarning
            //
            this.lblWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(60)))), ((int)(((byte)(0)))));
            this.lblWarning.Location = new System.Drawing.Point(6, 3);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(754, 28);
            this.lblWarning.TabIndex = 0;
            this.lblWarning.Text = "⚠ Not in the tool folder";
            this.lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnBackToFolder
            //
            this.btnBackToFolder.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnBackToFolder.Location = new System.Drawing.Point(760, 3);
            this.btnBackToFolder.Name = "btnBackToFolder";
            this.btnBackToFolder.Size = new System.Drawing.Size(126, 28);
            this.btnBackToFolder.TabIndex = 1;
            this.btnBackToFolder.Text = "Back to folder";
            this.btnBackToFolder.UseVisualStyleBackColor = true;
            this.btnBackToFolder.Click += new System.EventHandler(this.btnBackToFolder_Click);
            //
            // panelInput
            //
            this.panelInput.Controls.Add(this.cboInput);
            this.panelInput.Controls.Add(this.btnSend);
            this.panelInput.Controls.Add(this.btnEnter);
            this.panelInput.Controls.Add(this.btnEof);
            this.panelInput.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelInput.Location = new System.Drawing.Point(0, 454);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(892, 36);
            this.panelInput.TabIndex = 3;
            this.panelInput.Layout += new System.Windows.Forms.LayoutEventHandler(this.panelInput_Layout);
            //
            // cboInput
            //
            this.cboInput.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cboInput.FormattingEnabled = true;
            this.cboInput.Location = new System.Drawing.Point(6, 6);
            this.cboInput.Name = "cboInput";
            this.cboInput.Size = new System.Drawing.Size(598, 23);
            this.cboInput.TabIndex = 0;
            this.cboInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboInput_KeyDown);
            //
            // btnSend
            //
            this.btnSend.Location = new System.Drawing.Point(610, 5);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(88, 26);
            this.btnSend.TabIndex = 1;
            this.btnSend.Text = "Send ⏎";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // btnEnter
            //
            this.btnEnter.Location = new System.Drawing.Point(704, 5);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(88, 26);
            this.btnEnter.TabIndex = 2;
            this.btnEnter.Text = "Just Enter";
            this.btnEnter.UseVisualStyleBackColor = true;
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            //
            // btnEof
            //
            this.btnEof.Location = new System.Drawing.Point(798, 5);
            this.btnEof.Name = "btnEof";
            this.btnEof.Size = new System.Drawing.Size(88, 26);
            this.btnEof.TabIndex = 3;
            this.btnEof.Text = "Close stdin";
            this.btnEof.UseVisualStyleBackColor = true;
            this.btnEof.Click += new System.EventHandler(this.btnEof_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblState,
            this.lblCpu,
            this.lblPid,
            this.lblWeb,
            this.lblInfo});
            this.statusStrip.Location = new System.Drawing.Point(0, 518);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(900, 22);
            this.statusStrip.TabIndex = 4;
            //
            // lblState
            //
            this.lblState.AutoSize = false;
            this.lblState.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(170, 17);
            this.lblState.Text = "Not started";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCpu
            //
            this.lblCpu.AutoSize = false;
            this.lblCpu.Name = "lblCpu";
            this.lblCpu.Size = new System.Drawing.Size(150, 17);
            this.lblCpu.Text = "CPU –";
            this.lblCpu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPid
            //
            this.lblPid.AutoSize = false;
            this.lblPid.Name = "lblPid";
            this.lblPid.Size = new System.Drawing.Size(150, 17);
            this.lblPid.Text = "PID –";
            this.lblPid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblWeb
            //
            this.lblWeb.Name = "lblWeb";
            this.lblWeb.Size = new System.Drawing.Size(0, 17);
            this.lblWeb.ToolTipText = "Web pages open in this window (their own processes)";
            //
            // lblInfo
            //
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(475, 17);
            this.lblInfo.Spring = true;
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ConsoleForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.chkSideBySide);
            this.Controls.Add(this.tableWindows);
            this.Controls.Add(this.tabsMain);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Name = "ConsoleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Console";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ConsoleForm_FormClosing);
            this.Shown += new System.EventHandler(this.ConsoleForm_Shown);
            this.VisibleChanged += new System.EventHandler(this.ConsoleForm_VisibleChanged);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.tabsMain.ResumeLayout(false);
            this.panelConsole.ResumeLayout(false);
            this.panelConsole.PerformLayout();
            this.tabConsole.ResumeLayout(false);
            this.panelWarning.ResumeLayout(false);
            this.panelInput.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton tsbStart;
        private System.Windows.Forms.ToolStripButton tsbStop;
        private System.Windows.Forms.ToolStripButton tsbRestart;
        private System.Windows.Forms.ToolStripButton tsbPause;
        private System.Windows.Forms.ToolStripButton tsbCtrlC;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel tslShell;
        private System.Windows.Forms.ToolStripComboBox tscShell;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbRealWindow;
        private System.Windows.Forms.ToolStripButton tsbAutoScroll;
        private System.Windows.Forms.ToolStripButton tsbClear;
        private System.Windows.Forms.ToolStripButton tsbLog;
        private System.Windows.Forms.ToolStripButton tsbSettings;
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.CheckBox chkSideBySide;
        private System.Windows.Forms.TableLayoutPanel tableWindows;
        private System.Windows.Forms.Panel panelConsole;
        private System.Windows.Forms.ToolStripButton tsbSideBySide;
        private WinConsolesToTray.ClosableTabControl tabsMain;
        private System.Windows.Forms.TabPage tabConsole;
        private System.Windows.Forms.RichTextBox rtbOutput;
        private System.Windows.Forms.Panel panelWarning;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Button btnBackToFolder;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.ComboBox cboInput;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Button btnEof;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblState;
        private System.Windows.Forms.ToolStripStatusLabel lblCpu;
        private System.Windows.Forms.ToolStripStatusLabel lblPid;
        private System.Windows.Forms.ToolStripStatusLabel lblWeb;
        private System.Windows.Forms.ToolStripStatusLabel lblInfo;
    }
}

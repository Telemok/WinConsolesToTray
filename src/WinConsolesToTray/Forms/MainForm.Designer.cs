// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

namespace WinConsolesToTray
{
    partial class MainForm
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
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabPageApps = new System.Windows.Forms.TabPage();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tsbAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbEdit = new System.Windows.Forms.ToolStripButton();
            this.tsbClone = new System.Windows.Forms.ToolStripButton();
            this.tsbRemove = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbStart = new System.Windows.Forms.ToolStripButton();
            this.tsbStop = new System.Windows.Forms.ToolStripButton();
            this.tsbRestart = new System.Windows.Forms.ToolStripButton();
            this.tsbPause = new System.Windows.Forms.ToolStripButton();
            this.tsbConsole = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbUp = new System.Windows.Forms.ToolStripButton();
            this.tsbDown = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbStartAll = new WinConsolesToTray.HoldToolStripButton();
            this.tsbStopAll = new WinConsolesToTray.HoldToolStripButton();
            this.listApps = new WinConsolesToTray.DoubleBufferedListView();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colLabel = new System.Windows.Forms.ColumnHeader();
            this.colState = new System.Windows.Forms.ColumnHeader();
            this.colCpu = new System.Windows.Forms.ColumnHeader();
            this.colRam = new System.Windows.Forms.ColumnHeader();
            this.colWebCpu = new System.Windows.Forms.ColumnHeader();
            this.colWebRam = new System.Windows.Forms.ColumnHeader();
            this.colPid = new System.Windows.Forms.ColumnHeader();
            this.colShell = new System.Windows.Forms.ColumnHeader();
            this.colCommand = new System.Windows.Forms.ColumnHeader();
            this.imageList = new System.Windows.Forms.ImageList(this.components);
            this.lblHint = new System.Windows.Forms.Label();
            this.tabPageSettings = new System.Windows.Forms.TabPage();
            this.grpStartup = new System.Windows.Forms.GroupBox();
            this.chkShowOnStart = new System.Windows.Forms.CheckBox();
            this.chkAutorun = new System.Windows.Forms.CheckBox();
            this.chkRestore = new System.Windows.Forms.CheckBox();
            this.grpTray = new System.Windows.Forms.GroupBox();
            this.chkManagerIcon = new System.Windows.Forms.CheckBox();
            this.chkStoppedIcons = new System.Windows.Forms.CheckBox();
            this.chkNotify = new System.Windows.Forms.CheckBox();
            this.grpConsoles = new System.Windows.Forms.GroupBox();
            this.chkColors = new System.Windows.Forms.CheckBox();
            this.chkKeepOutput = new System.Windows.Forms.CheckBox();
            this.lnkFolder = new System.Windows.Forms.LinkLabel();
            this.lnkExeFolder = new System.Windows.Forms.LinkLabel();
            this.lnkTempFolder = new System.Windows.Forms.LinkLabel();
            this.lnkAdmin = new System.Windows.Forms.LinkLabel();
            this.tabPageExplorer = new System.Windows.Forms.TabPage();
            this.lblExplorerInfo = new System.Windows.Forms.Label();
            this.grpMenuRegistry = new System.Windows.Forms.GroupBox();
            this.btnMenuAdd = new System.Windows.Forms.Button();
            this.btnMenuAddShift = new System.Windows.Forms.Button();
            this.btnMenuRemove = new System.Windows.Forms.Button();
            this.lblMenuStatus = new System.Windows.Forms.Label();
            this.grpMenuRegFiles = new System.Windows.Forms.GroupBox();
            this.btnMakeRegFiles = new System.Windows.Forms.Button();
            this.lnkRegFolder = new System.Windows.Forms.LinkLabel();
            this.lblRegFilesInfo = new System.Windows.Forms.Label();
            this.tabPageCommunity = new System.Windows.Forms.TabPage();
            this.ctxCommunity = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiCommunityUrl = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCommunityCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCommunityOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTipCommunity = new System.Windows.Forms.ToolTip(this.components);
            this.lblCommunityIntro = new System.Windows.Forms.Label();
            this.lnkPatreon = new System.Windows.Forms.LinkLabel();
            this.lblPatreon = new System.Windows.Forms.Label();
            this.lnkTelegram = new System.Windows.Forms.LinkLabel();
            this.lblTelegram = new System.Windows.Forms.Label();
            this.lnkWhatsApp = new System.Windows.Forms.LinkLabel();
            this.lblWhatsApp = new System.Windows.Forms.Label();
            this.lnkReleases = new System.Windows.Forms.LinkLabel();
            this.lblReleases = new System.Windows.Forms.Label();
            this.lnkDiscussions = new System.Windows.Forms.LinkLabel();
            this.lblDiscussions = new System.Windows.Forms.Label();
            this.tabPageWindows = new System.Windows.Forms.TabPage();
            this.lblArrangeIntro = new System.Windows.Forms.Label();
            this.btnArrangeFrame = new System.Windows.Forms.Button();
            this.lblArrangeFrame = new System.Windows.Forms.Label();
            this.btnArrangeDisplay = new System.Windows.Forms.Button();
            this.lblArrangeDisplay = new System.Windows.Forms.Label();
            this.btnArrangeAll = new System.Windows.Forms.Button();
            this.lblArrangeAll = new System.Windows.Forms.Label();
            this.tabPageLicense = new System.Windows.Forms.TabPage();
            this.lblLicenseTitle = new System.Windows.Forms.Label();
            this.lnkLicense = new System.Windows.Forms.LinkLabel();
            this.txtLicense = new System.Windows.Forms.TextBox();
            this.tabPageAbout = new System.Windows.Forms.TabPage();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblAbout = new System.Windows.Forms.Label();
            this.lnkGitHub = new System.Windows.Forms.LinkLabel();
            this.tabMain.SuspendLayout();
            this.tabPageApps.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.tabPageSettings.SuspendLayout();
            this.grpStartup.SuspendLayout();
            this.grpTray.SuspendLayout();
            this.grpConsoles.SuspendLayout();
            this.tabPageExplorer.SuspendLayout();
            this.grpMenuRegistry.SuspendLayout();
            this.grpMenuRegFiles.SuspendLayout();
            this.tabPageCommunity.SuspendLayout();
            this.ctxCommunity.SuspendLayout();
            this.tabPageWindows.SuspendLayout();
            this.tabPageLicense.SuspendLayout();
            this.tabPageAbout.SuspendLayout();
            this.SuspendLayout();
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabPageApps);
            this.tabMain.Controls.Add(this.tabPageWindows);
            this.tabMain.Controls.Add(this.tabPageSettings);
            this.tabMain.Controls.Add(this.tabPageExplorer);
            this.tabMain.Controls.Add(this.tabPageCommunity);
            this.tabMain.Controls.Add(this.tabPageLicense);
            this.tabMain.Controls.Add(this.tabPageAbout);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            this.tabMain.Size = new System.Drawing.Size(884, 475);
            this.tabMain.TabIndex = 0;
            //
            // tabPageApps
            //
            this.tabPageApps.Controls.Add(this.listApps);
            this.tabPageApps.Controls.Add(this.lblHint);
            this.tabPageApps.Controls.Add(this.toolStrip);
            this.tabPageApps.Location = new System.Drawing.Point(4, 24);
            this.tabPageApps.Name = "tabPageApps";
            this.tabPageApps.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageApps.Size = new System.Drawing.Size(876, 447);
            this.tabPageApps.TabIndex = 0;
            this.tabPageApps.Text = "Apps";
            this.tabPageApps.UseVisualStyleBackColor = true;
            //
            // toolStrip
            //
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAdd,
            this.tsbEdit,
            this.tsbClone,
            this.tsbRemove,
            this.toolStripSeparator1,
            this.tsbStart,
            this.tsbStop,
            this.tsbRestart,
            this.tsbPause,
            this.tsbConsole,
            this.toolStripSeparator2,
            this.tsbUp,
            this.tsbDown,
            this.toolStripSeparator3,
            this.tsbStartAll,
            this.tsbStopAll});
            this.toolStrip.Location = new System.Drawing.Point(3, 3);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(870, 25);
            this.toolStrip.TabIndex = 0;
            //
            // tsbAdd
            //
            this.tsbAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAdd.Name = "tsbAdd";
            this.tsbAdd.Size = new System.Drawing.Size(42, 22);
            this.tsbAdd.Text = "Add…";
            this.tsbAdd.ToolTipText = "Add a .bat / .ps1 / .exe or an interactive shell (you can also drop files here)";
            this.tsbAdd.Click += new System.EventHandler(this.tsbAdd_Click);
            //
            // tsbEdit
            //
            this.tsbEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEdit.Name = "tsbEdit";
            this.tsbEdit.Size = new System.Drawing.Size(39, 22);
            this.tsbEdit.Text = "Edit…";
            this.tsbEdit.Click += new System.EventHandler(this.tsbEdit_Click);
            //
            // tsbClone
            //
            this.tsbClone.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClone.Name = "tsbClone";
            this.tsbClone.Size = new System.Drawing.Size(49, 22);
            this.tsbClone.Text = "Clone…";
            this.tsbClone.ToolTipText = "Add a copy of the selected app (Ctrl+D)";
            this.tsbClone.Click += new System.EventHandler(this.tsbClone_Click);
            //
            // tsbRemove
            //
            this.tsbRemove.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRemove.Name = "tsbRemove";
            this.tsbRemove.Size = new System.Drawing.Size(54, 22);
            this.tsbRemove.Text = "Remove";
            this.tsbRemove.Click += new System.EventHandler(this.tsbRemove_Click);
            //
            // toolStripSeparator1
            //
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            //
            // tsbStart
            //
            this.tsbStart.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbStart.Name = "tsbStart";
            this.tsbStart.Size = new System.Drawing.Size(48, 22);
            this.tsbStart.Text = "▶ Start";
            this.tsbStart.Click += new System.EventHandler(this.tsbStart_Click);
            //
            // tsbStop
            //
            this.tsbStop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbStop.Name = "tsbStop";
            this.tsbStop.Size = new System.Drawing.Size(46, 22);
            this.tsbStop.Text = "■ Stop";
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
            this.tsbPause.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPause.Name = "tsbPause";
            this.tsbPause.Size = new System.Drawing.Size(56, 22);
            this.tsbPause.Text = "⏸ Pause";
            this.tsbPause.Click += new System.EventHandler(this.tsbPause_Click);
            //
            // tsbConsole
            //
            this.tsbConsole.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbConsole.Name = "tsbConsole";
            this.tsbConsole.Size = new System.Drawing.Size(55, 22);
            this.tsbConsole.Text = "Console";
            this.tsbConsole.Click += new System.EventHandler(this.tsbConsole_Click);
            //
            // toolStripSeparator2
            //
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            //
            // tsbUp
            //
            this.tsbUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUp.AutoSize = false;
            this.tsbUp.Name = "tsbUp";
            this.tsbUp.Size = new System.Drawing.Size(30, 22);
            this.tsbUp.Text = "▲";
            this.tsbUp.ToolTipText = "Move up (also changes the order of tray icons). Shift: to the top";
            this.tsbUp.Click += new System.EventHandler(this.tsbUp_Click);
            //
            // tsbDown
            //
            this.tsbDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDown.AutoSize = false;
            this.tsbDown.Name = "tsbDown";
            this.tsbDown.Size = new System.Drawing.Size(30, 22);
            this.tsbDown.Text = "▼";
            this.tsbDown.ToolTipText = "Move down. Shift: to the bottom";
            this.tsbDown.Click += new System.EventHandler(this.tsbDown_Click);
            //
            // toolStripSeparator3
            //
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            //
            // tsbStartAll
            //
            this.tsbStartAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbStartAll.Name = "tsbStartAll";
            this.tsbStartAll.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(20)))), ((int)(((byte)(170)))), ((int)(((byte)(70)))));
            this.tsbStartAll.Size = new System.Drawing.Size(53, 22);
            this.tsbStartAll.Text = "Start all";
            this.tsbStartAll.ToolTipText = "Hold for 1.5 seconds to start all apps";
            this.tsbStartAll.HoldCompleted += new System.EventHandler(this.tsbStartAll_HoldCompleted);
            //
            // tsbStopAll
            //
            this.tsbStopAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbStopAll.Name = "tsbStopAll";
            this.tsbStopAll.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(210)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.tsbStopAll.Size = new System.Drawing.Size(52, 22);
            this.tsbStopAll.Text = "Stop all";
            this.tsbStopAll.ToolTipText = "Hold for 1.5 seconds to stop all apps";
            this.tsbStopAll.HoldCompleted += new System.EventHandler(this.tsbStopAll_HoldCompleted);
            //
            // listApps
            //
            this.listApps.AllowDrop = true;
            this.listApps.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colLabel,
            this.colState,
            this.colCpu,
            this.colRam,
            this.colWebCpu,
            this.colWebRam,
            this.colPid,
            this.colShell,
            this.colCommand});
            this.listApps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listApps.FullRowSelect = true;
            this.listApps.HideSelection = false;
            this.listApps.Location = new System.Drawing.Point(3, 28);
            this.listApps.MultiSelect = false;
            this.listApps.Name = "listApps";
            this.listApps.Size = new System.Drawing.Size(870, 394);
            this.listApps.SmallImageList = this.imageList;
            this.listApps.TabIndex = 1;
            this.listApps.UseCompatibleStateImageBehavior = false;
            this.listApps.View = System.Windows.Forms.View.Details;
            this.listApps.SelectedIndexChanged += new System.EventHandler(this.listApps_SelectedIndexChanged);
            this.listApps.DragDrop += new System.Windows.Forms.DragEventHandler(this.listApps_DragDrop);
            this.listApps.DragEnter += new System.Windows.Forms.DragEventHandler(this.listApps_DragEnter);
            this.listApps.DoubleClick += new System.EventHandler(this.listApps_DoubleClick);
            this.listApps.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listApps_KeyDown);
            //
            // colName
            //
            this.colName.Text = "Name";
            this.colName.Width = 170;
            //
            // colLabel
            //
            this.colLabel.Text = "Label";
            this.colLabel.Width = 80;
            //
            // colState
            //
            this.colState.Text = "State";
            this.colState.Width = 140;
            //
            // colCpu
            //
            this.colCpu.Text = "CPU";
            this.colCpu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colCpu.Width = 60;
            //
            // colRam
            //
            this.colRam.Text = "RAM";
            this.colRam.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colRam.Width = 70;
            //
            // colWebCpu
            //
            this.colWebCpu.Text = "Web CPU";
            this.colWebCpu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colWebCpu.Width = 64;
            //
            // colWebRam
            //
            this.colWebRam.Text = "Web RAM";
            this.colWebRam.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colWebRam.Width = 70;
            //
            // colPid
            //
            this.colPid.Text = "PID";
            this.colPid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colPid.Width = 60;
            //
            // colShell
            //
            this.colShell.Text = "Shell";
            this.colShell.Width = 80;
            //
            // colCommand
            //
            this.colCommand.Text = "Command";
            this.colCommand.Width = 280;
            //
            // imageList
            //
            this.imageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageList.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList.TransparentColor = System.Drawing.Color.Transparent;
            //
            // lblHint
            //
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(3, 422);
            this.lblHint.Name = "lblHint";
            this.lblHint.Padding = new System.Windows.Forms.Padding(3, 4, 0, 0);
            this.lblHint.Size = new System.Drawing.Size(870, 22);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "Tip: drop .bat / .ps1 / .exe files or a tool folder on the list. Hold \"Start all\" / \"Stop all\" for 1.5 s. X = hide to tray; hold X for 1.5 s = exit.";
            //
            // tabPageSettings
            //
            this.tabPageSettings.Controls.Add(this.grpStartup);
            this.tabPageSettings.Controls.Add(this.grpTray);
            this.tabPageSettings.Controls.Add(this.grpConsoles);
            this.tabPageSettings.Controls.Add(this.lnkFolder);
            this.tabPageSettings.Controls.Add(this.lnkExeFolder);
            this.tabPageSettings.Controls.Add(this.lnkTempFolder);
            this.tabPageSettings.Controls.Add(this.lnkAdmin);
            this.tabPageSettings.Location = new System.Drawing.Point(4, 24);
            this.tabPageSettings.Name = "tabPageSettings";
            this.tabPageSettings.Padding = new System.Windows.Forms.Padding(12);
            this.tabPageSettings.Size = new System.Drawing.Size(876, 447);
            this.tabPageSettings.TabIndex = 1;
            this.tabPageSettings.Text = "Settings";
            this.tabPageSettings.UseVisualStyleBackColor = true;
            //
            // grpStartup
            //
            this.grpStartup.Controls.Add(this.chkShowOnStart);
            this.grpStartup.Controls.Add(this.chkAutorun);
            this.grpStartup.Controls.Add(this.chkRestore);
            this.grpStartup.Location = new System.Drawing.Point(16, 12);
            this.grpStartup.Name = "grpStartup";
            this.grpStartup.Size = new System.Drawing.Size(520, 104);
            this.grpStartup.TabIndex = 0;
            this.grpStartup.TabStop = false;
            this.grpStartup.Text = "Start";
            //
            // chkShowOnStart
            //
            this.chkShowOnStart.AutoSize = true;
            this.chkShowOnStart.Location = new System.Drawing.Point(16, 24);
            this.chkShowOnStart.Name = "chkShowOnStart";
            this.chkShowOnStart.Size = new System.Drawing.Size(330, 19);
            this.chkShowOnStart.TabIndex = 0;
            this.chkShowOnStart.Text = "Open this window when WinConsolesToTray starts (otherwise only the tray)";
            this.chkShowOnStart.UseVisualStyleBackColor = true;
            this.chkShowOnStart.Click += new System.EventHandler(this.chkShowOnStart_Click);
            //
            // chkAutorun
            //
            this.chkAutorun.AutoSize = true;
            this.chkAutorun.Location = new System.Drawing.Point(16, 50);
            this.chkAutorun.Name = "chkAutorun";
            this.chkAutorun.Size = new System.Drawing.Size(251, 19);
            this.chkAutorun.TabIndex = 1;
            this.chkAutorun.Text = "Start WinConsolesToTray when I sign in";
            this.chkAutorun.UseVisualStyleBackColor = true;
            this.chkAutorun.Click += new System.EventHandler(this.chkAutorun_Click);
            //
            // chkRestore
            //
            this.chkRestore.AutoSize = true;
            this.chkRestore.Location = new System.Drawing.Point(16, 76);
            this.chkRestore.Name = "chkRestore";
            this.chkRestore.Size = new System.Drawing.Size(290, 19);
            this.chkRestore.TabIndex = 2;
            this.chkRestore.Text = "Restart the apps that were running at last exit";
            this.chkRestore.UseVisualStyleBackColor = true;
            this.chkRestore.Click += new System.EventHandler(this.chkRestore_Click);
            //
            // grpTray
            //
            this.grpTray.Controls.Add(this.chkManagerIcon);
            this.grpTray.Controls.Add(this.chkStoppedIcons);
            this.grpTray.Controls.Add(this.chkNotify);
            this.grpTray.Location = new System.Drawing.Point(16, 126);
            this.grpTray.Name = "grpTray";
            this.grpTray.Size = new System.Drawing.Size(520, 104);
            this.grpTray.TabIndex = 1;
            this.grpTray.TabStop = false;
            this.grpTray.Text = "Tray";
            //
            // chkManagerIcon
            //
            this.chkManagerIcon.AutoSize = true;
            this.chkManagerIcon.Location = new System.Drawing.Point(16, 24);
            this.chkManagerIcon.Name = "chkManagerIcon";
            this.chkManagerIcon.Size = new System.Drawing.Size(209, 19);
            this.chkManagerIcon.TabIndex = 0;
            this.chkManagerIcon.Text = "Show the manager icon in the tray";
            this.chkManagerIcon.UseVisualStyleBackColor = true;
            this.chkManagerIcon.Click += new System.EventHandler(this.chkManagerIcon_Click);
            //
            // chkStoppedIcons
            //
            this.chkStoppedIcons.AutoSize = true;
            this.chkStoppedIcons.Location = new System.Drawing.Point(16, 50);
            this.chkStoppedIcons.Name = "chkStoppedIcons";
            this.chkStoppedIcons.Size = new System.Drawing.Size(218, 19);
            this.chkStoppedIcons.TabIndex = 1;
            this.chkStoppedIcons.Text = "Show tray icons of stopped apps";
            this.chkStoppedIcons.UseVisualStyleBackColor = true;
            this.chkStoppedIcons.Click += new System.EventHandler(this.chkStoppedIcons_Click);
            //
            // chkNotify
            //
            this.chkNotify.AutoSize = true;
            this.chkNotify.Location = new System.Drawing.Point(16, 76);
            this.chkNotify.Name = "chkNotify";
            this.chkNotify.Size = new System.Drawing.Size(266, 19);
            this.chkNotify.TabIndex = 2;
            this.chkNotify.Text = "Notify when an app waits for input or fails";
            this.chkNotify.UseVisualStyleBackColor = true;
            this.chkNotify.Click += new System.EventHandler(this.chkNotify_Click);
            //
            // grpConsoles
            //
            this.grpConsoles.Controls.Add(this.chkColors);
            this.grpConsoles.Controls.Add(this.chkKeepOutput);
            this.grpConsoles.Location = new System.Drawing.Point(16, 240);
            this.grpConsoles.Name = "grpConsoles";
            this.grpConsoles.Size = new System.Drawing.Size(520, 78);
            this.grpConsoles.TabIndex = 2;
            this.grpConsoles.TabStop = false;
            this.grpConsoles.Text = "Consoles";
            //
            // chkColors
            //
            this.chkColors.AutoSize = true;
            this.chkColors.Location = new System.Drawing.Point(16, 24);
            this.chkColors.Name = "chkColors";
            this.chkColors.Size = new System.Drawing.Size(330, 19);
            this.chkColors.TabIndex = 0;
            this.chkColors.Text = "Ask apps for colored output (FORCE_COLOR, next start)";
            this.chkColors.UseVisualStyleBackColor = true;
            this.chkColors.Click += new System.EventHandler(this.chkColors_Click);
            //
            // chkKeepOutput
            //
            this.chkKeepOutput.AutoSize = true;
            this.chkKeepOutput.Location = new System.Drawing.Point(16, 50);
            this.chkKeepOutput.Name = "chkKeepOutput";
            this.chkKeepOutput.Size = new System.Drawing.Size(330, 19);
            this.chkKeepOutput.TabIndex = 1;
            this.chkKeepOutput.Text = "Keep output of earlier runs in the console (otherwise each start begins empty)";
            this.chkKeepOutput.UseVisualStyleBackColor = true;
            this.chkKeepOutput.Click += new System.EventHandler(this.chkKeepOutput_Click);
            //
            // lnkFolder
            //
            this.lnkFolder.AutoSize = true;
            this.lnkFolder.Location = new System.Drawing.Point(16, 334);
            this.lnkFolder.Name = "lnkFolder";
            this.lnkFolder.Size = new System.Drawing.Size(130, 15);
            this.lnkFolder.TabIndex = 3;
            this.lnkFolder.TabStop = true;
            this.lnkFolder.Text = "Open settings folder (settings.json, logs, history)";
            this.lnkFolder.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkFolder_LinkClicked);
            //
            // lnkExeFolder
            //
            this.lnkExeFolder.AutoSize = true;
            this.lnkExeFolder.Location = new System.Drawing.Point(16, 358);
            this.lnkExeFolder.Name = "lnkExeFolder";
            this.lnkExeFolder.Size = new System.Drawing.Size(200, 15);
            this.lnkExeFolder.TabIndex = 5;
            this.lnkExeFolder.TabStop = true;
            this.lnkExeFolder.Text = "Open the folder of WinConsolesToTray.exe";
            this.lnkExeFolder.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkExeFolder_LinkClicked);
            //
            // lnkTempFolder
            //
            this.lnkTempFolder.AutoSize = true;
            this.lnkTempFolder.Location = new System.Drawing.Point(16, 382);
            this.lnkTempFolder.Name = "lnkTempFolder";
            this.lnkTempFolder.Size = new System.Drawing.Size(200, 15);
            this.lnkTempFolder.TabIndex = 6;
            this.lnkTempFolder.TabStop = true;
            this.lnkTempFolder.Text = "Open temp folder";
            this.lnkTempFolder.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkTempFolder_LinkClicked);
            //
            // lnkAdmin
            //
            this.lnkAdmin.AutoSize = true;
            this.lnkAdmin.Location = new System.Drawing.Point(16, 412);
            this.lnkAdmin.Name = "lnkAdmin";
            this.lnkAdmin.Size = new System.Drawing.Size(130, 15);
            this.lnkAdmin.TabIndex = 4;
            this.lnkAdmin.TabStop = true;
            this.lnkAdmin.Text = "Restart as administrator";
            this.lnkAdmin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkAdmin_LinkClicked);
            //
            // tabPageExplorer
            //
            this.tabPageExplorer.Controls.Add(this.lblExplorerInfo);
            this.tabPageExplorer.Controls.Add(this.grpMenuRegistry);
            this.tabPageExplorer.Controls.Add(this.grpMenuRegFiles);
            this.tabPageExplorer.Location = new System.Drawing.Point(4, 24);
            this.tabPageExplorer.Name = "tabPageExplorer";
            this.tabPageExplorer.Padding = new System.Windows.Forms.Padding(12);
            this.tabPageExplorer.Size = new System.Drawing.Size(876, 447);
            this.tabPageExplorer.TabIndex = 2;
            this.tabPageExplorer.Text = "Explorer menu";
            this.tabPageExplorer.UseVisualStyleBackColor = true;
            //
            // lblExplorerInfo
            //
            this.lblExplorerInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblExplorerInfo.Location = new System.Drawing.Point(16, 12);
            this.lblExplorerInfo.Name = "lblExplorerInfo";
            this.lblExplorerInfo.Size = new System.Drawing.Size(840, 92);
            this.lblExplorerInfo.TabIndex = 0;
            this.lblExplorerInfo.Text = "Adds \"Add to WinConsolesToTray\" to the right-click menu of .bat, .cmd and .ps1 files, \"Open in WinConsolesToTray (folder console)\" to folders, " +
    "and \"Open this folder in WinConsolesToTray (folder console)\" to the empty space inside an open folder. " +
    "Clicking it opens the Add dialog in the running WinConsolesToTray.\r\n\r\n" +
    "Only your Windows user is changed (HKEY_CURRENT_USER), so no administrator rights are needed.\r\n" +
    "Windows 11: on a normal right-click the items are under \"Show more options\"; with Shift+right-click they are in the menu directly.";
            //
            // grpMenuRegistry
            //
            this.grpMenuRegistry.Controls.Add(this.btnMenuAdd);
            this.grpMenuRegistry.Controls.Add(this.btnMenuAddShift);
            this.grpMenuRegistry.Controls.Add(this.btnMenuRemove);
            this.grpMenuRegistry.Controls.Add(this.lblMenuStatus);
            this.grpMenuRegistry.Location = new System.Drawing.Point(16, 112);
            this.grpMenuRegistry.Name = "grpMenuRegistry";
            this.grpMenuRegistry.Size = new System.Drawing.Size(640, 112);
            this.grpMenuRegistry.TabIndex = 1;
            this.grpMenuRegistry.TabStop = false;
            this.grpMenuRegistry.Text = "Change the menu now (registry)";
            //
            // btnMenuAdd
            //
            this.btnMenuAdd.Location = new System.Drawing.Point(16, 26);
            this.btnMenuAdd.Name = "btnMenuAdd";
            this.btnMenuAdd.Size = new System.Drawing.Size(190, 28);
            this.btnMenuAdd.TabIndex = 0;
            this.btnMenuAdd.Text = "Add to right-click menu";
            this.btnMenuAdd.UseVisualStyleBackColor = true;
            this.btnMenuAdd.Click += new System.EventHandler(this.btnMenuAdd_Click);
            //
            // btnMenuAddShift
            //
            this.btnMenuAddShift.Location = new System.Drawing.Point(214, 26);
            this.btnMenuAddShift.Name = "btnMenuAddShift";
            this.btnMenuAddShift.Size = new System.Drawing.Size(230, 28);
            this.btnMenuAddShift.TabIndex = 1;
            this.btnMenuAddShift.Text = "Add to Shift+right-click menu only";
            this.btnMenuAddShift.UseVisualStyleBackColor = true;
            this.btnMenuAddShift.Click += new System.EventHandler(this.btnMenuAddShift_Click);
            //
            // btnMenuRemove
            //
            this.btnMenuRemove.Location = new System.Drawing.Point(452, 26);
            this.btnMenuRemove.Name = "btnMenuRemove";
            this.btnMenuRemove.Size = new System.Drawing.Size(170, 28);
            this.btnMenuRemove.TabIndex = 2;
            this.btnMenuRemove.Text = "Remove from menu";
            this.btnMenuRemove.UseVisualStyleBackColor = true;
            this.btnMenuRemove.Click += new System.EventHandler(this.btnMenuRemove_Click);
            //
            // lblMenuStatus
            //
            this.lblMenuStatus.Location = new System.Drawing.Point(16, 62);
            this.lblMenuStatus.Name = "lblMenuStatus";
            this.lblMenuStatus.Size = new System.Drawing.Size(606, 40);
            this.lblMenuStatus.TabIndex = 3;
            this.lblMenuStatus.Text = "Now: not in the menu";
            //
            // grpMenuRegFiles
            //
            this.grpMenuRegFiles.Controls.Add(this.btnMakeRegFiles);
            this.grpMenuRegFiles.Controls.Add(this.lnkRegFolder);
            this.grpMenuRegFiles.Controls.Add(this.lblRegFilesInfo);
            this.grpMenuRegFiles.Location = new System.Drawing.Point(16, 236);
            this.grpMenuRegFiles.Name = "grpMenuRegFiles";
            this.grpMenuRegFiles.Size = new System.Drawing.Size(640, 112);
            this.grpMenuRegFiles.TabIndex = 2;
            this.grpMenuRegFiles.TabStop = false;
            this.grpMenuRegFiles.Text = "Or use .reg files (to look at, keep or run by double-click)";
            //
            // btnMakeRegFiles
            //
            this.btnMakeRegFiles.Location = new System.Drawing.Point(16, 26);
            this.btnMakeRegFiles.Name = "btnMakeRegFiles";
            this.btnMakeRegFiles.Size = new System.Drawing.Size(190, 28);
            this.btnMakeRegFiles.TabIndex = 0;
            this.btnMakeRegFiles.Text = "Create the 3 .reg files";
            this.btnMakeRegFiles.UseVisualStyleBackColor = true;
            this.btnMakeRegFiles.Click += new System.EventHandler(this.btnMakeRegFiles_Click);
            //
            // lnkRegFolder
            //
            this.lnkRegFolder.AutoEllipsis = true;
            this.lnkRegFolder.Location = new System.Drawing.Point(214, 32);
            this.lnkRegFolder.Name = "lnkRegFolder";
            this.lnkRegFolder.Size = new System.Drawing.Size(408, 18);
            this.lnkRegFolder.TabIndex = 1;
            this.lnkRegFolder.TabStop = true;
            this.lnkRegFolder.Text = "Open temp folder";
            this.lnkRegFolder.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRegFolder_LinkClicked);
            //
            // lblRegFilesInfo
            //
            this.lblRegFilesInfo.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRegFilesInfo.Location = new System.Drawing.Point(16, 62);
            this.lblRegFilesInfo.Name = "lblRegFilesInfo";
            this.lblRegFilesInfo.Size = new System.Drawing.Size(606, 40);
            this.lblRegFilesInfo.TabIndex = 2;
            this.lblRegFilesInfo.Text = "1 = right-click menu, 2 = Shift+right-click menu, 3 = remove. They are written to %TEMP%\\Telemok\\WinConsolesToTray " +
    "and deleted when WinConsolesToTray exits; copy them elsewhere to keep them.";
            //
            // tabPageCommunity
            //
            this.tabPageCommunity.Controls.Add(this.lblCommunityIntro);
            this.tabPageCommunity.Controls.Add(this.lnkPatreon);
            this.tabPageCommunity.Controls.Add(this.lblPatreon);
            this.tabPageCommunity.Controls.Add(this.lnkTelegram);
            this.tabPageCommunity.Controls.Add(this.lblTelegram);
            this.tabPageCommunity.Controls.Add(this.lnkWhatsApp);
            this.tabPageCommunity.Controls.Add(this.lblWhatsApp);
            this.tabPageCommunity.Controls.Add(this.lnkReleases);
            this.tabPageCommunity.Controls.Add(this.lblReleases);
            this.tabPageCommunity.Controls.Add(this.lnkDiscussions);
            this.tabPageCommunity.Controls.Add(this.lblDiscussions);
            this.tabPageCommunity.AutoScroll = true;
            this.tabPageCommunity.Location = new System.Drawing.Point(4, 24);
            this.tabPageCommunity.Name = "tabPageCommunity";
            this.tabPageCommunity.Padding = new System.Windows.Forms.Padding(12);
            this.tabPageCommunity.Size = new System.Drawing.Size(876, 447);
            this.tabPageCommunity.TabIndex = 5;
            this.tabPageCommunity.Text = "Donate & community";
            this.tabPageCommunity.UseVisualStyleBackColor = true;
            this.tabPageCommunity.Resize += new System.EventHandler(this.tabPageCommunity_Resize);
            //
            // ctxCommunity
            //
            this.ctxCommunity.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiCommunityUrl,
            this.tsmiCommunityCopy,
            this.tsmiCommunityOpen});
            this.ctxCommunity.Name = "ctxCommunity";
            this.ctxCommunity.Size = new System.Drawing.Size(220, 70);
            this.ctxCommunity.Opening += new System.ComponentModel.CancelEventHandler(this.ctxCommunity_Opening);
            //
            // tsmiCommunityUrl
            //
            this.tsmiCommunityUrl.Enabled = false;
            this.tsmiCommunityUrl.Name = "tsmiCommunityUrl";
            this.tsmiCommunityUrl.Size = new System.Drawing.Size(219, 22);
            this.tsmiCommunityUrl.Text = "https://";
            //
            // tsmiCommunityCopy
            //
            this.tsmiCommunityCopy.Name = "tsmiCommunityCopy";
            this.tsmiCommunityCopy.Size = new System.Drawing.Size(219, 22);
            this.tsmiCommunityCopy.Text = "Copy to clipboard";
            this.tsmiCommunityCopy.Click += new System.EventHandler(this.tsmiCommunityCopy_Click);
            //
            // tsmiCommunityOpen
            //
            this.tsmiCommunityOpen.Name = "tsmiCommunityOpen";
            this.tsmiCommunityOpen.Size = new System.Drawing.Size(219, 22);
            this.tsmiCommunityOpen.Text = "Open in system browser";
            this.tsmiCommunityOpen.Click += new System.EventHandler(this.tsmiCommunityOpen_Click);
            //
            // toolTipCommunity
            //
            this.toolTipCommunity.AutoPopDelay = 15000;
            //
            // lblCommunityIntro
            //
            this.lblCommunityIntro.AutoSize = true;
            this.lblCommunityIntro.Location = new System.Drawing.Point(16, 16);
            this.lblCommunityIntro.Name = "lblCommunityIntro";
            this.lblCommunityIntro.Size = new System.Drawing.Size(560, 15);
            this.lblCommunityIntro.TabIndex = 0;
            this.lblCommunityIntro.Text = "WinConsolesToTray is free. If it saves you time, you can support it, or come and talk about it:";
            //
            // lnkPatreon
            //
            this.lnkPatreon.AutoSize = true;
            this.lnkPatreon.ContextMenuStrip = this.ctxCommunity;
            this.lnkPatreon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lnkPatreon.Location = new System.Drawing.Point(16, 52);
            this.lnkPatreon.Name = "lnkPatreon";
            this.lnkPatreon.Size = new System.Drawing.Size(250, 17);
            this.lnkPatreon.TabIndex = 1;
            this.lnkPatreon.TabStop = true;
            this.lnkPatreon.Tag = "https://www.patreon.com/Telemok/posts/winconsolestotra-179232640";
            this.lnkPatreon.Text = "Patreon - support the development";
            this.lnkPatreon.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCommunity_LinkClicked);
            //
            // lblPatreon
            //
            this.lblPatreon.AutoSize = true;
            this.lblPatreon.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblPatreon.Location = new System.Drawing.Point(32, 73);
            this.lblPatreon.Name = "lblPatreon";
            this.lblPatreon.Size = new System.Drawing.Size(500, 15);
            this.lblPatreon.TabIndex = 2;
            this.lblPatreon.Text = "Donate to keep the app free and growing; news about new versions and plans.";
            //
            // lnkTelegram
            //
            this.lnkTelegram.AutoSize = true;
            this.lnkTelegram.ContextMenuStrip = this.ctxCommunity;
            this.lnkTelegram.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lnkTelegram.Location = new System.Drawing.Point(16, 114);
            this.lnkTelegram.Name = "lnkTelegram";
            this.lnkTelegram.Size = new System.Drawing.Size(250, 17);
            this.lnkTelegram.TabIndex = 3;
            this.lnkTelegram.TabStop = true;
            this.lnkTelegram.Tag = "https://t.me/github_Telemok_WinConsolesToTray";
            this.lnkTelegram.Text = "Telegram group";
            this.lnkTelegram.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCommunity_LinkClicked);
            //
            // lblTelegram
            //
            this.lblTelegram.AutoSize = true;
            this.lblTelegram.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTelegram.Location = new System.Drawing.Point(32, 135);
            this.lblTelegram.Name = "lblTelegram";
            this.lblTelegram.Size = new System.Drawing.Size(500, 15);
            this.lblTelegram.TabIndex = 4;
            this.lblTelegram.Text = "Chat with the author and other users: questions, ideas, bug reports.";
            //
            // lnkWhatsApp
            //
            this.lnkWhatsApp.AutoSize = true;
            this.lnkWhatsApp.ContextMenuStrip = this.ctxCommunity;
            this.lnkWhatsApp.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lnkWhatsApp.Location = new System.Drawing.Point(16, 176);
            this.lnkWhatsApp.Name = "lnkWhatsApp";
            this.lnkWhatsApp.Size = new System.Drawing.Size(250, 17);
            this.lnkWhatsApp.TabIndex = 5;
            this.lnkWhatsApp.TabStop = true;
            this.lnkWhatsApp.Tag = "https://chat.whatsapp.com/Kt3l7OhCXlgCP8ul8DUUph";
            this.lnkWhatsApp.Text = "WhatsApp group";
            this.lnkWhatsApp.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCommunity_LinkClicked);
            //
            // lblWhatsApp
            //
            this.lblWhatsApp.AutoSize = true;
            this.lblWhatsApp.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblWhatsApp.Location = new System.Drawing.Point(32, 197);
            this.lblWhatsApp.Name = "lblWhatsApp";
            this.lblWhatsApp.Size = new System.Drawing.Size(500, 15);
            this.lblWhatsApp.TabIndex = 6;
            this.lblWhatsApp.Text = "The same community in WhatsApp: talk, ask for help, report bugs.";
            //
            // lnkReleases
            //
            this.lnkReleases.AutoSize = true;
            this.lnkReleases.ContextMenuStrip = this.ctxCommunity;
            this.lnkReleases.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lnkReleases.Location = new System.Drawing.Point(16, 238);
            this.lnkReleases.Name = "lnkReleases";
            this.lnkReleases.Size = new System.Drawing.Size(250, 17);
            this.lnkReleases.TabIndex = 7;
            this.lnkReleases.TabStop = true;
            this.lnkReleases.Tag = "https://github.com/Telemok/WinConsolesToTray/releases";
            this.lnkReleases.Text = "GitHub Releases";
            this.lnkReleases.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCommunity_LinkClicked);
            //
            // lblReleases
            //
            this.lblReleases.AutoSize = true;
            this.lblReleases.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblReleases.Location = new System.Drawing.Point(32, 259);
            this.lblReleases.Name = "lblReleases";
            this.lblReleases.Size = new System.Drawing.Size(500, 15);
            this.lblReleases.TabIndex = 8;
            this.lblReleases.Text = "Download the latest version and read what changed in each release.";
            //
            // lnkDiscussions
            //
            this.lnkDiscussions.AutoSize = true;
            this.lnkDiscussions.ContextMenuStrip = this.ctxCommunity;
            this.lnkDiscussions.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lnkDiscussions.Location = new System.Drawing.Point(16, 300);
            this.lnkDiscussions.Name = "lnkDiscussions";
            this.lnkDiscussions.Size = new System.Drawing.Size(250, 17);
            this.lnkDiscussions.TabIndex = 9;
            this.lnkDiscussions.TabStop = true;
            this.lnkDiscussions.Tag = "https://github.com/Telemok/WinConsolesToTray/discussions";
            this.lnkDiscussions.Text = "GitHub Discussions";
            this.lnkDiscussions.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCommunity_LinkClicked);
            //
            // lblDiscussions
            //
            this.lblDiscussions.AutoSize = true;
            this.lblDiscussions.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDiscussions.Location = new System.Drawing.Point(32, 321);
            this.lblDiscussions.Name = "lblDiscussions";
            this.lblDiscussions.Size = new System.Drawing.Size(500, 15);
            this.lblDiscussions.TabIndex = 10;
            this.lblDiscussions.Text = "Public questions, feature ideas and bug reports that everyone can find later.";
            //
            // tabPageWindows
            //
            this.tabPageWindows.Controls.Add(this.lblArrangeIntro);
            this.tabPageWindows.Controls.Add(this.btnArrangeFrame);
            this.tabPageWindows.Controls.Add(this.lblArrangeFrame);
            this.tabPageWindows.Controls.Add(this.btnArrangeDisplay);
            this.tabPageWindows.Controls.Add(this.lblArrangeDisplay);
            this.tabPageWindows.Controls.Add(this.btnArrangeAll);
            this.tabPageWindows.Controls.Add(this.lblArrangeAll);
            this.tabPageWindows.AutoScroll = true;
            this.tabPageWindows.Location = new System.Drawing.Point(4, 24);
            this.tabPageWindows.Name = "tabPageWindows";
            this.tabPageWindows.Size = new System.Drawing.Size(876, 447);
            this.tabPageWindows.TabIndex = 6;
            this.tabPageWindows.Text = "Windows";
            this.tabPageWindows.UseVisualStyleBackColor = true;
            this.tabPageWindows.Resize += new System.EventHandler(this.tabPageWindows_Resize);
            //
            // lblArrangeIntro
            //
            this.lblArrangeIntro.Location = new System.Drawing.Point(16, 16);
            this.lblArrangeIntro.Name = "lblArrangeIntro";
            this.lblArrangeIntro.Size = new System.Drawing.Size(600, 30);
            this.lblArrangeIntro.TabIndex = 0;
            this.lblArrangeIntro.Text = "Show the main window and the windows of all started apps at the same time, without overlapping:";
            //
            // btnArrangeFrame
            //
            this.btnArrangeFrame.Location = new System.Drawing.Point(16, 56);
            this.btnArrangeFrame.Name = "btnArrangeFrame";
            this.btnArrangeFrame.Size = new System.Drawing.Size(240, 32);
            this.btnArrangeFrame.TabIndex = 1;
            this.btnArrangeFrame.Text = "In the main window's place";
            this.btnArrangeFrame.UseVisualStyleBackColor = true;
            this.btnArrangeFrame.Click += new System.EventHandler(this.btnArrangeFrame_Click);
            //
            // lblArrangeFrame
            //
            this.lblArrangeFrame.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblArrangeFrame.Location = new System.Drawing.Point(16, 92);
            this.lblArrangeFrame.Name = "lblArrangeFrame";
            this.lblArrangeFrame.Size = new System.Drawing.Size(600, 15);
            this.lblArrangeFrame.TabIndex = 2;
            this.lblArrangeFrame.Text = "All windows share the space the main window has now. Make it bigger first if there are many apps.";
            //
            // btnArrangeDisplay
            //
            this.btnArrangeDisplay.Location = new System.Drawing.Point(16, 132);
            this.btnArrangeDisplay.Name = "btnArrangeDisplay";
            this.btnArrangeDisplay.Size = new System.Drawing.Size(240, 32);
            this.btnArrangeDisplay.TabIndex = 3;
            this.btnArrangeDisplay.Text = "On this display";
            this.btnArrangeDisplay.UseVisualStyleBackColor = true;
            this.btnArrangeDisplay.Click += new System.EventHandler(this.btnArrangeDisplay_Click);
            //
            // lblArrangeDisplay
            //
            this.lblArrangeDisplay.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblArrangeDisplay.Location = new System.Drawing.Point(16, 168);
            this.lblArrangeDisplay.Name = "lblArrangeDisplay";
            this.lblArrangeDisplay.Size = new System.Drawing.Size(600, 15);
            this.lblArrangeDisplay.TabIndex = 4;
            this.lblArrangeDisplay.Text = "All windows fill the display where the main window is. Consoles with opened web pages get more space.";
            //
            // btnArrangeAll
            //
            this.btnArrangeAll.Location = new System.Drawing.Point(16, 208);
            this.btnArrangeAll.Name = "btnArrangeAll";
            this.btnArrangeAll.Size = new System.Drawing.Size(240, 32);
            this.btnArrangeAll.TabIndex = 5;
            this.btnArrangeAll.Text = "On all displays";
            this.btnArrangeAll.UseVisualStyleBackColor = true;
            this.btnArrangeAll.Click += new System.EventHandler(this.btnArrangeAll_Click);
            //
            // lblArrangeAll
            //
            this.lblArrangeAll.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblArrangeAll.Location = new System.Drawing.Point(16, 244);
            this.lblArrangeAll.Name = "lblArrangeAll";
            this.lblArrangeAll.Size = new System.Drawing.Size(600, 15);
            this.lblArrangeAll.TabIndex = 6;
            this.lblArrangeAll.Text = "All windows are divided between all your displays. Consoles with opened web pages get more space.";
            //
            // tabPageLicense
            //
            this.tabPageLicense.Controls.Add(this.lblLicenseTitle);
            this.tabPageLicense.Controls.Add(this.lnkLicense);
            this.tabPageLicense.Controls.Add(this.txtLicense);
            this.tabPageLicense.Location = new System.Drawing.Point(4, 24);
            this.tabPageLicense.Name = "tabPageLicense";
            this.tabPageLicense.Padding = new System.Windows.Forms.Padding(12);
            this.tabPageLicense.Size = new System.Drawing.Size(876, 447);
            this.tabPageLicense.TabIndex = 3;
            this.tabPageLicense.Text = "License";
            this.tabPageLicense.UseVisualStyleBackColor = true;
            //
            // lblLicenseTitle
            //
            this.lblLicenseTitle.AutoSize = true;
            this.lblLicenseTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLicenseTitle.Location = new System.Drawing.Point(12, 12);
            this.lblLicenseTitle.Name = "lblLicenseTitle";
            this.lblLicenseTitle.Size = new System.Drawing.Size(410, 19);
            this.lblLicenseTitle.TabIndex = 0;
            this.lblLicenseTitle.Text = "MIT License \u2014 free for home and commercial use";
            //
            // lnkLicense
            //
            this.lnkLicense.AutoSize = true;
            this.lnkLicense.Location = new System.Drawing.Point(12, 38);
            this.lnkLicense.Name = "lnkLicense";
            this.lnkLicense.Size = new System.Drawing.Size(420, 15);
            this.lnkLicense.TabIndex = 1;
            this.lnkLicense.TabStop = true;
            this.lnkLicense.Text = "https://github.com/Telemok/WinConsolesToTray/blob/main/LICENSE";
            this.lnkLicense.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLicense_LinkClicked);
            //
            // txtLicense
            //
            this.txtLicense.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLicense.BackColor = System.Drawing.SystemColors.Window;
            this.txtLicense.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLicense.Location = new System.Drawing.Point(12, 64);
            this.txtLicense.Multiline = true;
            this.txtLicense.Name = "txtLicense";
            this.txtLicense.ReadOnly = true;
            this.txtLicense.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLicense.Size = new System.Drawing.Size(852, 371);
            this.txtLicense.TabIndex = 2;
            //
            // tabPageAbout
            //
            this.tabPageAbout.Controls.Add(this.lblAppName);
            this.tabPageAbout.Controls.Add(this.lblVersion);
            this.tabPageAbout.Controls.Add(this.lblAbout);
            this.tabPageAbout.Controls.Add(this.lnkGitHub);
            this.tabPageAbout.Location = new System.Drawing.Point(4, 24);
            this.tabPageAbout.Name = "tabPageAbout";
            this.tabPageAbout.Padding = new System.Windows.Forms.Padding(12);
            this.tabPageAbout.Size = new System.Drawing.Size(876, 447);
            this.tabPageAbout.TabIndex = 4;
            this.tabPageAbout.Text = "About";
            this.tabPageAbout.UseVisualStyleBackColor = true;
            this.tabPageAbout.AutoScroll = true;
            this.tabPageAbout.Resize += new System.EventHandler(this.tabPageAbout_Resize);
            //
            // lblAppName
            //
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAppName.Location = new System.Drawing.Point(12, 12);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(232, 30);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "WinConsolesToTray";
            //
            // lblVersion
            //
            this.lblVersion.AutoSize = true;
            this.lblVersion.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblVersion.Location = new System.Drawing.Point(15, 46);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(60, 15);
            this.lblVersion.TabIndex = 1;
            this.lblVersion.Text = "Version";
            //
            // lblAbout
            //
            this.lblAbout.Location = new System.Drawing.Point(15, 74);
            this.lblAbout.Name = "lblAbout";
            this.lblAbout.Size = new System.Drawing.Size(846, 250);
            this.lblAbout.TabIndex = 2;
            this.lblAbout.Text = "Runs your console apps (.bat, .ps1, .exe) hidden, with one tray icon per app.\r\n\r\n" +
    "\u2022  Small and light: the app is under 2 MB. With no consoles running it uses under 25 MB of RAM and almost no CPU in the background.\r\n" +
    "\u2022  No spying: nothing about you or your computer is collected.\r\n" +
    "\u2022  No hidden logging: the only logs are the console output logs, kept on your PC in the settings folder.\r\n" +
    "\u2022  No internet: the app itself never connects to the internet (your console apps may). Web tabs load only the pages you open (Microsoft Edge WebView2 engine; it follows your Windows/Edge diagnostic settings).\r\n" +
    "\u2022  No telemetry, no update checks, no ads.\r\n" +
    "\u2022  Nothing keeps running after you exit: exiting stops the app and every app it started. (Closing this window only hides it to the tray. It starts with Windows only if you turn that on.)\r\n" +
    "\u2022  Free to use at home and at work (MIT License).\r\n" +
    "\u2022  No warranty: provided \"as is\".";
            //
            // lnkGitHub
            //
            this.lnkGitHub.AutoSize = true;
            this.lnkGitHub.Location = new System.Drawing.Point(15, 334);
            this.lnkGitHub.Name = "lnkGitHub";
            this.lnkGitHub.Size = new System.Drawing.Size(300, 15);
            this.lnkGitHub.TabIndex = 3;
            this.lnkGitHub.TabStop = true;
            this.lnkGitHub.Text = "https://github.com/Telemok/WinConsolesToTray";
            this.lnkGitHub.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkGitHub_LinkClicked);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 475);
            this.Controls.Add(this.tabMain);
            this.MinimumSize = new System.Drawing.Size(640, 400);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WinConsolesToTray";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.KeyPreview = true;
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.VisibleChanged += new System.EventHandler(this.MainForm_VisibleChanged);
            this.tabMain.ResumeLayout(false);
            this.tabPageApps.ResumeLayout(false);
            this.tabPageApps.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.tabPageSettings.ResumeLayout(false);
            this.tabPageSettings.PerformLayout();
            this.grpStartup.ResumeLayout(false);
            this.grpStartup.PerformLayout();
            this.grpTray.ResumeLayout(false);
            this.grpTray.PerformLayout();
            this.grpConsoles.ResumeLayout(false);
            this.grpConsoles.PerformLayout();
            this.tabPageExplorer.ResumeLayout(false);
            this.grpMenuRegistry.ResumeLayout(false);
            this.grpMenuRegFiles.ResumeLayout(false);
            this.ctxCommunity.ResumeLayout(false);
            this.tabPageCommunity.ResumeLayout(false);
            this.tabPageCommunity.PerformLayout();
            this.tabPageWindows.ResumeLayout(false);
            this.tabPageLicense.ResumeLayout(false);
            this.tabPageLicense.PerformLayout();
            this.tabPageAbout.ResumeLayout(false);
            this.tabPageAbout.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabPageApps;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton tsbAdd;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripButton tsbClone;
        private System.Windows.Forms.ToolStripButton tsbRemove;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbStart;
        private System.Windows.Forms.ToolStripButton tsbStop;
        private System.Windows.Forms.ToolStripButton tsbRestart;
        private System.Windows.Forms.ToolStripButton tsbPause;
        private System.Windows.Forms.ToolStripButton tsbConsole;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbUp;
        private System.Windows.Forms.ToolStripButton tsbDown;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private WinConsolesToTray.HoldToolStripButton tsbStartAll;
        private WinConsolesToTray.HoldToolStripButton tsbStopAll;
        private WinConsolesToTray.DoubleBufferedListView listApps;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colLabel;
        private System.Windows.Forms.ColumnHeader colState;
        private System.Windows.Forms.ColumnHeader colCpu;
        private System.Windows.Forms.ColumnHeader colRam;
        private System.Windows.Forms.ColumnHeader colWebCpu;
        private System.Windows.Forms.ColumnHeader colWebRam;
        private System.Windows.Forms.ColumnHeader colPid;
        private System.Windows.Forms.ColumnHeader colShell;
        private System.Windows.Forms.ColumnHeader colCommand;
        private System.Windows.Forms.ImageList imageList;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.TabPage tabPageSettings;
        private System.Windows.Forms.GroupBox grpStartup;
        private System.Windows.Forms.CheckBox chkShowOnStart;
        private System.Windows.Forms.CheckBox chkAutorun;
        private System.Windows.Forms.CheckBox chkRestore;
        private System.Windows.Forms.GroupBox grpTray;
        private System.Windows.Forms.CheckBox chkManagerIcon;
        private System.Windows.Forms.CheckBox chkStoppedIcons;
        private System.Windows.Forms.CheckBox chkNotify;
        private System.Windows.Forms.GroupBox grpConsoles;
        private System.Windows.Forms.CheckBox chkColors;
        private System.Windows.Forms.CheckBox chkKeepOutput;
        private System.Windows.Forms.LinkLabel lnkFolder;
        private System.Windows.Forms.LinkLabel lnkExeFolder;
        private System.Windows.Forms.LinkLabel lnkTempFolder;
        private System.Windows.Forms.LinkLabel lnkAdmin;
        private System.Windows.Forms.TabPage tabPageExplorer;
        private System.Windows.Forms.Label lblExplorerInfo;
        private System.Windows.Forms.GroupBox grpMenuRegistry;
        private System.Windows.Forms.Button btnMenuAdd;
        private System.Windows.Forms.Button btnMenuAddShift;
        private System.Windows.Forms.Button btnMenuRemove;
        private System.Windows.Forms.Label lblMenuStatus;
        private System.Windows.Forms.GroupBox grpMenuRegFiles;
        private System.Windows.Forms.Button btnMakeRegFiles;
        private System.Windows.Forms.LinkLabel lnkRegFolder;
        private System.Windows.Forms.Label lblRegFilesInfo;
        private System.Windows.Forms.TabPage tabPageCommunity;
        private System.Windows.Forms.Label lblCommunityIntro;
        private System.Windows.Forms.ContextMenuStrip ctxCommunity;
        private System.Windows.Forms.ToolStripMenuItem tsmiCommunityUrl;
        private System.Windows.Forms.ToolStripMenuItem tsmiCommunityCopy;
        private System.Windows.Forms.ToolStripMenuItem tsmiCommunityOpen;
        private System.Windows.Forms.ToolTip toolTipCommunity;
        private System.Windows.Forms.LinkLabel lnkPatreon;
        private System.Windows.Forms.Label lblPatreon;
        private System.Windows.Forms.LinkLabel lnkTelegram;
        private System.Windows.Forms.Label lblTelegram;
        private System.Windows.Forms.LinkLabel lnkWhatsApp;
        private System.Windows.Forms.Label lblWhatsApp;
        private System.Windows.Forms.LinkLabel lnkReleases;
        private System.Windows.Forms.Label lblReleases;
        private System.Windows.Forms.LinkLabel lnkDiscussions;
        private System.Windows.Forms.Label lblDiscussions;
        private System.Windows.Forms.TabPage tabPageWindows;
        private System.Windows.Forms.Label lblArrangeIntro;
        private System.Windows.Forms.Button btnArrangeFrame;
        private System.Windows.Forms.Label lblArrangeFrame;
        private System.Windows.Forms.Button btnArrangeDisplay;
        private System.Windows.Forms.Label lblArrangeDisplay;
        private System.Windows.Forms.Button btnArrangeAll;
        private System.Windows.Forms.Label lblArrangeAll;
        private System.Windows.Forms.TabPage tabPageLicense;
        private System.Windows.Forms.Label lblLicenseTitle;
        private System.Windows.Forms.LinkLabel lnkLicense;
        private System.Windows.Forms.TextBox txtLicense;
        private System.Windows.Forms.TabPage tabPageAbout;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.LinkLabel lnkGitHub;
    }
}

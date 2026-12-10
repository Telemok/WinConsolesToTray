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
            this.colPid = new System.Windows.Forms.ColumnHeader();
            this.colShell = new System.Windows.Forms.ColumnHeader();
            this.colCommand = new System.Windows.Forms.ColumnHeader();
            this.imageList = new System.Windows.Forms.ImageList(this.components);
            this.panelBottom = new System.Windows.Forms.Panel();
            this.chkAutorun = new System.Windows.Forms.CheckBox();
            this.chkRestore = new System.Windows.Forms.CheckBox();
            this.chkManagerIcon = new System.Windows.Forms.CheckBox();
            this.chkNotify = new System.Windows.Forms.CheckBox();
            this.chkStoppedIcons = new System.Windows.Forms.CheckBox();
            this.chkColors = new System.Windows.Forms.CheckBox();
            this.chkKeepOutput = new System.Windows.Forms.CheckBox();
            this.lnkFolder = new System.Windows.Forms.LinkLabel();
            this.lnkAdmin = new System.Windows.Forms.LinkLabel();
            this.lblHint = new System.Windows.Forms.Label();
            this.toolStrip.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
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
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(884, 25);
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
            this.tsbUp.Name = "tsbUp";
            this.tsbUp.Size = new System.Drawing.Size(23, 22);
            this.tsbUp.Text = "▲";
            this.tsbUp.ToolTipText = "Move up (also changes the order of tray icons)";
            this.tsbUp.Click += new System.EventHandler(this.tsbUp_Click);
            //
            // tsbDown
            //
            this.tsbDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDown.Name = "tsbDown";
            this.tsbDown.Size = new System.Drawing.Size(23, 22);
            this.tsbDown.Text = "▼";
            this.tsbDown.ToolTipText = "Move down";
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
            this.tsbStartAll.ToolTipText = "Hold for 2 seconds to start all apps";
            this.tsbStartAll.HoldCompleted += new System.EventHandler(this.tsbStartAll_HoldCompleted);
            //
            // tsbStopAll
            //
            this.tsbStopAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbStopAll.Name = "tsbStopAll";
            this.tsbStopAll.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(210)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.tsbStopAll.Size = new System.Drawing.Size(52, 22);
            this.tsbStopAll.Text = "Stop all";
            this.tsbStopAll.ToolTipText = "Hold for 2 seconds to stop all apps";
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
            this.colPid,
            this.colShell,
            this.colCommand});
            this.listApps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listApps.FullRowSelect = true;
            this.listApps.HideSelection = false;
            this.listApps.Location = new System.Drawing.Point(0, 25);
            this.listApps.MultiSelect = false;
            this.listApps.Name = "listApps";
            this.listApps.Size = new System.Drawing.Size(884, 352);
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
            // panelBottom
            //
            this.panelBottom.Controls.Add(this.chkAutorun);
            this.panelBottom.Controls.Add(this.chkRestore);
            this.panelBottom.Controls.Add(this.chkManagerIcon);
            this.panelBottom.Controls.Add(this.chkNotify);
            this.panelBottom.Controls.Add(this.chkStoppedIcons);
            this.panelBottom.Controls.Add(this.chkColors);
            this.panelBottom.Controls.Add(this.chkKeepOutput);
            this.panelBottom.Controls.Add(this.lnkFolder);
            this.panelBottom.Controls.Add(this.lnkAdmin);
            this.panelBottom.Controls.Add(this.lblHint);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 377);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(884, 132);
            this.panelBottom.TabIndex = 2;
            //
            // chkAutorun
            //
            this.chkAutorun.AutoSize = true;
            this.chkAutorun.Location = new System.Drawing.Point(12, 8);
            this.chkAutorun.Name = "chkAutorun";
            this.chkAutorun.Size = new System.Drawing.Size(251, 19);
            this.chkAutorun.TabIndex = 0;
            this.chkAutorun.Text = "Start WinConsolesToTray when I sign in";
            this.chkAutorun.UseVisualStyleBackColor = true;
            this.chkAutorun.Click += new System.EventHandler(this.chkAutorun_Click);
            //
            // chkRestore
            //
            this.chkRestore.AutoSize = true;
            this.chkRestore.Location = new System.Drawing.Point(12, 32);
            this.chkRestore.Name = "chkRestore";
            this.chkRestore.Size = new System.Drawing.Size(290, 19);
            this.chkRestore.TabIndex = 1;
            this.chkRestore.Text = "Restart the apps that were running at last exit";
            this.chkRestore.UseVisualStyleBackColor = true;
            this.chkRestore.Click += new System.EventHandler(this.chkRestore_Click);
            //
            // chkManagerIcon
            //
            this.chkManagerIcon.AutoSize = true;
            this.chkManagerIcon.Location = new System.Drawing.Point(330, 8);
            this.chkManagerIcon.Name = "chkManagerIcon";
            this.chkManagerIcon.Size = new System.Drawing.Size(209, 19);
            this.chkManagerIcon.TabIndex = 2;
            this.chkManagerIcon.Text = "Show the manager icon in the tray";
            this.chkManagerIcon.UseVisualStyleBackColor = true;
            this.chkManagerIcon.Click += new System.EventHandler(this.chkManagerIcon_Click);
            //
            // chkNotify
            //
            this.chkNotify.AutoSize = true;
            this.chkNotify.Location = new System.Drawing.Point(330, 32);
            this.chkNotify.Name = "chkNotify";
            this.chkNotify.Size = new System.Drawing.Size(266, 19);
            this.chkNotify.TabIndex = 3;
            this.chkNotify.Text = "Notify when an app waits for input or fails";
            this.chkNotify.UseVisualStyleBackColor = true;
            this.chkNotify.Click += new System.EventHandler(this.chkNotify_Click);
            //
            // chkStoppedIcons
            //
            this.chkStoppedIcons.AutoSize = true;
            this.chkStoppedIcons.Location = new System.Drawing.Point(12, 56);
            this.chkStoppedIcons.Name = "chkStoppedIcons";
            this.chkStoppedIcons.Size = new System.Drawing.Size(218, 19);
            this.chkStoppedIcons.TabIndex = 7;
            this.chkStoppedIcons.Text = "Show tray icons of stopped apps";
            this.chkStoppedIcons.UseVisualStyleBackColor = true;
            this.chkStoppedIcons.Click += new System.EventHandler(this.chkStoppedIcons_Click);
            //
            // chkColors
            //
            this.chkColors.AutoSize = true;
            this.chkColors.Location = new System.Drawing.Point(330, 56);
            this.chkColors.Name = "chkColors";
            this.chkColors.Size = new System.Drawing.Size(330, 19);
            this.chkColors.TabIndex = 8;
            this.chkColors.Text = "Ask apps for colored output (FORCE_COLOR, next start)";
            this.chkColors.UseVisualStyleBackColor = true;
            this.chkColors.Click += new System.EventHandler(this.chkColors_Click);
            //
            // chkKeepOutput
            //
            this.chkKeepOutput.AutoSize = true;
            this.chkKeepOutput.Location = new System.Drawing.Point(12, 80);
            this.chkKeepOutput.Name = "chkKeepOutput";
            this.chkKeepOutput.Size = new System.Drawing.Size(330, 19);
            this.chkKeepOutput.TabIndex = 9;
            this.chkKeepOutput.Text = "Keep output of earlier runs in the console (otherwise each start begins empty)";
            this.chkKeepOutput.UseVisualStyleBackColor = true;
            this.chkKeepOutput.Click += new System.EventHandler(this.chkKeepOutput_Click);
            //
            // lnkFolder
            //
            this.lnkFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkFolder.AutoSize = true;
            this.lnkFolder.Location = new System.Drawing.Point(742, 9);
            this.lnkFolder.Name = "lnkFolder";
            this.lnkFolder.Size = new System.Drawing.Size(130, 15);
            this.lnkFolder.TabIndex = 4;
            this.lnkFolder.TabStop = true;
            this.lnkFolder.Text = "Open settings folder";
            this.lnkFolder.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkFolder_LinkClicked);
            //
            // lnkAdmin
            //
            this.lnkAdmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkAdmin.AutoSize = true;
            this.lnkAdmin.Location = new System.Drawing.Point(742, 33);
            this.lnkAdmin.Name = "lnkAdmin";
            this.lnkAdmin.Size = new System.Drawing.Size(130, 15);
            this.lnkAdmin.TabIndex = 5;
            this.lnkAdmin.TabStop = true;
            this.lnkAdmin.Text = "Restart as administrator";
            this.lnkAdmin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkAdmin_LinkClicked);
            //
            // lblHint
            //
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(12, 106);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(860, 18);
            this.lblHint.TabIndex = 6;
            this.lblHint.Text = "Tip: drop .bat / .ps1 / .exe files or a tool folder on the list. Hold \"Start all\" / \"Stop all\" for 2 seconds. Closing this window keeps everything running.";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 509);
            this.Controls.Add(this.listApps);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.toolStrip);
            this.MinimumSize = new System.Drawing.Size(640, 360);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WinConsolesToTray";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.VisibleChanged += new System.EventHandler(this.MainForm_VisibleChanged);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.ColumnHeader colPid;
        private System.Windows.Forms.ColumnHeader colShell;
        private System.Windows.Forms.ColumnHeader colCommand;
        private System.Windows.Forms.ImageList imageList;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.CheckBox chkAutorun;
        private System.Windows.Forms.CheckBox chkRestore;
        private System.Windows.Forms.CheckBox chkManagerIcon;
        private System.Windows.Forms.CheckBox chkNotify;
        private System.Windows.Forms.CheckBox chkStoppedIcons;
        private System.Windows.Forms.CheckBox chkColors;
        private System.Windows.Forms.CheckBox chkKeepOutput;
        private System.Windows.Forms.LinkLabel lnkFolder;
        private System.Windows.Forms.LinkLabel lnkAdmin;
        private System.Windows.Forms.Label lblHint;
    }
}

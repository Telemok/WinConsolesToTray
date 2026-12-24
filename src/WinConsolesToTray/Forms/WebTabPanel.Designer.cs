// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

namespace WinConsolesToTray
{
    partial class WebTabPanel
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
            if (disposing)
            {
                CloseWeb();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tsbBack = new System.Windows.Forms.ToolStripButton();
            this.tsbForward = new System.Windows.Forms.ToolStripButton();
            this.tsbReload = new System.Windows.Forms.ToolStripButton();
            this.tstUrl = new System.Windows.Forms.ToolStripTextBox();
            this.tsbCopy = new System.Windows.Forms.ToolStripButton();
            this.tsbNewTab = new System.Windows.Forms.ToolStripButton();
            this.tsbSystem = new System.Windows.Forms.ToolStripButton();
            this.tsbDevTools = new System.Windows.Forms.ToolStripButton();
            this.tslStats = new System.Windows.Forms.ToolStripLabel();
            this.panelHost = new System.Windows.Forms.Panel();
            this.lnkRuntime = new System.Windows.Forms.LinkLabel();
            this.lblMessage = new System.Windows.Forms.Label();
            this.toolStrip.SuspendLayout();
            this.panelHost.SuspendLayout();
            this.SuspendLayout();
            //
            // toolStrip
            //
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbBack,
            this.tsbForward,
            this.tsbReload,
            this.tstUrl,
            this.tsbCopy,
            this.tsbNewTab,
            this.tsbSystem,
            this.tsbDevTools,
            this.tslStats});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(800, 25);
            this.toolStrip.TabIndex = 0;
            this.toolStrip.Resize += new System.EventHandler(this.toolStrip_Resize);
            //
            // tsbBack
            //
            this.tsbBack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbBack.Enabled = false;
            this.tsbBack.Name = "tsbBack";
            this.tsbBack.Size = new System.Drawing.Size(23, 22);
            this.tsbBack.Text = "◀";
            this.tsbBack.ToolTipText = "Back";
            this.tsbBack.Click += new System.EventHandler(this.tsbBack_Click);
            //
            // tsbForward
            //
            this.tsbForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbForward.Enabled = false;
            this.tsbForward.Name = "tsbForward";
            this.tsbForward.Size = new System.Drawing.Size(23, 22);
            this.tsbForward.Text = "▶";
            this.tsbForward.ToolTipText = "Forward";
            this.tsbForward.Click += new System.EventHandler(this.tsbForward_Click);
            //
            // tsbReload
            //
            this.tsbReload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbReload.Name = "tsbReload";
            this.tsbReload.Size = new System.Drawing.Size(23, 22);
            this.tsbReload.Text = "↻";
            this.tsbReload.ToolTipText = "Reload";
            this.tsbReload.Click += new System.EventHandler(this.tsbReload_Click);
            //
            // tstUrl
            //
            this.tstUrl.BackColor = System.Drawing.SystemColors.Window;
            this.tstUrl.Name = "tstUrl";
            this.tstUrl.ReadOnly = true;
            this.tstUrl.Size = new System.Drawing.Size(400, 25);
            this.tstUrl.ToolTipText = "Address (read-only)";
            //
            // tsbCopy
            //
            this.tsbCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCopy.Name = "tsbCopy";
            this.tsbCopy.Size = new System.Drawing.Size(39, 22);
            this.tsbCopy.Text = "Copy";
            this.tsbCopy.ToolTipText = "Copy the address";
            this.tsbCopy.Click += new System.EventHandler(this.tsbCopy_Click);
            //
            // tsbNewTab
            //
            this.tsbNewTab.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNewTab.Name = "tsbNewTab";
            this.tsbNewTab.Size = new System.Drawing.Size(56, 22);
            this.tsbNewTab.Text = "New tab";
            this.tsbNewTab.ToolTipText = "Open this address in a new tab";
            this.tsbNewTab.Click += new System.EventHandler(this.tsbNewTab_Click);
            //
            // tsbSystem
            //
            this.tsbSystem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSystem.Name = "tsbSystem";
            this.tsbSystem.Size = new System.Drawing.Size(100, 22);
            this.tsbSystem.Text = "System browser";
            this.tsbSystem.ToolTipText = "Open this address in the system browser";
            this.tsbSystem.Click += new System.EventHandler(this.tsbSystem_Click);
            //
            // tsbDevTools
            //
            this.tsbDevTools.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDevTools.Name = "tsbDevTools";
            this.tsbDevTools.Size = new System.Drawing.Size(29, 22);
            this.tsbDevTools.Text = "F12";
            this.tsbDevTools.ToolTipText = "Developer tools";
            this.tsbDevTools.Click += new System.EventHandler(this.tsbDevTools_Click);
            //
            // tslStats
            //
            this.tslStats.ForeColor = System.Drawing.SystemColors.GrayText;
            this.tslStats.Name = "tslStats";
            this.tslStats.Size = new System.Drawing.Size(0, 22);
            this.tslStats.ToolTipText = "This page's process / the Edge engine shared by all web tabs";
            //
            // panelHost
            //
            this.panelHost.Controls.Add(this.lnkRuntime);
            this.panelHost.Controls.Add(this.lblMessage);
            this.panelHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHost.Location = new System.Drawing.Point(0, 25);
            this.panelHost.Name = "panelHost";
            this.panelHost.Size = new System.Drawing.Size(800, 375);
            this.panelHost.TabIndex = 1;
            //
            // lnkRuntime
            //
            this.lnkRuntime.AutoSize = true;
            this.lnkRuntime.Location = new System.Drawing.Point(16, 64);
            this.lnkRuntime.Name = "lnkRuntime";
            this.lnkRuntime.Size = new System.Drawing.Size(220, 15);
            this.lnkRuntime.TabIndex = 1;
            this.lnkRuntime.TabStop = true;
            this.lnkRuntime.Text = "Download the WebView2 Runtime (Microsoft)";
            this.lnkRuntime.Visible = false;
            this.lnkRuntime.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRuntime_LinkClicked);
            //
            // lblMessage
            //
            this.lblMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMessage.Location = new System.Drawing.Point(16, 16);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(768, 44);
            this.lblMessage.TabIndex = 0;
            this.lblMessage.Visible = false;
            //
            // WebTabPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelHost);
            this.Controls.Add(this.toolStrip);
            this.Name = "WebTabPanel";
            this.Size = new System.Drawing.Size(800, 400);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.panelHost.ResumeLayout(false);
            this.panelHost.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton tsbBack;
        private System.Windows.Forms.ToolStripButton tsbForward;
        private System.Windows.Forms.ToolStripButton tsbReload;
        private System.Windows.Forms.ToolStripTextBox tstUrl;
        private System.Windows.Forms.ToolStripButton tsbCopy;
        private System.Windows.Forms.ToolStripButton tsbNewTab;
        private System.Windows.Forms.ToolStripButton tsbSystem;
        private System.Windows.Forms.ToolStripButton tsbDevTools;
        private System.Windows.Forms.ToolStripLabel tslStats;
        private System.Windows.Forms.Panel panelHost;
        private System.Windows.Forms.LinkLabel lnkRuntime;
        private System.Windows.Forms.Label lblMessage;
    }
}

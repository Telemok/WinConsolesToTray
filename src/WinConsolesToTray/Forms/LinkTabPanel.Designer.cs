// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

namespace WinConsolesToTray
{
    partial class LinkTabPanel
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnOpenHere = new System.Windows.Forms.Button();
            this.btnOpenNewTab = new System.Windows.Forms.Button();
            this.btnOpenSystem = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(16, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 15);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Link found in the output:";
            //
            // txtUrl
            //
            this.txtUrl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUrl.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtUrl.Location = new System.Drawing.Point(16, 36);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.ReadOnly = true;
            this.txtUrl.Size = new System.Drawing.Size(668, 23);
            this.txtUrl.TabIndex = 1;
            //
            // btnCopy
            //
            this.btnCopy.Location = new System.Drawing.Point(16, 72);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(120, 30);
            this.btnCopy.TabIndex = 2;
            this.btnCopy.Text = "Copy link";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            //
            // btnOpenHere
            //
            this.btnOpenHere.Location = new System.Drawing.Point(144, 72);
            this.btnOpenHere.Name = "btnOpenHere";
            this.btnOpenHere.Size = new System.Drawing.Size(120, 30);
            this.btnOpenHere.TabIndex = 3;
            this.btnOpenHere.Text = "Open here";
            this.btnOpenHere.UseVisualStyleBackColor = true;
            this.btnOpenHere.Click += new System.EventHandler(this.btnOpenHere_Click);
            //
            // btnOpenNewTab
            //
            this.btnOpenNewTab.Enabled = false;
            this.btnOpenNewTab.Location = new System.Drawing.Point(272, 72);
            this.btnOpenNewTab.Name = "btnOpenNewTab";
            this.btnOpenNewTab.Size = new System.Drawing.Size(150, 30);
            this.btnOpenNewTab.TabIndex = 4;
            this.btnOpenNewTab.Text = "Open in a new tab";
            this.btnOpenNewTab.UseVisualStyleBackColor = true;
            this.btnOpenNewTab.Click += new System.EventHandler(this.btnOpenNewTab_Click);
            //
            // btnOpenSystem
            //
            this.btnOpenSystem.Location = new System.Drawing.Point(430, 72);
            this.btnOpenSystem.Name = "btnOpenSystem";
            this.btnOpenSystem.Size = new System.Drawing.Size(170, 30);
            this.btnOpenSystem.TabIndex = 5;
            this.btnOpenSystem.Text = "Open in system browser";
            this.btnOpenSystem.UseVisualStyleBackColor = true;
            this.btnOpenSystem.Click += new System.EventHandler(this.btnOpenSystem_Click);
            //
            // lblInfo
            //
            this.lblInfo.AutoSize = true;
            this.lblInfo.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblInfo.Location = new System.Drawing.Point(16, 114);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(330, 15);
            this.lblInfo.TabIndex = 6;
            this.lblInfo.Text = "Not opened — this tab uses no memory until you open it.";
            //
            // LinkTabPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtUrl);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnOpenHere);
            this.Controls.Add(this.btnOpenNewTab);
            this.Controls.Add(this.btnOpenSystem);
            this.Controls.Add(this.lblInfo);
            this.Name = "LinkTabPanel";
            this.Size = new System.Drawing.Size(700, 300);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnOpenHere;
        private System.Windows.Forms.Button btnOpenNewTab;
        private System.Windows.Forms.Button btnOpenSystem;
        private System.Windows.Forms.Label lblInfo;
    }
}

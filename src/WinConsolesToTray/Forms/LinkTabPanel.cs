// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>
    /// Content of a link tab that is not opened: the link and 4 actions. No web view exists yet,
    /// so the tab uses no memory and no disk.
    /// </summary>
    public partial class LinkTabPanel : UserControl
    {
        public LinkTabPanel()
        {
            InitializeComponent();
        }

        public event EventHandler CopyClicked;

        public event EventHandler OpenHereClicked;

        public event EventHandler OpenNewTabClicked;

        public event EventHandler OpenSystemClicked;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Url
        {
            get
            {
                return txtUrl.Text;
            }

            set
            {
                txtUrl.Text = value;
                bool openable = ButtonActions.CanOpen(value);
                btnOpenHere.Enabled = openable;
                btnOpenSystem.Enabled = openable;
                lblInfo.Text = openable
                    ? "Not opened \u2014 this tab uses no memory until you open it."
                    : "WebSocket link: it cannot be shown as a page. Copy it to use it in a client.";
            }
        }

        /// <summary>"Open in a new tab" is available when this link is already open in a tab.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CanOpenNewTab
        {
            get { return btnOpenNewTab.Enabled; }
            set { btnOpenNewTab.Enabled = value && ButtonActions.CanOpen(Url); }
        }

        private static void Raise(EventHandler h, object sender)
        {
            if (h != null)
            {
                h(sender, EventArgs.Empty);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            Raise(CopyClicked, this);
        }

        private void btnOpenHere_Click(object sender, EventArgs e)
        {
            Raise(OpenHereClicked, this);
        }

        private void btnOpenNewTab_Click(object sender, EventArgs e)
        {
            Raise(OpenNewTabClicked, this);
        }

        private void btnOpenSystem_Click(object sender, EventArgs e)
        {
            Raise(OpenSystemClicked, this);
        }
    }
}

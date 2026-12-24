// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace WinConsolesToTray
{
    /// <summary>
    /// An opened link tab: a WebView2 (Edge engine) page with back / forward / reload and a read-only address.
    /// The web view is created only when the tab is opened and freed when the tab is closed.
    /// Pages keep running while the window is hidden in the tray (see <see cref="WebViewHost"/>).
    /// </summary>
    public partial class WebTabPanel : UserControl
    {
        private WebView2 _web;

        public WebTabPanel()
        {
            InitializeComponent();
        }

        /// <summary>The page wants a new window (target="_blank", window.open): the URL to open in a new tab.</summary>
        public event EventHandler<LinkEventArgs> NewTabRequested;

        /// <summary>The page title changed (shown as the tab's tooltip).</summary>
        public event EventHandler TitleChanged;

        public string StartUrl { get; private set; }

        /// <summary>The renderer process of this page (0 until known).</summary>
        public int PageProcessId
        {
            get
            {
                try
                {
                    return _web != null && _web.CoreWebView2 != null ? WebViewHost.ProcessOfFrame(_web.CoreWebView2.FrameId) : 0;
                }
                catch (Exception)
                {
                    return 0;
                }
            }
        }

        /// <summary>Shows the page's CPU/RAM (after each measurement).</summary>
        public void UpdateStats()
        {
            int pid = PageProcessId;
            string text = pid > 0 ? "Page: " + ProcessStats.Get(pid).Format() : "";
            if (WebViewHost.HasEngine)
            {
                text += (text.Length > 0 ? "   " : "") + "Engine: " + WebViewHost.EngineUsage().Format();
            }

            if (tslStats.Text != text)
            {
                tslStats.Text = text;
                toolStrip_Resize(this, EventArgs.Empty);
            }
        }

        public string Title { get; private set; }

        public string CurrentUrl
        {
            get
            {
                try
                {
                    return _web != null && _web.Source != null ? _web.Source.ToString() : StartUrl;
                }
                catch (Exception)
                {
                    return StartUrl;
                }
            }
        }

        /// <summary>Creates the web view and opens the link.</summary>
        public async void Open(string url)
        {
            StartUrl = url;
            tstUrl.Text = url;
            ShowMessage(null, false);
            if (WebViewHost.RuntimeVersion() == null)
            {
                ShowMessage("The Microsoft Edge WebView2 Runtime is not installed, so pages cannot be shown here.\r\nInstall it, or open the link in the system browser.", true);
                return;
            }

            try
            {
                _web = new WebView2();
                _web.Dock = DockStyle.Fill;
                panelHost.Controls.Add(_web);
                CoreWebView2Environment env = await WebViewHost.GetEnvironmentAsync();
                if (_web == null || IsDisposed)
                {
                    return;
                }

                await _web.EnsureCoreWebView2Async(env);
                if (_web == null || IsDisposed)
                {
                    return;
                }

                CoreWebView2 core = _web.CoreWebView2;
                core.NewWindowRequested += Core_NewWindowRequested;
                core.DocumentTitleChanged += Core_DocumentTitleChanged;
                core.SourceChanged += Core_SourceChanged;
                core.HistoryChanged += Core_HistoryChanged;
                core.Navigate(url);
            }
            catch (WebView2RuntimeNotFoundException)
            {
                CloseWeb();
                ShowMessage("The Microsoft Edge WebView2 Runtime is not installed, so pages cannot be shown here.\r\nInstall it, or open the link in the system browser.", true);
            }
            catch (Exception ex)
            {
                CloseWeb();
                ShowMessage("The page cannot be shown here: " + ex.Message, false);
            }
        }

        /// <summary>Frees the web view (its Edge processes end).</summary>
        public void CloseWeb()
        {
            if (_web == null)
            {
                return;
            }

            WebView2 web = _web;
            _web = null;
            try
            {
                panelHost.Controls.Remove(web);
                web.Dispose();
            }
            catch (Exception)
            {
                // already gone
            }
        }

        private void ShowMessage(string text, bool showRuntimeLink)
        {
            lblMessage.Text = text ?? "";
            lblMessage.Visible = text != null;
            lnkRuntime.Visible = showRuntimeLink;
        }

        private void Core_NewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true;
            EventHandler<LinkEventArgs> h = NewTabRequested;
            if (h != null)
            {
                h(this, new LinkEventArgs(e.Uri));
            }
        }

        private void Core_DocumentTitleChanged(object sender, object e)
        {
            Title = _web != null && _web.CoreWebView2 != null ? _web.CoreWebView2.DocumentTitle : "";
            EventHandler h = TitleChanged;
            if (h != null)
            {
                h(this, EventArgs.Empty);
            }
        }

        private void Core_SourceChanged(object sender, CoreWebView2SourceChangedEventArgs e)
        {
            UpdateNavigation();
        }

        private void Core_HistoryChanged(object sender, object e)
        {
            UpdateNavigation();
        }

        private void UpdateNavigation()
        {
            if (_web == null)
            {
                return;
            }

            tstUrl.Text = CurrentUrl;
            tsbBack.Enabled = _web.CanGoBack;
            tsbForward.Enabled = _web.CanGoForward;
        }

        private void toolStrip_Resize(object sender, EventArgs e)
        {
            // the address box takes the free width of the toolbar
            int used = 0;
            foreach (ToolStripItem item in toolStrip.Items)
            {
                if (item != tstUrl && item.Visible)
                {
                    used += item.Width + item.Margin.Horizontal;
                }
            }

            tstUrl.Width = Math.Max(120, toolStrip.ClientSize.Width - used - 24);
        }

        private void tsbBack_Click(object sender, EventArgs e)
        {
            if (_web != null && _web.CanGoBack)
            {
                _web.GoBack();
            }
        }

        private void tsbForward_Click(object sender, EventArgs e)
        {
            if (_web != null && _web.CanGoForward)
            {
                _web.GoForward();
            }
        }

        private void tsbReload_Click(object sender, EventArgs e)
        {
            if (_web != null)
            {
                _web.Reload();
            }
            else if (StartUrl != null)
            {
                Open(StartUrl);
            }
        }

        private void tsbCopy_Click(object sender, EventArgs e)
        {
            ButtonActions.CopyText(CurrentUrl);
        }

        private void tsbNewTab_Click(object sender, EventArgs e)
        {
            EventHandler<LinkEventArgs> h = NewTabRequested;
            if (h != null)
            {
                h(this, new LinkEventArgs(CurrentUrl));
            }
        }

        private void tsbSystem_Click(object sender, EventArgs e)
        {
            ButtonActions.Open(CurrentUrl);
        }

        private void tsbDevTools_Click(object sender, EventArgs e)
        {
            if (_web != null && _web.CoreWebView2 != null)
            {
                _web.CoreWebView2.OpenDevToolsWindow();
            }
        }

        private void lnkRuntime_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ButtonActions.Open(WebViewHost.RuntimeDownloadUrl);
        }
    }

    public sealed class LinkEventArgs : EventArgs
    {
        public LinkEventArgs(string url)
        {
            Url = url;
        }

        public string Url { get; private set; }
    }
}

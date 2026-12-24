// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

namespace WinConsolesToTray
{
    /// <summary>
    /// One WebView2 environment for all web tabs (Microsoft Edge engine that comes with Windows).
    /// Nothing is started until the first web tab is opened.
    /// </summary>
    internal static class WebViewHost
    {
        public const string RuntimeDownloadUrl = "https://go.microsoft.com/fwlink/p/?LinkId=2124703";

        /// <summary>
        /// Pages keep running at full speed when the console window is hidden in the tray or the tab is not selected
        /// (no timer throttling of hidden pages, so WebSocket clients, timers etc. keep working).
        /// </summary>
        private const string BrowserArguments =
            "--disable-background-timer-throttling --disable-renderer-backgrounding --disable-backgrounding-occluded-windows";

        private static Task<CoreWebView2Environment> _environment;

        /// <summary>Cookies and cache of the web tabs: %LocalAppData%\WinConsolesToTray\WebView2 (or next to the exe in portable mode).</summary>
        public static string UserDataFolder
        {
            get
            {
                string exeDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
                bool portable = string.Equals(SettingsStore.Folder.TrimEnd('\\'), exeDir, StringComparison.OrdinalIgnoreCase);
                string root = portable ? exeDir : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Program.AppName);
                return Path.Combine(root, "WebView2");
            }
        }

        public static Task<CoreWebView2Environment> GetEnvironmentAsync()
        {
            if (_environment == null || _environment.IsFaulted || _environment.IsCanceled)
            {
                var options = new CoreWebView2EnvironmentOptions(BrowserArguments);
                _environment = CoreWebView2Environment.CreateAsync(null, UserDataFolder, options);
            }

            return _environment;
        }

        /// <summary>The installed WebView2 Runtime version, or null if it is not installed.</summary>
        public static string RuntimeVersion()
        {
            try
            {
                return CoreWebView2Environment.GetAvailableBrowserVersionString(null);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}

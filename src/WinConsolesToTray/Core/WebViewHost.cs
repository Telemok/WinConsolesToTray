// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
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

        // =====================================================================
        // CPU / RAM of the Edge processes
        // =====================================================================

        private static bool _sampling;

        /// <summary>Main frame id of a page -> the renderer process that runs it.</summary>
        private static Dictionary<uint, int> _frameProcess = new Dictionary<uint, int>();

        /// <summary>Browser, GPU and utility processes: shared by all web tabs.</summary>
        private static List<int> _enginePids = new List<int>();

        /// <summary>Raised on the UI thread after a new measurement.</summary>
        public static event EventHandler Sampled;

        public static bool HasEngine
        {
            get { return _enginePids.Count > 0; }
        }

        /// <summary>The renderer process of a page (0 if unknown).</summary>
        public static int ProcessOfFrame(uint mainFrameId)
        {
            int pid;
            return _frameProcess.TryGetValue(mainFrameId, out pid) ? pid : 0;
        }

        /// <summary>CPU/RAM of the shared Edge engine processes (browser, GPU, utilities).</summary>
        public static ProcessUsage EngineUsage()
        {
            return ProcessStats.Get(_enginePids);
        }

        /// <summary>
        /// Asks WebView2 which processes run which pages and measures them. Does nothing (and starts nothing)
        /// until a web tab has been opened. Call on the UI thread every ~2 s.
        /// </summary>
        public static async void SampleAsync()
        {
            if (_sampling || _environment == null || _environment.Status != TaskStatus.RanToCompletion)
            {
                return;
            }

            _sampling = true;
            try
            {
                IReadOnlyList<CoreWebView2ProcessExtendedInfo> infos = await _environment.Result.GetProcessExtendedInfosAsync();
                var frames = new Dictionary<uint, int>();
                var engine = new List<int>();
                var all = new List<int>();
                foreach (CoreWebView2ProcessExtendedInfo info in infos)
                {
                    int pid = info.ProcessInfo.ProcessId;
                    all.Add(pid);
                    if (info.ProcessInfo.Kind == CoreWebView2ProcessKind.Renderer)
                    {
                        foreach (CoreWebView2FrameInfo frame in info.AssociatedFrameInfos)
                        {
                            frames[frame.FrameId] = pid;
                        }
                    }
                    else
                    {
                        engine.Add(pid);
                    }
                }

                ProcessStats.Update(all);
                _frameProcess = frames;
                _enginePids = engine;
            }
            catch (Exception)
            {
                // the engine closed meanwhile, or an older runtime without this API
            }
            finally
            {
                _sampling = false;
            }

            EventHandler h = Sampled;
            if (h != null)
            {
                h(null, EventArgs.Empty);
            }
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

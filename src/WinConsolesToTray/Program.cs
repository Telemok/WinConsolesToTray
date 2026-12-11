// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    internal static class Program
    {
        public const string AppName = "WinConsolesToTray";

        [STAThread]
        private static void Main(string[] args)
        {
            bool autostart = false;
            string addPath = null;
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (string.Equals(a, "--autostart", StringComparison.OrdinalIgnoreCase))
                {
                    autostart = true;
                }
                else if (string.Equals(a, "--add", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    // from the Explorer right-click menu: a .bat/.cmd/.ps1 file or a folder
                    addPath = args[++i];

                    // Explorer passes a drive root as "C:\", which arrives as C:" (backslash-quote)
                    addPath = addPath.Trim().TrimEnd('"');
                    if (addPath.Length == 2 && addPath[1] == ':')
                    {
                        addPath += "\\";
                    }
                }
                else if (a.StartsWith("--wait-pid=", StringComparison.OrdinalIgnoreCase))
                {
                    // "Restart as administrator": wait until the old copy has exited.
                    int pid;
                    if (int.TryParse(a.Substring("--wait-pid=".Length), out pid))
                    {
                        try
                        {
                            using (Process old = Process.GetProcessById(pid))
                            {
                                old.WaitForExit(15000);
                            }
                        }
                        catch (ArgumentException)
                        {
                            // already gone
                        }
                    }
                }
            }

            bool createdNew;
            Mutex mutex;
            try
            {
                mutex = new Mutex(true, @"Local\WinConsolesToTray.SingleInstance", out createdNew);
            }
            catch (UnauthorizedAccessException)
            {
                // an elevated copy owns the mutex
                mutex = null;
                createdNew = false;
            }

            using (mutex)
            {
                if (!createdNew)
                {
                    // Only one copy runs. Hand the file (if any) to the running copy.
                    try
                    {
                        if (addPath != null)
                        {
                            AddRequests.Write(addPath);
                        }
                    }
                    catch (Exception)
                    {
                        // the running copy will just show its window
                    }

                    NativeMethods.AllowSetForegroundWindow(NativeMethods.ASFW_ANY);
                    if (!SingleInstance.SignalFirstInstance())
                    {
                        MessageBox.Show(AppName + " is already running (maybe as administrator).\nLook for its icon in the notification area." +
                            (addPath != null ? "\n\nAdd the file there: " + addPath : ""),
                            AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    return;
                }

#if !NETFRAMEWORK
                Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
#endif
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.ThreadException += (s, e) => ShowError(e.Exception);
                AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowError(e.ExceptionObject as Exception);

                using (var context = new TrayApplicationContext(autostart, addPath))
                {
                    Application.Run(context);
                }

                GC.KeepAlive(mutex);
            }
        }

        private static void ShowError(Exception ex)
        {
            if (ex == null)
            {
                return;
            }

            MessageBox.Show(ex.ToString(), AppName + " - error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

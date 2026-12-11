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
            foreach (string a in args)
            {
                if (string.Equals(a, "--autostart", StringComparison.OrdinalIgnoreCase))
                {
                    autostart = true;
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
                    if (!SingleInstance.SignalFirstInstance())
                    {
                        MessageBox.Show(AppName + " is already running (maybe as administrator).\nLook for its icon in the notification area.",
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

                using (var context = new TrayApplicationContext(autostart))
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

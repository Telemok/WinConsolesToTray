// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>Runs custom button actions and small shell helpers.</summary>
    internal static class ButtonActions
    {
        public static void Execute(ButtonSpec button, ConsoleRunner runner, IWin32Window owner)
        {
            string value = Environment.ExpandEnvironmentVariables(button.Value ?? "");
            try
            {
                switch ((button.Action ?? "open").ToLowerInvariant())
                {
                    case "copy":
                        CopyText(value);
                        break;
                    case "send":
                        if (!runner.SendLine(value))
                        {
                            MessageBox.Show(owner, "The app is not running or its input is closed.", Program.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        break;
                    case "run":
                        var psi = new ProcessStartInfo(Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe", "/d /c " + value)
                        {
                            UseShellExecute = false,
                            CreateNoWindow = true,
                            WorkingDirectory = WorkingFolder(runner)
                        };
                        Process.Start(psi);
                        break;
                    default:
                        Open(value);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, button.Caption + ":\n" + ex.Message, Program.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>ws:// and wss:// cannot be opened by Windows; they are copied instead.</summary>
        public static bool CanOpen(string target)
        {
            string t = (target ?? "").TrimStart().ToLowerInvariant();
            return !(t.StartsWith("ws://", StringComparison.Ordinal) || t.StartsWith("wss://", StringComparison.Ordinal));
        }

        public static void Open(string target)
        {
            if (!CanOpen(target))
            {
                CopyText(target);
                return;
            }

            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        }

        public static void CopyText(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                Clipboard.SetText(text);
            }
        }

        public static void OpenFolder(string folder)
        {
            if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
            {
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + folder + "\"") { UseShellExecute = true });
            }
        }

        public static void EditFile(string file)
        {
            if (string.IsNullOrEmpty(file) || !File.Exists(file))
            {
                return;
            }

            Process.Start(new ProcessStartInfo("notepad.exe", "\"" + file + "\"") { UseShellExecute = true });
        }

        public static string WorkingFolder(ConsoleRunner runner)
        {
            string wd = Environment.ExpandEnvironmentVariables(runner.Config.WorkingDirectory ?? "");
            if (wd.Length > 0 && Directory.Exists(wd))
            {
                return wd;
            }

            string script = CommandBuilder.ResolveScriptPath(runner.Config);
            return script != null ? Path.GetDirectoryName(script) : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }
    }
}

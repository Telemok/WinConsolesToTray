// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WinConsolesToTray
{
    /// <summary>
    /// %TEMP%\Telemok\WinConsolesToTray: .reg files and requests from Explorer.
    /// Deleted when WinConsolesToTray exits (and the Telemok folder too, if it is then empty).
    /// Only one copy of WinConsolesToTray runs at a time, so nobody else uses this folder.
    /// </summary>
    internal static class AppTempFolder
    {
        public static string Root
        {
            get { return Path.Combine(Path.GetTempPath(), "Telemok"); }
        }

        public static string Folder
        {
            get { return Path.Combine(Root, Program.AppName); }
        }

        public static string RequestsFolder
        {
            get { return Path.Combine(Folder, "requests"); }
        }

        public static void Cleanup()
        {
            try
            {
                if (Directory.Exists(Folder))
                {
                    Directory.Delete(Folder, true);
                }
            }
            catch (Exception)
            {
                // a file is open somewhere (e.g. a .reg file in an editor); try again next time
            }

            try
            {
                if (Directory.Exists(Root) && !Directory.EnumerateFileSystemEntries(Root).Any())
                {
                    Directory.Delete(Root);
                }
            }
            catch (Exception)
            {
                // ignore
            }
        }
    }

    /// <summary>
    /// A second WinConsolesToTray started from Explorer ("--add file") passes the file to the running copy:
    /// it writes a small request file into the temp folder and signals the running copy.
    /// </summary>
    internal static class AddRequests
    {
        public static void Write(string path)
        {
            Directory.CreateDirectory(AppTempFolder.RequestsFolder);
            string file = Path.Combine(AppTempFolder.RequestsFolder, DateTime.UtcNow.Ticks.ToString("D20") + "-" + Guid.NewGuid().ToString("N") + ".txt");
            File.WriteAllText(file, path, new UTF8Encoding(false));
        }

        /// <summary>Reads and deletes all waiting requests, oldest first.</summary>
        public static List<string> TakeAll()
        {
            var result = new List<string>();
            try
            {
                if (!Directory.Exists(AppTempFolder.RequestsFolder))
                {
                    return result;
                }

                string[] files = Directory.GetFiles(AppTempFolder.RequestsFolder, "*.txt");
                Array.Sort(files, StringComparer.Ordinal);
                foreach (string f in files)
                {
                    try
                    {
                        string path = File.ReadAllText(f, Encoding.UTF8).Trim();
                        File.Delete(f);
                        if (path.Length > 0)
                        {
                            result.Add(path);
                        }
                    }
                    catch (IOException)
                    {
                        // still being written; it is picked up with the next signal
                    }
                }
            }
            catch (Exception)
            {
                // ignore
            }

            return result;
        }
    }

    public enum ExplorerMenuState
    {
        NotInstalled,
        RightClick,
        ShiftRightClick,
        /// <summary>Installed, but for another WinConsolesToTray.exe (moved or another build).</summary>
        OtherExe,
        /// <summary>Some menu items are missing (e.g. installed by an older version).</summary>
        Partial
    }

    /// <summary>
    /// Explorer right-click menu: "Add to WinConsolesToTray" for .bat, .cmd and .ps1 files,
    /// "Open in WinConsolesToTray (folder console)" for folders, and
    /// "Open this folder in WinConsolesToTray (folder console)" on the empty space inside an open folder.
    /// Written to HKEY_CURRENT_USER\Software\Classes, so it needs no administrator rights and only affects the current user.
    /// "Shift+right-click" adds the "Extended" value: Windows shows such items only while Shift is held.
    /// </summary>
    internal static class ShellIntegration
    {
        private const string VerbName = "WinConsolesToTray";
        public const string FileMenuText = "Add to WinConsolesToTray";
        public const string FolderMenuText = "Open in WinConsolesToTray (folder console)";
        public const string BackgroundMenuText = "Open this folder in WinConsolesToTray (folder console)";

        public static readonly string[] Extensions = { ".bat", ".cmd", ".ps1" };

        private static string ExePath
        {
            get { return Application.ExecutablePath; }
        }

        /// <summary>One menu entry: registry key, menu text, and what Explorer passes (%1 = the clicked item, %V = the open folder).</summary>
        private sealed class MenuEntry
        {
            public MenuEntry(string key, string text, string placeholder)
            {
                Key = key;
                Text = text;
                Placeholder = placeholder;
            }

            public string Key { get; private set; }

            public string Text { get; private set; }

            public string Placeholder { get; private set; }

            public string Command
            {
                get { return "\"" + ExePath + "\" --add \"" + Placeholder + "\""; }
            }
        }

        private static IEnumerable<MenuEntry> Keys()
        {
            foreach (string ext in Extensions)
            {
                yield return new MenuEntry(@"Software\Classes\SystemFileAssociations\" + ext + @"\shell\" + VerbName, FileMenuText, "%1");
            }

            // right-click on a folder icon
            yield return new MenuEntry(@"Software\Classes\Directory\shell\" + VerbName, FolderMenuText, "%1");

            // right-click on the empty space inside an open folder
            yield return new MenuEntry(@"Software\Classes\Directory\Background\shell\" + VerbName, BackgroundMenuText, "%V");
        }

        public static ExplorerMenuState GetState(out string registeredCommand)
        {
            registeredCommand = null;
            int present = 0;
            int missing = 0;
            bool otherExe = false;
            bool shift = false;
            foreach (MenuEntry k in Keys())
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(k.Key, false))
                {
                    if (key == null)
                    {
                        missing++;
                        continue;
                    }

                    present++;
                    string command;
                    using (RegistryKey cmd = key.OpenSubKey("command", false))
                    {
                        command = cmd != null ? cmd.GetValue("") as string : null;
                    }

                    if (!string.Equals(command, k.Command, StringComparison.OrdinalIgnoreCase))
                    {
                        otherExe = true;
                        registeredCommand = command;
                    }

                    shift = key.GetValue("Extended") != null;
                }
            }

            if (present == 0)
            {
                return ExplorerMenuState.NotInstalled;
            }

            if (otherExe)
            {
                return ExplorerMenuState.OtherExe;
            }

            if (missing > 0)
            {
                return ExplorerMenuState.Partial;
            }

            return shift ? ExplorerMenuState.ShiftRightClick : ExplorerMenuState.RightClick;
        }

        public static void Install(bool shiftOnly)
        {
            Remove();
            foreach (MenuEntry k in Keys())
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(k.Key))
                {
                    key.SetValue("MUIVerb", k.Text);
                    key.SetValue("Icon", "\"" + ExePath + "\",0");
                    if (shiftOnly)
                    {
                        key.SetValue("Extended", "");
                    }

                    using (RegistryKey cmd = key.CreateSubKey("command"))
                    {
                        cmd.SetValue("", k.Command);
                    }
                }
            }

            NotifyExplorer();
        }

        public static void Remove()
        {
            foreach (MenuEntry k in Keys())
            {
                Registry.CurrentUser.DeleteSubKeyTree(k.Key, false);
            }

            NotifyExplorer();
        }

        private static void NotifyExplorer()
        {
            const int SHCNE_ASSOCCHANGED = 0x08000000;
            NativeMethods.SHChangeNotify(SHCNE_ASSOCCHANGED, 0, IntPtr.Zero, IntPtr.Zero);
        }

        // =====================================================================
        // .reg files
        // =====================================================================

        public const string RegInstall = "1-add-to-right-click-menu.reg";
        public const string RegInstallShift = "2-add-to-shift-right-click-menu.reg";
        public const string RegRemove = "3-remove-from-menu.reg";

        /// <summary>Writes the 3 .reg files to the temp folder and returns the folder.</summary>
        public static string WriteRegFiles()
        {
            string folder = AppTempFolder.Folder;
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, RegInstall), BuildReg(true, false), Encoding.Unicode);
            File.WriteAllText(Path.Combine(folder, RegInstallShift), BuildReg(true, true), Encoding.Unicode);
            File.WriteAllText(Path.Combine(folder, RegRemove), BuildReg(false, false), Encoding.Unicode);
            return folder;
        }

        private static string BuildReg(bool install, bool shiftOnly)
        {
            var sb = new StringBuilder();
            sb.Append("Windows Registry Editor Version 5.00\r\n\r\n");
            sb.Append("; WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray\r\n");
            sb.Append(install
                ? "; Adds \"" + FileMenuText + "\" (.bat, .cmd, .ps1), \"" + FolderMenuText + "\" (folders)\r\n; and \"" + BackgroundMenuText + "\" (empty space in a folder)\r\n; to the " + (shiftOnly ? "Shift+right-click" : "right-click") + " menu of the current user. No administrator rights needed.\r\n"
                : "; Removes the WinConsolesToTray items from the right-click menu of the current user.\r\n");
            sb.Append("; Program: " + ExePath + "\r\n\r\n");

            foreach (MenuEntry k in Keys())
            {
                string full = @"HKEY_CURRENT_USER\" + k.Key;
                sb.Append("[-" + full + "]\r\n\r\n");
                if (!install)
                {
                    continue;
                }

                sb.Append("[" + full + "]\r\n");
                sb.Append("\"MUIVerb\"=\"" + Escape(k.Text) + "\"\r\n");
                sb.Append("\"Icon\"=\"" + Escape("\"" + ExePath + "\",0") + "\"\r\n");
                if (shiftOnly)
                {
                    sb.Append("\"Extended\"=\"\"\r\n");
                }

                sb.Append("\r\n[" + full + "\\command]\r\n");
                sb.Append("@=\"" + Escape(k.Command) + "\"\r\n\r\n");
            }

            return sb.ToString();
        }

        private static string Escape(string value)
        {
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}

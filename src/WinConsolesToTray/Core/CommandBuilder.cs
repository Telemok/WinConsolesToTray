// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace WinConsolesToTray
{
    /// <summary>Everything needed to start one app.</summary>
    public sealed class StartPlan
    {
        public ProcessStartInfo StartInfo { get; set; }
        public bool Captured { get; set; }
        public ShellKind Shell { get; set; }
        public RunMode Mode { get; set; }
        public Encoding Encoding { get; set; }
        /// <summary>Text written to stdin right after start (used for interactive PowerShell).</summary>
        public string InitialInput { get; set; }
        public string ScriptPath { get; set; }
    }

    /// <summary>Builds the command line for cmd / PowerShell / pwsh / direct start.</summary>
    public static class CommandBuilder
    {
        private const string PsUtf8 = "[Console]::OutputEncoding=[System.Text.Encoding]::UTF8; $OutputEncoding=[System.Text.Encoding]::UTF8; ";

        /// <summary>The app runs its built-in script (Command is empty, Script is not).</summary>
        public static bool IsInlineScript(AppConfig app)
        {
            return !app.FixedFolder && string.IsNullOrWhiteSpace(app.Command) && !string.IsNullOrWhiteSpace(app.Script);
        }

        /// <summary>The folder of a fixed-folder console (environment variables expanded, no trailing backslash).</summary>
        public static string FixedFolderPath(AppConfig app)
        {
            return NormalizeFolder(Environment.ExpandEnvironmentVariables((app.WorkingDirectory ?? "").Trim().Trim('"')));
        }

        public static string NormalizeFolder(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
            {
                return "";
            }

            string f = folder.Trim();
            try
            {
                f = Path.GetFullPath(f);
            }
            catch (Exception)
            {
                // keep as typed
            }

            return f.Length > 3 ? f.TrimEnd('\\') : f;
        }

        public static bool SameFolder(string a, string b)
        {
            return string.Equals(NormalizeFolder(a), NormalizeFolder(b), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Where the built-in script is written before it runs: %AppData%\WinConsolesToTray\scripts\&lt;id&gt;.cmd or .ps1</summary>
        public static string InlineScriptPath(AppConfig app, ShellKind shell)
        {
            string ext = shell == ShellKind.PowerShell || shell == ShellKind.Pwsh ? ".ps1" : ".cmd";
            return Path.Combine(SettingsStore.Folder, "scripts", app.Id + ext);
        }

        /// <summary>Writes the built-in script to its file. cmd: CRLF, no BOM; PowerShell: UTF-8 with BOM (so Windows PowerShell 5 reads it right).</summary>
        private static string WriteInlineScript(AppConfig app, ShellKind shell)
        {
            string path = InlineScriptPath(app, shell);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string text = (app.Script ?? "").Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n");
            if (!text.EndsWith("\r\n", StringComparison.Ordinal))
            {
                text += "\r\n";
            }

            bool ps = path.EndsWith(".ps1", StringComparison.OrdinalIgnoreCase);
            File.WriteAllText(path, text, new UTF8Encoding(ps));
            return path;
        }

        /// <summary>
        /// Splits a picked file into folder + file name: "C:\dir\web.bat" -> Working directory "C:\dir", Command "web.bat".
        /// If a different working directory is already set, the full path is kept as the command.
        /// </summary>
        public static void SplitFileIntoFolderAndCommand(string filePath, string currentWorkingDirectory, out string workingDirectory, out string command)
        {
            string dir = Path.GetDirectoryName(filePath) ?? "";
            string name = Path.GetFileName(filePath);
            string current = (currentWorkingDirectory ?? "").Trim();
            if (current.Length == 0 || SameFolder(Environment.ExpandEnvironmentVariables(current), dir))
            {
                workingDirectory = current.Length == 0 ? dir : current;
                command = name.IndexOf(' ') >= 0 ? "\"" + name + "\"" : name;
            }
            else
            {
                workingDirectory = current;
                command = filePath.IndexOf(' ') >= 0 ? "\"" + filePath + "\"" : filePath;
            }
        }

        /// <summary>Full path of the script/exe if Command points to an existing file, otherwise null.</summary>
        public static string ResolveScriptPath(AppConfig app)
        {
            string cmd = Environment.ExpandEnvironmentVariables((app.Command ?? "").Trim()).Trim('"');
            if (cmd.Length == 0)
            {
                return null;
            }

            try
            {
                if (Path.IsPathRooted(cmd) && File.Exists(cmd))
                {
                    return Path.GetFullPath(cmd);
                }

                string wd = Environment.ExpandEnvironmentVariables(app.WorkingDirectory ?? "");
                if (wd.Length > 0)
                {
                    string candidate = Path.Combine(wd, cmd);
                    if (File.Exists(candidate))
                    {
                        return Path.GetFullPath(candidate);
                    }
                }
            }
            catch (ArgumentException)
            {
                // the command is a command line with characters that are invalid in paths
            }

            return null;
        }

        public static ShellKind EffectiveShell(AppConfig app, ScriptDirectives d)
        {
            if (app.FixedFolder)
            {
                return ShellKind.Cmd;
            }

            if (app.Shell != ShellKind.Auto)
            {
                return app.Shell;
            }

            if (d != null && d.Shell.HasValue && d.Shell.Value != ShellKind.Auto)
            {
                return d.Shell.Value;
            }

            if (IsInlineScript(app))
            {
                return ShellKind.Cmd;
            }

            string script = ResolveScriptPath(app);
            string ext = script != null ? Path.GetExtension(script).ToLowerInvariant() : "";
            switch (ext)
            {
                case ".ps1":
                    return ShellKind.PowerShell;
                case ".exe":
                case ".com":
                    return ShellKind.Direct;
                default:
                    return ShellKind.Cmd;
            }
        }

        public static RunMode EffectiveMode(AppConfig app, ScriptDirectives d)
        {
            if (app.FixedFolder)
            {
                return RunMode.Captured; // the prompt is read from the output to know the current folder
            }

            if (app.Mode != RunMode.Auto)
            {
                return app.Mode;
            }

            if (d != null && d.Mode.HasValue && d.Mode.Value != RunMode.Auto)
            {
                return d.Mode.Value;
            }

            return d != null && d.NeedsRealConsole ? RunMode.HiddenWindow : RunMode.Captured;
        }

        public static Encoding ResolveEncoding(string name)
        {
            string n = (name ?? "").Trim().ToLowerInvariant();
            try
            {
                switch (n)
                {
                    case "":
                    case "utf8":
                    case "utf-8":
                    case "65001":
                        return new UTF8Encoding(false);
                    case "oem":
                        return Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
                    case "ansi":
                        return Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.ANSICodePage);
                }

                int cp;
                if (int.TryParse(n, out cp))
                {
                    return Encoding.GetEncoding(cp);
                }

                return Encoding.GetEncoding(n);
            }
            catch (Exception)
            {
                return new UTF8Encoding(false);
            }
        }

        /// <param name="forceColors">Ask apps to keep colors although the output is redirected (FORCE_COLOR etc.).</param>
        public static StartPlan Build(AppConfig app, ScriptDirectives d, bool forceColors = false)
        {
            var plan = new StartPlan();
            plan.Shell = EffectiveShell(app, d);
            plan.Mode = EffectiveMode(app, d);
            plan.Captured = plan.Mode == RunMode.Captured;
            string encodingName = !string.IsNullOrWhiteSpace(app.Encoding) ? app.Encoding : (d != null ? d.Encoding : null);
            if (d != null && !string.IsNullOrWhiteSpace(d.Encoding) && (string.IsNullOrWhiteSpace(app.Encoding) || app.Encoding.Trim().ToLowerInvariant() == "utf-8"))
            {
                encodingName = d.Encoding;
            }

            plan.Encoding = ResolveEncoding(encodingName);
            bool utf8 = plan.Encoding.CodePage == 65001;
            bool inline = IsInlineScript(app);
            if (inline && plan.Shell == ShellKind.Direct)
            {
                plan.Shell = ShellKind.Cmd;
            }

            plan.ScriptPath = inline ? WriteInlineScript(app, plan.Shell) : ResolveScriptPath(app);

            string command = app.FixedFolder ? "" : Environment.ExpandEnvironmentVariables((app.Command ?? "").Trim());
            string args = app.FixedFolder ? "" : Environment.ExpandEnvironmentVariables((app.Arguments ?? "").Trim());
            bool interactive = command.Length == 0 && !inline;
            if (app.FixedFolder)
            {
                plan.ScriptPath = null;
            }

            var psi = new ProcessStartInfo();
            psi.UseShellExecute = false;
            psi.WorkingDirectory = ResolveWorkingDirectory(app, inline ? null : plan.ScriptPath);

            string title = (app.Name ?? "").Replace("\"", "").Replace("&", "and").Replace("^", "").Replace("|", "/").Replace("<", "").Replace(">", "");

            switch (plan.Shell)
            {
                case ShellKind.Cmd:
                    psi.FileName = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe";
                    string prefix = "";
                    if (plan.Captured && utf8)
                    {
                        prefix = "chcp 65001>nul & ";
                    }
                    else if (!plan.Captured && title.Length > 0)
                    {
                        prefix = "title " + title + " & ";
                    }

                    if (interactive)
                    {
                        string init = prefix.Length > 0 ? prefix.Substring(0, prefix.Length - 3) : "";
                        psi.Arguments = init.Length > 0 ? "/d /k \"" + init + "\"" : "/d /k";
                    }
                    else
                    {
                        string target;
                        if (plan.ScriptPath != null)
                        {
                            string ext = Path.GetExtension(plan.ScriptPath).ToLowerInvariant();
                            target = (ext == ".bat" || ext == ".cmd" ? "call " : "") + Quote(plan.ScriptPath);
                        }
                        else
                        {
                            target = command;
                        }

                        psi.Arguments = "/d /s /c \"" + prefix + target + (args.Length > 0 ? " " + args : "") + "\"";
                    }

                    break;

                case ShellKind.PowerShell:
                case ShellKind.Pwsh:
                    psi.FileName = plan.Shell == ShellKind.Pwsh ? "pwsh.exe" : "powershell.exe";
                    string encPrefix = plan.Captured && utf8 ? PsUtf8 : "";
                    if (interactive)
                    {
                        if (plan.Captured)
                        {
                            psi.Arguments = "-NoLogo -NoProfile -ExecutionPolicy Bypass -Command -";
                            plan.InitialInput = encPrefix.Length > 0 ? encPrefix.TrimEnd(' ', ';') : null;
                        }
                        else
                        {
                            psi.Arguments = "-NoLogo -ExecutionPolicy Bypass -NoExit";
                        }
                    }
                    else
                    {
                        string body;
                        if (plan.ScriptPath != null)
                        {
                            body = "& '" + plan.ScriptPath.Replace("'", "''") + "'" + (args.Length > 0 ? " " + args : "");
                        }
                        else
                        {
                            body = command + (args.Length > 0 ? " " + args : "");
                        }

                        string windowTitle = !plan.Captured && title.Length > 0 ? "$Host.UI.RawUI.WindowTitle='" + title.Replace("'", "''") + "'; " : "";
                        psi.Arguments = "-NoLogo -NoProfile -ExecutionPolicy Bypass -Command \"" + (encPrefix + windowTitle + body).Replace("\"", "\\\"") + "\"";
                    }

                    break;

                default: // Direct
                    if (plan.ScriptPath != null)
                    {
                        psi.FileName = plan.ScriptPath;
                        psi.Arguments = args;
                    }
                    else
                    {
                        string file, rest;
                        SplitCommandLine(command, out file, out rest);
                        psi.FileName = file;
                        psi.Arguments = (rest + " " + args).Trim();
                    }

                    break;
            }

            if (plan.Captured)
            {
                psi.RedirectStandardInput = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.CreateNoWindow = true;
                psi.StandardOutputEncoding = plan.Encoding;
                psi.StandardErrorEncoding = plan.Encoding;
                psi.EnvironmentVariables["PYTHONUNBUFFERED"] = "1";
                if (forceColors)
                {
                    // Node (chalk, kleur...), Rust/Go CLIs, pytest, .NET console apps
                    SetIfMissing(psi, "FORCE_COLOR", "1");
                    SetIfMissing(psi, "CLICOLOR_FORCE", "1");
                    SetIfMissing(psi, "PY_COLORS", "1");
                    SetIfMissing(psi, "DOTNET_SYSTEM_CONSOLE_ALLOW_ANSI_COLOR_REDIRECTION", "1");
                }

                if (utf8)
                {
                    psi.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";
                }
            }
            else
            {
                psi.CreateNoWindow = false;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
            }

            if (app.FixedFolder)
            {
                // the tool folder comes first in PATH for this console only (the system PATH is not changed)
                string folder = FixedFolderPath(app);
                string path = psi.EnvironmentVariables.ContainsKey("PATH") ? psi.EnvironmentVariables["PATH"] : "";
                psi.EnvironmentVariables["PATH"] = folder + ";" + path;
            }

            psi.EnvironmentVariables["WINCONSOLESTOTRAY"] = "1";
            psi.EnvironmentVariables["WINCONSOLESTOTRAY_APP"] = app.Name ?? "";
            plan.StartInfo = psi;
            return plan;
        }

        /// <summary>Never throws: a color hint must not stop an app from starting.</summary>
        private static void SetIfMissing(ProcessStartInfo psi, string name, string value)
        {
            try
            {
                if (!psi.EnvironmentVariables.ContainsKey(name) && Environment.GetEnvironmentVariable("NO_COLOR") == null)
                {
                    psi.EnvironmentVariables[name] = value;
                }
            }
            catch (Exception)
            {
                // ignore
            }
        }

        private static string ResolveWorkingDirectory(AppConfig app, string script)
        {
            string wd = Environment.ExpandEnvironmentVariables((app.WorkingDirectory ?? "").Trim().Trim('"'));
            if (wd.Length > 0 && Directory.Exists(wd))
            {
                return wd;
            }

            if (script != null)
            {
                return Path.GetDirectoryName(script);
            }

            return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }

        public static string Quote(string path)
        {
            return path.IndexOf(' ') >= 0 || path.IndexOf('&') >= 0 || path.IndexOf('(') >= 0 ? "\"" + path + "\"" : path;
        }

        /// <summary>"C:\a b\x.exe" --port 1  ->  file = C:\a b\x.exe, rest = --port 1</summary>
        public static void SplitCommandLine(string commandLine, out string file, out string rest)
        {
            string s = commandLine.Trim();
            if (s.StartsWith("\"", StringComparison.Ordinal))
            {
                int end = s.IndexOf('"', 1);
                if (end > 0)
                {
                    file = s.Substring(1, end - 1);
                    rest = s.Substring(end + 1).Trim();
                    return;
                }
            }

            int space = s.IndexOf(' ');
            if (space < 0)
            {
                file = s;
                rest = "";
            }
            else
            {
                file = s.Substring(0, space);
                rest = s.Substring(space + 1).Trim();
            }
        }

        /// <summary>Human-readable summary for the edit form / logs.</summary>
        public static string Describe(StartPlan plan)
        {
            return plan.StartInfo.FileName + " " + plan.StartInfo.Arguments;
        }
    }
}

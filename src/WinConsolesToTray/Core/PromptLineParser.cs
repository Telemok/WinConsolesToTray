// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Text.RegularExpressions;

namespace WinConsolesToTray
{
    /// <summary>
    /// Understands a line copied from a console window, prompt included:
    /// <code>
    /// C:\Users\user\repo>npx serve          (cmd)
    /// PS C:\Users\user\repo> npx serve      (PowerShell)
    /// \\server\share\dir>run.bat            (cmd, network folder)
    /// </code>
    /// and splits it into the folder and the command.
    /// </summary>
    public static class PromptLineParser
    {
        private const string Folder = @"(?:[A-Za-z]:\\|\\\\[^\\/:*?""<>|\r\n]+\\)[^<>|""*?\r\n]*?";

        private static readonly Regex PowerShellPrompt = new Regex(
            @"^\s*PS\s+(?:Microsoft\.PowerShell\.Core\\FileSystem::)?(?<dir>" + Folder + @")>\s*(?<cmd>\S.*?)\s*$",
            RegexOptions.CultureInvariant);

        private static readonly Regex CmdPrompt = new Regex(
            @"^\s*(?<dir>" + Folder + @")>\s*(?<cmd>\S.*?)\s*$",
            RegexOptions.CultureInvariant);

        public sealed class Result
        {
            public string WorkingDirectory { get; set; }
            public string Command { get; set; }
            public ShellKind Shell { get; set; }

            /// <summary>A short name made from the command, e.g. "npx serve".</summary>
            public string SuggestedName
            {
                get
                {
                    string c = Command.Trim();
                    return c.Length > 40 ? c.Substring(0, 40).TrimEnd() + "\u2026" : c;
                }
            }
        }

        /// <summary>Uses the first line of the text that looks like "prompt + command".</summary>
        public static bool TryParse(string text, out Result result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(text) || text.Length > 100000)
            {
                return false;
            }

            foreach (string raw in text.Replace("\r", "").Split('\n'))
            {
                Match m = PowerShellPrompt.Match(raw);
                ShellKind shell = ShellKind.PowerShell;
                if (!m.Success)
                {
                    m = CmdPrompt.Match(raw);
                    shell = ShellKind.Cmd;
                }

                if (!m.Success)
                {
                    continue;
                }

                string dir = m.Groups["dir"].Value.Trim();
                if (dir.Length > 3)
                {
                    dir = dir.TrimEnd('\\');
                }

                result = new Result
                {
                    WorkingDirectory = dir,
                    Command = m.Groups["cmd"].Value.Trim(),
                    Shell = shell
                };
                return true;
            }

            return false;
        }
    }
}

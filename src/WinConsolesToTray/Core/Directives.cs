// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace WinConsolesToTray
{
    /// <summary>A custom button: open a URL, copy text, run a command or send text to stdin.</summary>
    public sealed class ButtonSpec
    {
        public string Caption { get; set; }
        /// <summary>open | copy | run | send</summary>
        public string Action { get; set; }
        public string Value { get; set; }
    }

    /// <summary>A read-only text box with a copy button.</summary>
    public sealed class TextBoxSpec
    {
        public string Caption { get; set; }
        public string Value { get; set; }
    }

    /// <summary>
    /// Settings read from comment lines inside a script, for example:
    /// <code>
    /// rem WinConsolesToTray label "WEB\n8080"
    /// rem WinConsolesToTray button "Open" open "http://localhost:8080"
    /// # WinConsolesToTray label "PS"          (PowerShell)
    /// </code>
    /// </summary>
    public sealed class ScriptDirectives
    {
        private static readonly Regex DirectiveLine = new Regex(
            @"^\s*(?:@?\s*rem\b|::|#|//|;)\s*WinConsolesToTray\b\s*(?<rest>.*)$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public string Label { get; set; }
        public string Name { get; set; }
        public ShellKind? Shell { get; set; }
        public RunMode? Mode { get; set; }
        public string Encoding { get; set; }
        public string PromptRegex { get; set; }
        public bool? RestartOnCrash { get; set; }
        public List<ButtonSpec> Buttons { get; } = new List<ButtonSpec>();
        public List<TextBoxSpec> TextBoxes { get; } = new List<TextBoxSpec>();
        public List<string> Warnings { get; } = new List<string>();
        /// <summary>The script contains commands that need a real console (timeout, choice).</summary>
        public bool NeedsRealConsole { get; set; }
        public int DirectiveCount { get; set; }

        /// <summary>Directives from the app's script file (if any) plus the app's extra directives.</summary>
        public static ScriptDirectives ForApp(AppConfig app)
        {
            var result = new ScriptDirectives();
            if (CommandBuilder.IsInlineScript(app))
            {
                string[] lines = app.Script.Replace("\r", "").Split('\n');
                result.ParseLines(lines, true);
                var needs = new Regex(@"^\s*@?\s*(timeout|choice)\b", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                bool ps = app.Shell == ShellKind.PowerShell || app.Shell == ShellKind.Pwsh || (result.Shell.HasValue && (result.Shell.Value == ShellKind.PowerShell || result.Shell.Value == ShellKind.Pwsh));
                result.NeedsRealConsole = !ps && needs.IsMatch(app.Script);
            }

            string script = CommandBuilder.ResolveScriptPath(app);
            if (script != null)
            {
                try
                {
                    string ext = Path.GetExtension(script).ToLowerInvariant();
                    if (ext == ".bat" || ext == ".cmd" || ext == ".ps1" || ext == ".py" || ext == ".js" || ext == ".sh")
                    {
                        string[] lines = ReadLinesSafe(script, 2000);
                        result.ParseLines(lines, true);
                        if (ext == ".bat" || ext == ".cmd")
                        {
                            var needs = new Regex(@"^\s*@?\s*(timeout|choice)\b", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                            result.NeedsRealConsole = needs.IsMatch(string.Join("\n", lines));
                        }
                    }
                }
                catch (Exception ex)
                {
                    result.Warnings.Add("Cannot read script: " + ex.Message);
                }
            }

            if (!string.IsNullOrWhiteSpace(app.ExtraDirectives))
            {
                result.ParseLines(app.ExtraDirectives.Replace("\r", "").Split('\n'), false);
            }

            return result;
        }

        private static string[] ReadLinesSafe(string path, int maxLines)
        {
            var list = new List<string>();
            using (var reader = new StreamReader(path, System.Text.Encoding.UTF8, true))
            {
                string line;
                while ((line = reader.ReadLine()) != null && list.Count < maxLines)
                {
                    list.Add(line);
                }
            }

            return list.ToArray();
        }

        /// <param name="requirePrefix">true for script files ("rem WinConsolesToTray ..."), false for the settings box.</param>
        public void ParseLines(IEnumerable<string> lines, bool requirePrefix)
        {
            foreach (string raw in lines)
            {
                if (raw == null)
                {
                    continue;
                }

                string rest;
                Match m = DirectiveLine.Match(raw);
                if (m.Success)
                {
                    rest = m.Groups["rest"].Value;
                }
                else if (!requirePrefix)
                {
                    rest = raw.Trim();
                    if (rest.Length == 0 || rest.StartsWith("#", StringComparison.Ordinal) || rest.StartsWith("//", StringComparison.Ordinal))
                    {
                        continue;
                    }
                }
                else
                {
                    continue;
                }

                ParseDirective(rest, raw);
            }
        }

        private void ParseDirective(string rest, string rawLine)
        {
            List<string> t = Tokenize(rest);
            if (t.Count == 0)
            {
                return;
            }

            string keyword = t[0].ToLowerInvariant();
            DirectiveCount++;
            switch (keyword)
            {
                case "label":
                    Label = Arg(t, 1);
                    break;
                case "name":
                    Name = Arg(t, 1);
                    break;
                case "shell":
                    Shell = ParseShell(Arg(t, 1));
                    break;
                case "mode":
                    Mode = ParseMode(Arg(t, 1));
                    break;
                case "encoding":
                    Encoding = Arg(t, 1);
                    break;
                case "prompt":
                    PromptRegex = Arg(t, 1);
                    break;
                case "restart":
                    string r = (Arg(t, 1) ?? "").ToLowerInvariant();
                    RestartOnCrash = r == "on-crash" || r == "oncrash" || r == "yes" || r == "true" || r == "always";
                    break;
                case "button":
                    AddButton(t);
                    break;
                case "open":
                case "link":
                    if (t.Count >= 2)
                    {
                        Buttons.Add(new ButtonSpec { Caption = t.Count >= 3 ? t[2] : "Open " + t[1], Action = "open", Value = t[1] });
                    }

                    break;
                case "copy":
                    if (t.Count >= 2)
                    {
                        Buttons.Add(new ButtonSpec { Caption = t.Count >= 3 ? t[2] : "Copy " + t[1], Action = "copy", Value = t[1] });
                    }

                    break;
                case "textbox":
                case "text":
                    if (t.Count >= 3)
                    {
                        TextBoxes.Add(new TextBoxSpec { Caption = t[1], Value = t[2] });
                    }
                    else if (t.Count == 2)
                    {
                        TextBoxes.Add(new TextBoxSpec { Caption = "", Value = t[1] });
                    }

                    break;
                default:
                    DirectiveCount--;
                    Warnings.Add("Unknown directive: " + rawLine.Trim());
                    break;
            }
        }

        private void AddButton(List<string> t)
        {
            // button "Caption" open "url"   |   button "Caption" "url"
            if (t.Count < 3)
            {
                Warnings.Add("button needs: button \"Caption\" open|copy|run|send \"value\"");
                return;
            }

            string caption = t[1];
            string action = t[2].ToLowerInvariant();
            string value;
            if (action == "open" || action == "copy" || action == "run" || action == "send")
            {
                value = Arg(t, 3) ?? "";
            }
            else
            {
                value = t[2];
                action = "open";
            }

            Buttons.Add(new ButtonSpec { Caption = caption, Action = action, Value = value });
        }

        private static string Arg(List<string> t, int index)
        {
            return index < t.Count ? t[index] : null;
        }

        public static ShellKind? ParseShell(string s)
        {
            switch ((s ?? "").Trim().ToLowerInvariant())
            {
                case "cmd": return ShellKind.Cmd;
                case "ps":
                case "powershell": return ShellKind.PowerShell;
                case "pwsh": return ShellKind.Pwsh;
                case "direct":
                case "exe": return ShellKind.Direct;
                case "auto": return ShellKind.Auto;
                default: return null;
            }
        }

        public static RunMode? ParseMode(string s)
        {
            switch ((s ?? "").Trim().ToLowerInvariant())
            {
                case "captured":
                case "capture":
                case "pipe": return RunMode.Captured;
                case "hidden":
                case "window":
                case "hiddenwindow":
                case "console": return RunMode.HiddenWindow;
                case "auto": return RunMode.Auto;
                default: return null;
            }
        }

        /// <summary>Splits on spaces; "quoted strings" may contain \n, \t, \" and \\.</summary>
        public static List<string> Tokenize(string s)
        {
            var tokens = new List<string>();
            int i = 0;
            while (i < s.Length)
            {
                while (i < s.Length && char.IsWhiteSpace(s[i]))
                {
                    i++;
                }

                if (i >= s.Length)
                {
                    break;
                }

                var sb = new StringBuilder();
                if (s[i] == '"')
                {
                    i++;
                    while (i < s.Length && s[i] != '"')
                    {
                        if (s[i] == '\\' && i + 1 < s.Length)
                        {
                            char n = s[i + 1];
                            if (n == 'n') { sb.Append('\n'); i += 2; continue; }
                            if (n == 't') { sb.Append('\t'); i += 2; continue; }
                            if (n == '"') { sb.Append('"'); i += 2; continue; }
                            if (n == '\\') { sb.Append('\\'); i += 2; continue; }
                        }

                        sb.Append(s[i]);
                        i++;
                    }

                    i++; // closing quote
                }
                else
                {
                    while (i < s.Length && !char.IsWhiteSpace(s[i]))
                    {
                        sb.Append(s[i]);
                        i++;
                    }
                }

                tokens.Add(sb.ToString());
            }

            return tokens;
        }

        /// <summary>Turns the two characters \n typed in a text box into a line break.</summary>
        public static string UnescapeLabel(string label)
        {
            if (string.IsNullOrEmpty(label))
            {
                return label;
            }

            return label.Replace("\\n", "\n").Replace("|", "\n");
        }
    }
}

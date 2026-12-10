using System;
using System.Collections.Generic;

namespace WinConsolesToTray
{
    /// <summary>Which shell runs the command.</summary>
    public enum ShellKind
    {
        /// <summary>By file extension: .bat/.cmd = cmd, .ps1 = PowerShell, .exe = Direct.</summary>
        Auto,
        Cmd,
        PowerShell,
        Pwsh,
        /// <summary>Start the .exe directly, without a shell.</summary>
        Direct
    }

    /// <summary>How the console app is hosted.</summary>
    public enum RunMode
    {
        /// <summary>Captured, unless the script uses commands that need a real console (timeout, choice).</summary>
        Auto,
        /// <summary>stdin/stdout/stderr are redirected into WinConsolesToTray (full log, URL detection).</summary>
        Captured,
        /// <summary>A real console window that is hidden; it can be shown at any time. Best compatibility.</summary>
        HiddenWindow
    }

    /// <summary>One console app managed by WinConsolesToTray (saved in settings.json).</summary>
    public class AppConfig
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "";
        /// <summary>Path to .bat/.cmd/.ps1/.exe, or a command line. Empty = interactive shell.</summary>
        public string Command { get; set; } = "";
        public string Arguments { get; set; } = "";
        public string WorkingDirectory { get; set; } = "";
        public ShellKind Shell { get; set; } = ShellKind.Auto;
        public RunMode Mode { get; set; } = RunMode.Auto;
        /// <summary>Tray icon text. "\n" starts a new line. Empty = from script directive or name.</summary>
        public string Label { get; set; } = "";
        /// <summary>utf-8, oem, ansi, or a code page number (866, 1251...).</summary>
        public string Encoding { get; set; } = "utf-8";
        public bool Autostart { get; set; }
        public bool RestartOnCrash { get; set; }
        public bool ShowTrayIcon { get; set; } = true;
        /// <summary>Extra directives, one per line, same syntax as in scripts (without "rem WinConsolesToTray").</summary>
        public string ExtraDirectives { get; set; } = "";
        /// <summary>Remembered on exit, used by "Restore apps that were running".</summary>
        public bool WasRunning { get; set; }

        public AppConfig Clone()
        {
            return (AppConfig)MemberwiseClone();
        }
    }

    /// <summary>Global settings (settings.json).</summary>
    public class AppSettings
    {
        public List<AppConfig> Apps { get; set; } = new List<AppConfig>();
        public bool RestoreRunningApps { get; set; } = true;
        public bool ShowManagerIcon { get; set; } = true;
        public bool ConfirmExit { get; set; } = true;
        public bool NotifyOnInput { get; set; } = true;
        public bool NotifyOnCrash { get; set; } = true;
        public bool WriteLogFiles { get; set; } = true;
        /// <summary>No output for this long + an unfinished last line = "waiting for input".</summary>
        public int StdinIdleMs { get; set; } = 700;
        /// <summary>How many characters of output each console keeps in memory.</summary>
        public int MaxConsoleChars { get; set; } = 400000;
    }

    public enum RunnerState
    {
        NotStarted,
        Starting,
        Running,
        Paused,
        WaitingInput,
        Exited,
        Failed,
        Stopped,
        RestartPending
    }

    public enum OutputKind
    {
        StdOut,
        StdErr,
        Input,
        Info
    }

    public sealed class OutputChunk
    {
        public OutputChunk(string text, OutputKind kind)
        {
            Text = text;
            Kind = kind;
        }

        public string Text { get; set; }
        public OutputKind Kind { get; }
    }
}

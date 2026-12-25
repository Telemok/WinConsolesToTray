// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace WinConsolesToTray
{
    /// <summary>
    /// Runs one console app and tracks its state, CPU, output and input.
    /// All public members must be used on the UI thread; events are raised on the UI thread.
    /// </summary>
    public sealed class ConsoleRunner : IDisposable
    {
        private static readonly Regex UrlRegex = new Regex(
            @"\b(?:https?|wss?)://[^\s""'<>`]+",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex DefaultPrompt = new Regex(
            @"(press any key|any key to continue|\(y/n\)|\[y/n\]|y/n\??\s*$|password\s*:?\s*$|[:?>#$]\s*$|\.\.\.\s*$|\s$)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private readonly SynchronizationContext _ui;
        private readonly List<OutputChunk> _buffer = new List<OutputChunk>();
        private readonly List<string> _urls = new List<string>();
        private readonly AnsiParser _stdoutAnsi = new AnsiParser();
        private readonly AnsiParser _stderrAnsi = new AnsiParser();
        private List<OutputChunk> _screenChunks = new List<OutputChunk>();

        private Process _process;
        private JobObject _job;
        private StartPlan _plan;
        private Stream _stdin;
        private StreamWriter _log;
        private int _generation;
        private int _bufferChars;
        private string _tail = "";
        private bool _pendingCr;
        private DateTime _lastOutputUtc;
        private DateTime _startUtc;
        private DateTime _lastCpuSampleUtc;
        private long _lastCpuTicks;
        private bool _paused;
        private bool _waitingInput;
        private DateTime _waitingSinceUtc;
        private bool _userStopped;
        private RunnerState _baseState = RunnerState.NotStarted;
        private int _crashRestarts;
        private DateTime _restartAtUtc;
        private IntPtr _consoleWindow;
        private bool _windowShown;
        private DateTime _lastScreenReadUtc;
        private string _screen;
        private Regex _customPrompt;
        private string _currentFolder;
        private string _pendingEcho;
        private DateTime _pendingEchoUtc;

        private static readonly Regex CmdPromptOnly = new Regex(
            @"^(?<dir>(?:[A-Za-z]:\\|\\\\[^\\/:*?""<>|\r\n]+\\)[^<>|""*?\r\n]*)>$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex FolderCommand = new Regex(
            @"^\s*(cd|chdir|pushd|popd)(\s|\\|/|\.|$)|^\s*[A-Za-z]:\s*$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public ConsoleRunner(AppConfig config, AppSettings settings)
        {
            _ui = SynchronizationContext.Current ?? new SynchronizationContext();
            Settings = settings;
            Config = config;
            History = new InputHistory(config.Id);
            ReloadDirectives();
        }

        /// <summary>Raised when the state, CPU, URLs or directives change.</summary>
        public event EventHandler StateChanged;

        /// <summary>New text for the console view (captured mode).</summary>
        public event EventHandler<OutputChunk> OutputReceived;

        /// <summary>The output buffer was cleared (new run or "Clear").</summary>
        public event EventHandler OutputCleared;

        /// <summary>The hidden console's screen text changed (hidden-window mode).</summary>
        public event EventHandler ScreenChanged;

        public AppConfig Config { get; private set; }

        public AppSettings Settings { get; private set; }

        public ScriptDirectives Directives { get; private set; }

        public InputHistory History { get; private set; }

        public double CpuPercent { get; private set; }

        public int ActiveProcessCount { get; private set; }

        /// <summary>Private memory of the app and all its child processes, in bytes (updated every ~2 s).</summary>
        public long MemoryBytes { get; private set; }

        private DateTime _lastMemorySampleUtc;

        public int? ExitCode { get; private set; }

        public int ProcessId { get; private set; }

        public DateTime? StartedAt { get; private set; }

        public IList<string> DetectedUrls
        {
            get { return _urls.AsReadOnly(); }
        }

        public IList<OutputChunk> Buffer
        {
            get { return _buffer.AsReadOnly(); }
        }

        /// <summary>Hidden-window mode: last lines of the console screen.</summary>
        public string ScreenText
        {
            get { return _screen ?? ""; }
        }

        /// <summary>Hidden-window mode: the console screen with colors.</summary>
        public IList<OutputChunk> ScreenChunks
        {
            get { return _screenChunks.AsReadOnly(); }
        }

        /// <summary>The unfinished last line (usually a prompt).</summary>
        public string PendingLine
        {
            get { return _tail; }
        }

        public bool IsRunning
        {
            get { return _process != null; }
        }

        /// <summary>Fixed-folder console: the folder its programs are in.</summary>
        public string FixedFolder
        {
            get { return Config.FixedFolder ? CommandBuilder.FixedFolderPath(Config) : null; }
        }

        /// <summary>The folder shown by the last cmd prompt (fixed-folder consoles).</summary>
        public string CurrentFolder
        {
            get { return _currentFolder ?? FixedFolder; }
        }

        /// <summary>False when a fixed-folder console was moved to another folder (cd, pushd, D:).</summary>
        public bool IsInFixedFolder
        {
            get { return !Config.FixedFolder || CommandBuilder.SameFolder(CurrentFolder, FixedFolder); }
        }

        /// <summary>Whether Up/Down history may be offered now.</summary>
        public bool HistoryAvailable
        {
            get { return IsInFixedFolder; }
        }

        public bool IsCaptured
        {
            get { return _plan != null ? _plan.Captured : CommandBuilder.EffectiveMode(Config, Directives) == RunMode.Captured; }
        }

        public bool IsWindowShown
        {
            get { return _windowShown; }
        }

        public ShellKind CurrentShell
        {
            get { return _plan != null && IsRunning ? _plan.Shell : CommandBuilder.EffectiveShell(Config, Directives); }
        }

        public RunMode CurrentMode
        {
            get { return _plan != null && IsRunning ? _plan.Mode : CommandBuilder.EffectiveMode(Config, Directives); }
        }

        public string CommandLine
        {
            get { return _plan != null ? CommandBuilder.Describe(_plan) : ""; }
        }

        /// <summary>How long the app has been waiting for input.</summary>
        public TimeSpan WaitingFor
        {
            get { return _waitingInput ? DateTime.UtcNow - _waitingSinceUtc : TimeSpan.Zero; }
        }

        public RunnerState State
        {
            get
            {
                if (_process == null)
                {
                    return _baseState;
                }

                if ((DateTime.UtcNow - _startUtc).TotalMilliseconds < 800 && _lastOutputUtc <= _startUtc)
                {
                    return RunnerState.Starting;
                }

                if (_paused)
                {
                    return RunnerState.Paused;
                }

                return _waitingInput ? RunnerState.WaitingInput : RunnerState.Running;
            }
        }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Config.Name))
                {
                    return Config.Name;
                }

                if (!string.IsNullOrWhiteSpace(Directives.Name))
                {
                    return Directives.Name;
                }

                string script = CommandBuilder.ResolveScriptPath(Config);
                if (script != null)
                {
                    return Path.GetFileNameWithoutExtension(script);
                }

                if (CommandBuilder.IsInlineScript(Config))
                {
                    return "Script";
                }

                return string.IsNullOrWhiteSpace(Config.Command) ? CurrentShell.ToString() : Config.Command;
            }
        }

        /// <summary>Text drawn on the tray icon (may contain line breaks).</summary>
        public string EffectiveLabel
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Config.Label))
                {
                    return ScriptDirectives.UnescapeLabel(Config.Label);
                }

                if (!string.IsNullOrWhiteSpace(Directives.Label))
                {
                    return Directives.Label;
                }

                return AutoLabel(DisplayName);
            }
        }

        public string StateText
        {
            get
            {
                switch (State)
                {
                    case RunnerState.NotStarted: return "Not started";
                    case RunnerState.Starting: return "Starting";
                    case RunnerState.Running: return "Running";
                    case RunnerState.Paused: return "Paused";
                    case RunnerState.WaitingInput: return "Waiting for input";
                    case RunnerState.Exited: return "Completed (exit " + ExitCode + ")";
                    case RunnerState.Failed: return "Failed (exit " + ExitCode + ")";
                    case RunnerState.Stopped: return "Stopped";
                    case RunnerState.RestartPending:
                        int s = Math.Max(0, (int)Math.Ceiling((_restartAtUtc - DateTime.UtcNow).TotalSeconds));
                        return "Restarting in " + s + " s";
                    default: return State.ToString();
                }
            }
        }

        public static string AutoLabel(string name)
        {
            var sb = new StringBuilder();
            foreach (char c in name ?? "")
            {
                if (char.IsLetterOrDigit(c))
                {
                    sb.Append(char.ToUpperInvariant(c));
                }

                if (sb.Length == 4)
                {
                    break;
                }
            }

            return sb.Length > 0 ? sb.ToString() : "?";
        }

        public void ReloadDirectives()
        {
            Directives = ScriptDirectives.ForApp(Config);
            _customPrompt = null;
            if (!string.IsNullOrEmpty(Directives.PromptRegex))
            {
                try
                {
                    _customPrompt = new Regex(Directives.PromptRegex, RegexOptions.IgnoreCase);
                }
                catch (ArgumentException)
                {
                    Directives.Warnings.Add("Bad prompt regex: " + Directives.PromptRegex);
                }
            }
        }

        public void UpdateConfig(AppConfig config)
        {
            Config = config;
            ReloadDirectives();
            RaiseStateChanged();
        }

        // =====================================================================
        // Start / stop
        // =====================================================================

        public void Start()
        {
            if (_process != null)
            {
                return;
            }

            ReloadDirectives();
            if (!Settings.KeepPreviousOutput)
            {
                // a new run starts with an empty console, so old errors are not mistaken for new ones
                // (found links stay: their tabs must not disappear while the app is starting)
                ClearBuffer();
            }

            _userStopped = false;
            _paused = false;
            _waitingInput = false;
            _currentFolder = null;
            _tail = "";
            _pendingCr = false;
            _screen = null;
            _screenChunks = new List<OutputChunk>();
            _screenKey = null;
            _stdoutAnsi.Reset();
            _stderrAnsi.Reset();
            _consoleWindow = IntPtr.Zero;
            _windowShown = false;
            ExitCode = null;
            CpuPercent = 0;
            _lastCpuTicks = 0;
            DisposeJob();

            StartPlan plan;
            try
            {
                plan = CommandBuilder.Build(Config, Directives, Settings.AskAppsForColors);
            }
            catch (Exception ex)
            {
                AddInfo("Cannot build command: " + ex.Message);
                _baseState = RunnerState.Failed;
                RaiseStateChanged();
                return;
            }

            _plan = plan;
            AddInfo("▶ " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + plan.Shell + ", " + (plan.Captured ? "captured" : "hidden window") + "\n  " + CommandBuilder.Describe(plan) + "\n  in " + plan.StartInfo.WorkingDirectory);

            var process = new Process { StartInfo = plan.StartInfo, EnableRaisingEvents = true };
            try
            {
                process.Start();
            }
            catch (Exception ex)
            {
                process.Dispose();
                AddInfo("Failed to start: " + ex.Message);
                _baseState = RunnerState.Failed;
                RaiseStateChanged();
                return;
            }

            _process = process;
            _job = JobObject.TryCreate();
            if (_job != null && !_job.Assign(process))
            {
                _job.Dispose();
                _job = null;
            }

            ProcessId = process.Id;
            StartedAt = DateTime.Now;
            _startUtc = DateTime.UtcNow;
            _lastOutputUtc = _startUtc;
            _lastCpuSampleUtc = _startUtc;
            _baseState = RunnerState.Running;
            OpenLog();

            int gen = ++_generation;
            if (plan.Captured)
            {
                _stdin = process.StandardInput.BaseStream;
                Stream stdout = process.StandardOutput.BaseStream;
                Stream stderr = process.StandardError.BaseStream;
                Encoding enc = plan.Encoding;
                Task t1 = Task.Factory.StartNew(() => ReadLoop(stdout, OutputKind.StdOut, gen, enc), TaskCreationOptions.LongRunning);
                Task t2 = Task.Factory.StartNew(() => ReadLoop(stderr, OutputKind.StdErr, gen, enc), TaskCreationOptions.LongRunning);
                Task.Factory.StartNew(() =>
                {
                    try
                    {
                        Task.WaitAll(t1, t2);
                        process.WaitForExit();
                    }
                    catch (Exception)
                    {
                        // process disposed
                    }

                    Post(() => OnExited(gen, process));
                }, TaskCreationOptions.LongRunning);

                if (!string.IsNullOrEmpty(plan.InitialInput))
                {
                    WriteStdin(plan.InitialInput + "\r\n");
                }
            }
            else
            {
                _stdin = null;
                process.Exited += (s, e) => Post(() => OnExited(gen, process));
                if (process.HasExited)
                {
                    Post(() => OnExited(gen, process));
                }
            }

            RaiseStateChanged();
        }

        public void Stop()
        {
            _userStopped = true;
            if (_baseState == RunnerState.RestartPending && _process == null)
            {
                _baseState = RunnerState.Stopped;
                RaiseStateChanged();
                return;
            }

            if (_process == null)
            {
                return;
            }

            AddInfo("■ Stopped by user");
            try
            {
                if (_job != null)
                {
                    _job.Terminate(1);
                }
                else
                {
                    ProcessTree.Kill(ProcessTree.GetTree(_process.Id));
                }
            }
            catch (Exception ex)
            {
                AddInfo("Stop failed: " + ex.Message);
            }
        }

        public void Restart()
        {
            if (_process == null)
            {
                Start();
                return;
            }

            _restartAfterExit = true;
            Stop();
        }

        private bool _restartAfterExit;

        private void OnExited(int gen, Process process)
        {
            if (gen != _generation)
            {
                return;
            }

            int code = 0;
            try
            {
                code = process.ExitCode;
            }
            catch (Exception)
            {
                code = -1;
            }

            FlushPendingCr();
            ExitCode = code;
            MemoryBytes = 0;
            _process = null;
            _stdin = null;
            _paused = false;
            _waitingInput = false;
            CpuPercent = 0;
            ActiveProcessCount = 0;
            _consoleWindow = IntPtr.Zero;
            _windowShown = false;
            try
            {
                process.Dispose();
            }
            catch (Exception)
            {
                // ignore
            }

            if (_userStopped)
            {
                // stop leftovers (e.g. "start /b ..." children)
                DisposeJob();
            }

            AddInfo((code == 0 ? "✔" : "✖") + " " + DateTime.Now.ToString("HH:mm:ss") + "  exit code " + code + " (0x" + code.ToString("X") + ")");
            CloseLog();

            if (_restartAfterExit)
            {
                _restartAfterExit = false;
                _baseState = RunnerState.Stopped;
                Start();
                return;
            }

            if (_userStopped)
            {
                _baseState = RunnerState.Stopped;
            }
            else if (code == 0)
            {
                _baseState = RunnerState.Exited;
                _crashRestarts = 0;
            }
            else
            {
                _baseState = RunnerState.Failed;
                bool restart = Config.RestartOnCrash || (Directives.RestartOnCrash ?? false);
                if (restart)
                {
                    int delay = Math.Min(60, 2 << Math.Min(_crashRestarts, 5));
                    _crashRestarts++;
                    _restartAtUtc = DateTime.UtcNow.AddSeconds(delay);
                    _baseState = RunnerState.RestartPending;
                    AddInfo("Restarting in " + delay + " s (restart on crash is on)");
                }
            }

            RaiseStateChanged();
        }

        // =====================================================================
        // Pause / input / window
        // =====================================================================

        public void Pause()
        {
            SetPaused(true);
        }

        public void Resume()
        {
            SetPaused(false);
        }

        public void TogglePause()
        {
            SetPaused(!_paused);
        }

        private void SetPaused(bool pause)
        {
            if (_process == null || _paused == pause)
            {
                return;
            }

            IEnumerable<int> pids = _job != null ? (IEnumerable<int>)_job.GetProcessIds() : ProcessTree.GetTree(_process.Id);
            ProcessTree.SetSuspended(pids, pause);
            _paused = pause;
            if (pause)
            {
                _waitingInput = false;
                CpuPercent = 0;
            }

            _lastOutputUtc = DateTime.UtcNow;
            AddInfo(pause ? "⏸ Paused" : "▶ Resumed");
            RaiseStateChanged();
        }

        /// <summary>Sends a line of text (Enter is added).</summary>
        public bool SendLine(string text)
        {
            return Send(text, true);
        }

        public bool Send(string text, bool enter)
        {
            if (_process == null || _paused)
            {
                return false;
            }

            bool ok;
            if (_plan.Captured)
            {
                ok = WriteStdin((text ?? "") + (enter ? "\r\n" : ""));
            }
            else
            {
                ok = ConsoleAccess.WriteInput(_process.Id, text, enter);
            }

            if (ok)
            {
                if (_plan.Captured)
                {
                    AppendText((text ?? "") + (enter ? "\n" : ""), OutputKind.Input, false);
                    _tail = "";
                    if (enter && _plan.Shell == ShellKind.Cmd && !string.IsNullOrEmpty(text))
                    {
                        // cmd repeats a command it reads from a pipe; we already showed it
                        _pendingEcho = text;
                        _pendingEchoUtc = DateTime.UtcNow;
                    }
                }

                if (enter && !string.IsNullOrEmpty(text) && ShouldRemember(text))
                {
                    History.Add(text);
                }

                _waitingInput = false;
                _lastOutputUtc = DateTime.UtcNow;
                RaiseStateChanged();
            }

            return ok;
        }

        /// <summary>
        /// Fixed-folder consoles remember only commands typed in their own folder,
        /// and not the commands that change the folder.
        /// </summary>
        private bool ShouldRemember(string text)
        {
            if (!Config.FixedFolder)
            {
                return true;
            }

            return IsInFixedFolder && !FolderCommand.IsMatch(text);
        }

        /// <summary>Reads the current folder from a cmd prompt like "C:\tools>".</summary>
        private void TrackFolder(string tail)
        {
            if (!Config.FixedFolder || string.IsNullOrEmpty(tail))
            {
                return;
            }

            Match m = CmdPromptOnly.Match(tail.TrimEnd(' '));
            if (!m.Success)
            {
                return;
            }

            string folder = CommandBuilder.NormalizeFolder(m.Groups["dir"].Value);
            if (!string.Equals(folder, _currentFolder, StringComparison.OrdinalIgnoreCase))
            {
                bool wasInside = IsInFixedFolder;
                _currentFolder = folder;
                if (wasInside != IsInFixedFolder)
                {
                    AddInfo(IsInFixedFolder
                        ? "\u2714 Back in " + FixedFolder + " \u2014 commands are remembered again."
                        : "\u26A0 The folder changed to " + folder + ". Commands typed here are not remembered and history is not offered. Use \"Back to folder\" or: cd /d \"" + FixedFolder + "\"");
                }

                RaiseStateChanged();
            }
        }

        /// <summary>Fixed-folder console: goes back to its folder.</summary>
        public bool GoToFixedFolder()
        {
            return Config.FixedFolder && SendLine("cd /d \"" + FixedFolder + "\"");
        }

        private bool WriteStdin(string text)
        {
            if (_stdin == null)
            {
                return false;
            }

            try
            {
                byte[] bytes = _plan.Encoding.GetBytes(text);
                _stdin.Write(bytes, 0, bytes.Length);
                _stdin.Flush();
                return true;
            }
            catch (Exception ex)
            {
                AddInfo("stdin is closed: " + ex.Message);
                return false;
            }
        }

        /// <summary>Closes stdin (end of file, like Ctrl+Z Enter).</summary>
        public void CloseInput()
        {
            if (_stdin != null)
            {
                try
                {
                    _stdin.Close();
                }
                catch (Exception)
                {
                    // ignore
                }

                _stdin = null;
                AddInfo("stdin closed (EOF)");
            }
        }

        public bool SendCtrlC()
        {
            if (_process == null || _paused)
            {
                return false;
            }

            bool ok = ConsoleAccess.SendCtrlC(_process.Id);
            AddInfo(ok ? "^C sent" : "Could not send Ctrl+C");
            return ok;
        }

        /// <summary>Hidden-window mode: shows or hides the real console window.</summary>
        public bool ShowRealWindow(bool show)
        {
            if (_process == null || _plan.Captured)
            {
                return false;
            }

            if (_consoleWindow == IntPtr.Zero)
            {
                _consoleWindow = ConsoleAccess.FindWindow(_process.Id);
            }

            if (_consoleWindow == IntPtr.Zero)
            {
                return false;
            }

            NativeMethods.ShowWindow(_consoleWindow, show ? NativeMethods.SW_RESTORE : NativeMethods.SW_HIDE);
            if (show)
            {
                NativeMethods.SetForegroundWindow(_consoleWindow);
            }

            _windowShown = show;
            RaiseStateChanged();
            return true;
        }

        public void ClearOutput()
        {
            ClearBuffer();
            RaiseStateChanged();
        }

        private void ClearBuffer()
        {
            _buffer.Clear();
            _bufferChars = 0;
            EventHandler h = OutputCleared;
            if (h != null)
            {
                h(this, EventArgs.Empty);
            }
        }

        // =====================================================================
        // Timer: CPU, waiting-for-input, hidden console screen, crash restarts
        // =====================================================================

        public void Tick(DateTime nowUtc)
        {
            if (_process == null)
            {
                if (_baseState == RunnerState.RestartPending && nowUtc >= _restartAtUtc)
                {
                    Start();
                }

                return;
            }

            bool changed = false;
            double elapsedMs = (nowUtc - _lastCpuSampleUtc).TotalMilliseconds;
            if (elapsedMs >= 900)
            {
                long ticks = CpuTicks();
                if (ticks >= _lastCpuTicks && !_paused)
                {
                    double cpu = (ticks - _lastCpuTicks) / (elapsedMs * 10000.0 * Environment.ProcessorCount) * 100.0;
                    cpu = Math.Max(0, Math.Min(100, cpu));
                    double smooth = (CpuPercent * 0.4) + (cpu * 0.6);
                    if (Math.Abs(smooth - CpuPercent) > 0.05)
                    {
                        changed = true;
                    }

                    CpuPercent = smooth;
                }

                _lastCpuTicks = ticks;
                _lastCpuSampleUtc = nowUtc;
                ActiveProcessCount = _job != null ? _job.ActiveProcesses : 1;
                if ((nowUtc - _lastMemorySampleUtc).TotalMilliseconds >= 1900)
                {
                    _lastMemorySampleUtc = nowUtc;
                    MemoryBytes = MeasureMemory();
                }
            }

            if (!_plan.Captured && !_paused && (nowUtc - _lastScreenReadUtc).TotalMilliseconds >= 1000)
            {
                _lastScreenReadUtc = nowUtc;
                ReadHiddenConsole(nowUtc);
            }

            if (!_paused)
            {
                bool idle = (nowUtc - _lastOutputUtc).TotalMilliseconds >= Settings.StdinIdleMs;
                bool waiting = idle && CpuPercent < 5 && LooksLikePrompt(_tail);
                if (waiting != _waitingInput)
                {
                    _waitingInput = waiting;
                    if (waiting)
                    {
                        _waitingSinceUtc = nowUtc;
                    }

                    changed = true;
                }
            }

            if (changed)
            {
                RaiseStateChanged();
            }
        }

        private long MeasureMemory()
        {
            IEnumerable<int> pids = _job != null ? (IEnumerable<int>)_job.GetProcessIds() : new[] { _process.Id };
            long total = 0;
            foreach (int pid in pids)
            {
                try
                {
                    using (Process p = Process.GetProcessById(pid))
                    {
                        total += p.PrivateMemorySize64;
                    }
                }
                catch (Exception)
                {
                    // exited
                }
            }

            return total;
        }

        private long CpuTicks()
        {
            if (_job != null)
            {
                return _job.TotalCpuTicks;
            }

            try
            {
                return _process.TotalProcessorTime.Ticks;
            }
            catch (Exception)
            {
                return _lastCpuTicks;
            }
        }

        private bool LooksLikePrompt(string tail)
        {
            if (string.IsNullOrEmpty(tail) || tail.Trim().Length == 0)
            {
                return false;
            }

            if (_customPrompt != null)
            {
                return _customPrompt.IsMatch(tail);
            }

            // A line that does not end with a newline and nothing printed for a while: almost always a prompt.
            return DefaultPrompt.IsMatch(tail) || tail.Length < 200;
        }

        private string _screenKey;

        private static string ScreenKey(List<OutputChunk> chunks)
        {
            var sb = new StringBuilder();
            foreach (OutputChunk c in chunks)
            {
                sb.Append(c.Style.GetHashCode()).Append('\u0001').Append(c.Text).Append('\u0002');
            }

            return sb.ToString();
        }

        private void ReadHiddenConsole(DateTime nowUtc)
        {
            if (_consoleWindow == IntPtr.Zero && (nowUtc - _startUtc).TotalMilliseconds > 300)
            {
                _consoleWindow = ConsoleAccess.FindWindow(_process.Id);
                if (_consoleWindow != IntPtr.Zero && !_windowShown && NativeMethods.IsWindowVisible(_consoleWindow))
                {
                    NativeMethods.ShowWindow(_consoleWindow, NativeMethods.SW_HIDE);
                }
            }

            string cursorLine;
            List<OutputChunk> chunks;
            string screen = ConsoleAccess.ReadScreen(_process.Id, 400, out cursorLine, out chunks);
            if (screen == null)
            {
                return;
            }

            string key = ScreenKey(chunks);
            if (key == _screenKey)
            {
                return;
            }

            _screenKey = key;
            _screen = screen;
            _screenChunks = chunks;
            _tail = cursorLine ?? "";
            _lastOutputUtc = nowUtc;
            DetectUrls(screen.Length > 20000 ? screen.Substring(screen.Length - 20000) : screen);
            EventHandler h = ScreenChanged;
            if (h != null)
            {
                h(this, EventArgs.Empty);
            }
        }

        // =====================================================================
        // Output
        // =====================================================================

        private void ReadLoop(Stream stream, OutputKind kind, int gen, Encoding encoding)
        {
            Decoder decoder = encoding.GetDecoder();
            var bytes = new byte[8192];
            var chars = new char[encoding.GetMaxCharCount(bytes.Length) + 16];
            try
            {
                int n;
                while ((n = stream.Read(bytes, 0, bytes.Length)) > 0)
                {
                    int count = decoder.GetChars(bytes, 0, n, chars, 0, false);
                    if (count > 0)
                    {
                        string text = new string(chars, 0, count);
                        Post(() =>
                        {
                            if (gen == _generation)
                            {
                                AppendText(text, kind, true);
                            }
                        });
                    }
                }
            }
            catch (Exception)
            {
                // pipe closed
            }
        }

        private void AppendText(string text, OutputKind kind, bool fromProcess)
        {
            if (!fromProcess)
            {
                AddChunk(text, kind, new TextStyle());
                return;
            }

            if (kind == OutputKind.StdOut)
            {
                text = SkipEcho(text);
                if (text.Length == 0)
                {
                    return;
                }
            }

            AnsiParser parser = kind == OutputKind.StdErr ? _stderrAnsi : _stdoutAnsi;
            List<KeyValuePair<string, TextStyle>> pieces;
            try
            {
                pieces = parser.Parse(text);
            }
            catch (Exception)
            {
                // never lose output because of a color problem: show it uncolored
                parser.Reset();
                pieces = new List<KeyValuePair<string, TextStyle>> { new KeyValuePair<string, TextStyle>(text, new TextStyle()) };
            }

            var plain = new StringBuilder();
            foreach (KeyValuePair<string, TextStyle> piece in pieces)
            {
                string clean = CleanControlChars(piece.Key);
                if (clean.Length == 0)
                {
                    continue;
                }

                plain.Append(clean);
                AddChunk(clean, kind, piece.Value);
            }

            string all = plain.ToString();
            if (all.Length == 0)
            {
                return;
            }

            int nl = all.LastIndexOf('\n');
            _tail = nl >= 0 ? all.Substring(nl + 1) : _tail + all;
            if (_tail.Length > 1000)
            {
                _tail = _tail.Substring(_tail.Length - 1000);
            }

            _lastOutputUtc = DateTime.UtcNow;
            if (_waitingInput)
            {
                _waitingInput = false;
                RaiseStateChanged();
            }

            TrackFolder(_tail);
            DetectUrls(all);
        }

        /// <summary>Removes cmd's copy of the command we just sent (it may come split over several chunks).</summary>
        private string SkipEcho(string text)
        {
            if (_pendingEcho == null)
            {
                return text;
            }

            if ((DateTime.UtcNow - _pendingEchoUtc).TotalSeconds > 3)
            {
                _pendingEcho = null;
                return text;
            }

            string expected = _pendingEcho + "\r\n";
            if (text.StartsWith(expected, StringComparison.Ordinal))
            {
                _pendingEcho = null;
                return text.Substring(expected.Length);
            }

            if (expected.StartsWith(text, StringComparison.Ordinal))
            {
                // only a part arrived; wait for the rest
                string rest = expected.Substring(text.Length);
                _pendingEcho = rest.EndsWith("\r\n", StringComparison.Ordinal) && rest.Length > 2 ? rest.Substring(0, rest.Length - 2) : null;
                if (_pendingEcho == null && rest == "\r\n")
                {
                    _pendingEcho = "";
                }

                return "";
            }

            if (_pendingEcho.Length == 0 && text.StartsWith("\r\n", StringComparison.Ordinal))
            {
                _pendingEcho = null;
                return text.Substring(2);
            }

            _pendingEcho = null;
            return text;
        }

        /// <summary>CR LF and lone CR become LF; NUL and BEL are dropped. A CR at the end waits for the next chunk.</summary>
        private string CleanControlChars(string text)
        {
            var sb = new StringBuilder(text.Length);
            foreach (char ch in text)
            {
                if (_pendingCr)
                {
                    _pendingCr = false;
                    sb.Append('\n');
                    if (ch == '\n')
                    {
                        continue;
                    }
                }

                if (ch == '\r')
                {
                    _pendingCr = true;
                    continue;
                }

                if (ch == '\0' || ch == '\a')
                {
                    continue;
                }

                sb.Append(ch);
            }

            return sb.ToString();
        }

        private void FlushPendingCr()
        {
            if (_pendingCr)
            {
                _pendingCr = false;
                AddChunk("\n", OutputKind.StdOut, new TextStyle());
            }
        }

        private void AddInfo(string text)
        {
            string prefix = _bufferChars > 0 && !EndsWithNewline() ? "\n" : "";
            AddChunk(prefix + text + "\n", OutputKind.Info, new TextStyle());
        }

        private bool EndsWithNewline()
        {
            if (_buffer.Count == 0)
            {
                return true;
            }

            string last = _buffer[_buffer.Count - 1].Text;
            return last.Length == 0 || last[last.Length - 1] == '\n';
        }

        private void AddChunk(string text, OutputKind kind, TextStyle style)
        {
            OutputChunk last = _buffer.Count > 0 ? _buffer[_buffer.Count - 1] : null;
            if (last != null && last.Kind == kind && last.Style.Equals(style) && last.Text.Length < 8192)
            {
                last.Text += text;
            }
            else
            {
                _buffer.Add(new OutputChunk(text, kind, style));
            }

            _bufferChars += text.Length;
            while (_bufferChars > Settings.MaxConsoleChars && _buffer.Count > 1)
            {
                _bufferChars -= _buffer[0].Text.Length;
                _buffer.RemoveAt(0);
            }

            WriteLog(text, kind);
            EventHandler<OutputChunk> h = OutputReceived;
            if (h != null)
            {
                h(this, new OutputChunk(text, kind, style));
            }
        }

        private void DetectUrls(string text)
        {
            bool added = false;
            foreach (Match m in UrlRegex.Matches(text))
            {
                string url = m.Value.TrimEnd('.', ',', ';', ')', ']', '}', '\'', '"', ':');
                url = url.Replace("://0.0.0.0", "://localhost").Replace("://[::]", "://localhost").Replace("://127.0.0.1", "://localhost");
                if (url.Length < 10 || _urls.Contains(url))
                {
                    continue;
                }

                _urls.Add(url);
                if (_urls.Count > 12)
                {
                    _urls.RemoveAt(0);
                }

                added = true;
            }

            if (added)
            {
                RaiseStateChanged();
            }
        }

        /// <summary>Forgets one found link (its tab was closed).</summary>
        public void RemoveDetectedUrl(string url)
        {
            if (_urls.Remove(url))
            {
                RaiseStateChanged();
            }
        }

        public void ClearDetectedUrls()
        {
            _urls.Clear();
            RaiseStateChanged();
        }

        // =====================================================================
        // Log file
        // =====================================================================

        public string LogPath
        {
            get { return Path.Combine(SettingsStore.LogsFolder, SafeFileName(DisplayName) + "-" + Config.Id.Substring(0, Math.Min(6, Config.Id.Length)) + ".log"); }
        }

        private static string SafeFileName(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in s ?? "app")
            {
                sb.Append(Array.IndexOf(Path.GetInvalidFileNameChars(), c) >= 0 || c == ' ' ? '_' : c);
            }

            return sb.Length > 40 ? sb.ToString(0, 40) : sb.ToString();
        }

        private void OpenLog()
        {
            CloseLog();
            if (!Settings.WriteLogFiles)
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(SettingsStore.LogsFolder);
                string path = LogPath;
                if (File.Exists(path) && new FileInfo(path).Length > 5 * 1024 * 1024)
                {
                    string old = Path.ChangeExtension(path, ".old.log");
                    File.Copy(path, old, true);
                    File.WriteAllText(path, "");
                }

                _log = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite), new UTF8Encoding(false));
                _log.AutoFlush = true;
            }
            catch (Exception)
            {
                _log = null;
            }
        }

        private void WriteLog(string text, OutputKind kind)
        {
            if (_log == null)
            {
                return;
            }

            try
            {
                _log.Write(text.Replace("\n", "\r\n"));
            }
            catch (Exception)
            {
                CloseLog();
            }
        }

        private void CloseLog()
        {
            if (_log != null)
            {
                try
                {
                    _log.Dispose();
                }
                catch (Exception)
                {
                    // ignore
                }

                _log = null;
            }
        }

        // =====================================================================

        private void Post(Action action)
        {
            try
            {
                _ui.Post(_ => action(), null);
            }
            catch (Exception)
            {
                // the UI is already closed (app exit)
            }
        }

        private void RaiseStateChanged()
        {
            EventHandler h = StateChanged;
            if (h != null)
            {
                h(this, EventArgs.Empty);
            }
        }

        private void DisposeJob()
        {
            if (_job != null)
            {
                _job.Dispose();
                _job = null;
            }
        }

        /// <summary>Kills the app (and its children) and releases everything.</summary>
        public void Dispose()
        {
            _generation++;
            _userStopped = true;
            if (_paused && _process != null)
            {
                SetPaused(false);
            }

            if (_process != null)
            {
                try
                {
                    if (_job != null)
                    {
                        _job.Terminate(1);
                    }
                    else
                    {
                        ProcessTree.Kill(ProcessTree.GetTree(_process.Id));
                    }
                }
                catch (Exception)
                {
                    // ignore
                }

                try
                {
                    _process.Dispose();
                }
                catch (Exception)
                {
                    // ignore
                }

                _process = null;
            }

            DisposeJob();
            CloseLog();
        }
    }
}

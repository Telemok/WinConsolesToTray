// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace WinConsolesToTray
{
    /// <summary>
    /// A Windows job object: holds an app and all of its child processes.
    /// Used for CPU accounting, pause/resume of the whole tree, and killing the tree.
    /// When WinConsolesToTray exits (even if it crashes) the job closes and the apps are killed.
    /// </summary>
    internal sealed class JobObject : IDisposable
    {
        private IntPtr _handle;

        private JobObject(IntPtr handle)
        {
            _handle = handle;
        }

        public static JobObject TryCreate()
        {
            IntPtr h = NativeMethods.CreateJobObject(IntPtr.Zero, null);
            if (h == IntPtr.Zero)
            {
                return null;
            }

            var info = new NativeMethods.JOBOBJECT_EXTENDED_LIMIT_INFORMATION();
            info.BasicLimitInformation.LimitFlags = NativeMethods.JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE;
            uint size = (uint)Marshal.SizeOf(typeof(NativeMethods.JOBOBJECT_EXTENDED_LIMIT_INFORMATION));
            NativeMethods.SetInformationJobObject(h, NativeMethods.JobObjectExtendedLimitInformation, ref info, size);
            return new JobObject(h);
        }

        public bool Assign(Process process)
        {
            try
            {
                return _handle != IntPtr.Zero && NativeMethods.AssignProcessToJobObject(_handle, process.Handle);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Total user+kernel CPU time of every process that ran in the job, in 100 ns ticks.</summary>
        public long TotalCpuTicks
        {
            get
            {
                NativeMethods.JOBOBJECT_BASIC_ACCOUNTING_INFORMATION info;
                uint size = (uint)Marshal.SizeOf(typeof(NativeMethods.JOBOBJECT_BASIC_ACCOUNTING_INFORMATION));
                if (_handle != IntPtr.Zero && NativeMethods.QueryInformationJobObject(_handle, NativeMethods.JobObjectBasicAccountingInformation, out info, size, IntPtr.Zero))
                {
                    return info.TotalUserTime + info.TotalKernelTime;
                }

                return 0;
            }
        }

        public int ActiveProcesses
        {
            get
            {
                NativeMethods.JOBOBJECT_BASIC_ACCOUNTING_INFORMATION info;
                uint size = (uint)Marshal.SizeOf(typeof(NativeMethods.JOBOBJECT_BASIC_ACCOUNTING_INFORMATION));
                if (_handle != IntPtr.Zero && NativeMethods.QueryInformationJobObject(_handle, NativeMethods.JobObjectBasicAccountingInformation, out info, size, IntPtr.Zero))
                {
                    return (int)info.ActiveProcesses;
                }

                return 0;
            }
        }

        public int[] GetProcessIds()
        {
            const int max = 1024;
            int size = 8 + (IntPtr.Size * max);
            IntPtr buffer = Marshal.AllocHGlobal(size);
            try
            {
                if (_handle == IntPtr.Zero || !NativeMethods.QueryInformationJobObject(_handle, NativeMethods.JobObjectBasicProcessIdList, buffer, (uint)size, IntPtr.Zero))
                {
                    return new int[0];
                }

                int count = Marshal.ReadInt32(buffer, 4);
                var ids = new int[count];
                for (int i = 0; i < count; i++)
                {
                    ids[i] = (int)Marshal.ReadIntPtr(buffer, 8 + (i * IntPtr.Size)).ToInt64();
                }

                return ids;
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        public void Terminate(uint exitCode)
        {
            if (_handle != IntPtr.Zero)
            {
                NativeMethods.TerminateJobObject(_handle, exitCode);
            }
        }

        public void Dispose()
        {
            if (_handle != IntPtr.Zero)
            {
                NativeMethods.CloseHandle(_handle);
                _handle = IntPtr.Zero;
            }
        }
    }

    /// <summary>Process tree helpers (fallback when a job object cannot be used).</summary>
    internal static class ProcessTree
    {
        /// <summary>The root process and all its descendants.</summary>
        public static List<int> GetTree(int rootPid)
        {
            var parentOf = new Dictionary<int, int>();
            IntPtr snap = NativeMethods.CreateToolhelp32Snapshot(NativeMethods.TH32CS_SNAPPROCESS, 0);
            if (snap == NativeMethods.InvalidHandle || snap == IntPtr.Zero)
            {
                return new List<int> { rootPid };
            }

            try
            {
                var entry = new NativeMethods.PROCESSENTRY32();
                entry.dwSize = (uint)Marshal.SizeOf(typeof(NativeMethods.PROCESSENTRY32));
                if (NativeMethods.Process32First(snap, ref entry))
                {
                    do
                    {
                        parentOf[(int)entry.th32ProcessID] = (int)entry.th32ParentProcessID;
                    }
                    while (NativeMethods.Process32Next(snap, ref entry));
                }
            }
            finally
            {
                NativeMethods.CloseHandle(snap);
            }

            var result = new List<int> { rootPid };
            for (int i = 0; i < result.Count; i++)
            {
                foreach (KeyValuePair<int, int> kv in parentOf)
                {
                    if (kv.Value == result[i] && kv.Key != result[i] && !result.Contains(kv.Key))
                    {
                        result.Add(kv.Key);
                    }
                }
            }

            return result;
        }

        public static void Kill(IEnumerable<int> pids)
        {
            foreach (int pid in pids)
            {
                IntPtr h = NativeMethods.OpenProcess(NativeMethods.PROCESS_TERMINATE, false, pid);
                if (h != IntPtr.Zero)
                {
                    NativeMethods.TerminateProcess(h, 1);
                    NativeMethods.CloseHandle(h);
                }
            }
        }

        /// <summary>Suspends or resumes processes. conhost.exe is skipped so the console itself stays responsive.</summary>
        public static void SetSuspended(IEnumerable<int> pids, bool suspend)
        {
            foreach (int pid in pids)
            {
                if (IsConhost(pid))
                {
                    continue;
                }

                IntPtr h = NativeMethods.OpenProcess(NativeMethods.PROCESS_SUSPEND_RESUME, false, pid);
                if (h == IntPtr.Zero)
                {
                    continue;
                }

                if (suspend)
                {
                    NativeMethods.NtSuspendProcess(h);
                }
                else
                {
                    NativeMethods.NtResumeProcess(h);
                }

                NativeMethods.CloseHandle(h);
            }
        }

        private static bool IsConhost(int pid)
        {
            try
            {
                using (Process p = Process.GetProcessById(pid))
                {
                    return string.Equals(p.ProcessName, "conhost", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(p.ProcessName, "OpenConsole", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    /// <summary>
    /// Talks to the (hidden) console of a child process: find its window, read its screen,
    /// type into it, send Ctrl+C. Call only from the UI thread (a process can attach to one console at a time).
    /// </summary>
    internal static class ConsoleAccess
    {
        private static NativeMethods.ConsoleCtrlHandler _handler;
        private static bool _handlerInstalled;

        /// <summary>Makes sure Ctrl+C sent to a console we are attached to never closes WinConsolesToTray.</summary>
        public static void Initialize()
        {
            if (_handler == null)
            {
                _handler = IgnoreCtrl;
            }

            if (!_handlerInstalled)
            {
                _handlerInstalled = NativeMethods.SetConsoleCtrlHandler(_handler, true);
            }
        }

        private static bool IgnoreCtrl(uint ctrlType)
        {
            return true;
        }

        private static bool Attach(int pid)
        {
            NativeMethods.FreeConsole();
            if (!NativeMethods.AttachConsole((uint)pid))
            {
                return false;
            }

            Initialize();
            return true;
        }

        public static IntPtr FindWindow(int pid)
        {
            if (!Attach(pid))
            {
                return IntPtr.Zero;
            }

            try
            {
                return NativeMethods.GetConsoleWindow();
            }
            finally
            {
                NativeMethods.FreeConsole();
            }
        }

        public static bool SendCtrlC(int pid)
        {
            if (!Attach(pid))
            {
                return false;
            }

            try
            {
                return NativeMethods.GenerateConsoleCtrlEvent(NativeMethods.CTRL_C_EVENT, 0);
            }
            finally
            {
                Thread.Sleep(50);
                NativeMethods.FreeConsole();
            }
        }

        /// <summary>Reads the last lines of the console screen buffer up to the cursor, with colors.</summary>
        /// <param name="cursorLine">Text on the cursor line left of the cursor (an unanswered prompt).</param>
        /// <param name="chunks">The same text split into pieces of one color.</param>
        public static string ReadScreen(int pid, int maxLines, out string cursorLine, out List<OutputChunk> chunks)
        {
            cursorLine = "";
            chunks = new List<OutputChunk>();
            if (!Attach(pid))
            {
                return null;
            }

            IntPtr h = IntPtr.Zero;
            try
            {
                h = NativeMethods.CreateFile("CONOUT$", NativeMethods.GENERIC_READ | NativeMethods.GENERIC_WRITE,
                    NativeMethods.FILE_SHARE_READ | NativeMethods.FILE_SHARE_WRITE, IntPtr.Zero, NativeMethods.OPEN_EXISTING, 0, IntPtr.Zero);
                if (h == NativeMethods.InvalidHandle)
                {
                    h = IntPtr.Zero;
                    return null;
                }

                NativeMethods.CONSOLE_SCREEN_BUFFER_INFO info;
                if (!NativeMethods.GetConsoleScreenBufferInfo(h, out info))
                {
                    return null;
                }

                int width = Math.Max(1, (int)info.dwSize.X);
                int cursorY = info.dwCursorPosition.Y;
                int top = Math.Max(0, cursorY - maxLines + 1);
                var chars = new char[width];
                var attrs = new ushort[width];
                var sb = new StringBuilder();
                for (int y = top; y <= cursorY; y++)
                {
                    uint read;
                    if (!NativeMethods.ReadConsoleOutputCharacter(h, chars, (uint)width, new NativeMethods.COORD(0, (short)y), out read))
                    {
                        break;
                    }

                    string line = new string(chars, 0, (int)read);
                    uint readAttrs;
                    if (!NativeMethods.ReadConsoleOutputAttribute(h, attrs, (uint)width, new NativeMethods.COORD(0, (short)y), out readAttrs))
                    {
                        readAttrs = 0;
                    }

                    if (y == cursorY)
                    {
                        int x = Math.Min(Math.Max(0, (int)info.dwCursorPosition.X), line.Length);
                        cursorLine = line.Substring(0, x);
                    }

                    // keep colored trailing spaces (backgrounds), drop plain ones
                    int len = line.Length;
                    while (len > 0 && line[len - 1] == ' ' && (len - 1 >= readAttrs || ((attrs[len - 1] >> 4) & 0x0F) == 0))
                    {
                        len--;
                    }

                    AddLineChunks(chunks, line, attrs, (int)readAttrs, len);
                    sb.Append(line, 0, len);
                    if (y < cursorY)
                    {
                        sb.Append('\n');
                        AddChunk(chunks, "\n", new TextStyle());
                    }
                }

                return sb.ToString();
            }
            finally
            {
                if (h != IntPtr.Zero)
                {
                    NativeMethods.CloseHandle(h);
                }

                NativeMethods.FreeConsole();
            }
        }

        private static void AddLineChunks(List<OutputChunk> chunks, string line, ushort[] attrs, int attrCount, int length)
        {
            int start = 0;
            while (start < length)
            {
                ushort a = start < attrCount ? attrs[start] : (ushort)7;
                int end = start + 1;
                while (end < length && (end < attrCount ? attrs[end] : (ushort)7) == a)
                {
                    end++;
                }

                AddChunk(chunks, line.Substring(start, end - start), AnsiPalette.FromConsoleAttribute(a));
                start = end;
            }
        }

        private static void AddChunk(List<OutputChunk> chunks, string text, TextStyle style)
        {
            OutputChunk last = chunks.Count > 0 ? chunks[chunks.Count - 1] : null;
            if (last != null && last.Style.Equals(style))
            {
                last.Text += text;
            }
            else
            {
                chunks.Add(new OutputChunk(text, OutputKind.StdOut, style));
            }
        }

        /// <summary>Types text (and Enter if requested) into the console's input buffer.</summary>
        public static bool WriteInput(int pid, string text, bool pressEnter)
        {
            if (!Attach(pid))
            {
                return false;
            }

            IntPtr h = IntPtr.Zero;
            try
            {
                h = NativeMethods.CreateFile("CONIN$", NativeMethods.GENERIC_READ | NativeMethods.GENERIC_WRITE,
                    NativeMethods.FILE_SHARE_READ | NativeMethods.FILE_SHARE_WRITE, IntPtr.Zero, NativeMethods.OPEN_EXISTING, 0, IntPtr.Zero);
                if (h == NativeMethods.InvalidHandle)
                {
                    h = IntPtr.Zero;
                    return false;
                }

                var records = new List<NativeMethods.INPUT_RECORD>();
                foreach (char c in text ?? "")
                {
                    AddKey(records, c, 0);
                }

                if (pressEnter)
                {
                    AddKey(records, '\r', 0x0D);
                }

                if (records.Count == 0)
                {
                    return true;
                }

                uint written;
                return NativeMethods.WriteConsoleInput(h, records.ToArray(), (uint)records.Count, out written);
            }
            finally
            {
                if (h != IntPtr.Zero)
                {
                    NativeMethods.CloseHandle(h);
                }

                NativeMethods.FreeConsole();
            }
        }

        private static void AddKey(List<NativeMethods.INPUT_RECORD> records, char c, ushort vk)
        {
            var down = new NativeMethods.INPUT_RECORD();
            down.EventType = NativeMethods.KEY_EVENT;
            down.bKeyDown = 1;
            down.wRepeatCount = 1;
            down.wVirtualKeyCode = vk;
            down.UnicodeChar = c;
            records.Add(down);
            var up = down;
            up.bKeyDown = 0;
            records.Add(up);
        }
    }
}

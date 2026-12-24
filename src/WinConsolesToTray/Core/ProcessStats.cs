// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace WinConsolesToTray
{
    /// <summary>CPU % (of the whole PC, like Task Manager) and private memory of one process.</summary>
    public struct ProcessUsage
    {
        public double CpuPercent;
        public long MemoryBytes;

        public double MemoryMB
        {
            get { return MemoryBytes / (1024.0 * 1024.0); }
        }

        public static ProcessUsage Sum(IEnumerable<ProcessUsage> items)
        {
            var total = new ProcessUsage();
            foreach (ProcessUsage u in items)
            {
                total.CpuPercent += u.CpuPercent;
                total.MemoryBytes += u.MemoryBytes;
            }

            return total;
        }

        public string Format()
        {
            return "CPU " + CpuPercent.ToString("0.0") + "% \u00B7 " + MemoryMB.ToString("0") + " MB";
        }
    }

    /// <summary>
    /// Measures processes by id. Call <see cref="Update"/> regularly (every ~2 s) with the ids of interest;
    /// CPU % is the CPU time used since the previous update.
    /// </summary>
    internal static class ProcessStats
    {
        private sealed class Sample
        {
            public TimeSpan Cpu;
            public DateTime TimeUtc;
            public ProcessUsage Usage;
        }

        private static readonly Dictionary<int, Sample> Samples = new Dictionary<int, Sample>();

        public static void Update(IEnumerable<int> pids)
        {
            DateTime now = DateTime.UtcNow;
            var seen = new HashSet<int>();
            foreach (int pid in pids)
            {
                if (pid <= 0 || !seen.Add(pid))
                {
                    continue;
                }

                try
                {
                    using (Process p = Process.GetProcessById(pid))
                    {
                        TimeSpan cpu = p.TotalProcessorTime;
                        long memory = p.PrivateMemorySize64;
                        Sample old;
                        var s = new Sample { Cpu = cpu, TimeUtc = now };
                        s.Usage.MemoryBytes = memory;
                        if (Samples.TryGetValue(pid, out old))
                        {
                            double ms = (now - old.TimeUtc).TotalMilliseconds;
                            if (ms > 0 && cpu >= old.Cpu)
                            {
                                s.Usage.CpuPercent = Math.Min(100, (cpu - old.Cpu).TotalMilliseconds / (ms * Environment.ProcessorCount) * 100.0);
                            }
                        }

                        Samples[pid] = s;
                    }
                }
                catch (Exception)
                {
                    Samples.Remove(pid); // exited or no access
                }
            }
        }

        public static ProcessUsage Get(int pid)
        {
            Sample s;
            return Samples.TryGetValue(pid, out s) ? s.Usage : new ProcessUsage();
        }

        public static ProcessUsage Get(IEnumerable<int> pids)
        {
            var list = new List<ProcessUsage>();
            var seen = new HashSet<int>();
            foreach (int pid in pids)
            {
                if (seen.Add(pid))
                {
                    list.Add(Get(pid));
                }
            }

            return ProcessUsage.Sum(list);
        }

        /// <summary>Forgets processes that are not in the list any more.</summary>
        public static void Forget(ICollection<int> keep)
        {
            var remove = new List<int>();
            foreach (int pid in Samples.Keys)
            {
                if (!keep.Contains(pid))
                {
                    remove.Add(pid);
                }
            }

            foreach (int pid in remove)
            {
                Samples.Remove(pid);
            }
        }
    }
}

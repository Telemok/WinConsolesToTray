// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WinConsolesToTray
{
    /// <summary>
    /// "Start with Windows".
    /// Normal user: HKCU\...\Run registry value.
    /// Administrator: a Task Scheduler task with highest privileges (no UAC prompt at logon).
    /// </summary>
    internal static class StartupManager
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string TaskName = "WinConsolesToTray";

        public static bool IsElevated
        {
            get
            {
                try
                {
                    using (WindowsIdentity id = WindowsIdentity.GetCurrent())
                    {
                        return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
                    }
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public static bool IsEnabled()
        {
            return IsRegistryEnabled() || IsTaskEnabled();
        }

        public static string Describe()
        {
            if (IsTaskEnabled())
            {
                return "Task Scheduler (as administrator)";
            }

            if (IsRegistryEnabled())
            {
                return "Registry Run key";
            }

            return "off";
        }

        public static void Enable()
        {
            if (IsElevated)
            {
                CreateTask();
                SetRegistry(false);
            }
            else
            {
                SetRegistry(true);
            }
        }

        public static void Disable()
        {
            SetRegistry(false);
            if (IsTaskEnabled())
            {
                int code = RunSchtasks("/Delete /F /TN \"" + TaskName + "\"");
                if (code != 0)
                {
                    throw new InvalidOperationException("The startup task was created as administrator. Run WinConsolesToTray as administrator to remove it.");
                }
            }
        }

        private static string ExePath
        {
            get { return Application.ExecutablePath; }
        }

        private static bool IsRegistryEnabled()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, false))
            {
                return key != null && key.GetValue(Program.AppName) != null;
            }
        }

        private static void SetRegistry(bool enable)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKey))
            {
                if (enable)
                {
                    key.SetValue(Program.AppName, "\"" + ExePath + "\" --autostart");
                }
                else if (key.GetValue(Program.AppName) != null)
                {
                    key.DeleteValue(Program.AppName, false);
                }
            }
        }

        private static bool IsTaskEnabled()
        {
            return RunSchtasks("/Query /TN \"" + TaskName + "\"") == 0;
        }

        private static void CreateTask()
        {
            string user;
            using (WindowsIdentity id = WindowsIdentity.GetCurrent())
            {
                user = id.Name;
            }

            // XML so that we can turn off the 72-hour time limit and "only on AC power".
            string xml =
                "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" +
                "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n" +
                "  <RegistrationInfo><Description>Starts WinConsolesToTray at logon</Description></RegistrationInfo>\r\n" +
                "  <Triggers><LogonTrigger><Enabled>true</Enabled><UserId>" + SecurityElement.Escape(user) + "</UserId><Delay>PT5S</Delay></LogonTrigger></Triggers>\r\n" +
                "  <Principals><Principal id=\"Author\"><UserId>" + SecurityElement.Escape(user) + "</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>\r\n" +
                "  <Settings>\r\n" +
                "    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>\r\n" +
                "    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>\r\n" +
                "    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>\r\n" +
                "    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>\r\n" +
                "    <Priority>4</Priority>\r\n" +
                "  </Settings>\r\n" +
                "  <Actions Context=\"Author\"><Exec>\r\n" +
                "    <Command>" + SecurityElement.Escape(ExePath) + "</Command>\r\n" +
                "    <Arguments>--autostart</Arguments>\r\n" +
                "    <WorkingDirectory>" + SecurityElement.Escape(Path.GetDirectoryName(ExePath)) + "</WorkingDirectory>\r\n" +
                "  </Exec></Actions>\r\n" +
                "</Task>\r\n";

            string file = Path.Combine(Path.GetTempPath(), "WinConsolesToTray.task.xml");
            File.WriteAllText(file, xml, Encoding.Unicode);
            try
            {
                int code = RunSchtasks("/Create /F /TN \"" + TaskName + "\" /XML \"" + file + "\"");
                if (code != 0)
                {
                    throw new InvalidOperationException("schtasks.exe failed with exit code " + code + ".");
                }
            }
            finally
            {
                try
                {
                    File.Delete(file);
                }
                catch (Exception)
                {
                    // ignore
                }
            }
        }

        private static int RunSchtasks(string arguments)
        {
            var psi = new ProcessStartInfo("schtasks.exe", arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using (Process p = Process.Start(psi))
            {
                p.StandardOutput.ReadToEnd();
                p.StandardError.ReadToEnd();
                p.WaitForExit(15000);
                return p.HasExited ? p.ExitCode : -1;
            }
        }

        /// <summary>Starts a new elevated copy of WinConsolesToTray. Returns false if the user cancelled UAC.</summary>
        public static bool RestartElevated()
        {
            try
            {
                var psi = new ProcessStartInfo(ExePath, "--wait-pid=" + Process.GetCurrentProcess().Id)
                {
                    UseShellExecute = true,
                    Verb = "runas"
                };
                Process.Start(psi);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    /// <summary>Second launch of the exe shows the manager window of the first one.</summary>
    internal static class SingleInstance
    {
        private const string EventName = @"Local\WinConsolesToTray.ShowManager";
        private static EventWaitHandle _event;
        private static RegisteredWaitHandle _wait;

        public static void Listen(Action onSignal)
        {
            try
            {
                _event = new EventWaitHandle(false, EventResetMode.AutoReset, EventName);
                _wait = ThreadPool.RegisterWaitForSingleObject(_event, (state, timedOut) => onSignal(), null, -1, false);
            }
            catch (Exception)
            {
                // not critical
            }
        }

        public static bool SignalFirstInstance()
        {
            try
            {
                using (EventWaitHandle ev = EventWaitHandle.OpenExisting(EventName))
                {
                    ev.Set();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static void Stop()
        {
            if (_wait != null)
            {
                _wait.Unregister(null);
                _wait = null;
            }

            if (_event != null)
            {
                _event.Dispose();
                _event = null;
            }
        }
    }
}

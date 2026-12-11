// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
#if !NETFRAMEWORK
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
#endif

namespace WinConsolesToTray
{
    /// <summary>
    /// Where settings, history and logs are kept:
    /// %AppData%\WinConsolesToTray, or the exe folder if a settings.json is next to the exe (portable mode).
    /// </summary>
    internal static class SettingsStore
    {
        static SettingsStore()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            Folder = File.Exists(Path.Combine(exeDir, "settings.json"))
                ? exeDir
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), Program.AppName);
            Directory.CreateDirectory(Folder);
        }

        public static string Folder { get; private set; }

        public static string SettingsPath
        {
            get { return Path.Combine(Folder, "settings.json"); }
        }

        public static string LogsFolder
        {
            get { return Path.Combine(Folder, "logs"); }
        }

        public static string HistoryFolder
        {
            get { return Path.Combine(Folder, "history"); }
        }

        public static AppSettings Load()
        {
            AppSettings settings = null;
            try
            {
                if (File.Exists(SettingsPath))
                {
                    settings = Deserialize(File.ReadAllText(SettingsPath, Encoding.UTF8));
                }
            }
            catch (Exception ex)
            {
                try
                {
                    File.Copy(SettingsPath, Path.Combine(Folder, "settings.broken.json"), true);
                }
                catch (Exception)
                {
                    // ignore
                }

                System.Windows.Forms.MessageBox.Show(
                    "settings.json could not be read and was copied to settings.broken.json.\n\n" + ex.Message,
                    Program.AppName, System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }

            if (settings == null)
            {
                settings = new AppSettings();
            }

            if (settings.Apps == null)
            {
                settings.Apps = new List<AppConfig>();
            }

            var ids = new HashSet<string>();
            foreach (AppConfig app in settings.Apps)
            {
                if (string.IsNullOrEmpty(app.Id) || !ids.Add(app.Id))
                {
                    app.Id = Guid.NewGuid().ToString("N");
                    ids.Add(app.Id);
                }
            }

            if (settings.StdinIdleMs < 200)
            {
                settings.StdinIdleMs = 700;
            }

            if (settings.MaxConsoleChars < 10000)
            {
                settings.MaxConsoleChars = 400000;
            }

            return settings;
        }

        public static void Save(AppSettings settings)
        {
            try
            {
                string tmp = SettingsPath + ".tmp";
                File.WriteAllText(tmp, Serialize(settings), new UTF8Encoding(false));
                File.Copy(tmp, SettingsPath, true);
                File.Delete(tmp);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Save settings failed: " + ex.Message);
            }
        }

#if !NETFRAMEWORK
        private static JsonSerializerOptions Options()
        {
            var o = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
                PropertyNameCaseInsensitive = true
            };
            o.Converters.Add(new JsonStringEnumConverter());
            return o;
        }

        private static string Serialize(AppSettings s)
        {
            return JsonSerializer.Serialize(s, Options());
        }

        private static AppSettings Deserialize(string json)
        {
            return JsonSerializer.Deserialize<AppSettings>(json, Options());
        }
#else
        // Only used by the compile check; the real app targets .NET 8+.
        private static string Serialize(AppSettings s)
        {
            throw new NotSupportedException();
        }

        private static AppSettings Deserialize(string json)
        {
            throw new NotSupportedException();
        }
#endif
    }

    /// <summary>Input history of one app (history\&lt;app id&gt;.txt), newest last.</summary>
    public sealed class InputHistory
    {
        private const int MaxItems = 255;
        private readonly string _path;
        private readonly List<string> _items = new List<string>();

        public InputHistory(string appId)
        {
            _path = Path.Combine(SettingsStore.HistoryFolder, appId + ".txt");
            try
            {
                if (File.Exists(_path))
                {
                    _items.AddRange(File.ReadAllLines(_path, Encoding.UTF8));
                }
            }
            catch (Exception)
            {
                // ignore broken history
            }
        }

        public IList<string> Items
        {
            get { return _items.AsReadOnly(); }
        }

        public void Add(string line)
        {
            if (string.IsNullOrWhiteSpace(line) || line.IndexOf('\n') >= 0)
            {
                return;
            }

            _items.Remove(line);
            _items.Add(line);
            while (_items.Count > MaxItems)
            {
                _items.RemoveAt(0);
            }

            try
            {
                Directory.CreateDirectory(SettingsStore.HistoryFolder);
                File.WriteAllLines(_path, _items.ToArray(), new UTF8Encoding(false));
            }
            catch (Exception)
            {
                // history is best-effort
            }
        }

        public void Clear()
        {
            _items.Clear();
            try
            {
                if (File.Exists(_path))
                {
                    File.WriteAllText(_path, "");
                }
            }
            catch (Exception)
            {
                // ignore
            }
        }
    }
}

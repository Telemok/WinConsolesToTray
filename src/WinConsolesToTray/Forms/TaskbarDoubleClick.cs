// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>
    /// Double-click on a window's taskbar button hides the window to the tray.
    /// Windows does not report clicks on taskbar buttons, only their results: one click shows the window,
    /// the next one minimizes it (or the other way round). So "shown" and "minimized" following each other
    /// within the double-click time, with the mouse at the same place on the taskbar, is a double-click.
    /// </summary>
    internal sealed class TaskbarDoubleClick : NativeWindow
    {
        private const int WM_SIZE = 0x0005;
        private const int WM_ACTIVATE = 0x0006;
        private const int SIZE_MINIMIZED = 1;

        private readonly Form _form;
        private readonly Detector _detector = new Detector();
        private bool _minimized;

        public TaskbarDoubleClick(Form form)
        {
            _form = form;
            if (form.IsHandleCreated)
            {
                AssignHandle(form.Handle);
            }

            form.HandleCreated += (s, e) => AssignHandle(_form.Handle);
            form.HandleDestroyed += (s, e) => ReleaseHandle();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_SIZE)
            {
                bool minimized = m.WParam.ToInt64() == SIZE_MINIMIZED;
                if (minimized != _minimized)
                {
                    _minimized = minimized;
                    Changed(!minimized);
                }
            }
            else if (m.Msg == WM_ACTIVATE)
            {
                long w = m.WParam.ToInt64();
                bool active = (w & 0xFFFF) != 0;
                bool stillMinimized = ((w >> 16) & 0xFFFF) != 0;
                if (active && !stillMinimized)
                {
                    Changed(true);
                }
            }
        }

        private void Changed(bool shown)
        {
            Point p = Cursor.Position;
            if (_detector.Add(shown, Environment.TickCount, p, IsOverTaskbar(p)))
            {
                // after Windows has finished showing/minimizing the window
                _form.BeginInvoke(new Action(HideToTray));
            }
        }

        private void HideToTray()
        {
            // a disabled window has a dialog open: leave it
            if (!_form.IsDisposed && _form.Visible && NativeMethods.IsWindowEnabled(_form.Handle))
            {
                _form.Hide();
            }
        }

        private static bool IsOverTaskbar(Point p)
        {
            IntPtr root = NativeMethods.GetAncestor(NativeMethods.WindowFromPoint(p), NativeMethods.GA_ROOT);
            var name = new StringBuilder(64);
            NativeMethods.GetClassName(root, name, name.Capacity);
            string s = name.ToString();
            return s == "Shell_TrayWnd" || s == "Shell_SecondaryTrayWnd";
        }

        /// <summary>The decision itself, without any window, so it can be tested.</summary>
        internal sealed class Detector
        {
            private bool _has;
            private bool _shown;
            private int _time;
            private Point _point;

            /// <summary>Returns true when this change completes a double-click on the taskbar button.</summary>
            public bool Add(bool shown, int time, Point point, bool overTaskbar)
            {
                if (!overTaskbar)
                {
                    _has = false;
                    return false;
                }

                // a little more than the double-click time: the window needs a moment to react to each click
                bool isDouble = _has
                    && _shown != shown
                    && unchecked(time - _time) <= SystemInformation.DoubleClickTime + 100
                    && Math.Abs(point.X - _point.X) <= 16
                    && Math.Abs(point.Y - _point.Y) <= 16;

                _has = !isDouble;
                _shown = shown;
                _time = time;
                _point = point;
                return isDouble;
            }
        }
    }
}

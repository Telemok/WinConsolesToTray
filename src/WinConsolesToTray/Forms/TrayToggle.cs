// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>
    /// Click on a tray icon: show the window, or hide it to the tray if it is already in front.
    /// Clicks that come less than 400 ms after the previous one are ignored, so a double-click
    /// (or a nervous second click) does not open and close the window at once.
    /// </summary>
    internal sealed class TrayToggle
    {
        public const int DebounceMs = 400;

        // A click on the tray makes the taskbar the active window, so the form is already
        // deactivated when the click arrives. A form deactivated this recently counts as "in front".
        private const int JustDeactivatedMs = 700;

        private int _lastClick;
        private bool _hasClicked;
        private int _deactivatedAt;
        private Form _hooked;

        /// <summary>True when this click comes too soon after the previous one and must be ignored.</summary>
        public bool IsBounce()
        {
            int now = Environment.TickCount;
            if (_hasClicked && unchecked(now - _lastClick) < DebounceMs)
            {
                return true;
            }

            _hasClicked = true;
            _lastClick = now;
            return false;
        }

        /// <summary>Starts watching the form, so <see cref="IsInFront"/> knows when it lost focus.</summary>
        public void Watch(Form form)
        {
            if (form == null || form == _hooked)
            {
                return;
            }

            _hooked = form;
            _deactivatedAt = Environment.TickCount - (JustDeactivatedMs * 2);
            form.Deactivate += (s, e) => _deactivatedAt = Environment.TickCount;
        }

        /// <summary>The form is visible, not minimized and was the active window (also just before the tray click).</summary>
        public bool IsInFront(Form form)
        {
            if (form == null || form.IsDisposed || !form.Visible || form.WindowState == FormWindowState.Minimized)
            {
                return false;
            }

            if (Form.ActiveForm == form)
            {
                return true;
            }

            return form == _hooked && unchecked(Environment.TickCount - _deactivatedAt) < JustDeactivatedMs;
        }
    }
}

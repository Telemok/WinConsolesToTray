// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>
    /// Makes a window's title-bar close (X) button "hold to activate":
    /// a short click runs <c>onClick</c>; holding it for <see cref="HoldProgress.DefaultDuration"/> ms
    /// runs <c>onHold</c> after the "done" animation. The clock animation is drawn over the X
    /// by a small see-through <see cref="HoldOverlayForm"/> (Windows draws the title bar itself).
    /// Moving off the X winds the animation back; releasing away from the X does nothing.
    /// Alt+F4 and the system menu are not affected.
    /// </summary>
    internal sealed class CloseButtonHold : NativeWindow, IDisposable
    {
        private const int WM_NCHITTEST = 0x0084;
        private const int WM_NCLBUTTONDOWN = 0x00A1;
        private const int WM_NCLBUTTONDBLCLK = 0x00A3;
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_CAPTURECHANGED = 0x0215;
        private const int HTCLOSE = 20;

        private readonly Form _form;
        private readonly Action _onClick;
        private readonly Action _onHold;
        private readonly Color _color;
        private readonly HoldProgress _hold = new HoldProgress();
        private HoldOverlayForm _overlay;
        private bool _pressed;
        private bool _completed;

        public CloseButtonHold(Form form, Color color, Action onClick, Action onHold)
        {
            _form = form;
            _color = color;
            _onClick = onClick;
            _onHold = onHold;
            _hold.Changed += (s, e) =>
            {
                if (_overlay != null && !_overlay.IsDisposed && _overlay.Visible)
                {
                    _overlay.Invalidate();
                }
            };
            _hold.Completed += (s, e) => _completed = true;
            _hold.Finished += Hold_Finished;

            if (form.IsHandleCreated)
            {
                AssignHandle(form.Handle);
            }

            form.HandleCreated += (s, e) => AssignHandle(_form.Handle);
            form.HandleDestroyed += (s, e) => ReleaseHandle();
        }

        protected override void WndProc(ref Message m)
        {
            if ((m.Msg == WM_NCLBUTTONDOWN || m.Msg == WM_NCLBUTTONDBLCLK) && m.WParam.ToInt64() == HTCLOSE)
            {
                Begin();
                return;
            }

            if (_pressed)
            {
                if (m.Msg == WM_MOUSEMOVE)
                {
                    if (IsOverCloseButton())
                    {
                        _hold.Press();
                    }
                    else
                    {
                        _hold.Pause();
                    }
                }
                else if (m.Msg == WM_LBUTTONUP)
                {
                    End(true);
                    return;
                }
                else if (m.Msg == WM_CAPTURECHANGED)
                {
                    End(false);
                }
            }

            base.WndProc(ref m);
        }

        private void Begin()
        {
            if (_overlay == null || _overlay.IsDisposed)
            {
                _overlay = new HoldOverlayForm { Hold = _hold, ProgressColor = _color };
            }

            _pressed = true;
            _completed = false;
            _form.Capture = true;
            _overlay.Bounds = CloseButtonScreenRect();
            if (!_overlay.Visible)
            {
                _overlay.Show(_form);
            }

            _hold.Press();
        }

        private void End(bool released)
        {
            if (!_pressed)
            {
                return;
            }

            _pressed = false;
            bool shortClick = released && !_completed && IsOverCloseButton();
            if (_form.Capture)
            {
                _form.Capture = false;
            }

            _hold.Release();
            if (shortClick)
            {
                _overlay.Hide();
                _onClick();
            }
        }

        private void Hold_Finished(object sender, EventArgs e)
        {
            if (_overlay != null && !_overlay.IsDisposed)
            {
                _overlay.Hide();
            }

            if (_completed)
            {
                _completed = false;
                _onHold();
            }
        }

        private bool IsOverCloseButton()
        {
            Point p = Cursor.Position;
            var lParam = new IntPtr(((p.Y & 0xFFFF) << 16) | (p.X & 0xFFFF));
            return NativeMethods.SendMessage(_form.Handle, WM_NCHITTEST, IntPtr.Zero, lParam).ToInt64() == HTCLOSE;
        }

        /// <summary>Screen rectangle of the title bar's X button.</summary>
        private Rectangle CloseButtonScreenRect()
        {
            NativeMethods.RECT window;
            NativeMethods.GetWindowRect(_form.Handle, out window);
            try
            {
                NativeMethods.RECT buttons;
                if (NativeMethods.DwmGetWindowAttribute(_form.Handle, NativeMethods.DWMWA_CAPTION_BUTTON_BOUNDS, out buttons, Marshal.SizeOf(typeof(NativeMethods.RECT))) == 0
                    && buttons.Right > buttons.Left && buttons.Bottom > buttons.Top)
                {
                    int count = _form.MinimizeBox || _form.MaximizeBox ? 3 : 1;
                    int w = (buttons.Right - buttons.Left) / count;
                    return new Rectangle(window.Left + buttons.Right - w, window.Top + buttons.Top, w, buttons.Bottom - buttons.Top);
                }
            }
            catch (DllNotFoundException)
            {
                // no DWM
            }

            Size size = SystemInformation.CaptionButtonSize;
            int border = Math.Max(0, ((window.Right - window.Left) - _form.ClientSize.Width) / 2);
            return new Rectangle(window.Right - border - size.Width, window.Top + border, size.Width, size.Height);
        }

        public void Dispose()
        {
            _hold.Dispose();
            if (_overlay != null && !_overlay.IsDisposed)
            {
                _overlay.Dispose();
            }

            ReleaseHandle();
        }
    }
}

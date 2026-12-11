// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>
    /// The "hold to activate" logic shared by <see cref="HoldToolStripButton"/> and the manager's close (X) button:
    /// while pressed, <see cref="Progress"/> grows from 0 to 1 in <see cref="Duration"/> ms.
    /// Released early: it runs back at the same speed (pressing again continues from there).
    /// Completed: <see cref="Completed"/> is raised and a filled circle quickly shrinks to nothing
    /// (<see cref="Burst"/> 1 -> 0), so success looks clearly different from a cancel.
    /// </summary>
    internal sealed class HoldProgress : IDisposable
    {
        public const int DefaultDuration = 1500;
        private const double BurstMs = 280;

        private readonly Timer _timer;
        private DateTime _lastTickUtc;
        private bool _waitForRelease;
        private int _duration = DefaultDuration;

        public HoldProgress()
        {
            _timer = new Timer { Interval = 15 };
            _timer.Tick += Timer_Tick;
        }

        /// <summary>Something to redraw.</summary>
        public event EventHandler Changed;

        /// <summary>The button was held for the whole duration.</summary>
        public event EventHandler Completed;

        /// <summary>All animation has ended (after a cancel or after the completion burst).</summary>
        public event EventHandler Finished;

        public int Duration
        {
            get { return _duration; }
            set { _duration = Math.Max(100, value); }
        }

        /// <summary>0..1: how far the clock sweep has gone.</summary>
        public double Progress { get; private set; }

        /// <summary>True while the button is held down.</summary>
        public bool Holding { get; private set; }

        /// <summary>True during the short "done" animation.</summary>
        public bool Bursting { get; private set; }

        /// <summary>1 -> 0 during the "done" animation: size of the shrinking filled circle.</summary>
        public double Burst { get; private set; }

        public bool IsAnimating
        {
            get { return _timer.Enabled; }
        }

        public void Press()
        {
            if (_waitForRelease || Bursting)
            {
                return;
            }

            Holding = true;
            StartTimer();
        }

        /// <summary>Mouse button released: if not completed, the sweep runs back.</summary>
        public void Release()
        {
            Holding = false;
            _waitForRelease = false;
            StartTimer();
        }

        /// <summary>Pointer left the button while pressed: the sweep runs back (but a later press is allowed only after release).</summary>
        public void Pause()
        {
            Holding = false;
            StartTimer();
        }

        private void StartTimer()
        {
            if (!_timer.Enabled && (Holding || Progress > 0 || Bursting))
            {
                _lastTickUtc = DateTime.UtcNow;
                _timer.Start();
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.UtcNow;
            double ms = (now - _lastTickUtc).TotalMilliseconds;
            _lastTickUtc = now;

            if (Bursting)
            {
                Burst -= ms / BurstMs;
                if (Burst <= 0)
                {
                    Burst = 0;
                    Bursting = false;
                    Progress = 0;
                    _timer.Stop();
                    Raise(Changed);
                    Raise(Finished);
                    return;
                }
            }
            else if (Holding)
            {
                Progress += ms / _duration;
                if (Progress >= 1)
                {
                    Progress = 1;
                    Holding = false;
                    _waitForRelease = true;
                    Bursting = true;
                    Burst = 1;
                    Raise(Changed);
                    Raise(Completed);
                    return;
                }
            }
            else
            {
                Progress -= ms / _duration;
                if (Progress <= 0)
                {
                    Progress = 0;
                    _timer.Stop();
                    Raise(Changed);
                    Raise(Finished);
                    return;
                }
            }

            Raise(Changed);
        }

        private void Raise(EventHandler handler)
        {
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Draws the current state: a clock sweep (darker toward the edge, with a "hand") while holding or cancelling,
        /// or a filled circle shrinking to the center after completion.
        /// </summary>
        /// <param name="antiAlias">false for windows with a transparency key (no colored fringes).</param>
        public static void Paint(Graphics g, Rectangle rect, double progress, bool bursting, double burst, Color color, bool antiAlias)
        {
            if (rect.Width <= 0 || rect.Height <= 0 || (!bursting && progress <= 0))
            {
                return;
            }

            GraphicsState state = g.Save();
            try
            {
                g.SetClip(rect);
                g.SmoothingMode = antiAlias ? SmoothingMode.AntiAlias : SmoothingMode.None;
                float cx = rect.Left + (rect.Width / 2f);
                float cy = rect.Top + (rect.Height / 2f);
                float radius = ((float)Math.Sqrt((rect.Width * rect.Width) + (rect.Height * rect.Height)) / 2f) + 1f;

                if (bursting)
                {
                    float r = (float)(radius * Math.Max(0, burst));
                    int alpha = Math.Min(200, color.A + 60); // strong, but the button text stays readable
                    using (var brush = new SolidBrush(Color.FromArgb(alpha, color)))
                    {
                        g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);
                    }

                    return;
                }

                float sweep = (float)(360.0 * Math.Min(1.0, progress));
                var circle = new RectangleF(cx - radius, cy - radius, radius * 2, radius * 2);
                if (antiAlias)
                {
                    using (var path = new GraphicsPath())
                    {
                        path.AddEllipse(circle);
                        using (var brush = new PathGradientBrush(path))
                        {
                            brush.CenterPoint = new PointF(cx, cy);
                            brush.CenterColor = Color.FromArgb(color.A / 3, color);
                            brush.SurroundColors = new[] { color };
                            g.FillPie(brush, circle.X, circle.Y, circle.Width, circle.Height, -90f, sweep);
                        }
                    }
                }
                else
                {
                    using (var brush = new SolidBrush(color))
                    {
                        g.FillPie(brush, circle.X, circle.Y, circle.Width, circle.Height, -90f, sweep);
                    }
                }

                double angle = (sweep - 90.0) * Math.PI / 180.0;
                Color handColor = antiAlias ? Color.FromArgb(Math.Min(255, color.A * 2), color) : ControlPaint.Dark(color);
                using (var pen = new Pen(handColor, 1.5f))
                {
                    g.DrawLine(pen, cx, cy, cx + (float)(Math.Cos(angle) * radius), cy + (float)(Math.Sin(angle) * radius));
                }
            }
            finally
            {
                g.Restore(state);
            }
        }

        public void Dispose()
        {
            _timer.Dispose();
        }
    }
}

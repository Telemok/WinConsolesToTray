using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace WinConsolesToTray
{
    /// <summary>
    /// A toolbar button that must be held down: a clock-like shadow sweeps around the button,
    /// and <see cref="HoldCompleted"/> is raised when it closes the circle (after <see cref="HoldDuration"/> ms).
    /// Releasing earlier makes the shadow run back at the same speed; pressing again continues from where it is.
    /// A normal click does nothing.
    /// </summary>
    [ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
    [DefaultEvent("HoldCompleted")]
    [DesignerCategory("Code")]
    public class HoldToolStripButton : ToolStripButton
    {
        private static readonly Color DefaultProgressColor = Color.FromArgb(120, 0, 120, 215);

        private readonly Timer _timer;
        private int _holdDuration = 2000;
        private Color _progressColor = DefaultProgressColor;
        private double _progress;
        private bool _holding;
        private bool _waitForRelease;
        private bool _fastReturn;
        private DateTime _lastTickUtc;

        public HoldToolStripButton()
        {
            _timer = new Timer { Interval = 15 };
            _timer.Tick += Timer_Tick;
        }

        /// <summary>Raised when the button was held down for the whole <see cref="HoldDuration"/>.</summary>
        [Category("Action")]
        [Description("Raised when the button was held down for HoldDuration milliseconds.")]
        public event EventHandler HoldCompleted;

        [Category("Behavior")]
        [DefaultValue(2000)]
        [Description("How long (ms) the button must be held down.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int HoldDuration
        {
            get { return _holdDuration; }
            set { _holdDuration = Math.Max(100, value); }
        }

        [Category("Appearance")]
        [Description("Color of the clock shadow (use alpha for transparency).")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ProgressColor
        {
            get
            {
                return _progressColor;
            }

            set
            {
                _progressColor = value;
                Invalidate();
            }
        }

        /// <summary>0..1, how far the clock has gone.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Progress
        {
            get { return _progress; }
        }

        private bool ShouldSerializeProgressColor()
        {
            return _progressColor != DefaultProgressColor;
        }

        private void ResetProgressColor()
        {
            ProgressColor = DefaultProgressColor;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled && !_waitForRelease)
            {
                _holding = true;
                _fastReturn = false;
                StartTimer();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _holding = false;
            _waitForRelease = false;
            StartTimer();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _holding = false;
            StartTimer();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled)
            {
                _holding = false;
                StartTimer();
            }
        }

        private void StartTimer()
        {
            if (!_timer.Enabled && (_holding || _progress > 0))
            {
                _lastTickUtc = DateTime.UtcNow;
                _timer.Start();
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.UtcNow;
            double step = (now - _lastTickUtc).TotalMilliseconds / _holdDuration;
            _lastTickUtc = now;

            if (_holding)
            {
                _progress += step;
                if (_progress >= 1)
                {
                    _progress = 1;
                    _holding = false;
                    _waitForRelease = true; // keep holding does not repeat the action
                    _fastReturn = true;
                    Invalidate();
                    OnHoldCompleted(EventArgs.Empty);
                }
            }
            else
            {
                _progress -= step * (_fastReturn ? 4 : 1);
                if (_progress <= 0)
                {
                    _progress = 0;
                    _fastReturn = false;
                    _timer.Stop();
                }
            }

            Invalidate();
        }

        protected virtual void OnHoldCompleted(EventArgs e)
        {
            EventHandler h = HoldCompleted;
            if (h != null)
            {
                h(this, e);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var rect = new Rectangle(Point.Empty, Size);
            rect.Inflate(-1, -1);
            PaintClock(e.Graphics, rect, _progress, _progressColor);
        }

        /// <summary>Draws the clock shadow: a pie from 12 o'clock, darker toward the edge, with a "hand".</summary>
        public static void PaintClock(Graphics g, Rectangle rect, double progress, Color color)
        {
            if (progress <= 0 || rect.Width <= 0 || rect.Height <= 0)
            {
                return;
            }

            GraphicsState state = g.Save();
            try
            {
                g.SetClip(rect);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float cx = rect.Left + (rect.Width / 2f);
                float cy = rect.Top + (rect.Height / 2f);
                float radius = ((float)Math.Sqrt((rect.Width * rect.Width) + (rect.Height * rect.Height)) / 2f) + 1f;
                float sweep = (float)(360.0 * Math.Min(1.0, progress));
                var circle = new RectangleF(cx - radius, cy - radius, radius * 2, radius * 2);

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

                if (sweep < 360f)
                {
                    double angle = (sweep - 90.0) * Math.PI / 180.0;
                    using (var pen = new Pen(Color.FromArgb(Math.Min(255, color.A * 2), color), 1.5f))
                    {
                        g.DrawLine(pen, cx, cy, cx + (float)(Math.Cos(angle) * radius), cy + (float)(Math.Sin(angle) * radius));
                    }
                }
                else
                {
                    using (var pen = new Pen(Color.FromArgb(220, color), 2f))
                    {
                        g.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
                    }
                }
            }
            finally
            {
                g.Restore(state);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}

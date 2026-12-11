// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace WinConsolesToTray
{
    /// <summary>
    /// A toolbar button that must be held down: a clock-like shadow sweeps around the button,
    /// and <see cref="HoldCompleted"/> is raised when it closes the circle (after <see cref="HoldDuration"/> ms).
    /// Released early: the shadow runs back at the same speed; pressing again continues from where it is.
    /// Completed: a filled circle quickly shrinks to the center. A normal click does nothing.
    /// </summary>
    [ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
    [DefaultEvent("HoldCompleted")]
    [DesignerCategory("Code")]
    public class HoldToolStripButton : ToolStripButton
    {
        private static readonly Color DefaultProgressColor = Color.FromArgb(120, 0, 120, 215);

        private readonly HoldProgress _hold = new HoldProgress();
        private Color _progressColor = DefaultProgressColor;

        public HoldToolStripButton()
        {
            _hold.Changed += (s, e) => Invalidate();
            _hold.Completed += (s, e) => OnHoldCompleted(EventArgs.Empty);
        }

        /// <summary>Raised when the button was held down for the whole <see cref="HoldDuration"/>.</summary>
        [Category("Action")]
        [Description("Raised when the button was held down for HoldDuration milliseconds.")]
        public event EventHandler HoldCompleted;

        [Category("Behavior")]
        [DefaultValue(HoldProgress.DefaultDuration)]
        [Description("How long (ms) the button must be held down.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int HoldDuration
        {
            get { return _hold.Duration; }
            set { _hold.Duration = value; }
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
            get { return _hold.Progress; }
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
            if (e.Button == MouseButtons.Left && Enabled)
            {
                _hold.Press();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _hold.Release();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hold.Pause();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled)
            {
                _hold.Pause();
            }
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
            HoldProgress.Paint(e.Graphics, rect, _hold.Progress, _hold.Bursting, _hold.Burst, _progressColor, true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _hold.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}

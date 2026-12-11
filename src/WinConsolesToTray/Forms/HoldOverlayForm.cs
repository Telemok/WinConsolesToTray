// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>
    /// A small see-through window laid over the title bar's close (X) button to draw the hold animation there
    /// (Windows draws the title bar itself, so we cannot paint on it directly).
    /// It never takes focus and lets the mouse through.
    /// </summary>
    public partial class HoldOverlayForm : Form
    {
        public HoldOverlayForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal HoldProgress Hold { get; set; }

        /// <summary>Opaque color; the window's Opacity makes it see-through.</summary>
        [Category("Appearance")]
        [DefaultValue(typeof(Color), "Red")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ProgressColor { get; set; } = Color.Red;

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_EX_TRANSPARENT = 0x00000020;
                const int WS_EX_TOOLWINDOW = 0x00000080;
                const int WS_EX_NOACTIVATE = 0x08000000;
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
            if (Hold != null)
            {
                HoldProgress.Paint(e.Graphics, ClientRectangle, Hold.Progress, Hold.Bursting, Hold.Burst, Color.FromArgb(255, ProgressColor), false);
            }
        }
    }
}

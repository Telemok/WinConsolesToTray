// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>A link tab: a URL found in the output, with or without a loaded web page.</summary>
    [DesignerCategory("Code")]
    public class LinkTabPage : TabPage
    {
        public LinkTabPage(string url, bool isCopy)
        {
            Url = url;
            IsCopy = isCopy;
            UseVisualStyleBackColor = true;
        }

        /// <summary>The link this tab was made for (it never changes; the page may navigate elsewhere).</summary>
        public string Url { get; private set; }

        /// <summary>A second tab with the same link ("Open in a new tab"); closing it removes it.</summary>
        public bool IsCopy { get; private set; }

        internal WebTabPanel Web { get; set; }

        internal LinkTabPanel Placeholder { get; set; }

        public bool IsLoaded
        {
            get { return Web != null; }
        }
    }

    public sealed class TabCloseEventArgs : EventArgs
    {
        public TabCloseEventArgs(TabPage page)
        {
            Page = page;
        }

        public TabPage Page { get; private set; }
    }

    /// <summary>
    /// Tabs with an "×" close button on every opened <see cref="LinkTabPage"/> (it closes the page, not the tab).
    /// Link tabs that are not opened (drawn in grey) have no ×. Middle click works like ×.
    /// The console tab (<see cref="StopTab"/>) has an × only while <see cref="ShowStop"/> is on; it needs a real click on the ×.
    /// </summary>
    [DesignerCategory("Code")]
    public class ClosableTabControl : TabControl
    {
        private const int CloseSize = 14;
        private int _hoverClose = -1;

        public ClosableTabControl()
        {
            DrawMode = TabDrawMode.OwnerDrawFixed;
            // room for the × (Windows makes each tab text width + 2 x Padding.X wide)
            Padding = new Point(20, 4);
        }

        /// <summary>The × of a link tab was clicked (or the tab was middle-clicked).</summary>
        [Category("Action")]
        public event EventHandler<TabCloseEventArgs> CloseRequested;

        /// <summary>A tab header was right-clicked.</summary>
        [Category("Action")]
        public event EventHandler<TabCloseEventArgs> TabRightClicked;

        /// <summary>The console tab: its × stops the console.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TabPage StopTab { get; set; }

        private bool _showStop;

        /// <summary>Shows the × on <see cref="StopTab"/>.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowStop
        {
            get { return _showStop; }
            set
            {
                if (_showStop != value)
                {
                    _showStop = value;
                    _hoverClose = -1;
                    Invalidate();
                }
            }
        }

        public bool IsClosable(TabPage page)
        {
            if (page != null && page == StopTab)
            {
                return _showStop;
            }

            var link = page as LinkTabPage;
            return link != null && (link.IsLoaded || link.IsCopy);
        }

        private Rectangle CloseRect(int index)
        {
            Rectangle r = GetTabRect(index);
            return new Rectangle(r.Right - CloseSize - 5, r.Top + ((r.Height - CloseSize) / 2), CloseSize, CloseSize);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= TabPages.Count)
            {
                return;
            }

            TabPage page = TabPages[e.Index];
            Rectangle r = GetTabRect(e.Index);
            bool selected = e.Index == SelectedIndex;
            Graphics g = e.Graphics;
            using (var back = new SolidBrush(selected ? SystemColors.Window : SystemColors.Control))
            {
                g.FillRectangle(back, r);
            }

            var link = page as LinkTabPage;
            Color textColor = link != null && !link.IsLoaded ? SystemColors.GrayText : SystemColors.ControlText;
            Rectangle textRect = new Rectangle(r.Left + 6, r.Top, r.Width - 12 - (IsClosable(page) ? CloseSize + 4 : 0), r.Height);
            TextRenderer.DrawText(g, page.Text, Font, textRect, textColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            if (IsClosable(page))
            {
                Rectangle c = CloseRect(e.Index);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (e.Index == _hoverClose)
                {
                    using (var hover = new SolidBrush(Color.FromArgb(220, 60, 60)))
                    {
                        g.FillEllipse(hover, c);
                    }
                }

                using (var pen = new Pen(e.Index == _hoverClose ? Color.White : SystemColors.ControlDarkDark, 1.6f))
                {
                    int m = 4;
                    g.DrawLine(pen, c.Left + m, c.Top + m, c.Right - m, c.Bottom - m);
                    g.DrawLine(pen, c.Right - m, c.Top + m, c.Left + m, c.Bottom - m);
                }
            }
        }

        private int TabAt(Point p)
        {
            for (int i = 0; i < TabPages.Count; i++)
            {
                if (GetTabRect(i).Contains(p))
                {
                    return i;
                }
            }

            return -1;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            int i = TabAt(e.Location);
            if (i >= 0)
            {
                TabPage page = TabPages[i];
                if (IsClosable(page) && ((e.Button == MouseButtons.Left && CloseRect(i).Contains(e.Location)) || (e.Button == MouseButtons.Middle && page != StopTab)))
                {
                    EventHandler<TabCloseEventArgs> h = CloseRequested;
                    if (h != null)
                    {
                        h(this, new TabCloseEventArgs(page));
                    }

                    return;
                }

                if (e.Button == MouseButtons.Right)
                {
                    EventHandler<TabCloseEventArgs> h = TabRightClicked;
                    if (h != null)
                    {
                        h(this, new TabCloseEventArgs(page));
                    }

                    return;
                }
            }

            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int i = TabAt(e.Location);
            int hover = i >= 0 && IsClosable(TabPages[i]) && CloseRect(i).Contains(e.Location) ? i : -1;
            if (hover != _hoverClose)
            {
                _hoverClose = hover;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverClose != -1)
            {
                _hoverClose = -1;
                Invalidate();
            }
        }
    }
}

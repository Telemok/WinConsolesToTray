// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WinConsolesToTray
{
    /// <summary>Where "Arrange windows" puts the windows.</summary>
    public enum ArrangeArea
    {
        MainWindow,
        ThisDisplay,
        AllDisplays
    }

    /// <summary>Divides an area between windows so that all of them are visible at the same time.</summary>
    internal static class WindowTiler
    {
        /// <summary>A window is most useful at about this width : height.</summary>
        private const double BestAspect = 1.5;

        /// <summary>
        /// Rows of windows that fill the whole area. The number of rows is chosen so that the windows are neither
        /// too wide nor too narrow. If the area is too small for <paramref name="min"/>, the windows overlap evenly.
        /// </summary>
        public static List<Rectangle> Grid(Rectangle area, int count, Size min)
        {
            var best = new List<Rectangle>();
            double bestScore = double.MaxValue;
            for (int rows = 1; rows <= count; rows++)
            {
                List<Rectangle> cells = Rows(area, count, rows);
                double score = cells.Sum(c => Math.Abs(Math.Log(Math.Max(1, c.Width) / (double)Math.Max(1, c.Height) / BestAspect)));
                if (score < bestScore - 0.0001)
                {
                    bestScore = score;
                    best = cells;
                }
            }

            return best.Select(c => KeepInside(c, area, min)).ToList();
        }

        private static List<Rectangle> Rows(Rectangle area, int count, int rows)
        {
            var cells = new List<Rectangle>();
            for (int r = 0; r < rows; r++)
            {
                // rows with fewer (bigger) windows come first: the first window is the main one
                int inRow = (count / rows) + (r >= rows - (count % rows) ? 1 : 0);
                int top = area.Top + (area.Height * r / rows);
                int bottom = area.Top + (area.Height * (r + 1) / rows);
                for (int i = 0; i < inRow; i++)
                {
                    int left = area.Left + (area.Width * i / inRow);
                    int right = area.Left + (area.Width * (i + 1) / inRow);
                    cells.Add(Rectangle.FromLTRB(left, top, right, bottom));
                }
            }

            return cells;
        }

        private static Rectangle KeepInside(Rectangle cell, Rectangle area, Size min)
        {
            int w = Math.Max(cell.Width, Math.Min(min.Width, area.Width));
            int h = Math.Max(cell.Height, Math.Min(min.Height, area.Height));
            return new Rectangle(Math.Min(cell.Left, area.Right - w), Math.Min(cell.Top, area.Bottom - h), w, h);
        }

        /// <summary>
        /// How many windows go to each display: one to every display first (in the given order),
        /// then more to the bigger ones.
        /// </summary>
        public static int[] Distribute(IList<Rectangle> displays, int count)
        {
            var result = new int[displays.Count];
            for (int n = 0; n < count; n++)
            {
                int best = 0;
                double bestShare = -1;
                for (int d = 0; d < displays.Count; d++)
                {
                    double share = result[d] == 0
                        ? double.MaxValue
                        : (double)displays[d].Width * displays[d].Height / (result[d] + 1);
                    if (share > bestShare)
                    {
                        best = d;
                        bestShare = share;
                    }
                }

                result[best]++;
            }

            return result;
        }

        /// <summary>The window's visible rectangle, without the invisible borders of Windows 10/11.</summary>
        public static Rectangle VisibleBounds(Form form)
        {
            NativeMethods.RECT r;
            const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
            if (NativeMethods.DwmGetWindowAttribute(form.Handle, DWMWA_EXTENDED_FRAME_BOUNDS, out r, Marshal.SizeOf(typeof(NativeMethods.RECT))) == 0
                && r.Right > r.Left && r.Bottom > r.Top)
            {
                return Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
            }

            return form.Bounds;
        }

        /// <summary>Moves a shown window so that its visible edges are exactly at <paramref name="target"/>.</summary>
        public static void Place(Form form, Rectangle target, Size min)
        {
            if (form.WindowState != FormWindowState.Normal)
            {
                form.WindowState = FormWindowState.Normal;
            }

            form.MinimumSize = min;

            // First move: on a display with another scale Windows resizes the window, so set the size again after it.
            form.Bounds = target;
            Rectangle outer = form.Bounds;
            Rectangle visible = VisibleBounds(form);
            form.Bounds = Rectangle.FromLTRB(
                target.Left - (visible.Left - outer.Left),
                target.Top - (visible.Top - outer.Top),
                target.Right + (outer.Right - visible.Right),
                target.Bottom + (outer.Bottom - visible.Bottom));
        }
    }
}

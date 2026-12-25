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
        /// Fills the area so that each window's share of it is proportional to its weight: weights 1, 1, 2 give 25%, 25%, 50%.
        /// The heaviest windows come first (left / top). The result is in the order of <paramref name="weights"/>.
        /// </summary>
        public static List<Rectangle> Weighted(Rectangle area, IList<int> weights, Size min)
        {
            var result = new Rectangle[weights.Count];
            List<int> order = Enumerable.Range(0, weights.Count).OrderByDescending(i => weights[i]).ToList();

            // "Squarified treemap": windows are added to a strip along the shorter side while their shape gets better.
            // Widths are divided by BestAspect, so a "square" here is a window of the best shape.
            double left = area.Left / BestAspect;
            double right = area.Right / BestAspect;
            double top = area.Top;
            double bottom = area.Bottom;
            double perWeight = (right - left) * (bottom - top) / weights.Sum();
            int next = 0;
            while (next < order.Count)
            {
                bool column = right - left >= bottom - top;
                double side = column ? bottom - top : right - left;
                int count = 1;
                while (next + count < order.Count
                    && WorstShape(order, weights, next, count + 1, side, perWeight) <= WorstShape(order, weights, next, count, side, perWeight))
                {
                    count++;
                }

                double sum = order.Skip(next).Take(count).Sum(i => weights[i]);
                double thickness = next + count == order.Count
                    ? (column ? right - left : bottom - top)
                    : sum * perWeight / side;
                double done = 0;
                for (int k = 0; k < count; k++)
                {
                    int i = order[next + k];
                    double from = done / sum * side;
                    done += weights[i];
                    double to = done / sum * side;
                    Rectangle cell = column
                        ? Round(left, top + from, left + thickness, top + to)
                        : Round(left + from, top, left + to, top + thickness);
                    result[i] = KeepInside(cell, area, min);
                }

                if (column)
                {
                    left += thickness;
                }
                else
                {
                    top += thickness;
                }

                next += count;
            }

            return result.ToList();
        }

        private static double WorstShape(List<int> order, IList<int> weights, int first, int count, double side, double perWeight)
        {
            double sum = order.Skip(first).Take(count).Sum(i => weights[i]);
            double thickness = sum * perWeight / side;
            return order.Skip(first).Take(count).Max(i =>
            {
                double length = weights[i] / sum * side;
                return Math.Max(length / thickness, thickness / length);
            });
        }

        private static Rectangle Round(double left, double top, double right, double bottom)
        {
            return Rectangle.FromLTRB(
                (int)Math.Round(left * BestAspect),
                (int)Math.Round(top),
                (int)Math.Round(right * BestAspect),
                (int)Math.Round(bottom));
        }

        /// <summary>
        /// Chooses a display for every window: the heaviest windows first, each to the biggest empty display,
        /// then to the display with the most space per weight. Window 0 (the main window) stays on display 0
        /// (where it is now) when another display of the same size would be equally good.
        /// </summary>
        public static int[] Distribute(IList<Rectangle> displays, IList<int> weights)
        {
            Func<int, double> size = d => (double)displays[d].Width * displays[d].Height;
            var result = new int[weights.Count];
            var load = new double[displays.Count];
            foreach (int i in Enumerable.Range(0, weights.Count).OrderByDescending(i => weights[i]))
            {
                List<int> empty = Enumerable.Range(0, displays.Count).Where(d => load[d] == 0).ToList();
                int best = empty.Count > 0
                    ? empty.OrderByDescending(size).First()
                    : Enumerable.Range(0, displays.Count).OrderByDescending(d => size(d) / (load[d] + weights[i])).First();
                result[i] = best;
                load[best] += weights[i];
            }

            int main = result[0];
            if (main != 0 && displays[main].Size == displays[0].Size)
            {
                for (int i = 0; i < result.Length; i++)
                {
                    result[i] = result[i] == main ? 0 : result[i] == 0 ? main : result[i];
                }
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

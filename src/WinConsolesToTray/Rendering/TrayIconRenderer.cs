// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace WinConsolesToTray
{
    /// <summary>
    /// Draws a tray icon:
    ///   background = CPU load (dark = idle, green -> amber -> red = busy),
    ///   text       = the app label (1-2 lines, pixel font),
    ///   bottom bar = state (green running, yellow paused, cyan waiting for input, grey done, red failed),
    ///   cyan frame = waiting for input (blinks for the first seconds).
    /// </summary>
    public static class TrayIconRenderer
    {
        public static Color StateColor(RunnerState state)
        {
            switch (state)
            {
                case RunnerState.Starting: return Color.FromArgb(0, 140, 255);
                case RunnerState.Running: return Color.FromArgb(40, 220, 90);
                case RunnerState.Paused: return Color.FromArgb(255, 200, 0);
                case RunnerState.WaitingInput: return Color.FromArgb(0, 230, 255);
                case RunnerState.Exited: return Color.FromArgb(160, 160, 160);
                case RunnerState.Failed: return Color.FromArgb(255, 50, 50);
                case RunnerState.RestartPending: return Color.FromArgb(255, 120, 0);
                default: return Color.FromArgb(110, 110, 110);
            }
        }

        public static Color CpuColor(double cpu)
        {
            if (cpu < 0.3)
            {
                return Color.FromArgb(28, 36, 48);
            }

            // square root so that one busy thread on a 16-core PC is still visible
            double t = Math.Sqrt(Math.Min(100, cpu) / 100.0);
            Color[] stops =
            {
                Color.FromArgb(28, 36, 48),
                Color.FromArgb(20, 110, 45),
                Color.FromArgb(170, 130, 0),
                Color.FromArgb(215, 85, 0),
                Color.FromArgb(220, 20, 20)
            };
            double pos = t * (stops.Length - 1);
            int i = Math.Min(stops.Length - 2, (int)pos);
            double f = pos - i;
            return Lerp(stops[i], stops[i + 1], f);
        }

        private static Color Lerp(Color a, Color b, double f)
        {
            return Color.FromArgb(
                (int)(a.R + ((b.R - a.R) * f)),
                (int)(a.G + ((b.G - a.G) * f)),
                (int)(a.B + ((b.B - a.B) * f)));
        }

        public static Bitmap Render(int size, string label, RunnerState state, double cpu, bool frameOn)
        {
            size = Math.Max(16, size);
            var bmp = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            bool alive = state == RunnerState.Running || state == RunnerState.Paused || state == RunnerState.WaitingInput || state == RunnerState.Starting;

            Color back;
            Color text = Color.White;
            if (alive)
            {
                back = CpuColor(cpu);
                if (state == RunnerState.Paused)
                {
                    text = Color.FromArgb(255, 225, 110);
                }
            }
            else if (state == RunnerState.Failed || state == RunnerState.RestartPending)
            {
                back = Color.FromArgb(90, 18, 18);
                text = Color.FromArgb(255, 200, 200);
            }
            else
            {
                back = Color.FromArgb(48, 48, 48);
                text = Color.FromArgb(175, 175, 175);
            }

            int stripe = Math.Max(2, size / 8);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (var b = new SolidBrush(back))
                {
                    g.FillRectangle(b, 0, 0, size, size);
                }

                using (var b = new SolidBrush(StateColor(state)))
                {
                    g.FillRectangle(b, 0, size - stripe, size, stripe);
                }

                if (state == RunnerState.WaitingInput && frameOn)
                {
                    using (var p = new Pen(StateColor(state), 1))
                    {
                        g.DrawRectangle(p, 0, 0, size - 1, size - 1);
                    }
                }

                DrawLabel(g, bmp, label ?? "", new Rectangle(0, 0, size, size - stripe), text);
            }

            return bmp;
        }

        private static void DrawLabel(Graphics g, Bitmap bmp, string label, Rectangle area, Color color)
        {
            string[] lines = label.Replace("\r", "").Split('\n');
            if (lines.Length > 3)
            {
                Array.Resize(ref lines, 3);
            }

            if (DrawPixelText(bmp, lines, area, color))
            {
                return;
            }

            DrawGdiText(g, lines, area, color);
        }

        /// <summary>
        /// Uses the first pixel font that fits with a 1 px gap between letters:
        /// the 4x6 font (up to 3 characters per line on a 16 px icon), else the 3x5 font (4 characters).
        /// Letters without a gap are only a last resort. Bigger icons (24/32 px) scale the font up.
        /// Returns false if no pixel font can draw the text.
        /// </summary>
        private static bool DrawPixelText(Bitmap bmp, string[] lines, Rectangle area, Color color)
        {
            string joined = string.Join("", lines);
            for (int spacing = 1; spacing >= 0; spacing--)
            {
                foreach (PixelFont font in PixelFont.All)
                {
                    if (!font.CanRender(joined))
                    {
                        continue;
                    }

                    int scale = FitScale(font, lines, area, spacing);
                    if (scale > 0)
                    {
                        DrawWith(font, scale, spacing, bmp, lines, area, color);
                        return true;
                    }
                }
            }

            return false;
        }

        private static int FitScale(PixelFont font, string[] lines, Rectangle area, int spacing)
        {
            int n = lines.Length;
            int maxW = 0;
            foreach (string l in lines)
            {
                maxW = Math.Max(maxW, font.MeasureWidth(l, spacing));
            }

            for (int s = 4; s >= 1; s--)
            {
                int h = (n * font.Height * s) + ((n - 1) * s);
                if (maxW * s <= area.Width && h <= area.Height)
                {
                    return s;
                }
            }

            return 0;
        }

        private static void DrawWith(PixelFont font, int scale, int spacing, Bitmap bmp, string[] lines, Rectangle area, Color color)
        {
            int n = lines.Length;
            int totalH = (n * font.Height * scale) + ((n - 1) * scale);
            int y = area.Top + Math.Max(0, (area.Height - totalH + 1) / 2);
            foreach (string line in lines)
            {
                int w = font.MeasureWidth(line, spacing) * scale;
                int x = area.Left + Math.Max(0, (area.Width - w + 1) / 2);
                foreach (char c in line)
                {
                    string[] glyph;
                    if (!font.TryGetGlyph(c, out glyph))
                    {
                        continue;
                    }

                    for (int gy = 0; gy < font.Height; gy++)
                    {
                        for (int gx = 0; gx < glyph[gy].Length; gx++)
                        {
                            if (glyph[gy][gx] != '#')
                            {
                                continue;
                            }

                            for (int sy = 0; sy < scale; sy++)
                            {
                                for (int sx = 0; sx < scale; sx++)
                                {
                                    int px = x + (gx * scale) + sx;
                                    int py = y + (gy * scale) + sy;
                                    if (px >= 0 && py >= 0 && px < bmp.Width && py < bmp.Height)
                                    {
                                        bmp.SetPixel(px, py, color);
                                    }
                                }
                            }
                        }
                    }

                    x += (glyph[0].Length + spacing) * scale;
                }

                y += (font.Height + 1) * scale;
            }
        }

        /// <summary>Fallback for characters the pixel font does not have (e.g. Cyrillic): system font, squeezed to fit.</summary>
        private static void DrawGdiText(Graphics g, string[] lines, Rectangle area, Color color)
        {
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.SmoothingMode = SmoothingMode.HighQuality;
            float lineH = (float)area.Height / lines.Length;
            using (var brush = new SolidBrush(color))
            using (var format = new StringFormat(StringFormat.GenericTypographic))
            {
                format.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces;
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (line.Length == 0)
                    {
                        continue;
                    }

                    float em = Math.Max(5f, lineH * 1.05f);
                    using (var font = new Font("Segoe UI", em, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        SizeF sz = g.MeasureString(line, font, 1000, format);
                        float sx = sz.Width > area.Width ? area.Width / sz.Width : 1f;
                        float sy = sz.Height > lineH ? lineH / sz.Height : 1f;
                        GraphicsState st = g.Save();
                        float drawW = sz.Width * sx;
                        float tx = area.Left + ((area.Width - drawW) / 2f);
                        float ty = area.Top + (i * lineH) + ((lineH - (sz.Height * sy)) / 2f);
                        g.TranslateTransform(tx, ty);
                        g.ScaleTransform(sx, sy);
                        g.DrawString(line, font, brush, 0, 0, format);
                        g.Restore(st);
                    }
                }
            }
        }

        /// <summary>Big preview with crisp pixels (for the settings dialog).</summary>
        /// <summary>Big preview with crisp pixels (for the settings dialog): every icon pixel becomes a zoom x zoom block.</summary>
        public static Bitmap RenderPreview(int iconSize, int zoom, string label, RunnerState state, double cpu)
        {
            zoom = Math.Max(1, zoom);
            using (Bitmap small = Render(iconSize, label, state, cpu, true))
            {
                var big = new Bitmap(small.Width * zoom, small.Height * zoom, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(big))
                {
                    g.Clear(Color.Transparent);
                    for (int y = 0; y < small.Height; y++)
                    {
                        for (int x = 0; x < small.Width; x++)
                        {
                            Color c = small.GetPixel(x, y);
                            if (c.A == 0)
                            {
                                continue;
                            }

                            using (var b = new SolidBrush(c))
                            {
                                g.FillRectangle(b, x * zoom, y * zoom, zoom, zoom);
                            }
                        }
                    }
                }

                return big;
            }
        }

        /// <summary>
        /// The size Windows uses for tray icons right now: the small-icon size at the taskbar's current DPI.
        /// Read again every time, because the scaling can change while WinConsolesToTray runs
        /// (sleep/wake, another monitor, Remote Desktop); an icon of the old size is stretched and looks blurry.
        /// </summary>
        public static int CurrentTrayIconSize()
        {
            try
            {
                IntPtr taskbar = NativeMethods.FindWindow("Shell_TrayWnd", null);
                uint dpi = taskbar != IntPtr.Zero ? NativeMethods.GetDpiForWindow(taskbar) : 0;
                if (dpi > 0)
                {
                    int size = NativeMethods.GetSystemMetricsForDpi(NativeMethods.SM_CXSMICON, dpi);
                    if (size > 0)
                    {
                        return Math.Max(16, size);
                    }
                }
            }
            catch (EntryPointNotFoundException)
            {
                // Windows older than 10 (1607)
            }
            catch (DllNotFoundException)
            {
                // not Windows
            }

            return Math.Max(16, System.Windows.Forms.SystemInformation.SmallIconSize.Width);
        }
    }
}

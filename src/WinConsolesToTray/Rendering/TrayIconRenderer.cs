// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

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

            // Everything is drawn into a plain pixel array and copied into the bitmap once.
            // No GDI+ drawing and no system fonts: the text is always the sharp pixel font.
            int stripe = Math.Max(2, size / 8);
            int[] px = new int[size * size];
            int backArgb = back.ToArgb();
            for (int i = 0; i < px.Length; i++)
            {
                px[i] = backArgb;
            }

            int stateArgb = StateColor(state).ToArgb();
            for (int y = size - stripe; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    px[(y * size) + x] = stateArgb;
                }
            }

            if (state == RunnerState.WaitingInput && frameOn)
            {
                for (int i = 0; i < size; i++)
                {
                    px[i] = stateArgb;
                    px[((size - 1) * size) + i] = stateArgb;
                    px[(i * size)] = stateArgb;
                    px[(i * size) + size - 1] = stateArgb;
                }
            }

            string[] lines = (label ?? "").Replace("\r", "").Split('\n');
            if (lines.Length > 3)
            {
                Array.Resize(ref lines, 3);
            }

            DrawPixelText(px, size, lines, new Rectangle(0, 0, size, size - stripe), text.ToArgb());
            return ToBitmap(px, size, size);
        }

        private static Bitmap ToBitmap(int[] px, int width, int height)
        {
            var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                for (int y = 0; y < height; y++)
                {
                    Marshal.Copy(px, y * width, data.Scan0 + (y * data.Stride), width);
                }
            }
            finally
            {
                bmp.UnlockBits(data);
            }

            return bmp;
        }

        /// <summary>
        /// Uses the first pixel font that fits with a 1 px gap between letters:
        /// the 4x6 font (up to 3 characters per line on a 16 px icon), else the 3x5 font (4 characters).
        /// Letters without a gap are only a last resort; text that is still too long is cut at the edges.
        /// Bigger icons (24/32 px) scale the font up. Characters the fonts do not have are drawn as '?'.
        /// </summary>
        private static void DrawPixelText(int[] px, int size, string[] lines, Rectangle area, int color)
        {
            for (int spacing = 1; spacing >= 0; spacing--)
            {
                foreach (PixelFont font in PixelFont.All)
                {
                    int scale = FitScale(font, lines, area, spacing);
                    if (scale > 0)
                    {
                        DrawWith(font, scale, spacing, px, size, lines, area, color);
                        return;
                    }
                }
            }

            DrawWith(PixelFont.Small, 1, 0, px, size, lines, area, color);
        }

        private static string[] Glyph(PixelFont font, char c)
        {
            string[] glyph;
            if (font.TryGetGlyph(c, out glyph) || font.TryGetGlyph('?', out glyph))
            {
                return glyph;
            }

            return null;
        }

        private static int MeasureWidth(PixelFont font, string line, int spacing)
        {
            int w = 0;
            for (int i = 0; i < line.Length; i++)
            {
                string[] g = Glyph(font, line[i]);
                if (g == null)
                {
                    continue;
                }

                w += g[0].Length;
                if (i < line.Length - 1)
                {
                    w += spacing;
                }
            }

            return w;
        }

        private static int FitScale(PixelFont font, string[] lines, Rectangle area, int spacing)
        {
            int n = lines.Length;
            int maxW = 0;
            foreach (string l in lines)
            {
                maxW = Math.Max(maxW, MeasureWidth(font, l, spacing));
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

        private static void DrawWith(PixelFont font, int scale, int spacing, int[] px, int size, string[] lines, Rectangle area, int color)
        {
            int n = lines.Length;
            int totalH = (n * font.Height * scale) + ((n - 1) * scale);
            int y = area.Top + ((area.Height - totalH + 1) / 2);
            foreach (string line in lines)
            {
                int w = MeasureWidth(font, line, spacing) * scale;
                int x = area.Left + ((area.Width - w + 1) / 2);
                foreach (char c in line)
                {
                    string[] glyph = Glyph(font, c);
                    if (glyph == null)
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
                                    int pxX = x + (gx * scale) + sx;
                                    int pxY = y + (gy * scale) + sy;
                                    if (pxX >= area.Left && pxY >= area.Top && pxX < area.Right && pxY < area.Bottom)
                                    {
                                        px[(pxY * size) + pxX] = color;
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

        /// <summary>Big preview with crisp pixels (for the settings dialog): every icon pixel becomes a zoom x zoom block.</summary>
        public static Bitmap RenderPreview(int iconSize, int zoom, string label, RunnerState state, double cpu)
        {
            zoom = Math.Max(1, zoom);
            using (Bitmap small = Render(iconSize, label, state, cpu, true))
            {
                int s = small.Width;
                int[] src = new int[s * s];
                BitmapData data = small.LockBits(new Rectangle(0, 0, s, s), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    for (int y = 0; y < s; y++)
                    {
                        Marshal.Copy(data.Scan0 + (y * data.Stride), src, y * s, s);
                    }
                }
                finally
                {
                    small.UnlockBits(data);
                }

                int b = s * zoom;
                int[] big = new int[b * b];
                for (int y = 0; y < b; y++)
                {
                    for (int x = 0; x < b; x++)
                    {
                        big[(y * b) + x] = src[((y / zoom) * s) + (x / zoom)];
                    }
                }

                return ToBitmap(big, b, b);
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

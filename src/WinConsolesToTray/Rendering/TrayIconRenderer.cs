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

            string joined = string.Join("", lines);
            if (PixelFont.CanRender(joined) && DrawPixelText(bmp, lines, area, color))
            {
                return;
            }

            DrawGdiText(g, lines, area, color);
        }

        /// <summary>Pixel font, as large as fits. Returns false if it does not fit even at scale 1.</summary>
        private static bool DrawPixelText(Bitmap bmp, string[] lines, Rectangle area, Color color)
        {
            int n = lines.Length;
            int spacing = 1;
            int maxW = 0;
            foreach (string l in lines)
            {
                maxW = Math.Max(maxW, PixelFont.MeasureWidth(l, 1));
            }

            if (maxW > area.Width)
            {
                // try without spacing between letters
                spacing = 0;
                maxW = 0;
                foreach (string l in lines)
                {
                    maxW = Math.Max(maxW, PixelFont.MeasureWidth(l, 0));
                }
            }

            int scale = 0;
            for (int s = 4; s >= 1; s--)
            {
                int h = (n * PixelFont.Height * s) + ((n - 1) * s);
                if (maxW * s <= area.Width && h <= area.Height)
                {
                    scale = s;
                    break;
                }
            }

            if (scale == 0)
            {
                return false;
            }

            int totalH = (n * PixelFont.Height * scale) + ((n - 1) * scale);
            int y = area.Top + Math.Max(0, (area.Height - totalH + 1) / 2);
            foreach (string line in lines)
            {
                int w = PixelFont.MeasureWidth(line, spacing) * scale;
                int x = area.Left + Math.Max(0, (area.Width - w + 1) / 2);
                foreach (char c in line)
                {
                    string[] glyph;
                    if (!PixelFont.TryGetGlyph(c, out glyph))
                    {
                        continue;
                    }

                    for (int gy = 0; gy < PixelFont.Height; gy++)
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

                y += (PixelFont.Height + 1) * scale;
            }

            return true;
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
        public static Bitmap RenderPreview(int iconSize, int zoom, string label, RunnerState state, double cpu)
        {
            using (Bitmap small = Render(iconSize, label, state, cpu, true))
            {
                var big = new Bitmap(iconSize * zoom, iconSize * zoom);
                using (Graphics g = Graphics.FromImage(big))
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    g.DrawImage(small, new Rectangle(0, 0, big.Width, big.Height));
                }

                return big;
            }
        }
    }
}

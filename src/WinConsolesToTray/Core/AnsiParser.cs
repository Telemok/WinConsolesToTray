// WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
// SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
// Copyright (c) 2026 Telemok
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace WinConsolesToTray
{
    /// <summary>
    /// Text color/attributes of a piece of console output.
    /// Fore/Back: 0 = default, 1..256 = palette index + 1, 0x1000000 | RRGGBB = true color.
    /// </summary>
    public struct TextStyle : IEquatable<TextStyle>
    {
        public int Fore;
        public int Back;
        public bool Bold;
        public bool Inverse;

        public bool IsDefault
        {
            get { return Fore == 0 && Back == 0 && !Bold && !Inverse; }
        }

        public static int Palette(int index)
        {
            return index + 1;
        }

        public static int Rgb(int r, int g, int b)
        {
            return 0x1000000 | ((r & 0xFF) << 16) | ((g & 0xFF) << 8) | (b & 0xFF);
        }

        public bool Equals(TextStyle other)
        {
            return Fore == other.Fore && Back == other.Back && Bold == other.Bold && Inverse == other.Inverse;
        }

        public override bool Equals(object obj)
        {
            return obj is TextStyle && Equals((TextStyle)obj);
        }

        public override int GetHashCode()
        {
            return Fore ^ (Back * 397) ^ (Bold ? 0x40000000 : 0) ^ (Inverse ? 0x20000000 : 0);
        }
    }

    /// <summary>The 16 console colors (Windows Terminal "Campbell") and the xterm 256-color table.</summary>
    public static class AnsiPalette
    {
        private static readonly Color[] Base16 =
        {
            Color.FromArgb(12, 12, 12),
            Color.FromArgb(197, 15, 31),
            Color.FromArgb(19, 161, 14),
            Color.FromArgb(193, 156, 0),
            Color.FromArgb(0, 55, 218),
            Color.FromArgb(136, 23, 152),
            Color.FromArgb(58, 150, 221),
            Color.FromArgb(204, 204, 204),
            Color.FromArgb(118, 118, 118),
            Color.FromArgb(231, 72, 86),
            Color.FromArgb(22, 198, 12),
            Color.FromArgb(249, 241, 165),
            Color.FromArgb(59, 120, 255),
            Color.FromArgb(180, 0, 158),
            Color.FromArgb(97, 214, 214),
            Color.FromArgb(242, 242, 242)
        };

        private static readonly int[] CubeLevels = { 0, 95, 135, 175, 215, 255 };

        public static Color FromIndex(int index)
        {
            if (index < 0)
            {
                return Color.Empty;
            }

            if (index < 16)
            {
                return Base16[index];
            }

            if (index < 232)
            {
                int i = index - 16;
                return Color.FromArgb(CubeLevels[(i / 36) % 6], CubeLevels[(i / 6) % 6], CubeLevels[i % 6]);
            }

            int gray = 8 + ((Math.Min(index, 255) - 232) * 10);
            return Color.FromArgb(gray, gray, gray);
        }

        /// <summary>Resolves an encoded color. Bold + one of the 8 basic colors = the bright color, like terminals do.</summary>
        public static Color Resolve(int code, bool bold, Color fallback)
        {
            if (code == 0)
            {
                return fallback;
            }

            if (code >= 0x1000000)
            {
                return Color.FromArgb((code >> 16) & 0xFF, (code >> 8) & 0xFF, code & 0xFF);
            }

            int index = code - 1;
            if (bold && index < 8)
            {
                index += 8;
            }

            return FromIndex(index);
        }

        /// <summary>Foreground and background of a style.</summary>
        public static void Colors(TextStyle style, Color defaultFore, Color defaultBack, out Color fore, out Color back)
        {
            fore = Resolve(style.Fore, style.Bold, defaultFore);
            back = Resolve(style.Back, false, defaultBack);
            if (style.Inverse)
            {
                Color t = fore;
                fore = back;
                back = t;
            }
        }

        /// <summary>
        /// Windows console attribute (FOREGROUND_* / BACKGROUND_* bits) to a style.
        /// Light grey on black (the default 0x07) becomes the default style.
        /// </summary>
        public static TextStyle FromConsoleAttribute(ushort attr)
        {
            // console bit order: 1 = blue, 2 = green, 4 = red; ANSI order: 1 = red, 2 = green, 4 = blue
            int[] map = { 0, 4, 2, 6, 1, 5, 3, 7 };
            int fg = attr & 0x0F;
            int bg = (attr >> 4) & 0x0F;
            var s = new TextStyle();
            if (fg != 7)
            {
                s.Fore = TextStyle.Palette(map[fg & 7] + ((fg & 8) != 0 ? 8 : 0));
            }

            if (bg != 0)
            {
                s.Back = TextStyle.Palette(map[bg & 7] + ((bg & 8) != 0 ? 8 : 0));
            }

            s.Inverse = (attr & 0x4000) != 0;
            return s;
        }
    }

    /// <summary>
    /// Splits text with ANSI/VT escape sequences into styled pieces.
    /// Keeps state between calls (colors and sequences cut in half at a chunk border).
    /// Only colors (SGR, "ESC[...m") are used; other sequences (cursor movement, titles) are removed.
    /// </summary>
    public sealed class AnsiParser
    {
        private const char Esc = '\x1B';
        private TextStyle _style;
        private string _pending = "";

        public TextStyle Style
        {
            get { return _style; }
        }

        public void Reset()
        {
            _style = new TextStyle();
            _pending = "";
        }

        public List<KeyValuePair<string, TextStyle>> Parse(string input)
        {
            var result = new List<KeyValuePair<string, TextStyle>>();
            string s = _pending + input;
            _pending = "";
            var sb = new StringBuilder();
            int i = 0;
            while (i < s.Length)
            {
                char c = s[i];
                if (c != Esc)
                {
                    sb.Append(c);
                    i++;
                    continue;
                }

                if (i + 1 >= s.Length)
                {
                    _pending = s.Substring(i);
                    break;
                }

                char kind = s[i + 1];
                if (kind == '[')
                {
                    int end = i + 2;
                    while (end < s.Length && (s[end] < '@' || s[end] > '~'))
                    {
                        end++;
                    }

                    if (end >= s.Length)
                    {
                        if (s.Length - i < 64)
                        {
                            _pending = s.Substring(i);
                        }

                        break;
                    }

                    if (s[end] == 'm')
                    {
                        Flush(sb, result);
                        ApplySgr(s.Substring(i + 2, end - i - 2));
                    }

                    i = end + 1;
                }
                else if (kind == ']')
                {
                    // OSC: ends with BEL or ESC \
                    int end = i + 2;
                    int stop = -1;
                    while (end < s.Length)
                    {
                        if (s[end] == '\a')
                        {
                            stop = end + 1;
                            break;
                        }

                        if (s[end] == Esc && end + 1 < s.Length && s[end + 1] == '\\')
                        {
                            stop = end + 2;
                            break;
                        }

                        end++;
                    }

                    if (stop < 0)
                    {
                        if (s.Length - i < 512)
                        {
                            _pending = s.Substring(i);
                        }

                        break;
                    }

                    i = stop;
                }
                else
                {
                    // two-character sequence (ESC 7, ESC =, ...); "ESC ( B" has one more char
                    i += (kind == '(' || kind == ')') ? 3 : 2;
                }
            }

            Flush(sb, result);
            return result;
        }

        private void Flush(StringBuilder sb, List<KeyValuePair<string, TextStyle>> result)
        {
            if (sb.Length > 0)
            {
                result.Add(new KeyValuePair<string, TextStyle>(sb.ToString(), _style));
                sb.Length = 0;
            }
        }

        private void ApplySgr(string parameters)
        {
            string[] parts = parameters.Replace(':', ';').Split(';');
            var p = new List<int>(parts.Length);
            foreach (string part in parts)
            {
                int v;
                p.Add(int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : 0);
            }

            for (int k = 0; k < p.Count; k++)
            {
                int code = p[k];
                if (code == 0)
                {
                    _style = new TextStyle();
                }
                else if (code == 1)
                {
                    _style.Bold = true;
                }
                else if (code == 22)
                {
                    _style.Bold = false;
                }
                else if (code == 7)
                {
                    _style.Inverse = true;
                }
                else if (code == 27)
                {
                    _style.Inverse = false;
                }
                else if (code >= 30 && code <= 37)
                {
                    _style.Fore = TextStyle.Palette(code - 30);
                }
                else if (code == 39)
                {
                    _style.Fore = 0;
                }
                else if (code >= 40 && code <= 47)
                {
                    _style.Back = TextStyle.Palette(code - 40);
                }
                else if (code == 49)
                {
                    _style.Back = 0;
                }
                else if (code >= 90 && code <= 97)
                {
                    _style.Fore = TextStyle.Palette(code - 90 + 8);
                }
                else if (code >= 100 && code <= 107)
                {
                    _style.Back = TextStyle.Palette(code - 100 + 8);
                }
                else if (code == 38 || code == 48)
                {
                    int color = 0;
                    if (k + 2 < p.Count && p[k + 1] == 5)
                    {
                        color = TextStyle.Palette(Math.Max(0, Math.Min(255, p[k + 2])));
                        k += 2;
                    }
                    else if (k + 4 < p.Count && p[k + 1] == 2)
                    {
                        color = TextStyle.Rgb(p[k + 2], p[k + 3], p[k + 4]);
                        k += 4;
                    }

                    if (code == 38)
                    {
                        _style.Fore = color;
                    }
                    else
                    {
                        _style.Back = color;
                    }
                }
            }
        }
    }
}

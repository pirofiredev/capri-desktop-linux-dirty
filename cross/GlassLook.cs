using System;
using System.Drawing;
namespace CapriDesktop
{
    internal static class GlassLook
    {
        public static readonly Color Base = Color.FromArgb(10, 2, 4);
        public static readonly Color Wine = Color.FromArgb(26, 10, 14);
        public static readonly Color Well = Color.FromArgb(40, 10, 14);
        public static readonly Color Border = Color.FromArgb(78, 26, 32);
        public static readonly Color Ink = Color.FromArgb(245, 128, 120);
        public static readonly Color Coral = Color.FromArgb(255, 95, 88);
        public static readonly Color Red = Color.FromArgb(232, 66, 70);
        public static readonly Color Dim = Color.FromArgb(140, 56, 60);
        public static readonly Color Faint = Color.FromArgb(78, 30, 34);
        public static readonly Color White = Color.FromArgb(255, 255, 255);
        public static readonly Color Cyan = Color.FromArgb(94, 240, 246);
        public static readonly Color Dark = Color.FromArgb(2, 0, 2);
        public static readonly Color Gold = Color.FromArgb(244, 214, 70);
        public static readonly Color Frost = Color.FromArgb(10, 2, 4);
        public static Color Map(Color c)
        {
            return c;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using SkiaSharp;

namespace CapriDesktop
{
    
    
    
    internal static class GlassIconsPort
    {
        private sealed class GlassPart
        {
            public readonly string Data;
            public readonly bool EvenOdd;
            public readonly float Opacity;
            public GlassPart(string data, bool evenOdd = false, float opacity = 1) { Data = data; EvenOdd = evenOdd; Opacity = opacity; }
        }

        private sealed class GlassIcon
        {
            public readonly string Name;
            public readonly RectangleF View;
            public readonly GlassHue Hue;
            public readonly float Split;
            public readonly GlassPart[] Parts;
            public GlassIcon(string name, float w, float h, GlassHue hue, float split, GlassPart[] parts) { Name = name; View = new RectangleF(0, 0, w, h); Hue = hue; Split = split; Parts = parts; }
        }

        private static GlassIcon Symbol(string name, GlassHue hue, float split, params GlassPart[] parts) { return new GlassIcon(name, 24, 24, hue, split, parts); }

        
        private static readonly GlassIcon[] icons =
        {
            Symbol("apps", GlassHue.Rose, .7f,
                new GlassPart("M3 3h8v8H3zM13 3h8v8h-8zM3 13h8v8H3zM17 12.6l4.4 4.4-4.4 4.4-4.4-4.4z")),
            Symbol("computer", GlassHue.Cyan, .8f,
                new GlassPart("M2.5 3.5h19v13h-19zM4.5 5.5v9h15v-9zM8.5 8h2.5v2.5H8.5zM13 8h2.5v2.5H13zM9 12.2h6v1H9z", true),
                new GlassPart("M10 17.5h4v2h3v2H7v-2h3z")),
            Symbol("scan", GlassHue.Cyan, .8f,
                new GlassPart("M2.5 2.5H9v2.2H4.7V9H2.5zM15 2.5h6.5V9h-2.2V4.7H15zM2.5 15h2.2v4.3H9v2.2H2.5zM19.3 15h2.2v6.5H15v-2.2h4.3z"),
                new GlassPart("M12 6.8 17.2 12 12 17.2 6.8 12zM12 9.9 9.9 12l2.1 2.1 2.1-2.1z", true)),
            Symbol("weather", GlassHue.Cyan, .8f,
                new GlassPart("M8.5 3.8a4.2 4.2 0 1 1 0 8.4 4.2 4.2 0 0 1 0-8.4z", opacity: .6f),
                new GlassPart("M7 20.5h11.2a4.1 4.1 0 0 0 .8-8.12 5.7 5.7 0 0 0-10.9-1.3A4.75 4.75 0 0 0 7 20.5z")),
            Symbol("hourglass", GlassHue.Cyan, .8f,
                new GlassPart("M5.5 2.5h13v2.2h-1.3c0 3.3-2 5.4-3.9 6.8v1c1.9 1.4 3.9 3.5 3.9 6.8h1.3v2.2h-13v-2.2h1.3c0-3.3 2-5.4 3.9-6.8v-1C8.8 10.1 6.8 8 6.8 4.7H5.5zM9.1 4.7c.2 2.2 1.5 3.6 2.9 4.6 1.4-1 2.7-2.4 2.9-4.6z", true)),
            Symbol("games", GlassHue.Gold, .8f,
                new GlassPart("M7 7h10c2.8 0 4.6 2.2 5 5.2l.8 5.1c.3 1.8-1.7 3-3.1 1.8L16.8 17H7.2l-2.9 2.1c-1.4 1.2-3.4 0-3.1-1.8l.8-5.1C2.4 9.2 4.2 7 7 7zM7.5 9.5V11H6v1.6h1.5v1.5h1.6v-1.5h1.5V11H9.1V9.5zM16.3 9.6a1.1 1.1 0 1 0 0 2.2 1.1 1.1 0 0 0 0-2.2zM18.4 11.9a1.1 1.1 0 1 0 0 2.2 1.1 1.1 0 0 0 0-2.2z", true)),
            Symbol("music", GlassHue.Gold, .8f,
                new GlassPart("M8 6.2 19 4v11.2a2.8 2.8 0 1 1-2-2.68V7.3l-7 1.4v9.6a2.8 2.8 0 1 1-2-2.68z")),
            Symbol("clips", GlassHue.Gold, .8f,
                new GlassPart("M2.5 4.5h19v15h-19zM4 6h1.6v1.6H4zM7.6 6h1.6v1.6H7.6zM11.2 6h1.6v1.6h-1.6zM14.8 6h1.6v1.6h-1.6zM18.4 6h1.6v1.6h-1.6zM4 16.4h1.6V18H4zM7.6 16.4h1.6V18H7.6zM11.2 16.4h1.6V18h-1.6zM14.8 16.4h1.6V18h-1.6zM18.4 16.4h1.6V18h-1.6zM10 9.4v5.2l4.6-2.6z", true)),
            Symbol("code", GlassHue.Blue, .8f,
                new GlassPart("M8.4 6.4 2.8 12l5.6 5.6 1.6-1.6L6 12l4-4zM15.6 6.4l5.6 5.6-5.6 5.6-1.6-1.6 4-4-4-4zM13.3 4h2.1l-4.7 16H8.6z")),
            Symbol("files", GlassHue.Blue, .8f,
                new GlassPart("M5 2h9.5L20 7.5V21a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V3a1 1 0 0 1 1-1zM7.5 11v1.6h9V11zM7.5 14.5v1.6h9v-1.6zM7.5 18v1.6H13V18z", true),
                new GlassPart("M14.5 2v5.5H20z", opacity: .55f)),
            Symbol("maker", GlassHue.Blue, .8f,
                new GlassPart("M9.5 3.5a3.2 3.2 0 1 1 0 6.4 3.2 3.2 0 0 1 0-6.4zM3 20.5c0-3.9 2.9-6.6 6.5-6.6 2.4 0 4.4 1.2 5.5 3.1v3.5z"),
                new GlassPart("M17.4 4.5h2.2v2.4H22v2.2h-2.4v2.4h-2.2V9.1H15V6.9h2.4z")),
            Symbol("brain", GlassHue.Pink, .8f,
                new GlassPart("M11 4.2A3.2 3.2 0 0 0 6 5.6a3 3 0 0 0-2.6 4.2A3.3 3.3 0 0 0 3.6 15a3.1 3.1 0 0 0 3.2 4.1A3.2 3.2 0 0 0 11 20zM13 4.2A3.2 3.2 0 0 1 18 5.6a3 3 0 0 1 2.6 4.2A3.3 3.3 0 0 1 20.4 15a3.1 3.1 0 0 1-3.2 4.1A3.2 3.2 0 0 1 13 20zM7.4 9.1a1 1 0 1 0 0 2 1 1 0 0 0 0-2zM8.2 14.2a1 1 0 1 0 0 2 1 1 0 0 0 0-2zM16.6 9.1a1 1 0 1 0 0 2 1 1 0 0 0 0-2zM15.8 14.2a1 1 0 1 0 0 2 1 1 0 0 0 0-2z", true)),
            Symbol("gifs", GlassHue.Pink, .8f,
                new GlassPart("M4 3.5h16A1.5 1.5 0 0 1 21.5 5v10a1.5 1.5 0 0 1-1.5 1.5h-9.5l-5 4v-4H4A1.5 1.5 0 0 1 2.5 15V5A1.5 1.5 0 0 1 4 3.5zM8 7.6h2.2v2.6H8zM13.8 7.6H16v2.6h-2.2zM8.2 12h7.6a3.8 3.8 0 0 1-7.6 0z", true)),
            Symbol("call", GlassHue.Blue, .7f,
                new GlassPart("M6.6 2.5l3 .4 1.3 4.3-2 1.6a12 12 0 0 0 6.3 6.3l1.6-2 4.3 1.3.4 3c.1.9-.6 1.8-1.5 1.9C10.9 19.9 4.1 13.1 4.7 4c.1-.9 1-1.6 1.9-1.5z")),
            Symbol("mods", GlassHue.Rose, .7f,
                new GlassPart("M4 6h4V5a2 2 0 1 1 4 0v1h4v4h1a2 2 0 1 1 0 4h-1v6h-4v-1a2 2 0 1 0-4 0v1H4v-6h1a2 2 0 1 0 0-4H4z")),
            Symbol("sliders", GlassHue.Rose, .7f,
                new GlassPart("M3 5h18v2H3zM3 11h18v2H3zM3 17h18v2H3zM7 3.5h3v5H7zM14 9.5h3v5h-3zM9 15.5h3v5H9z")),

            
            
            
            
            Glyph("chevron-down", 9, 6, new GlassPart("M0 0h9L4.5 6z")),
            Glyph("chevron-down-small", 8, 6, new GlassPart("M0 0h8L4 6z")),
            Glyph("chevron-left", 6, 9, new GlassPart("M6 0v9L0 4.5z")),
            Glyph("chevron-right", 6, 9, new GlassPart("M0 0v9l6-4.5z")),
            Glyph("arrow-left", 8, 12, new GlassPart("M8 0v12L0 6z")),
            Glyph("arrow-right", 8, 12, new GlassPart("M0 0v12l8-6z")),
            Glyph("play", 8, 9, new GlassPart("M0 0v9l8-4.5z")),
            Glyph("minimize", 12, 12, new GlassPart("M1 8.5h10v1.6H1z")),
            Glyph("close", 12, 12, new GlassPart("M1.6.4 6 4.8 10.4.4l1.2 1.2L7.2 6l4.4 4.4-1.2 1.2L6 7.2l-4.4 4.4-1.2-1.2L4.8 6 .4 1.6z")),
            Glyph("tick", 12, 12, new GlassPart("M1 6.4 2.4 5l2.4 2.4L9.6 2.6 11 4 4.8 10.2z")),
            Glyph("grip", 14, 14, new GlassPart("M2 3h10v1.4H2zM2 6.3h10v1.4H2zM2 9.6h10V11H2z")),
        };

        
        
        private static GlassIcon Glyph(string name, float w, float h, params GlassPart[] parts) { return new GlassIcon(name, w, h, GlassHue.Rose, 0, parts); }

        private static readonly Dictionary<string, GlassIcon> byName = new Dictionary<string, GlassIcon>(StringComparer.Ordinal);
        private static readonly GlassGradient[] hues =
        {
            Gradient(0xF2FFFF, 0x5EF0F6, 0x1497A6),
            Gradient(0xFFF8D6, 0xF4D646, 0xB4840E),
            Gradient(0xE4F4FF, 0x38B0FF, 0x1458A8),
            Gradient(0xFFE2F1, 0xFF4F9C, 0xA3104F),
            Gradient(0xFFE4E6, 0xFF5D66, 0xB01F2D)
        };
        private static readonly GlassGradient gloss = GlassGradient.Linear(180, new GlassStop(0, Color.White), new GlassStop(.4f, Color.FromArgb(0, Color.White)));

        private static Color Rgb(int value) { return Color.FromArgb(unchecked((int)0xFF000000) | value); }

        private static GlassGradient Gradient(int light, int mid, int dark)
        {
            return GlassGradient.Linear(180, new GlassStop(0, Rgb(light)), new GlassStop(.42f, Rgb(mid)), new GlassStop(1, Rgb(dark)));
        }

        static GlassIconsPort() { foreach (GlassIcon icon in icons) byName[icon.Name] = icon; }

        
        private static RectangleF Fit(RectangleF box, float w, float h)
        {
            float scale = Math.Min(box.Width / w, box.Height / h);
            w *= scale;
            h *= scale;
            return new RectangleF(box.X + (box.Width - w) / 2, box.Y + (box.Height - h) / 2, w, h);
        }

        
        internal static void Plain(GlassCanvas g, string name, RectangleF box, Color colour)
        {
            Draw(g, byName[name], box, colour, null, 0, false);
        }

        
        internal static void Rich(GlassCanvas g, string name, RectangleF box, GlassHue hue, float splitPx)
        {
            Draw(g, byName[name], box, Color.Empty, hues[(int)hue], splitPx, true);
        }

        
        internal static void Fill(GlassCanvas g, string name, RectangleF box, GlassHue hue)
        {
            Draw(g, byName[name], box, Color.Empty, hues[(int)hue], 0, false);
        }

        
        internal static void Glow(GlassCanvas g, RectangleF tile, GlassHue hue, float opacity)
        {
            int alpha = (int)(Math.Min(1, Math.Max(0, opacity)) * 255 + .5f);
            if (alpha == 0) return;
            float w = tile.Width * .44f, h = tile.Height * .5f;
            GlassPath blob = GlassPath.Ellipse(new RectangleF(0, 0, w, h));
            g.Save();
            try
            {
                g.Translate(tile.X + tile.Width * .28f, tile.Y + tile.Height * .14f);
                g.Blur(blob, Color.FromArgb(alpha, hues[(int)hue].Stops[1].Color), 16);
            }
            finally { g.Restore(); }
        }

        
        private static void Draw(GlassCanvas g, GlassIcon icon, RectangleF box, Color colour, GlassGradient gradient, float split, bool shine)
        {
            if (icon == null || box.Width <= 0 || box.Height <= 0) return;
            RectangleF dest = Fit(box, icon.View.Width, icon.View.Height);
            g.Save();
            try
            {
                g.Translate(dest.X, dest.Y);
                float scale = dest.Width / icon.View.Width;
                g.ScaleAt(scale, scale, 0, 0);
                if (split != 0)
                {
                    Fringe(g, icon, -split, Rgb(0x5EF0F6), .5f);
                    Fringe(g, icon, split, Rgb(0xFF2E88), .45f);
                }
                Layer(g, icon, colour, gradient, 1);
                if (shine) Layer(g, icon, Color.Empty, gloss, .55f);
            }
            finally { g.Restore(); }
        }

        private static void Fringe(GlassCanvas g, GlassIcon icon, float dx, Color colour, float alpha)
        {
            g.Save();
            try
            {
                g.Translate(dx, 0);
                g.PushOpacity(alpha);
                try { Layer(g, icon, colour, null, 1); }
                finally { g.Pop(); }
            }
            finally { g.Restore(); }
        }

        private static void Layer(GlassCanvas g, GlassIcon icon, Color colour, GlassGradient fill, float alpha)
        {
            foreach (GlassPart part in icon.Parts)
            {
                GlassPath path = GlassPath.Svg(part.Data, part.EvenOdd);
                float a = alpha * part.Opacity;
                if (a != 1) g.PushOpacity(a);
                try
                {
                    if (fill != null) g.Fill(path, fill, icon.View);
                    else g.Fill(path, colour);
                }
                finally { if (a != 1) g.Pop(); }
            }
        }

        internal static int Count { get { return icons.Length; } }
    }
}

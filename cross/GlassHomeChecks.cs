using System;
using System.Collections.Generic;
using System.Drawing;
using SkiaSharp;
namespace CapriDesktop
{
    internal static class GlassHomeChecks
    {
        public static void Checks(List<string> checks)
        {
            Look(checks, "the board holds 12 tools: 4 DO, 3 PLAY, 3 MAKE, 2 HER", delegate
            {
                int[] counts = { MainframeGlassHome.All.Length, CountOf(1), CountOf(2), CountOf(3), CountOf(4) };
                if (counts[0] != 12 || counts[1] != 4 || counts[2] != 3 || counts[3] != 3 || counts[4] != 2)
                    throw new Exception("HOME's chips lost the board's counts: " + string.Join(",", counts));
            });
            Look(checks, "each tool's icon and category exist in the icon port", delegate
            {
                using Glass2D glass = new Glass2D();
                foreach (GlassHomeTool tool in MainframeGlassHome.All)
                {
                    if (tool.Cat < 0 || tool.Cat > 3) throw new Exception(tool.Id + " has category " + tool.Cat);
                    using SKSurface surface = SKSurface.Create(new SKImageInfo(48, 48));
                    glass.Frame(surface, new IconProbeScene(tool.Icon), 0, 1);
                }
            });
            Look(checks, "HOME renders its whole page without a renderer error", delegate
            {
                using SKBitmap shot = Shot(1);
                if (shot.Width != 438 || shot.Height != 704) throw new Exception("the 1x shot is " + shot.Width + "x" + shot.Height);
                int inked = 0;
                for (int y = 0; y < shot.Height; y++) for (int x = 0; x < shot.Width; x++) if (shot.GetPixel(x, y).Alpha > 0) inked++;
                if (inked < 438 * 704 / 5) throw new Exception("only " + inked + " of " + 438 * 704 + " pixels were drawn");
            });
            Look(checks, "the card's plate, the strip bed and the OPEN cta sit at the Windows geometry", delegate
            {
                using SKBitmap shot = Shot(1);
                Same(shot, 200, 155, MainframeGlassHome.A(.32f, 24, 10, 16), 14);
                Same(shot, 60, 12, Color.FromArgb(255, 211, 79, 75), 12);
                Same(shot, 400, 570, Color.FromArgb(175, 20, 6, 10), 12);
                Same(shot, 380, 550, Color.FromArgb(94, 240, 246), 14);
            });
            Look(checks, "the ALL chip's on-tint, the DO chip's off-fill and the kofi banner draw", delegate
            {
                using SKBitmap shot = Shot(1);
                SKColor all = shot.GetPixel(10, 240);
                if (Math.Abs(all.Alpha - 20) > 10) throw new Exception("(10,240) is " + Show(all) + ", not the ALL chip's 8% cyan on-fill");
                Same(shot, 90, 240, MainframeGlassHome.A(.18f, 90, 18, 28), 8);
                SKColor kofi = shot.GetPixel(200, 596);
                if (Math.Abs(kofi.Alpha - 24) > 12) throw new Exception("(200,596) is " + Show(kofi) + ", not the kofi banner's gold fill");
            });
            Look(checks, "1x and 2x HOME shots keep their dimensions", delegate
            {
                using (SKBitmap one = Shot(1))
                {
                    if (one.Width != 438 || one.Height != 704) throw new Exception("the 1x shot is " + one.Width + "x" + one.Height);
                }
                using SKBitmap two = Shot(2);
                if (two.Width != 876 || two.Height != 1408) throw new Exception("the 2x shot is " + two.Width + "x" + two.Height + ", not 876x1408");
            });
            Look(checks, "two HOME renders come out byte-identical", delegate
            {
                Shot(1, out byte[] first);
                Shot(1, out byte[] second);
                if (first.Length != second.Length) throw new Exception("the PNG lengths differ: " + first.Length + " and " + second.Length);
                for (int i = 0; i < first.Length; i++) if (first[i] != second[i]) throw new Exception("PNG byte " + i + " differs between renders");
            });
        }
        private sealed class IconProbeScene : IGlassScene
        {
            private readonly string icon;
            public IconProbeScene(string icon) { this.icon = icon; }
            public SizeF Size => new SizeF(48, 48);
            public void Draw(GlassCanvas g, double now) { GlassIconsPort.Plain(g, icon, new RectangleF(0, 0, 48, 48), Color.White); }
            public bool Moving(double now) => false;
        }
        private static int CountOf(int chip) { int n = 0; foreach (GlassHomeTool t in MainframeGlassHome.All) if (chip == 0 || t.Cat == chip - 1) n++; return n; }
        private static SKBitmap Shot(int scale) { return Shot(scale, out _); }
        private static SKBitmap Shot(int scale, out byte[] png)
        {
            MainframeGlassHome home = new MainframeGlassHome();
            using SKSurface surface = SKSurface.Create(new SKImageInfo(438 * scale, 704 * scale));
            if (surface == null) throw new Exception("Skia would not make a surface");
            using Glass2D glass = new Glass2D();
            glass.Frame(surface, home, 0, scale);
            using SKImage image = surface.Snapshot();
            using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
            png = data.ToArray();
            SKBitmap shot = SKBitmap.Decode(png);
            if (shot == null) throw new Exception("the HOME PNG did not decode");
            return shot;
        }
        private static void Look(List<string> checks, string what, Action look)
        {
            try { look(); checks.Add("PASS glass home: " + what); }
            catch (Exception error) { checks.Add("FAIL glass home: " + what + ": " + error.Message); }
        }
        private static void Same(SKBitmap shot, int x, int y, Color want, int tol)
        {
            SKColor got = shot.GetPixel(x, y);
            if (Math.Abs(got.Alpha - want.A) > tol || Math.Abs(got.Red - want.R) > tol || Math.Abs(got.Green - want.G) > tol || Math.Abs(got.Blue - want.B) > tol)
                throw new Exception("(" + x + "," + y + ") is " + Show(got) + ", not " + Show(new SKColor(want.R, want.G, want.B, want.A)) + " within " + tol);
        }
        private static string Show(SKColor c) { return c.Alpha + "," + c.Red + "," + c.Green + "," + c.Blue; }
    }
}

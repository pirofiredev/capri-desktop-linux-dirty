using System;
using System.Collections.Generic;
using System.Drawing;
using SkiaSharp;
namespace CapriDesktop
{
    internal static class GlassFixtureMap
    {
        public const float Cell = 128;
        public static RectangleF CellBox(int col, int row) { return new RectangleF(col * Cell + 8, row * Cell + 8, Cell - 16, Cell - 16); }
    }
    internal sealed class GlassRendererFixture : IGlassScene
    {
        public SizeF Size => new SizeF(GlassFixtureMap.Cell * 4, GlassFixtureMap.Cell * 4);
        public void Draw(GlassCanvas g, double now)
        {
            g.Fill(GlassFixtureMap.CellBox(0, 0), GlassLook.Well);
            g.Fill(GlassPath.CutBottomRight(GlassFixtureMap.CellBox(1, 0), 16), GlassLook.Wine);
            RectangleF rim = GlassFixtureMap.CellBox(2, 0);
            GlassPath ring = GlassPath.Rect(rim);
            ring.Add(GlassPath.Rect(new RectangleF(rim.X + 32, rim.Y + 32, 48, 48)));
            ring.EvenOdd = true;
            g.Fill(ring, GlassLook.Ink);
            RectangleF slant = GlassFixtureMap.CellBox(3, 0);
            g.Fill(slant, GlassGradient.Linear(45, new GlassStop(0, GlassLook.Wine), new GlassStop(1, GlassLook.Base)), slant);
            RectangleF bars = GlassFixtureMap.CellBox(0, 1);
            g.Fill(bars, GlassGradient.Stripes(90, GlassLook.Dim, 4, 12), bars);
            RectangleF glow = GlassFixtureMap.CellBox(1, 1);
            GlassGradient radial = GlassGradient.Ellipse(new GlassStop(0, GlassLook.Dim), new GlassStop(1, GlassLook.Base));
            radial.Radius = new SizeF(40, 40);
            g.Fill(glow, radial, glow);
            RectangleF window = GlassFixtureMap.CellBox(2, 1);
            g.PushClip(new RectangleF(window.X, window.Y, window.Width / 2, window.Height));
            g.PushClip(new RectangleF(window.X, window.Y, window.Width, window.Height / 2));
            g.PushOpacity(.5f);
            g.Fill(window, GlassLook.White);
            g.Pop();
            g.Pop();
            g.Pop();
            RectangleF framed = GlassFixtureMap.CellBox(3, 1);
            g.Inset(framed, GlassLook.Border, 6);
            g.Stroke(GlassPath.Rect(new RectangleF(framed.X + 16, framed.Y + 16, 80, 80)), GlassLook.Coral, 4);
            g.Line(framed.X + 16, framed.Y + 106, framed.X + 96, framed.Y + 106, GlassLook.Gold, 3);
            RectangleF spin = GlassFixtureMap.CellBox(0, 2);
            g.Save();
            g.RotateAt(45, spin.X + spin.Width / 2, spin.Y + spin.Height / 2);
            g.Fill(new RectangleF(spin.X + spin.Width / 2 - 30, spin.Y + spin.Height / 2 - 30, 60, 60), GlassLook.Well);
            g.Restore();
            RectangleF lean = GlassFixtureMap.CellBox(1, 2);
            g.Save();
            g.SkewAt(30, 0, lean.X + lean.Width / 2, lean.Y + lean.Height / 2);
            g.Fill(new RectangleF(lean.X + lean.Width / 2 - 30, lean.Y + lean.Height / 2 - 30, 60, 60), GlassLook.Wine);
            g.Restore();
            RectangleF halo = GlassFixtureMap.CellBox(2, 2);
            g.Blur(GlassPath.Rect(new RectangleF(halo.X + halo.Width / 2 - 20, halo.Y + halo.Height / 2 - 20, 40, 40)), Color.FromArgb(179, GlassLook.Cyan), 5);
            Pictures(g, GlassFixtureMap.CellBox(3, 2));
            GlassFace[] faces = { GlassFace.Title, GlassFace.Rajdhani, GlassFace.Mono, GlassFace.Oxanium };
            for (int i = 0; i < faces.Length; i++)
                g.Text("CAPRI", new GlassFont(faces[i], 700, 26, 0, 34, true), GlassLook.Ink, GlassFixtureMap.CellBox(i, 3), GlassAlign.Left, 1, false);
        }
        private static void Pictures(GlassCanvas g, RectangleF box)
        {
            using SKBitmap picture = new SKBitmap(new SKImageInfo(8, 8));
            picture.Erase(ToSk(GlassLook.Red), SKRectI.Create(0, 0, 4, 4));
            picture.Erase(ToSk(GlassLook.Gold), SKRectI.Create(4, 0, 4, 4));
            picture.Erase(ToSk(GlassLook.Cyan), SKRectI.Create(0, 4, 4, 4));
            picture.Erase(ToSk(GlassLook.White), SKRectI.Create(4, 4, 4, 4));
            using GlassImage image = new GlassImage(picture);
            g.Image(image, new RectangleF(box.X + 8, box.Y + 8, 48, 48), new RectangleF(0, 0, 4, 4), 1);
            g.Image(image, new RectangleF(box.X + 60, box.Y + 8, 48, 48), new RectangleF(4, 0, 4, 4), 1);
        }
        private static SKColor ToSk(Color c) { return new SKColor(c.R, c.G, c.B, c.A); }
        public bool Moving(double now) => false;
    }
    internal static class GlassFixtureChecks
    {
        public static void Checks(List<string> checks)
        {
            using SKBitmap one = Shot(1);
            Look(checks, "the board's margins and gutters stay (0,0,0,0)", delegate
            {
                Clear(one, 4, 4);
                Clear(one, 507, 507);
                Clear(one, 128, 64);
                Clear(one, 64, 128);
            });
            Look(checks, "solid fills paint Well, Wine and Ink exactly", delegate
            {
                Same(one, 64, 64, GlassLook.Well);
                Same(one, 192, 64, GlassLook.Wine);
                Same(one, 140, 12, GlassLook.Wine);
            });
            Look(checks, "the cut corner removes the panel's bottom-right triangle", delegate
            {
                Clear(one, 242, 114);
            });
            Look(checks, "the evenodd rim paints its band and leaves its hole empty", delegate
            {
                Same(one, 270, 64, GlassLook.Ink);
                Clear(one, 320, 64);
            });
            Look(checks, "the 45-degree gradient blends Wine into Base at its quarter, half and three-quarters", delegate
            {
                Same(one, 440, 112, Color.FromArgb(22, 8, 12), 3);
                Same(one, 448, 64, Color.FromArgb(18, 6, 9), 3);
                Same(one, 476, 36, Color.FromArgb(14, 4, 6), 3);
            });
            Look(checks, "repeating stripes tile Dim bars every 12px with clear gaps", delegate
            {
                Same(one, 10, 192, GlassLook.Dim, 2);
                Same(one, 20, 192, GlassLook.Dim, 2);
                Clear(one, 15, 192);
                Clear(one, 25, 192);
            });
            Look(checks, "the radial ellipse fades Dim to Base and clamps past its radius", delegate
            {
                Same(one, 192, 192, GlassLook.Dim, 3);
                Same(one, 212, 192, Color.FromArgb(75, 29, 32), 4);
                Same(one, 240, 192, GlassLook.Base, 2);
            });
            Look(checks, "nested clips cut to their intersection and opacity halves it", delegate
            {
                Same(one, 292, 164, Color.FromArgb(127, 255, 255, 255), 3);
                Clear(one, 340, 164);
                Clear(one, 292, 220);
            });
            Look(checks, "inset, stroke and line paint their edges and leave their middles clear", delegate
            {
                Same(one, 448, 139, GlassLook.Border, 2);
                Same(one, 448, 152, GlassLook.Coral, 2);
                Clear(one, 448, 192);
                Clear(one, 402, 170);
                Same(one, 448, 242, GlassLook.Gold, 2);
            });
            Look(checks, "RotateAt turns the square into a diamond", delegate
            {
                Same(one, 64, 320, GlassLook.Well, 2);
                Same(one, 102, 320, GlassLook.Well, 2);
                Clear(one, 114, 320);
            });
            Look(checks, "SkewAt slants the square without moving its centre", delegate
            {
                Same(one, 192, 320, GlassLook.Wine, 2);
                Same(one, 192, 300, GlassLook.Wine, 2);
                Clear(one, 230, 296);
            });
            Look(checks, "the blur keeps its centre, reaches past its shape and dies out", delegate
            {
                Same(one, 320, 320, Color.FromArgb(179, GlassLook.Cyan), 5);
                Between(one, 345, 320, 20, 160);
                Clear(one, 380, 320);
            });
            Look(checks, "image crops pick out their quadrants", delegate
            {
                Same(one, 424, 296, GlassLook.Red, 3);
                Same(one, 476, 296, GlassLook.Gold, 3);
                Clear(one, 424, 340);
            });
            Look(checks, "all four faces draw their text", delegate
            {
                GlassFace[] faces = { GlassFace.Title, GlassFace.Rajdhani, GlassFace.Mono, GlassFace.Oxanium };
                for (int i = 0; i < faces.Length; i++)
                {
                    RectangleF box = GlassFixtureMap.CellBox(i, 3);
                    bool inked = false;
                    for (int y = (int)box.Top; y < (int)box.Bottom && !inked; y++)
                        for (int x = (int)box.Left; x < (int)box.Right; x++)
                        {
                            SKColor pixel = one.GetPixel(x, y);
                            if (pixel.Alpha > 128 && Math.Abs(pixel.Red - GlassLook.Ink.R) < 16 && Math.Abs(pixel.Green - GlassLook.Ink.G) < 16 && Math.Abs(pixel.Blue - GlassLook.Ink.B) < 16) { inked = true; break; }
                        }
                    if (!inked) throw new Exception(faces[i] + " drew no Ink pixels in its cell");
                }
            });
            Look(checks, "1x and 2x shots keep their dimensions and agree on colours", delegate
            {
                if (one.Width != 512 || one.Height != 512) throw new Exception("the 1x shot is " + one.Width + "x" + one.Height + ", not 512x512");
                using SKBitmap two = Shot(2);
                if (two.Width != 1024 || two.Height != 1024) throw new Exception("the 2x shot is " + two.Width + "x" + two.Height + ", not 1024x1024");
                Same(two, 128, 128, GlassLook.Well, 2);
                Same(two, 384, 128, GlassLook.Wine, 2);
                Same(two, 896, 128, Color.FromArgb(18, 6, 9), 4);
            });
            Look(checks, "two renders of the same scene come out byte-identical", delegate
            {
                Shot(2, out byte[] first);
                Shot(2, out byte[] second);
                if (first.Length != second.Length) throw new Exception("the PNG lengths differ: " + first.Length + " and " + second.Length);
                for (int i = 0; i < first.Length; i++) if (first[i] != second[i]) throw new Exception("PNG byte " + i + " differs between renders");
            });
        }
        private static SKBitmap Shot(float scale) { return Shot(scale, out _); }
        private static SKBitmap Shot(float scale, out byte[] png)
        {
            GlassRendererFixture fixture = new GlassRendererFixture();
            int width = (int)(fixture.Size.Width * scale), height = (int)(fixture.Size.Height * scale);
            using SKSurface surface = SKSurface.Create(new SKImageInfo(width, height));
            if (surface == null) throw new Exception("Skia would not make a " + width + "x" + height + " surface");
            using Glass2D glass = new Glass2D();
            glass.Frame(surface, fixture, 0, scale);
            using SKImage image = surface.Snapshot();
            using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
            png = data.ToArray();
            SKBitmap shot = SKBitmap.Decode(png);
            if (shot == null) throw new Exception("the fixture PNG did not decode");
            return shot;
        }
        private static void Look(List<string> checks, string what, Action look)
        {
            try { look(); checks.Add("PASS glass fixture: " + what); }
            catch (Exception error) { checks.Add("FAIL glass fixture: " + what + ": " + error.Message); }
        }
        private static void Clear(SKBitmap shot, int x, int y)
        {
            SKColor got = shot.GetPixel(x, y);
            if (got.Alpha != 0) throw new Exception("(" + x + "," + y + ") is " + Show(got) + ", not (0,0,0,0)");
        }
        private static void Same(SKBitmap shot, int x, int y, Color want) { Same(shot, x, y, want, 0); }
        private static void Same(SKBitmap shot, int x, int y, Color want, int tol)
        {
            SKColor got = shot.GetPixel(x, y);
            if (Math.Abs(got.Alpha - want.A) > tol || Math.Abs(got.Red - want.R) > tol || Math.Abs(got.Green - want.G) > tol || Math.Abs(got.Blue - want.B) > tol)
                throw new Exception("(" + x + "," + y + ") is " + Show(got) + ", not " + Show(new SKColor(want.R, want.G, want.B, want.A)) + (tol > 0 ? " within " + tol : " exactly"));
        }
        private static void Between(SKBitmap shot, int x, int y, int low, int high)
        {
            int alpha = shot.GetPixel(x, y).Alpha;
            if (alpha < low || alpha > high) throw new Exception("(" + x + "," + y + ") has alpha " + alpha + ", outside " + low + " to " + high);
        }
        private static string Show(SKColor c) { return c.Alpha + "," + c.Red + "," + c.Green + "," + c.Blue; }
    }
}

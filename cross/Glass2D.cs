using System;
using System.Collections.Generic;
using System.Drawing;
using SkiaSharp;
namespace CapriDesktop
{
    internal sealed class Glass2D : GlassCanvas, IDisposable
    {
        private SKSurface surface;
        private SKCanvas canvas;
        private float width, height, scale;
        private int saveDepth;
        private Stack<StackEntry> stack = new Stack<StackEntry>();
        private enum StackType { Save, Clip, Opacity }
        private struct StackEntry { public StackType Type; }
        public override float Width => width;
        public override float Height => height;
        public override float Scale => scale;
        internal void Frame(SKSurface surf, IGlassScene scene, double now, float deviceScale)
        {
            surface = surf;
            canvas = surf.Canvas;
            SizeF size = scene.Size;
            width = size.Width;
            height = size.Height;
            scale = deviceScale;
            saveDepth = 0;
            stack.Clear();
            try
            {
                canvas.Clear(SKColors.Transparent);
                canvas.Save(); saveDepth++;
                canvas.Scale(scale, scale);
                scene.Draw(this, now);
            }
            finally
            {
                while (stack.Count > 0) { canvas.Restore(); stack.Pop(); }
                while (saveDepth > 0) { canvas.Restore(); saveDepth--; }
            }
        }
        public override void Save() { canvas.Save(); saveDepth++; }
        public override void Restore() { if (saveDepth <= 0) throw new InvalidOperationException("Restore without Save"); canvas.Restore(); saveDepth--; }
        public override void Translate(float dx, float dy) { canvas.Translate(dx, dy); }
        public override void ScaleAt(float sx, float sy, float cx, float cy) { canvas.Translate(cx, cy); canvas.Scale(sx, sy); canvas.Translate(-cx, -cy); }
        public override void RotateAt(float degrees, float cx, float cy) { canvas.Translate(cx, cy); canvas.RotateDegrees(degrees); canvas.Translate(-cx, -cy); }
        public override void SkewAt(float degreesX, float degreesY, float cx, float cy)
        {
            float radX = degreesX * (float)Math.PI / 180, radY = degreesY * (float)Math.PI / 180;
            SKMatrix skew = SKMatrix.CreateIdentity();
            skew.SkewX = (float)Math.Tan(radX); skew.SkewY = (float)Math.Tan(radY);
            canvas.Translate(cx, cy); canvas.Concat(ref skew); canvas.Translate(-cx, -cy);
        }
        public override void PushClip(RectangleF r)
        {
            canvas.Save();
            canvas.ClipRect(new SKRect(r.Left, r.Top, r.Right, r.Bottom), SKClipOperation.Intersect, true);
            stack.Push(new StackEntry { Type = StackType.Clip });
        }
        public override void PushClip(GlassPath shape)
        {
            SKPath path = ToSkPath(shape);
            canvas.Save();
            canvas.ClipPath(path, SKClipOperation.Intersect, true);
            stack.Push(new StackEntry { Type = StackType.Clip });
        }
        public override void PushOpacity(float alpha)
        {
            using (SKPaint paint = new SKPaint())
            {
                paint.Color = new SKColor(255, 255, 255, (byte)(alpha * 255));
                canvas.SaveLayer(paint);
            }
            stack.Push(new StackEntry { Type = StackType.Opacity });
        }
        public override void Pop()
        {
            if (stack.Count == 0) throw new InvalidOperationException("Pop without matching Push");
            canvas.Restore();
            stack.Pop();
        }
        private SKPath ToSkPath(GlassPath p)
        {
            if (p.Cache is SKPath cached) return cached;
            SKPath sk = new SKPath();
            sk.FillType = p.EvenOdd ? SKPathFillType.EvenOdd : SKPathFillType.Winding;
            int a = 0;
            foreach (GlassOp op in p.Ops)
            {
                switch (op)
                {
                    case GlassOp.Move: sk.MoveTo(p.Args[a], p.Args[a + 1]); a += 2; break;
                    case GlassOp.Line: sk.LineTo(p.Args[a], p.Args[a + 1]); a += 2; break;
                    case GlassOp.Cubic: sk.CubicTo(p.Args[a], p.Args[a + 1], p.Args[a + 2], p.Args[a + 3], p.Args[a + 4], p.Args[a + 5]); a += 6; break;
                    case GlassOp.Quad: sk.QuadTo(p.Args[a], p.Args[a + 1], p.Args[a + 2], p.Args[a + 3]); a += 4; break;
                    case GlassOp.Arc: ConvertArc(sk, p.Args, a); a += 7; break;
                    case GlassOp.Close: sk.Close(); break;
                }
            }
            p.Cache = sk;
            return sk;
        }
        private void ConvertArc(SKPath sk, List<float> args, int a)
        {
            float rx = args[a], ry = args[a + 1], rotation = args[a + 2];
            bool large = args[a + 3] != 0, sweep = args[a + 4] != 0;
            float x = args[a + 5], y = args[a + 6];
            SKPathArcSize arcSize = large ? SKPathArcSize.Large : SKPathArcSize.Small;
            SKPathDirection dir = sweep ? SKPathDirection.Clockwise : SKPathDirection.CounterClockwise;
            sk.ArcTo(rx, ry, rotation, arcSize, dir, x, y);
        }
        public override void Fill(RectangleF r, Color c)
        {
            if (c.A == 0) return;
            using (SKPaint paint = new SKPaint())
            {
                paint.Color = new SKColor(c.R, c.G, c.B, c.A);
                paint.IsAntialias = true;
                canvas.DrawRect(new SKRect(r.Left, r.Top, r.Right, r.Bottom), paint);
            }
        }
        public override void Fill(GlassPath shape, Color c)
        {
            if (c.A == 0) return;
            SKPath path = ToSkPath(shape);
            using (SKPaint paint = new SKPaint())
            {
                paint.Color = new SKColor(c.R, c.G, c.B, c.A);
                paint.IsAntialias = true;
                canvas.DrawPath(path, paint);
            }
        }
        public override void Stroke(GlassPath shape, Color c, float width)
        {
            if (c.A == 0 || width <= 0) return;
            SKPath path = ToSkPath(shape);
            using (SKPaint paint = new SKPaint())
            {
                paint.Color = new SKColor(c.R, c.G, c.B, c.A);
                paint.IsAntialias = true;
                paint.Style = SKPaintStyle.Stroke;
                paint.StrokeWidth = width;
                paint.StrokeCap = SKStrokeCap.Butt;
                paint.StrokeJoin = SKStrokeJoin.Miter;
                paint.StrokeMiter = 4;
                canvas.DrawPath(path, paint);
            }
        }
        public override void Line(float x1, float y1, float x2, float y2, Color c, float width)
        {
            if (c.A == 0 || width <= 0) return;
            using (SKPaint paint = new SKPaint())
            {
                paint.Color = new SKColor(c.R, c.G, c.B, c.A);
                paint.IsAntialias = true;
                paint.Style = SKPaintStyle.Stroke;
                paint.StrokeWidth = width;
                paint.StrokeCap = SKStrokeCap.Butt;
                canvas.DrawLine(x1, y1, x2, y2, paint);
            }
        }
        public override void Inset(RectangleF r, Color c, float width)
        {
            if (c.A == 0 || width <= 0) return;
            float minDim = Math.Min(r.Width, r.Height);
            if (width * 2 >= minDim)
            {
                Fill(r, c);
            }
            else
            {
                float half = width / 2;
                RectangleF inset = new RectangleF(r.X + half, r.Y + half, r.Width - width, r.Height - width);
                using (SKPaint paint = new SKPaint())
                {
                    paint.Color = new SKColor(c.R, c.G, c.B, c.A);
                    paint.IsAntialias = true;
                    paint.Style = SKPaintStyle.Stroke;
                    paint.StrokeWidth = width;
                    paint.StrokeCap = SKStrokeCap.Butt;
                    paint.StrokeJoin = SKStrokeJoin.Miter;
                    paint.StrokeMiter = 4;
                    canvas.DrawRect(new SKRect(inset.Left, inset.Top, inset.Right, inset.Bottom), paint);
                }
            }
        }
        public override void Fill(RectangleF r, GlassGradient g, RectangleF box)
        {
            using (SKPaint paint = new SKPaint())
            {
                paint.Shader = MakeGradient(g, box);
                paint.IsAntialias = true;
                canvas.DrawRect(new SKRect(r.Left, r.Top, r.Right, r.Bottom), paint);
            }
        }
        public override void Fill(GlassPath shape, GlassGradient g, RectangleF box)
        {
            SKPath path = ToSkPath(shape);
            using (SKPaint paint = new SKPaint())
            {
                paint.Shader = MakeGradient(g, box);
                paint.IsAntialias = true;
                canvas.DrawPath(path, paint);
            }
        }
        private SKShader MakeGradient(GlassGradient g, RectangleF box)
        {
            if (g.Stops.Length == 0) return SKShader.CreateColor(SKColors.Transparent);
            GlassStop last = g.Stops[g.Stops.Length - 1];
            if (g.Stops.Length == 1 || (g.Px && last.At <= 0)) return SKShader.CreateColor(ToSk(last.Color));
            if (g.Radial)
            {
                SKPoint center = float.IsNaN(g.At.X) ? new SKPoint(box.X + box.Width/2, box.Y + box.Height/2) : new SKPoint(g.At.X, g.At.Y);
                float radius = g.Radius.Width > 0 ? g.Radius.Width : Math.Max(box.Width, box.Height) * 0.707f;
                SKColor[] colors = new SKColor[g.Stops.Length];
                float[] positions = new float[g.Stops.Length];
                for (int i = 0; i < g.Stops.Length; i++) { colors[i] = ToSk(g.Stops[i].Color); positions[i] = g.Stops[i].At; }
                return SKShader.CreateRadialGradient(center, radius, colors, positions, SKShaderTileMode.Clamp);
            }
            float angleRad = g.Angle * (float)Math.PI / 180;
            float dx = (float)Math.Sin(angleRad), dy = -(float)Math.Cos(angleRad);
            float length = Math.Abs(box.Width * dx) + Math.Abs(box.Height * dy);
            if (length <= 0 && !g.Px) return SKShader.CreateColor(ToSk(last.Color));
            float cx = box.X + box.Width / 2, cy = box.Y + box.Height / 2;
            SKPoint start = new SKPoint(cx - dx * length / 2, cy - dy * length / 2);
            float unit = g.Px ? last.At : 1;
            float span = g.Px ? last.At : length;
            SKPoint end = new SKPoint(start.X + dx * span, start.Y + dy * span);
            SKColor[] colors2 = new SKColor[g.Stops.Length];
            float[] positions2 = new float[g.Stops.Length];
            for (int i = 0; i < g.Stops.Length; i++) { colors2[i] = ToSk(g.Stops[i].Color); positions2[i] = g.Stops[i].At / unit; }
            return SKShader.CreateLinearGradient(start, end, colors2, positions2, g.Repeat ? SKShaderTileMode.Repeat : SKShaderTileMode.Clamp);
        }
        private static SKColor ToSk(Color c) { return new SKColor(c.R, c.G, c.B, c.A); }
        public override void Blur(GlassPath shape, Color c, float sigma)
        {
            if (c.A == 0 || sigma <= 0) return;
            SKPath path = ToSkPath(shape);
            canvas.SaveLayer(null);
            using (SKPaint paint = new SKPaint())
            {
                paint.Color = new SKColor(c.R, c.G, c.B, 255);
                paint.IsAntialias = true;
                paint.ImageFilter = SKImageFilter.CreateBlur(sigma, sigma);
                canvas.DrawPath(path, paint);
            }
            if (c.A != 255)
            {
                using (SKPaint alphaPaint = new SKPaint())
                {
                    alphaPaint.Color = new SKColor(255, 255, 255, c.A);
                    alphaPaint.BlendMode = SKBlendMode.DstIn;
                    canvas.DrawPaint(alphaPaint);
                }
            }
            canvas.Restore();
        }
        public override void Image(GlassImage image, RectangleF dest, RectangleF source, float alpha)
        {
            if (alpha <= 0 || image.Pixels == null) return;
            SKRect skDest = new SKRect(dest.Left, dest.Top, dest.Right, dest.Bottom);
            SKRect skSource = new SKRect(source.Left, source.Top, source.Right, source.Bottom);
            using (SKPaint paint = new SKPaint())
            {
                paint.Color = new SKColor(255, 255, 255, (byte)(alpha * 255));
                paint.IsAntialias = true;
                paint.FilterQuality = dest.Width < source.Width || dest.Height < source.Height ? SKFilterQuality.High : SKFilterQuality.Medium;
                canvas.DrawBitmap(image.Pixels, skSource, skDest, paint);
            }
        }
        public override void Text(string text, GlassFont font, Color c, RectangleF box, GlassAlign align, int lines, bool ellipsis)
        {
            if (c.A == 0 || string.IsNullOrEmpty(text) || box.Width <= 0) return;
            text = font.Shown(text);
            using (SKPaint paint = new SKPaint())
            {
                paint.Color = new SKColor(c.R, c.G, c.B, c.A);
                paint.TextSize = font.Size;
                paint.IsAntialias = true;
                paint.Typeface = Typeface(font);
                float w = paint.MeasureText(text);
                float x = box.X;
                if (align == GlassAlign.Center) x = box.X + Math.Max(0, (box.Width - w) / 2);
                else if (align == GlassAlign.Right) x = Math.Max(box.X, box.Right - w);
                float y = box.Y + font.Line * 0.75f;
                canvas.DrawText(text, x, y, paint);
            }
        }
        public override SizeF Measure(string text, GlassFont font, float width, int lines)
        {
            if (string.IsNullOrEmpty(text) || font.Size <= 0) return new SizeF(0, lines * font.Line);
            using (SKPaint paint = new SKPaint())
            {
                paint.TextSize = font.Size;
                paint.Typeface = Typeface(font);
                float w = paint.MeasureText(font.Shown(text));
                return new SizeF(Math.Min(w, width), lines * font.Line);
            }
        }
        private SKTypeface Typeface(GlassFont font)
        {
            return SKTypeface.FromFamilyName("sans-serif", new SKFontStyle(font.Weight >= 700 ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright));
        }
        public void Dispose() { }
    }
    internal static class GlassSkia
    {
        internal static void Checks(List<string> checks)
        {
            try
            {
                using (SKSurface surf = SKSurface.Create(new SKImageInfo(100, 100)))
                {
                    Glass2D g = new Glass2D();
                    TestScene scene = new TestScene();
                    g.Frame(surf, scene, 0, 1);
                    if (scene.DrawCalled) checks.Add("PASS Glass2D Stage 3.1 frame lifecycle and transforms");
                    else throw new Exception("Scene.Draw not called");
                }
            }
            catch (Exception ex) { checks.Add("FAIL Glass2D Stage 3.1: " + ex.Message); }
        }
        private sealed class TestScene : IGlassScene
        {
            public bool DrawCalled;
            public SizeF Size => new SizeF(100, 100);
            public void Draw(GlassCanvas g, double now)
            {
                DrawCalled = true;
                g.Save(); g.Translate(10, 10); g.Restore();
                g.Save(); g.ScaleAt(2, 2, 50, 50); g.RotateAt(45, 50, 50); g.SkewAt(10, 0, 50, 50); g.Restore();
            }
            public bool Moving(double now) => false;
        }
    }
    internal static class GlassPreview
    {
        internal static void Checks(List<string> checks) { checks.Add("SKIP GlassPreview (deferred to later stages)"); }
    }
}

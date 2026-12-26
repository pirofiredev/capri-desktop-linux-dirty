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

                
                if (font.Face == GlassFace.Title && NeedsFallback(text, paint.Typeface))
                {
                    DrawTextWithFallback(text, font, paint, box, align);
                    return;
                }

                float w = SpacedWidth(paint, text, font);
                if (lines == 1 || w <= box.Width)
                {
                    
                    
                    
                    
                    LineMetrics metrics = MetricsOf(font, paint);
                    float x = box.X;
                    if (align == GlassAlign.Center) x = box.X + Math.Max(0, (box.Width - w) / 2);
                    else if (align == GlassAlign.Right) x = Math.Max(box.X, box.Right - w);
                    float y = box.Y + metrics.Baseline;
                    
                    
                    
                    
                    if (font.Spacing != 0) { DrawSpaced(text, font, paint, x, y); return; }
                    canvas.DrawText(text, x, y, paint);
                    return;
                }

                
                
                List<string> rows = WrapRows(paint, text, box.Width, lines, ellipsis);
                LineMetrics lineMetrics = MetricsOf(font, paint);
                for (int i = 0; i < rows.Count && i < lines; i++)
                {
                    string row = rows[i];
                    if (string.IsNullOrEmpty(row)) continue;
                    float rw = SpacedWidth(paint, row, font);
                    float x = box.X;
                    if (align == GlassAlign.Center) x = box.X + Math.Max(0, (box.Width - rw) / 2);
                    else if (align == GlassAlign.Right) x = Math.Max(box.X, box.Right - rw);
                    float y = box.Y + i * font.Line + lineMetrics.Baseline;
                    if (font.Spacing != 0) { DrawSpaced(row, font, paint, x, y); continue; }
                    canvas.DrawText(row, x, y, paint);
                }
            }
        }

        
        
        
        
        
        private void DrawSpaced(string text, GlassFont font, SKPaint paint, float x, float y)
        {
            float step = font.Spacing * font.Size;
            foreach (char ch in text)
            {
                string glyph = ch.ToString();
                canvas.DrawText(glyph, x, y, paint);
                x += paint.MeasureText(glyph) + step;
            }
        }

        
        
        
        
        private struct LineMetrics { internal float Ascent, Baseline, Descent; }
        private LineMetrics MetricsOf(GlassFont font, SKPaint paint)
        {
            if (font.Cache is LineMetrics cached) return cached;
            SKFontMetrics metrics;
            paint.GetFontMetrics(out metrics);
            
            
            
            
            float ascent = -metrics.Ascent, descent = metrics.Descent;
            LineMetrics line = new LineMetrics
            {
                Ascent = ascent,
                Descent = descent,
                Baseline = (font.Line - ascent - descent) / 2 + ascent,
            };
            font.Cache = line;
            return line;
        }

        
        
        
        
        private static float SpacedWidth(SKPaint paint, string text, GlassFont font)
        {
            float w = paint.MeasureText(text);
            if (font.Spacing != 0 && !string.IsNullOrEmpty(text)) w += text.Length * font.Spacing * font.Size;
            return w;
        }

        
        
        
        private static List<string> WrapRows(SKPaint paint, string text, float maxWidth, int maxLines, bool ellipsis)
        {
            List<string> rows = new List<string>();
            if (maxLines <= 0) return rows;
            string rest = text;
            while (rest.Length > 0 && rows.Count < maxLines)
            {
                if (paint.MeasureText(rest) <= maxWidth)
                {
                    rows.Add(rest);
                    return rows;
                }
                
                float measured;
                int fit = (int)paint.BreakText(rest, maxWidth, out measured);
                if (fit <= 0)
                {
                    
                    rows.Add(rest.Substring(0, 1));
                    rest = rest.Length > 1 ? rest.Substring(1) : "";
                    continue;
                }
                if (rows.Count == maxLines - 1 && ellipsis)
                {
                    
                    string head = rest.Substring(0, Math.Min(fit, rest.Length));
                    string shown = head.TrimEnd();
                    while (shown.Length > 0 && paint.MeasureText(shown + "...") > maxWidth) shown = shown.Substring(0, shown.Length - 1);
                    rows.Add(shown + "...");
                    return rows;
                }
                
                string row = rest.Substring(0, Math.Min(fit, rest.Length));
                int space = row.LastIndexOf(' ');
                if (space > 0)
                {
                    rows.Add(row.Substring(0, space));
                    rest = rest.Substring(space + 1);
                }
                else
                {
                    rows.Add(row);
                    rest = rest.Length > fit ? rest.Substring(fit) : "";
                }
            }
            return rows;
        }

        
        private static bool NeedsFallback(string text, SKTypeface typeface)
        {
            
            foreach (char ch in text)
            {
                if (ch == '>' || ch == '\u203a') return true;
            }
            return false;
        }

        
        private void DrawTextWithFallback(string text, GlassFont font, SKPaint paint, RectangleF box, GlassAlign align)
        {
            SKTypeface mainFace = paint.Typeface;
            SKTypeface fallbackFace = Face(Nearest(font.Weight, 5, 6)); 
            
            
            
            
            float totalWidth = 0;
            foreach (char ch in text)
            {
                paint.Typeface = (ch == '>' || ch == '\u203a') ? fallbackFace : mainFace;
                totalWidth += paint.MeasureText(ch.ToString());
                if (font.Spacing != 0) totalWidth += font.Spacing * font.Size;
            }
            paint.Typeface = mainFace;
            
            
            float x = box.X;
            if (align == GlassAlign.Center) x = box.X + Math.Max(0, (box.Width - totalWidth) / 2);
            else if (align == GlassAlign.Right) x = Math.Max(box.X, box.Right - totalWidth);
            
            
            
            float y = box.Y + MetricsOf(font, paint).Baseline;
            
            
            foreach (char ch in text)
            {
                paint.Typeface = (ch == '>' || ch == '\u203a') ? fallbackFace : mainFace;
                string charStr = ch.ToString();
                canvas.DrawText(charStr, x, y, paint);
                x += paint.MeasureText(charStr);
                if (font.Spacing != 0) x += font.Spacing * font.Size; 
            }
        }

        public override SizeF Measure(string text, GlassFont font, float width, int lines)
        {
            if (string.IsNullOrEmpty(text) || font.Size <= 0) return new SizeF(0, lines * font.Line);
            text = font.Shown(text);
            using (SKPaint paint = new SKPaint())
            {
                paint.TextSize = font.Size;
                paint.Typeface = Typeface(font);
                
                
                float w;
                if (font.Face == GlassFace.Title && NeedsFallback(text, paint.Typeface))
                {
                    SKTypeface mainFace = paint.Typeface;
                    SKTypeface fallbackFace = Face(Nearest(font.Weight, 5, 6)); 
                    w = 0;
                    foreach (char ch in text)
                    {
                        paint.Typeface = (ch == '>' || ch == '\u203a') ? fallbackFace : mainFace;
                        w += paint.MeasureText(ch.ToString());
                    }
                }
                else
                {
                    w = paint.MeasureText(text);
                }
                
                if (font.Spacing != 0) w += text.Length * font.Spacing * font.Size;
                
                return new SizeF(Math.Min(w, width), lines * font.Line);
            }
        }

        
        
        
        private static readonly SKTypeface[] faceCache = new SKTypeface[7];
        private static readonly string[] faceNames = { "Title", "Mono", "Rajdhani-Medium", "Rajdhani-SemiBold", "Rajdhani-Bold", "Oxanium-SemiBold", "Oxanium-Bold" };

        private static SKTypeface Face(int index)
        {
            SKTypeface face = faceCache[index];
            if (face != null) return face;
            lock (faceCache)
            {
                face = faceCache[index];
                if (face != null) return face;
                try
                {
                    using System.IO.Stream stream = typeof(Glass2D).Assembly.GetManifestResourceStream("Capri.Font." + faceNames[index] + ".ttf");
                    face = stream == null ? null : SKTypeface.FromStream(stream);
                }
                catch (Exception) { face = null; }
                
                if (face == null) face = SKTypeface.FromFamilyName("sans-serif", new SKFontStyle(index == 0 || index >= 4 ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright));
                faceCache[index] = face;
                return face;
            }
        }

        
        private static int Nearest(int weight, int start, int end)
        {
            int best = start;
            for (int i = start + 1; i <= end; i++) if (Math.Abs(weight - FaceWeight(i)) < Math.Abs(weight - FaceWeight(best))) best = i;
            return best;
        }

        private static int FaceWeight(int index)
        {
            switch (index)
            {
                case 0: return 700;
                case 1: return 400;
                case 2: return 500;
                case 3: return 600;
                case 4: return 700;
                case 5: return 600;
                default: return 700;
            }
        }

        
        private static SKTypeface Typeface(GlassFont font)
        {
            if (font.Face == GlassFace.Rajdhani) return Face(Nearest(font.Weight, 2, 4));
            if (font.Face == GlassFace.Oxanium) return Face(Nearest(font.Weight, 5, 6));
            return Face(font.Face == GlassFace.Mono ? 1 : 0);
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

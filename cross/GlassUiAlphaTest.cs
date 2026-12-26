using System;
using System.Drawing;
using SkiaSharp;

namespace CapriDesktop
{
    
    
    
    internal static class GlassUiAlphaTest
    {
        internal static void Run()
        {
            Console.WriteLine("=== GlassUi Alpha Test ===");

            var home = new GlassUiLiveHome();
            var surface = SKSurface.Create(new SKImageInfo(484, 860, SKColorType.Rgba8888, SKAlphaType.Premul));
            if (surface == null) throw new Exception("Skia would not make a surface");
            var g = new Glass2D();
            g.Frame(surface, home, 0, 1);

            using SKImage image = surface.Snapshot();
            using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
            using SKBitmap shot = SKBitmap.Decode(data.AsStream()) ?? throw new Exception("the alpha PNG did not decode");

            
            (int x, int y, string what)[] opaque =
            {
                (242, 430, "page centre"),
                (51, 406, "tile 0 centre"),
                (242, 170, "nav row"),
                (242, 840, "footer"),
            };
            
            (int x, int y, string what)[] corners =
            {
                (483, 3, "top-right cut (22px)"),
                (483, 858, "bottom-right cut (24px)"),
                (477, 858, "bottom-right notch"),
            };

            int failed = 0;
            foreach (var (x, y, what) in opaque)
            {
                byte a = shot.GetPixel(x, y).Alpha;
                bool ok = a == 255;
                if (!ok) failed++;
                Console.WriteLine($"{(ok ? "PASS" : "FAIL")}: {what} ({x},{y}) alpha {a} (expected 255)");
            }
            foreach (var (x, y, what) in corners)
            {
                byte a = shot.GetPixel(x, y).Alpha;
                bool ok = a == 0;
                if (!ok) failed++;
                Console.WriteLine($"{(ok ? "PASS" : "FAIL")}: {what} ({x},{y}) alpha {a} (expected 0)");
            }

            Console.WriteLine(failed == 0 ? "=== All Alpha Tests Passed ===" : $"=== Alpha Tests Failed: {failed} ===");
            if (failed > 0) Environment.Exit(1);
        }
    }
}

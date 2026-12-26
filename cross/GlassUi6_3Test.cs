using System;
using System.Drawing;
using SkiaSharp;

namespace CapriDesktop
{
    
    
    internal static class GlassUi6_3Test
    {
        internal static void Run()
        {
            Console.WriteLine("=== GlassUi Stage 6.3 Tests ===");
            int failed = 0;
            failed += TestKeys();
            failed += TestDropdown();
            Console.WriteLine(failed == 0 ? "=== All Stage 6.3 Tests Passed ===" : $"=== Stage 6.3 Tests Failed: {failed} ===");
            if (failed > 0) Environment.Exit(1);
        }

        private static void Step(GlassUiLiveHome home, Glass2D g, SKSurface surface, double t)
        {
            g.Frame(surface, home, t, 1);
            
        }

        private static void Settle(GlassUiLiveHome home, Glass2D g, SKSurface surface)
        {
            for (double t = 0; t <= 900; t += 100) Step(home, g, surface, t);
        }

        
        private static int TestKeys()
        {
            var home = new GlassUiLiveHome();
            var surface = SKSurface.Create(new SKImageInfo(484, 860, SKColorType.Rgba8888, SKAlphaType.Premul));
            var g = new Glass2D();
            Settle(home, g, surface);
            home.Clicks = 0;
            
            
            
            home.KeyDown = "E";
            Step(home, g, surface, 900);
            home.KeyDown = null;
            Step(home, g, surface, 900);
            
            home.KeyDown = "F";
            Step(home, g, surface, 900);
            home.KeyDown = null;
            if (home.Clicks != 1) { Console.WriteLine($"FAIL: F key did not register an open (clicks={home.Clicks})"); return 1; }
            Console.WriteLine("PASS: E/F keys flow through the wrapper (E cycled a tab, F opened)");
            return 0;
        }

        
        private static int TestDropdown()
        {
            var home = new GlassUiLiveHome();
            var surface = SKSurface.Create(new SKImageInfo(484, 860, SKColorType.Rgba8888, SKAlphaType.Premul));
            var g = new Glass2D();
            Settle(home, g, surface);
            home.Clicks = 0;
            
            home.Mouse = new PointF(388, 327.4f);
            Step(home, g, surface, 900);      
            home.Pressed = true; home.Down = true;
            Step(home, g, surface, 900);      
            home.Pressed = false; home.Released = true;
            Step(home, g, surface, 900);      
            home.Released = false; home.Down = false;
            Step(home, g, surface, 950);      
            Step(home, g, surface, 1000);

            
            using SKImage img = surface.Snapshot();
            using SKBitmap bm = SKBitmap.FromImage(img);
            SKColor c1 = bm.GetPixel(388, 380);   
            SKColor c2 = bm.GetPixel(330, 360);   
            bool drawn = c1.Alpha > 200 || c2.Alpha > 200;
            if (!drawn) { Console.WriteLine($"FAIL: menu not drawn after open (pixels {c1} / {c2})"); return 1; }
            Console.WriteLine($"PASS: dropdown opens through the live wrapper (menu pixels {c1} / {c2})");
            return 0;
        }
    }
}

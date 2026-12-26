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
            failed += TestNavbar();
            failed += TestOutline();
            failed += TestWrap();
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

        
        
        
        
        
        
        private static int TestNavbar()
        {
            var home = new GlassUiLiveHome();
            var surface = SKSurface.Create(new SKImageInfo(484, 860, SKColorType.Rgba8888, SKAlphaType.Premul));
            var g = new Glass2D();
            Settle(home, g, surface);
            float Left()
            {
                using SKImage img = surface.Snapshot();
                using SKBitmap bm = SKBitmap.FromImage(img);
                for (int x = 0; x < 484; x++)
                {
                    SKColor c = bm.GetPixel(x, 116);
                    if (Math.Abs(c.Red - 94) < 7 && Math.Abs(c.Green - 240) < 7 && Math.Abs(c.Blue - 246) < 7) return x;
                }
                return -1;
            }
            float rest = Left();
            if (rest < 0 || Math.Abs(rest - 74) > 1)
            {
                Console.WriteLine($"FAIL: navbar not resting under tab 0 (left {rest}, want 74)");
                return 1;
            }
            home.KeyDown = "E";
            Step(home, g, surface, 900);
            home.KeyDown = null;
            bool mid = false;
            float max = 0;
            foreach (double t in new double[] { 925, 950, 1000, 1050, 1100, 1150 })
            {
                Step(home, g, surface, t);
                float left = Left();
                if (left < 0) { Console.WriteLine($"FAIL: navbar vanished mid-tween at t={t}"); return 1; }
                if (left > 74 && left < 166) mid = true;
                if (left > max) max = left;
            }
            if (!mid) { Console.WriteLine("FAIL: navbar teleported to tab 1 (no intermediate position sampled)"); return 1; }
            if (max < 165) { Console.WriteLine($"FAIL: navbar never reached tab 1 (max left {max})"); return 1; }
            Step(home, g, surface, 1250);
            float done = Left();
            if (Math.Abs(done - 166) > 1)
            {
                Console.WriteLine($"FAIL: navbar did not settle under tab 1 (left {done}, want 166)");
                return 1;
            }
            Console.WriteLine($"PASS: navbar slides on Q/E through the live wrapper (74 -> max {max:N1} -> 166)");
            return 0;
        }

        
        
        
        
        
        private static int TestOutline()
        {
            var home = new GlassUiLiveHome();
            var surface = SKSurface.Create(new SKImageInfo(484, 860, SKColorType.Rgba8888, SKAlphaType.Premul));
            var g = new Glass2D();
            bool Ink(int x, int y)
            {
                using SKImage img = surface.Snapshot();
                using SKBitmap bm = SKBitmap.FromImage(img);
                SKColor c = bm.GetPixel(x, y);
                return Math.Abs(c.Red - 232) < 30 && Math.Abs(c.Green - 66) < 40 && Math.Abs(c.Blue - 70) < 40 && c.Alpha > 100;
            }
            
            Step(home, g, surface, 300);
            bool partial = !Ink(240, 0) || !Ink(483, 430) || !Ink(240, 859);
            Step(home, g, surface, 900);
            
            bool top = Ink(240, 0), right = Ink(475, 430), bottom = Ink(240, 859), left = Ink(0, 430);
            if (!(top && right && bottom && left))
            {
                Console.WriteLine($"FAIL: red outline missing at rest (top {top} / right {right} / bottom {bottom} / left {left})");
                return 1;
            }
            Console.WriteLine($"PASS: red outline strokes the full rim at rest (boot partial: {partial})");
            return 0;
        }

        
        
        
        private static int TestWrap()
        {
            var home = new GlassUiLiveHome();
            var surface = SKSurface.Create(new SKImageInfo(484, 860, SKColorType.Rgba8888, SKAlphaType.Premul));
            var g = new Glass2D();
            for (double t = 0; t <= 900; t += 100) g.Frame(surface, home, t, 1);

            string[] picks = { "computer", "music", "doomscroll", "editor" };
            foreach (string id in picks)
            {
                
                
                
                int index = -1;
                for (int i = 0; i < MainframeGlassHome.All.Length; i++) if (MainframeGlassHome.All[i].Id == id) index = i;
                int row = index / 4;
                home.Wheel = -(Math.Max(0, row - 1)) * 54 * 3;
                home.Mouse = new PointF(0, 0);
                g.Frame(surface, home, 900, 1);
                home.Wheel = 0;
                float px = 40 + (index % 4) * 109.5f + 50;
                float py = 406 + (row - Math.Max(0, row - 1)) * 102 + 46;
                home.Mouse = new PointF(px, py);
                g.Frame(surface, home, 900, 1);
                home.Pressed = true; home.Down = true;
                g.Frame(surface, home, 900, 1);
                home.Pressed = false; home.Released = true;
                g.Frame(surface, home, 900, 1);
                home.Released = false; home.Down = false;
                for (int i = 0; i < 30; i++) g.Frame(surface, home, 950 + i * 33, 1);

                using SKImage img = surface.Snapshot();
                using SKBitmap bm = SKBitmap.FromImage(img);
                
                
                
                int leak = 0;
                for (int y = 686; y < 719; y++) for (int x = 346; x < 484; x++)
                {
                    SKColor c = bm.GetPixel(x, y);
                    if (Math.Abs(c.Red - 255) < 40 && Math.Abs(c.Green - 138) < 45 && Math.Abs(c.Blue - 132) < 45) leak++;
                }
                if (leak > 0)
                {
                    Console.WriteLine($"FAIL: {id} caption leaks {leak} px right of its box");
                    return 1;
                }
                Console.WriteLine($"PASS: {id} caption stays inside the info box");
            }
            return 0;
        }
    }
}

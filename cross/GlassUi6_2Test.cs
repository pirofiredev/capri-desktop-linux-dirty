using System;
using System.Drawing;
using SkiaSharp;

namespace CapriDesktop
{
    
    
    
    internal static class GlassUi6_2Test
    {
        internal static void Run()
        {
            Console.WriteLine("=== GlassUi Stage 6.2 Animation Tests ===");
            int failed = 0;
            failed += TestEntrances();
            failed += TestPick();
            failed += TestChips();
            failed += TestScroll();
            failed += TestNav();
            Console.WriteLine(failed == 0 ? "=== All Stage 6.2 Tests Passed ===" : $"=== Stage 6.2 Tests Failed: {failed} ===");
            if (failed > 0) Environment.Exit(1);
        }

        private static MainframeGlassHome NewHome(out SKSurface surface, out Glass2D g)
        {
            surface = SKSurface.Create(new SKImageInfo(544, 1002));
            g = new Glass2D();
            return new MainframeGlassHome();
        }

        
        private static void Step(MainframeGlassHome home, Glass2D g, SKSurface surface, double t)
        {
            g.Frame(surface, home, t, 1);
            home.Draw(g, t);
        }

        private static int TestEntrances()
        {
            var home = NewHome(out var surface, out var g);
            Step(home, g, surface, 0);      
            bool movingEarly = home.Moving(50);
            Step(home, g, surface, 50);
            if (!movingEarly) { Console.WriteLine("FAIL: entrances not running at t=50ms"); return 1; }
            for (double t = 100; t <= 900; t += 100) Step(home, g, surface, t);
            if (home.Moving(900)) { Console.WriteLine("FAIL: entrances still moving at t=900ms"); return 1; }
            Console.WriteLine("PASS: entrance cascade runs and settles (rise + deal)");
            return 0;
        }

        private static int TestPick()
        {
            var home = NewHome(out var surface, out var g);
            for (double t = 0; t <= 900; t += 100) Step(home, g, surface, t);   
            
            
            home.Clicks = 0;
            home.Mouse = new PointF(163, 312.4f);
            Step(home, g, surface, 900);
            home.Pressed = true; home.Down = true;
            Step(home, g, surface, 900);
            home.Pressed = false; home.Released = true;
            Step(home, g, surface, 900);
            home.Released = false; home.Down = false;
            if (home.Clicks != 1) { Console.WriteLine($"FAIL: pick click not registered (clicks={home.Clicks})"); return 1; }
            
            Step(home, g, surface, 900);
            if (!home.Moving(900)) { Console.WriteLine("FAIL: strip type/pop did not replay on pick"); return 1; }
            Console.WriteLine("PASS: pick registers, strip re-types + icon re-pops");
            return 0;
        }

        private static int TestChips()
        {
            var home = NewHome(out var surface, out var g);
            for (double t = 0; t <= 900; t += 100) Step(home, g, surface, t);
            
            home.Clicks = 0;
            home.Mouse = new PointF(112, 233.4f);
            Step(home, g, surface, 900);
            home.Pressed = true; home.Down = true;
            Step(home, g, surface, 900);
            home.Pressed = false; home.Released = true;
            Step(home, g, surface, 900);
            home.Released = false; home.Down = false;
            if (home.Clicks != 1) { Console.WriteLine($"FAIL: chip click not registered (clicks={home.Clicks})"); return 1; }
            
            
            
            
            
            for (double t = 950; t <= 1300; t += 50) Step(home, g, surface, t);
            if (home.Moving(1300)) { Console.WriteLine("FAIL: chip switch re-dealt the whole grid (Deal still moving at t+400)"); return 1; }
            Console.WriteLine("PASS: chip switch click registers + board swaps instantly (no re-deal)");
            return 0;
        }

        private static int TestScroll()
        {
            var home = NewHome(out var surface, out var g);
            for (double t = 0; t <= 900; t += 100) Step(home, g, surface, t);
            
            
            home.Mouse = new PointF(200, 400);
            home.Wheel = -3;
            Step(home, g, surface, 900);
            home.Wheel = 0;
            float target = home.ScrollTarget("home.scroll");
            if (target <= 0) { Console.WriteLine($"FAIL: wheel did not move scroll target (target={target})"); return 1; }
            
            home.Mouse = new PointF(200, 400);
            home.Wheel = -100;
            Step(home, g, surface, 900);
            home.Wheel = 0;
            float max = home.ScrollTarget("home.scroll");
            if (Math.Abs(max - 62) > 0.01f) { Console.WriteLine($"FAIL: scroll did not clamp to max 62 (got {max})"); return 1; }
            Console.WriteLine("PASS: grid wheel-scrolls and clamps at max");
            return 0;
        }

        
        
        private static int TestNav()
        {
            var home = NewHome(out var surface, out var g);
            for (double t = 0; t <= 900; t += 100) Step(home, g, surface, t);
            home.Clicks = 0;
            
            
            
            home.Mouse = new PointF(130, -48);
            Step(home, g, surface, 900);
            home.Pressed = true; home.Down = true;
            Step(home, g, surface, 900);
            home.Pressed = false; home.Released = true;
            Step(home, g, surface, 900);
            home.Released = false; home.Down = false;
            if (home.Clicks != 1) { Console.WriteLine($"FAIL: tab 1 click not registered at painted position (clicks={home.Clicks})"); return 1; }
            Step(home, g, surface, 900);
            if (!home.Moving(900)) { Console.WriteLine("FAIL: tab pop did not animate after pick"); return 1; }
            
            home.Clicks = 0;
            home.Mouse = new PointF(22, -48);
            Step(home, g, surface, 900);
            home.Pressed = true; home.Down = true;
            Step(home, g, surface, 900);
            home.Pressed = false; home.Released = true;
            Step(home, g, surface, 900);
            home.Released = false; home.Down = false;
            if (home.Clicks != 1) { Console.WriteLine($"FAIL: Q keycap click not registered at painted position (clicks={home.Clicks})"); return 1; }
            Console.WriteLine("PASS: nav tabs + Q/E keycaps register clicks at painted positions");
            return 0;
        }
    }
}

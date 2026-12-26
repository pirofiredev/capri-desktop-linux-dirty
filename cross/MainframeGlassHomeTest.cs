using System;
using System.Drawing;
using SkiaSharp;

namespace CapriDesktop
{
    internal static class MainframeGlassHomeTest
    {
        internal static void Run()
        {
            Console.WriteLine("=== MainframeGlassHome Phase 2 Tests ===");
            
            TestStaticRender();
            TestHoverAnimation();
            TestButtonClick();
            
            Console.WriteLine("=== All Phase 2 Tests Passed ===");
        }
        
        private static void TestStaticRender()
        {
            var home = new MainframeGlassHome();
            var surface = SKSurface.Create(new SKImageInfo(544, 1002));
            var canvas = new Glass2D();

            
            
            
            canvas.Frame(surface, home, 0, 1);
            home.Draw(canvas, 0);

            double t = 900;
            canvas.Frame(surface, home, t, 1);
            home.Draw(canvas, t);

            if (home.Moving(t)) throw new Exception("Still moving at t=900ms - entrances did not settle");

            Console.WriteLine("PASS: Static render (entrances settled by t=900ms)");
        }
        
        private static void TestHoverAnimation()
        {
            var home = new MainframeGlassHome();
            var surface = SKSurface.Create(new SKImageInfo(544, 1002));
            var canvas = new Glass2D();

            
            
            
            
            canvas.Frame(surface, home, 0, 1);
            home.Mouse = new PointF(51, 312.4f);
            home.Draw(canvas, 0);

            
            canvas.Frame(surface, home, 50, 1);
            home.Mouse = new PointF(51, 312.4f);
            home.Draw(canvas, 50);

            
            
            
            if (!home.Moving(50)) throw new Exception("Hover animation not running at t=50ms (Moving=false)");

            Console.WriteLine("PASS: Hover animation (tile 0 hover animating at t=50ms)");
        }

        private static void TestButtonClick()
        {
            var home = new MainframeGlassHome();
            var surface = SKSurface.Create(new SKImageInfo(544, 1002));
            var canvas = new Glass2D();

            
            
            home.Clicks = 0;

            
            canvas.Frame(surface, home, 0, 1);
            home.Mouse = new PointF(230.5f, 61.5f);
            home.Draw(canvas, 0);

            
            home.Mouse = new PointF(230.5f, 61.5f);
            home.Down = true;
            home.Pressed = true;
            home.Draw(canvas, 0);

            
            home.Mouse = new PointF(230.5f, 61.5f);
            home.Down = false;
            home.Released = true;
            home.Draw(canvas, 0);

            if (home.Clicks != 1) throw new Exception("TURN OFF click not registered: clicks=" + home.Clicks);

            Console.WriteLine("PASS: Button click (TURN OFF registered, clicks=1)");
        }
    }
}

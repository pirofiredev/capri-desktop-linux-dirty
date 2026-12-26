using System;
using System.Drawing;
using SkiaSharp;

namespace CapriDesktop
{
    
    internal static class GlassUiCoordinateTest
    {
        internal static void Run()
        {
            Console.WriteLine("=== GlassUi Coordinate Alignment Test ===");
            Console.WriteLine();

            var home = new GlassUiLiveHome();
            var surface = SKSurface.Create(new SKImageInfo(484, 860, SKColorType.Rgba8888, SKAlphaType.Premul));
            var g = new Glass2D();
            int failed = 0;

            
            Console.WriteLine("Testing tile centers based on DrawGrid coordinates:");
            Console.WriteLine("Grid starts at page (0, 266.4), tiles are 102x92, step is 112");
            Console.WriteLine();

            for (int i = 0; i < 12; i++)
            {
                int row = i / 4;
                int col = i % 4;

                
                float pageX = col * 112 + 51;  
                float pageY = 266.4f + row * 102 + 46;  

                
                float fullX = pageX + 68;
                float fullY = pageY + 270;

                
                float windowX = fullX - 48;
                float windowY = fullY - 130;

                Console.WriteLine($"Tile {i}: page ({pageX:F1}, {pageY:F1}) -> window ({windowX:F1}, {windowY:F1})");

                
                
                
                home.Clicks = 0;
                home.Mouse = new PointF(windowX, windowY);
                g.Frame(surface, home, 0, 1);

                
                home.Pressed = true;
                home.Down = true;

                g.Frame(surface, home, 0, 1);

                home.Pressed = false;
                home.Released = true;

                g.Frame(surface, home, 0, 1);

                home.Released = false;
                home.Down = false;

                bool ok = home.Clicks == 1;
                if (!ok) failed++;
                Console.WriteLine($"{(ok ? "PASS" : "FAIL")}: tile {i} click registered at window ({windowX:F1}, {windowY:F1})");
                Console.WriteLine();
            }

            Console.WriteLine(failed == 0 ? "=== All Coordinate Tests Passed (12/12) ===" : $"=== Coordinate Tests Failed: {failed} ===");
            if (failed > 0) Environment.Exit(1);
        }
    }
}

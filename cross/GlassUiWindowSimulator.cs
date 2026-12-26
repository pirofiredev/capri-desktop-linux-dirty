using System;
using System.Drawing;
using System.IO;
using SkiaSharp;

namespace CapriDesktop
{
    
    internal static class GlassUiWindowSimulator
    {
        internal static void Run()
        {
            Console.WriteLine("=== GlassUi Window Simulator ===");
            Console.WriteLine("Simulating interactive window with mouse movements and clicks...");
            Console.WriteLine();
            
            var home = new MainframeGlassHome();
            
            
            RenderFrame(home, "frame1_static.png", 0, new PointF(10, 10), false, false, false);
            Console.WriteLine("Frame 1: Static view (mouse at 10,10)");
            
            
            for (int i = 0; i < 4; i++)
            {
                float t = i * 50;
                RenderFrame(home, $"frame{2+i}_hover.png", t, new PointF(118, 536), false, false, false);
            }
            Console.WriteLine("Frames 2-5: Hovering over first tile (animation playing)");
            
            
            RenderFrame(home, "frame6_press.png", 200, new PointF(259, 319), true, true, false);
            Console.WriteLine("Frame 6: Pressing 'TURN OFF' button");
            
            
            RenderFrame(home, "frame7_click.png", 200, new PointF(259, 319), false, false, true);
            Console.WriteLine("Frame 7: Released - CLICK detected!");
            
            Console.WriteLine();
            Console.WriteLine("=== Simulation Complete ===");
            Console.WriteLine("Generated PNG frames showing:");
            Console.WriteLine("  - Static render");
            Console.WriteLine("  - Hover animation over tile");
            Console.WriteLine("  - Button press and click");
            Console.WriteLine();
            Console.WriteLine("Check the generated frame*.png files to see the interactive UI!");
        }
        
        private static void RenderFrame(MainframeGlassHome home, string filename, double now, PointF mouse, bool down, bool pressed, bool released)
        {
            int width = 544, height = 1002;
            var info = new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
            var surface = SKSurface.Create(info);
            if (surface == null) return;
            
            var g = new Glass2D();
            g.Frame(surface, home, now, 1);
            
            home.Mouse = mouse;
            home.Down = down;
            home.Pressed = pressed;
            home.Released = released;
            
            home.Draw(g, now);
            
            
            using (var image = surface.Snapshot())
            using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
            using (var stream = File.Create(filename))
            {
                data.SaveTo(stream);
            }
        }
    }
}

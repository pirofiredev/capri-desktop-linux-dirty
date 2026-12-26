using System;
using System.Drawing;
using SkiaSharp;

namespace CapriDesktop
{
    internal static class GlassUiTest
    {
        internal static void Run()
        {
            Console.WriteLine("=== GlassUi Phase 1 Tests ===");
            
            TestStateManagement();
            TestHitTesting();
            TestAnimations();
            TestButtonWidget();
            
            Console.WriteLine("=== All Phase 1 Tests Passed ===");
        }
        
        private static void TestStateManagement()
        {
            var ui = new GlassUi();
            var anim = new GlassAnim();
            var canvas = new Glass2D();
            
            
            ui.Begin(canvas, anim, 0);
            ui.Mouse = new PointF(50, 50);
            ui.Hit("test", new RectangleF(40, 40, 20, 20));
            ui.End();
            
            if (ui.Hot != "test") throw new Exception("Hot not set on hover");
            
            
            ui.Begin(canvas, anim, 0);
            ui.Mouse = new PointF(50, 50);
            ui.Down = true;
            ui.Pressed = true;
            ui.Hit("test", new RectangleF(40, 40, 20, 20));
            
            
            if (ui.Active != "test") throw new Exception("Active not set during press");
            
            ui.End();
            
            
            ui.Begin(canvas, anim, 0);
            ui.Mouse = new PointF(50, 50);
            ui.Released = true;
            bool clicked = ui.Hit("test", new RectangleF(40, 40, 20, 20));
            ui.End();
            
            if (!clicked) throw new Exception("Click not detected on release");
            
            Console.WriteLine("PASS: State management (Hot/Active/Click tracking)");
        }
        
        private static void TestHitTesting()
        {
            var ui = new GlassUi();
            var anim = new GlassAnim();
            var canvas = new Glass2D();
            
            ui.Begin(canvas, anim, 0);
            
            ui.Mouse = new PointF(50, 50);
            ui.Pressed = true;
            ui.Hit("inside", new RectangleF(40, 40, 20, 20));
            ui.Hit("outside", new RectangleF(0, 0, 10, 10));
            
            ui.End();
            
            if (ui.Hot != "inside") throw new Exception("Hit test failed: should detect inside widget");
            
            Console.WriteLine("PASS: Hit-testing (mouse in box detection)");
        }
        
        private static void TestAnimations()
        {
            var ui = new GlassUi();
            var anim = new GlassAnim();
            var canvas = new Glass2D();
            
            
            ui.Begin(canvas, anim, 0);
            ui.Mouse = new PointF(10, 10);
            ui.Hit("test", new RectangleF(40, 40, 20, 20));
            float baseline = ui.HoverT("test", 150);
            ui.End();
            
            Console.WriteLine("  Frame 1 (not hovering): HoverT=" + baseline);
            if (baseline != 0) throw new Exception("Baseline should be 0: " + baseline);
            
            
            ui.Begin(canvas, anim, 0);
            ui.Mouse = new PointF(50, 50);
            ui.Hit("test", new RectangleF(40, 40, 20, 20));
            ui.End();
            
            Console.WriteLine("  Frame 2 (hover start): Hot=" + ui.Hot + ", IsHot=" + ui.IsHot("test"));
            
            ui.Begin(canvas, anim, 0);
            float startT = ui.HoverT("test", 150);
            ui.End();
            
            Console.WriteLine("  Frame 2 (after HoverT): HoverT=" + startT);
            
            
            ui.Begin(canvas, anim, 50);
            ui.Mouse = new PointF(50, 50);
            ui.Hit("test", new RectangleF(40, 40, 20, 20));
            float hoverT = ui.HoverT("test", 150);
            ui.End();
            
            Console.WriteLine("  Frame 3 (t=50ms): HoverT=" + hoverT);
            
            if (hoverT <= 0 || hoverT >= 1) throw new Exception("Hover animation not progressing at 50ms: " + hoverT + " (started at " + startT + ")");
            
            Console.WriteLine("PASS: Animations (HoverT progresses: " + hoverT.ToString("0.00") + ")");
        }
        
        private static void TestButtonWidget()
        {
            var ui = new GlassUi();
            var anim = new GlassAnim();
            var surface = SKSurface.Create(new SKImageInfo(200, 100));
            var canvas = new Glass2D();
            var dummyScene = new DummyScene();
            
            canvas.Frame(surface, dummyScene, 0, 1);
            
            
            ui.Begin(canvas, anim, 0);
            ui.Mouse = new PointF(50, 25);
            ui.Button("btn", new RectangleF(20, 10, 0, 24), "TEST", GlassButton.KSmall);
            ui.End();
            
            
            ui.Begin(canvas, anim, 0);
            ui.Mouse = new PointF(50, 25);
            ui.Down = true;
            ui.Pressed = true;
            bool clicked = ui.Button("btn", new RectangleF(20, 10, 0, 24), "TEST", GlassButton.KSmall);
            ui.End();
            
            if (clicked) throw new Exception("Button shouldn't click on press, only on release");
            
            
            ui.Begin(canvas, anim, 0);
            ui.Mouse = new PointF(50, 25);
            ui.Down = false;
            ui.Released = true;
            clicked = ui.Button("btn", new RectangleF(20, 10, 0, 24), "TEST", GlassButton.KSmall);
            ui.End();
            
            if (!clicked) throw new Exception("Button click not detected on release");
            
            Console.WriteLine("PASS: Button widget (click detection works)");
        }
        
        private sealed class DummyScene : IGlassScene
        {
            public SizeF Size => new SizeF(200, 100);
            public void Draw(GlassCanvas g, double now) { }
            public bool Moving(double now) { return false; }
        }
    }
}

using System;
using System.Drawing;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Avalonia.Threading;
using SkiaSharp;

namespace CapriDesktop
{
    
    internal sealed class GlassUiLiveWindow : Window
    {
        private readonly GlassUiLiveHome home = new GlassUiLiveHome();
        private readonly GlassRenderPanel panel;
        private readonly DispatcherTimer timer;
        private PointF mousePos = new PointF(0, 0);
        private bool mouseDown = false;
        private bool mousePressed = false;
        private bool mouseReleased = false;
        private float mouseWheel = 0;
        
        public GlassUiLiveWindow()
        {
            Title = "GlassUi Live Test";
            Width = 484;
            Height = 860;
            CanResize = false;
            
            
            WindowDecorations = WindowDecorations.None;
            TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
            Background = null;
            
            panel = new GlassRenderPanel(this);
            Content = panel;
            
            
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += (s, e) => panel.InvalidateVisual();
            timer.Start();
            
            panel.PointerMoved += OnPointerMoved;
            panel.PointerPressed += OnPointerPressed;
            panel.PointerReleased += OnPointerReleased;
            panel.PointerWheelChanged += OnPointerWheel;
            
            Console.WriteLine("=== GlassUi Live Window ===");
            Console.WriteLine("Panel-only view (484×860) - no header or spine");
            Console.WriteLine("Mouse coordinates will be logged for debugging...");
        }
        
        private void OnPointerMoved(object sender, PointerEventArgs e)
        {
            var pos = e.GetPosition(panel);
            mousePos = new PointF((float)pos.X, (float)pos.Y);
        }
        
        private void OnPointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (e.GetCurrentPoint(panel).Properties.IsLeftButtonPressed)
            {
                mouseDown = true;
                mousePressed = true;
                
                float fullX = mousePos.X + 48;
                float fullY = mousePos.Y + 130;
                Console.WriteLine($"Click at window ({mousePos.X:F1}, {mousePos.Y:F1}) -> full ({fullX:F1}, {fullY:F1})");
                
                
                float pageX = fullX - 68;
                float pageY = fullY - 270;
                Console.WriteLine($"  -> page coords ({pageX:F1}, {pageY:F1})");
                
                
                if (pageY >= 266.4f && pageY < 266.4f + 3*102)
                {
                    int col = (int)(pageX / 112);
                    int row = (int)((pageY - 266.4f) / 102);
                    if (col >= 0 && col < 4 && row >= 0 && row < 3)
                    {
                        int tileIndex = row * 4 + col;
                        if (tileIndex < 12)
                        {
                            Console.WriteLine($"  -> Should hit tile {tileIndex} (row {row}, col {col})");
                        }
                    }
                }
            }
        }
        
        private void OnPointerReleased(object sender, PointerReleasedEventArgs e)
        {
            mouseDown = false;
            mouseReleased = true;
        }

        private void OnPointerWheel(object sender, PointerWheelEventArgs e)
        {
            
            float dy = (float)e.Delta.Y;
            mouseWheel += Math.Abs(dy) >= 1 ? Math.Sign(dy) : dy;
        }
        
        internal void RenderFrame(SKCanvas canvas, int width, int height, double now)
        {
            var info = new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var surface = SKSurface.Create(info);
            if (surface == null)
            {
                canvas.Clear(new SKColor(40, 10, 16));
                return;
            }
            
            
            surface.Canvas.Clear(SKColors.Transparent);
            
            
            home.Mouse = mousePos;
            home.Down = mouseDown;
            home.Pressed = mousePressed;
            home.Released = mouseReleased;
            home.Wheel = mouseWheel;
            mouseWheel = 0;
            
            var g = new Glass2D();
            g.Frame(surface, home, now, 1);
            
            mousePressed = false;
            mouseReleased = false;
            
            using var image = surface.Snapshot();
            canvas.DrawImage(image, 0, 0);
        }

        private sealed class GlassRenderPanel : Control
        {
            private readonly GlassUiLiveWindow window;
            
            public GlassRenderPanel(GlassUiLiveWindow window)
            {
                this.window = window;
                ClipToBounds = true;
            }
            
            public override void Render(DrawingContext context)
            {
                context.Custom(new GlassDrawOp(window, Bounds));
            }
            
            private sealed class GlassDrawOp : ICustomDrawOperation
            {
                private readonly GlassUiLiveWindow window;
                private readonly Rect bounds;
                
                public GlassDrawOp(GlassUiLiveWindow window, Rect bounds)
                {
                    this.window = window;
                    this.bounds = bounds;
                }
                
                public Rect Bounds => bounds;
                public void Dispose() { }
                public bool Equals(ICustomDrawOperation other) => false;
                public bool HitTest(Avalonia.Point p) => bounds.Contains(p);
                
                public void Render(ImmediateDrawingContext context)
                {
                    var leaseFeature = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();
                    if (leaseFeature == null) return;
                    
                    using var lease = leaseFeature.Lease();
                    var canvas = lease.SkCanvas;
                    window.RenderFrame(canvas, (int)bounds.Width, (int)bounds.Height, Environment.TickCount);
                }
            }
        }
    }
    
    internal sealed class GlassUiLiveApp : Avalonia.Application
    {
        public override void Initialize()
        {
            Styles.Add(new Avalonia.Themes.Fluent.FluentTheme());
            RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
        }
        
        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new GlassUiLiveWindow();
            }
            base.OnFrameworkInitializationCompleted();
        }
    }
    
    internal static class GlassUiLiveRunner
    {
        internal static int Run()
        {
            return AppBuilder.Configure<GlassUiLiveApp>()
                .UsePlatformDetect()
                .LogToTrace()
                .StartWithClassicDesktopLifetime(new string[0]);
        }
    }
}



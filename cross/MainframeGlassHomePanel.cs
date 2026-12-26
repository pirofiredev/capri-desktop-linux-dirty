using System;
using System.Drawing;

namespace CapriDesktop
{
    
    
    internal sealed class GlassUiLiveHome : IGlassScene
    {
        private readonly MainframeGlassHome home = new MainframeGlassHome();
        
        public SizeF Size => new SizeF(484, 860);
        
        internal PointF Mouse { get; set; }
        internal bool Down { get; set; }
        internal bool Pressed { get; set; }
        internal bool Released { get; set; }
        internal float Wheel { get; set; }

        
        internal string KeyDown { get { return home.KeyDown; } set { home.KeyDown = value; } }

        
        internal int Clicks { get { return home.Clicks; } set { home.Clicks = value; } }
        
        public void Draw(GlassCanvas g, double now)
        {
            home.Mouse = new PointF(Mouse.X - 20, Mouse.Y - 140);
            home.Down = Down;
            home.Pressed = Pressed;
            home.Released = Released;
            home.Wheel = Wheel;
            
            
            var panelPath = GlassPath.Poly(0, 0, 462, 0, 484, 22, 484, 336, 476, 344, 476, 840, 456, 860, 0, 860);
            g.PushClip(panelPath);

            
            
            
            
            g.Fill(panelPath, Color.FromArgb(255, 24, 10, 16));

            
            g.Save();
            g.Translate(-48, -130);
            
            home.Draw(g, now);
            
            g.Restore();
            g.Pop();
        }
        
        public bool Moving(double now) => home.Moving(now);
    }
}

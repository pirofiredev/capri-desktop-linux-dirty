using System;
using System.Drawing;

namespace CapriDesktop
{
    // Stage 4: Minimal Glass menu scene for renderer verification.
    // Static-only: exercises gradients, paths, text, strokes without input/animation.
    internal sealed class GlassMenuFixture : IGlassScene
    {
        public SizeF Size => new SizeF(400, 300);

        public void Draw(GlassCanvas g, double now)
        {
            // Card background: Wine -> Base gradient at 135deg
            RectangleF card = new RectangleF(20, 20, 360, 260);
            GlassGradient bg = GlassGradient.Linear(135, 
                new GlassStop(0, GlassLook.Wine), 
                new GlassStop(1, GlassLook.Base));
            g.Fill(card, bg, card);

            // Border: 1px inset in Border color
            g.Inset(card, GlassLook.Border, 1);

            // Title text
            GlassFont title = new GlassFont(GlassFace.Title, 700, 24, 0, 32, true);
            g.Text("GLASS MENU", title, GlassLook.Ink, 40, 50);

            // Menu items (3 options)
            float itemY = 100;
            float itemH = 50;
            for (int i = 0; i < 3; i++)
            {
                DrawMenuItem(g, 40, itemY, 320, itemH, i + 1);
                itemY += itemH + 10;
            }
        }

        private void DrawMenuItem(GlassCanvas g, float x, float y, float w, float h, int index)
        {
            RectangleF box = new RectangleF(x, y, w, h);

            // Item background: subtle Well color
            g.Fill(box, GlassLook.Well);

            // Icon: simple circle (12px radius at 24px viewBox, scaled to 24px actual)
            float iconX = x + 12;
            float iconY = y + h / 2;
            GlassPath icon = GlassPath.Ellipse(new RectangleF(iconX - 8, iconY - 8, 16, 16));
            g.Fill(icon, GlassLook.Coral);

            // Label text
            GlassFont label = new GlassFont(GlassFace.Rajdhani, 500, 18, 0, 24, false);
            g.Text("Option " + index, label, GlassLook.Ink, x + 40, y + (h - 24) / 2);

            // Border
            g.Inset(box, GlassLook.Faint, 1);
        }

        public bool Moving(double now) => false;
    }
}

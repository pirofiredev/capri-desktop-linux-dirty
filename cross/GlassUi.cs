using System;
using System.Collections.Generic;
using System.Drawing;

namespace CapriDesktop
{
    internal enum GlassButton { K, KSmall, KGhost, KRed, KRedWide, Ob, ObSmall, Link, Cta, CtaSmall }

    internal sealed class GlassUi
    {
        internal static readonly Color Ink = Color.FromArgb(255, 138, 132);
        internal static readonly Color Red = Color.FromArgb(255, 95, 88);
        internal static readonly Color Cyan = Color.FromArgb(94, 240, 246);
        internal static readonly Color Salmon = Color.FromArgb(245, 128, 120);
        private static readonly Color SalmonHot = Color.FromArgb(255, 179, 172);
        internal static readonly Color ButtonRim = A(.85f, 232, 66, 70);
        private static readonly Color Soft = Color.FromArgb(201, 116, 111);
        private static readonly Color Deep = Color.FromArgb(22, 10, 14);
        private static readonly Color Rim = Color.FromArgb(232, 66, 70);

        private static readonly GlassFont fK = new GlassFont(GlassFace.Title, 700, 11, .12f, 11, true);
        private static readonly GlassFont fKSmall = new GlassFont(GlassFace.Title, 700, 10, .12f, 10, true);
        private static readonly GlassFont fNav = new GlassFont(GlassFace.Rajdhani, 700, 12, .16f, 12, false);
        private static readonly GlassFont fTag = new GlassFont(GlassFace.Rajdhani, 700, 10, .16f, 10, false);
        private static readonly GlassFont fName = new GlassFont(GlassFace.Rajdhani, 700, 10.5f, .08f, 12.075f, true);
        private static readonly GlassFont fChip = new GlassFont(GlassFace.Rajdhani, 700, 11, .14f, 11, false);

        private static readonly GlassGradient itemStripes = GlassGradient.Stripes(135, Color.FromArgb(23, 255, 95, 88), 2, 7);
        private static readonly GlassGradient itemStripesOn = GlassGradient.Stripes(135, Color.FromArgb(18, 94, 240, 246), 2, 7);
        private static readonly GlassGradient itemFade = GlassGradient.Linear(180, new GlassStop(0, Color.FromArgb(97, 110, 22, 34)), new GlassStop(1, Color.FromArgb(128, 40, 8, 14)));
        private static readonly GlassGradient itemFadeOn = GlassGradient.Linear(180, new GlassStop(0, Color.FromArgb(128, 60, 30, 44)), new GlassStop(1, Color.FromArgb(153, 20, 8, 14)));
        private static readonly GlassGradient sheen = GlassGradient.Linear(100, new GlassStop(0, Color.FromArgb(0, 94, 240, 246)), new GlassStop(.5f, Color.FromArgb(77, 94, 240, 246)), new GlassStop(1, Color.FromArgb(0, 94, 240, 246)));

        private readonly Dictionary<string, GlassPath> paths = new Dictionary<string, GlassPath>(StringComparer.Ordinal);
        private readonly Dictionary<string, bool> flags = new Dictionary<string, bool>(StringComparer.Ordinal);
        private readonly List<string> order = new List<string>();
        private List<string> previous = new List<string>();
        private string nextHot;
        private bool nextClickable;
        private PointF lastMouse = new PointF(-10000, -10000);

        internal GlassCanvas G;
        internal GlassAnim Anim;
        internal double Now;
        internal PointF Mouse;
        internal PointF RawMouse = new PointF(-10000, -10000);
        internal bool Down, Pressed, Released;
        internal string Hot, Active, Focus;

        private const int KindButton = 0, KindStep = 3;

        internal static bool Full { get { return GlassMotion.Effective == GlassMotionMode.Full; } }

        internal void Begin(GlassCanvas canvas, GlassAnim anim, double now)
        {
            G = canvas;
            Anim = anim;
            Now = now;
            order.Clear();
            nextHot = null;
            nextClickable = false;
            RawMouse = Mouse;
        }

        internal void End()
        {
            if (Pressed && Active != null && Active != nextHot) Active = nextHot;
            if (Released || !Down) Active = null;
            lastMouse = RawMouse;
            if (nextHot != Hot)
            {
                Hot = nextHot;
            }
            Pressed = Released = false;
            previous = new List<string>(order);
        }

        private static Color A(float alpha, int r, int g, int b)
        {
            return Color.FromArgb((int)(alpha * 255 + .5f), r, g, b);
        }

        private bool Over(RectangleF box)
        {
            return box.Contains(Mouse);
        }

        private bool Candidate(string id, RectangleF box, bool clickable)
        {
            if (!Over(box)) return false;
            nextHot = id;
            nextClickable = clickable;
            return true;
        }

        private bool Interact(string id, RectangleF box, bool focusable, int kind)
        {
            if (focusable) order.Add(id);
            Candidate(id, box, true);
            bool click = false;
            if (Pressed && Hot == id)
            {
                Active = id;
                if (focusable) Focus = id;
            }
            if (Released && Active == id)
            {
                if (Hot == id) click = true;
                Active = null;
            }
            return click;
        }

        private float PressOf(string id, bool active)
        {
            return Anim.Value(id + ".p", active ? 1f : 0f, active ? 60 : 240, GlassEase.Back, GlassKind.Move, Now);
        }

        internal bool Hit(string id, RectangleF box)
        {
            return Interact(id, box, true, KindButton);
        }

        internal bool IsHot(string id)
        {
            return id != null && id == Hot;
        }

        internal bool IsDown(string id)
        {
            return id != null && id == Active;
        }

        internal float HoverT(string id, float ms)
        {
            return Anim.Value(id + ".h", IsHot(id) ? 1f : 0f, ms, GlassEase.Out, GlassKind.Look, Now);
        }

        internal float PressT(string id)
        {
            return PressOf(id, IsDown(id) && IsHot(id));
        }

        private bool Pressing(string id)
        {
            return IsDown(id) && IsHot(id);
        }

        private void PressScale(string id, RectangleF box, float amount, float lift)
        {
            float p = Full ? PressOf(id, Pressing(id)) : 0;
            float s = 1 - amount * p;
            float lifted = lift == 0 || !Full ? 0 : lift * (1 - p) * Anim.Value(id + ".l", IsHot(id) ? 1f : 0f, 240, GlassEase.Back, GlassKind.Move, Now);
            G.Save();
            if (lifted != 0) G.Translate(0, lifted);
            if (s != 1) G.ScaleAt(s, s, box.X + box.Width / 2, box.Y + box.Height / 2);
        }

        private float Measure(string text, GlassFont font)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            return G.Measure(text, font, 100000, 1).Width;
        }

        private GlassPath Shape(string kind, float w, float h, float c)
        {
            string key = kind + "|" + w.ToString("0.##") + "|" + h.ToString("0.##") + "|" + c.ToString("0.##");
            GlassPath path;
            if (paths.TryGetValue(key, out path)) return path;
            RectangleF r = new RectangleF(0, 0, w, h);
            switch (kind)
            {
                case "cut": path = GlassPath.CutBottomRight(r, c); break;
                case "rim": path = GlassPath.RimBottomRight(r, c, 1); break;
                default: path = GlassPath.Rect(r); break;
            }
            if (paths.Count > 400) paths.Clear();
            paths[key] = path;
            return path;
        }

        private Color Tween(string key, Color target, float ms)
        {
            return Anim.Value(key, target, ms, GlassEase.Out, GlassKind.Look, Now);
        }

        private bool Flag(string key, bool value)
        {
            bool old;
            bool had = flags.TryGetValue(key, out old);
            flags[key] = value;
            return had && old != value;
        }

        internal bool Button(string id, RectangleF box, string text, GlassButton style)
        {
            bool small = style == GlassButton.KSmall;
            GlassFont font = small ? fKSmall : fK;
            float pad = small ? 9 : 12;
            float h = box.Height;
            if (h <= 0) h = small ? 24 : 30;
            
            bool hasArrow = text != null && text.EndsWith(">", StringComparison.Ordinal);
            if (box.Width <= 0)
            {
                string measure = hasArrow ? text.Substring(0, text.Length - 1).TrimEnd() : text;
                box = new RectangleF(box.X, box.Y, (float)Math.Ceiling(Measure(measure, font)) + pad * 2 + (hasArrow ? 12 : 0), h);
            }

            bool click = Interact(id, box, true, KindButton);
            bool hot = IsHot(id);
            Color fill = Tween(id + ".f", hot ? A(.18f, 232, 66, 70) : A(0, 232, 66, 70), 150);
            Color ink = Tween(id + ".i", hot ? SalmonHot : Salmon, 150);
            Color rim = ButtonRim;

            PressScale(id, box, 1 - .94f, 0);
            G.Save();
            G.Translate(box.X, box.Y);
            G.Fill(Shape("cut", box.Width, h, 7), fill);
            G.Fill(Shape("rim", box.Width, h, 7), rim);
            G.Restore();

            string drawText = hasArrow ? text.Substring(0, text.Length - 1).TrimEnd() : text;
            float tw = Measure(drawText, font) + (hasArrow ? 12 : 0);
            float x = box.X + (box.Width - tw) / 2;
            if (!string.IsNullOrEmpty(drawText))
            {
                G.Text(drawText, font, ink, new RectangleF(x, box.Y + (h - font.Line) / 2, box.Width, font.Line), GlassAlign.Left, 1, false);
            }
            if (hasArrow)
            {
                try
                {
                    GlassIconsPort.Plain(G, "chevron-right", new RectangleF(x + tw - 6, box.Y + (h - 9) / 2, 6, 9), ink);
                }
                catch (KeyNotFoundException) { }
            }
            G.Restore();
            return click;
        }

        internal bool Tab(string id, RectangleF box, string icon, string text, bool on)
        {
            bool click = Hit(id, box);
            bool hot = IsHot(id);
            Color ink = Tween(id + ".i", on ? Cyan : (hot ? Color.FromArgb(255, 156, 150) : Red), 150);
            if (Flag(id + ".on", on) && on) Anim.Play(id + ".pop", Now);

            float lift = Full ? -2 * Anim.Value(id + ".l", hot ? 1f : 0f, 240, GlassEase.Back, GlassKind.Move, Now) : 0;
            float press = Full ? PressOf(id, Pressing(id)) : 0;
            float pop = 1;
            float t = Anim.Run(id + ".pop", 0, 320, Now);
            if (t >= 0 && t < 1 && Full)
            {
                pop = .6f + (1 - .6f) * GlassEase.Out.At(t);
            }

            RectangleF ib = new RectangleF(box.X + (box.Width - 20) / 2, box.Y + 8, 20, 20);
            G.Save();
            G.Translate(0, lift * (1 - press) + press);
            float s = pop * (1 - (1 - .9f) * press);
            if (s != 1) G.ScaleAt(s, s, ib.X + 10, ib.Y + 10);
            try
            {
                GlassIconsPort.Plain(G, icon, ib, ink);
            }
            catch (KeyNotFoundException) { }
            G.Restore();
            G.Text(text, fNav, ink, new RectangleF(box.X, box.Y + 32, box.Width, 12), GlassAlign.Center, 1, false);
            return click;
        }

        internal bool Tile(string id, RectangleF box, string icon, GlassHue hue, string tag, string name, bool picked)
        {
            bool click = Interact(id, box, true, KindStep);
            bool hot = IsHot(id);
            if (Flag(id + ".on", picked) && picked)
            {
                Anim.Play(id + ".lock", Now);
                Anim.Play(id + ".sheen", Now);
            }

            float hover = Anim.Value(id + ".g", hot ? 1f : 0f, 200, GlassEase.Out, GlassKind.Move, Now);
            float rim = Anim.Value(id + ".rim", hot ? 1f : 0f, 150, GlassEase.Out, GlassKind.Look, Now);

            PressScale(id, box, 1 - .965f, -2);
            ItemBack(box, picked, rim);
            GlassIconsPort.Glow(G, box, hue, .5f + (.85f - .5f) * hover);

            float lift = Full ? -2 * Anim.Value(id + ".il", hot ? 1f : 0f, 240, GlassEase.Back, GlassKind.Move, Now) : 0;
            try
            {
                GlassIconsPort.Rich(G, icon, new RectangleF(box.X + (box.Width - 38) / 2, box.Y + 17 + lift, 38, 38), hue, .8f);
            }
            catch (KeyNotFoundException) { }

            if (!string.IsNullOrEmpty(tag))
            {
                G.Text(tag, fTag, HueColour(hue), new RectangleF(box.X + 7, box.Y + 7, box.Width - 14, 10), GlassAlign.Left, 1, false);
            }

            if (!string.IsNullOrEmpty(name))
            {
                float nh = G.Measure(name, fName, box.Width - 8, 2).Height;
                if (nh < fName.Line) nh = fName.Line;
                G.Text(name, fName, Ink, new RectangleF(box.X + 4, box.Bottom - 7 - nh, box.Width - 8, nh), GlassAlign.Center, 2, false);
            }

            if (picked)
            {
                float st = Anim.Run(id + ".sheen", 0, 480, Now);
                if (st >= 0 && st < 1 && Full)
                {
                    float sw = box.Width * .45f;
                    float x = box.X + box.Width * (-.5f) + (box.Width * 3.45f) * GlassEase.Out.At(st);
                    G.PushClip(box);
                    G.Fill(new RectangleF(x, box.Y, sw, box.Height), sheen, new RectangleF(x, box.Y, sw, box.Height));
                    G.Pop();
                }

                float lt = Anim.Run(id + ".lock", 0, Full ? 280 : 160, Now);
                float opacity = lt >= 0 && lt < 1 ? (Full ? 1 : GlassEase.Out.At(lt)) : 1;
                float scale = lt >= 0 && lt < 1 && Full ? 1.16f - .16f * GlassEase.Out.At(lt) : 1;

                RectangleF br = new RectangleF(box.X - 5, box.Y - 5, box.Width + 10, box.Height + 10);
                G.PushOpacity(opacity);
                G.Save();
                if (scale != 1) G.ScaleAt(scale, scale, br.X + br.Width / 2, br.Y + br.Height / 2);
                Brackets(br, Cyan);
                G.Restore();
                G.Pop();
            }

            G.Restore();
            return click;
        }

        private void ItemBack(RectangleF box, bool on, float hover)
        {
            G.Fill(box, on ? itemFadeOn : itemFade, box);
            G.Fill(box, on ? itemStripesOn : itemStripes, box);
            Color rim = on ? A(.55f, 94, 240, 246) : Color.FromArgb((int)((.3f + .6f * hover) * 255), 255, 95, 88);
            G.Inset(box, rim, 1);
        }

        private void Brackets(RectangleF b, Color c)
        {
            float l = 12, w = 2;
            G.Fill(new RectangleF(b.Left, b.Top, l, w), c);
            G.Fill(new RectangleF(b.Left, b.Top, w, l), c);
            G.Fill(new RectangleF(b.Right - l, b.Top, l, w), c);
            G.Fill(new RectangleF(b.Right - w, b.Top, w, l), c);
            G.Fill(new RectangleF(b.Left, b.Bottom - w, l, w), c);
            G.Fill(new RectangleF(b.Left, b.Bottom - l, w, l), c);
            G.Fill(new RectangleF(b.Right - l, b.Bottom - w, l, w), c);
            G.Fill(new RectangleF(b.Right - w, b.Bottom - l, w, l), c);
        }

        private static Color HueColour(GlassHue hue)
        {
            switch (hue)
            {
                case GlassHue.Cyan: return Cyan;
                case GlassHue.Gold: return Color.FromArgb(244, 214, 70);
                case GlassHue.Blue: return Color.FromArgb(56, 176, 255);
                case GlassHue.Pink: return Color.FromArgb(255, 79, 156);
                default: return Color.FromArgb(255, 93, 102);
            }
        }
    }
}

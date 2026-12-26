using System;
using System.Collections.Generic;
using System.Drawing;

namespace CapriDesktop
{
    internal enum GlassButton { K, KSmall, KGhost, KRed, KRedWide, Ob, ObSmall, Link, Cta, CtaSmall }

    
    internal struct GlassKeyEvent
    {
        internal string Key;
        internal char Char;
        internal bool IsChar;
    }

    internal sealed class GlassUi
    {
        internal static readonly Color Ink = Color.FromArgb(255, 138, 132);
        internal static readonly Color Red = Color.FromArgb(255, 95, 88);
        internal static readonly Color Cyan = Color.FromArgb(94, 240, 246);
        internal static readonly Color Salmon = Color.FromArgb(245, 128, 120);
        internal static readonly Color Gold = Color.FromArgb(244, 214, 70);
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
        private static readonly GlassFont fLink = new GlassFont(GlassFace.Mono, 400, 12, 0, 14.4f, false);
        private static readonly GlassFont fCta = new GlassFont(GlassFace.Rajdhani, 700, 16, .16f, 16, false);
        private static readonly GlassFont fCtaSmall = new GlassFont(GlassFace.Rajdhani, 700, 14, .16f, 14, false);
        private static readonly GlassFont fKey = new GlassFont(GlassFace.Rajdhani, 700, 11, .06f, 11, false);
        private static readonly GlassFont fDrop = new GlassFont(GlassFace.Rajdhani, 700, 13, .12f, 13, true);

        private static readonly GlassGradient itemStripes = GlassGradient.Stripes(135, Color.FromArgb(23, 255, 95, 88), 2, 7);
        private static readonly GlassGradient itemStripesOn = GlassGradient.Stripes(135, Color.FromArgb(18, 94, 240, 246), 2, 7);
        private static readonly GlassGradient itemFade = GlassGradient.Linear(180, new GlassStop(0, Color.FromArgb(97, 110, 22, 34)), new GlassStop(1, Color.FromArgb(128, 40, 8, 14)));
        private static readonly GlassGradient itemFadeOn = GlassGradient.Linear(180, new GlassStop(0, Color.FromArgb(128, 60, 30, 44)), new GlassStop(1, Color.FromArgb(153, 20, 8, 14)));
        private static readonly GlassGradient sheen = GlassGradient.Linear(100, new GlassStop(0, Color.FromArgb(0, 94, 240, 246)), new GlassStop(.5f, Color.FromArgb(77, 94, 240, 246)), new GlassStop(1, Color.FromArgb(0, 94, 240, 246)));
        private static readonly GlassGradient charge = GlassGradient.Linear(90, new GlassStop(0, Color.FromArgb(0, 255, 255, 255)), new GlassStop(.5f, Color.FromArgb(153, 255, 255, 255)), new GlassStop(1, Color.FromArgb(0, 255, 255, 255)));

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
        internal bool Down, Pressed, Released, DoubleClick;
        internal float Wheel;
        internal string Hot, Active, Focus;
        internal bool Booting;
        internal float ScrollAlpha = 1;

        
        
        internal string KeyDown;
        internal readonly List<GlassKeyEvent> Events = new List<GlassKeyEvent>();
        internal bool KeyboardUsed;
        internal string Typed;

        private int focusStep;
        private string lastFocus;
        private bool focusChanged;
        private readonly Dictionary<string, int> kinds = new Dictionary<string, int>(StringComparer.Ordinal);

        private const int KindButton = 0, KindStep = 3;

        
        private sealed class GlassScrollState
        {
            internal float Target, Max, View, Content;
            internal RectangleF Box;
            internal bool Dragging, Snap;
            internal float DragFrom, DragStart;
        }
        private readonly Dictionary<string, GlassScrollState> scrolls = new Dictionary<string, GlassScrollState>(StringComparer.Ordinal);
        private readonly List<string> scrollStack = new List<string>();
        private struct GlassClip { internal RectangleF Box; internal float X, Y; }
        private readonly List<GlassClip> clips = new List<GlassClip>();
        private RectangleF clip = new RectangleF(-100000, -100000, 200000, 200000);
        private float offsetX, offsetY;

        internal static bool Full { get { return GlassMotion.Effective == GlassMotionMode.Full; } }

        internal void Begin(GlassCanvas canvas, GlassAnim anim, double now)
        {
            G = canvas;
            Anim = anim;
            Now = now;
            order.Clear();
            kinds.Clear();
            overlays.Clear();
            nextHot = null;
            nextClickable = false;
            RawMouse = Mouse;
            closeMenu = null;
            if (focusStep != 0 && previous.Count > 0)
            {
                int at = Focus == null ? -1 : previous.IndexOf(Focus);
                int n = previous.Count;
                at = at < 0 ? (focusStep > 0 ? 0 : n - 1) : ((at + focusStep) % n + n) % n;
                Focus = previous[at];
                KeyboardUsed = true;
            }
            focusStep = 0;
            if (Pressed) { KeyboardUsed = false; DoubleClick = DoubleClick && Pressed; }
            if (Events.Count != 0) KeyboardUsed = true;
            focusChanged = Focus != lastFocus;
            lastFocus = Focus;
        }

        internal void End()
        {
            FlushOverlays();
            if (closeMenu != null && openMenu == closeMenu) openMenu = null;
            closeMenu = null;
            if (Pressed && Active != null && Active != nextHot) Active = nextHot;
            if (Released || !Down) Active = null;
            lastMouse = RawMouse;
            if (nextHot != Hot)
            {
                Hot = nextHot;
            }
            if (Pressed) DoubleClick = false;
            Pressed = Released = false;
            Wheel = 0;
            KeyDown = null;
            Typed = null;
            Events.Clear();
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
            
            if (openMenu != null && id != openMenu && !id.StartsWith(openMenu + ".", StringComparison.Ordinal)) return false;
            if (!Over(box)) return false;
            nextHot = id;
            nextClickable = clickable;
            return true;
        }

        private bool Interact(string id, RectangleF box, bool focusable, int kind)
        {
            if (focusable) { order.Add(id); kinds[id] = kind; }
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
            
            if (focusable && Focus == id)
            {
                for (int i = 0; i < Events.Count; i++)
                {
                    GlassKeyEvent e = Events[i];
                    if (e.IsChar) continue;
                    if (kind == KindButton && (e.Key == "Enter" || e.Key == "Space")) click = true;
                    else if (kind == KindStep)
                    {
                        if (e.Key == "Left" || e.Key == "Up") Move(-1);
                        else if (e.Key == "Right" || e.Key == "Down") Move(1);
                        else if (e.Key == "Enter" || e.Key == "Space") click = true;
                    }
                }
            }
            return click;
        }

        
        internal void Move(int step) { focusStep = step; }

        
        internal bool Escape()
        {
            
            if (openMenu != null) { StartFold(openMenu, lastMenu, lastOptions, lastCurrent, lastHot, false); return true; }
            return false;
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
            return ButtonCore(id, box, text, style, null, false);
        }

        internal bool Button(string id, RectangleF box, string text, GlassButton style, string keyCap, bool lit)
        {
            return ButtonCore(id, box, text, style, keyCap, lit);
        }

        private bool ButtonCore(string id, RectangleF box, string text, GlassButton style, string keyCap, bool lit)
        {
            switch (style)
            {
                case GlassButton.Link: return LinkCore(id, box, text);
                case GlassButton.Cta:
                case GlassButton.CtaSmall: return CtaCore(id, box, text, style == GlassButton.CtaSmall, keyCap, lit);
                default: return OldButtonBody(id, ref box, text, style);
            }
        }

        
        
        private bool OldButtonBody(string id, ref RectangleF box, string text, GlassButton style)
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

        

        internal void BeginPose(GlassPose pose, RectangleF box)
        {
            float cx = box.X + box.Width / 2, cy = box.Y + box.Height / 2;
            G.PushOpacity(pose.Opacity);
            G.Save();
            G.Translate(pose.X, pose.Y);
            if (pose.ScaleX != 1 || pose.ScaleY != 1) G.ScaleAt(pose.ScaleX, pose.ScaleY, cx, cy);
            if (pose.Rotation != 0) G.RotateAt(pose.Rotation, cx, cy);
            if (pose.SkewX != 0) G.SkewAt(pose.SkewX, 0, cx, cy);
        }

        internal void EndPose()
        {
            G.Restore();
            G.Pop();
        }

        

        private readonly List<string> grabs = new List<string>();

        private bool OverClip(RectangleF box) { return box.Contains(Mouse) && clip.Contains(new PointF(Mouse.X + offsetX, Mouse.Y + offsetY)); }

        internal float BeginScroll(string id, RectangleF box, float contentHeight)
        {
            GlassScrollState s;
            if (!scrolls.TryGetValue(id, out s)) scrolls[id] = s = new GlassScrollState();
            s.Box = box;
            s.Content = contentHeight;
            s.View = box.Height;
            s.Max = Math.Max(0, contentHeight - box.Height);
            bool inside = OverClip(box);
            if (inside && Wheel != 0) s.Target -= Wheel * 54;
            s.Target = Math.Max(0, Math.Min(s.Max, s.Target));
            float offset = Anim.Value(id + ".sc", s.Target, s.Snap ? 0 : 140, GlassEase.Out, GlassKind.Move, Now);
            s.Snap = false;
            offset = Math.Max(0, Math.Min(s.Max, offset));
            GlassClip c = new GlassClip();
            c.Box = clip;
            c.X = offsetX;
            c.Y = offsetY;
            clips.Add(c);
            RectangleF outer = new RectangleF(box.X + offsetX, box.Y + offsetY, box.Width, box.Height);
            G.Save();
            G.PushClip(box);
            G.Translate(box.X, box.Y - offset);
            offsetX += box.X;
            offsetY += box.Y - offset;
            clip = RectangleF.Intersect(clip, outer);
            if (clip.IsEmpty) clip = new RectangleF(-100000, -100000, 0, 0);
            Mouse = new PointF(Mouse.X - box.X, Mouse.Y - box.Y + offset);
            scrollStack.Add(id);
            return offset;
        }

        internal void EndScroll()
        {
            if (scrollStack.Count == 0) return;
            string id = scrollStack[scrollStack.Count - 1];
            scrollStack.RemoveAt(scrollStack.Count - 1);
            GlassScrollState s = scrolls[id];
            GlassClip c = clips[clips.Count - 1];
            clips.RemoveAt(clips.Count - 1);
            clip = c.Box;
            float offset = offsetY - c.Y - s.Box.Y;
            offset = -offset;
            offsetX = c.X;
            offsetY = c.Y;
            Mouse = new PointF(Mouse.X + s.Box.X, Mouse.Y + s.Box.Y - offset);
            G.Pop();
            G.Restore();
            if (s.Max > 0)
            {
                float th = Math.Max(24, s.View * s.View / s.Content);
                float ty0 = s.Box.Y + (s.View - th) * (offset / s.Max);
                RectangleF thumb = new RectangleF(s.Box.Right - 4, ty0, 4, th);
                RectangleF grab = new RectangleF(s.Box.Right - 12, s.Box.Y, 12, s.View);
                string gid = "sc:" + id;
                Interact(gid, grab, false, KindButton);
                grabs.Add(gid);
                if (Pressed && Hot == gid)
                {
                    if (!thumb.Contains(Mouse)) s.Target = Math.Max(0, Math.Min(s.Max, (Mouse.Y - s.Box.Y - th / 2) / (s.View - th) * s.Max));
                    s.Dragging = true;
                    s.DragStart = s.Target;
                    s.DragFrom = Mouse.Y;
                }
                if (s.Dragging)
                {
                    if (!Down) s.Dragging = false;
                    else s.Target = Math.Max(0, Math.Min(s.Max, s.DragStart + (Mouse.Y - s.DragFrom) / (s.View - th) * s.Max));
                }
                G.PushOpacity(ScrollAlpha);
                G.Fill(thumb, Red);
                G.Pop();
            }
        }

        internal float ScrollTarget(string id) { GlassScrollState s; return scrolls.TryGetValue(id, out s) ? s.Target : 0; }

        internal void ScrollTo(string id, float y)
        {
            GlassScrollState s;
            if (!scrolls.TryGetValue(id, out s)) scrolls[id] = s = new GlassScrollState();
            s.Target = Math.Max(0, y);
        }

        

        private sealed class GlassOverlay
        {
            internal float X, Y;
            internal Action Draw;
        }
        private readonly List<GlassOverlay> overlays = new List<GlassOverlay>();
        private string openMenu, closeMenu;
        
        
        
        
        
        private string foldingMenu;
        private RectangleF foldMenu;
        private string[] foldOptions;
        private int foldCurrent, foldHot;
        private bool foldChanged;
        private int menuHot;
        
        private RectangleF lastMenu;
        private string[] lastOptions;
        private int lastCurrent, lastHot;

        private void StartFold(string id, RectangleF menu, string[] options, int current, int hot, bool changed)
        {
            openMenu = null;
            closeMenu = null;
            foldingMenu = id;
            foldMenu = menu;
            foldOptions = options;
            foldCurrent = current;
            foldHot = hot;
            foldChanged = changed;
            Anim.Play(id + ".fold", Now);
        }

        internal bool MenuOpen { get { return openMenu != null; } }

        private void FlushOverlays()
        {
            for (int i = 0; i < overlays.Count; i++)
            {
                G.Save();
                G.Translate(overlays[i].X, overlays[i].Y);
                try { overlays[i].Draw(); }
                finally { G.Restore(); }
            }
            overlays.Clear();
        }

        private const int KindMenu = 4;

        
        
        
        
        internal int Dropdown(string id, RectangleF box, string label, string[] options, int index)
        {
            bool click = Interact(id, box, true, KindMenu);
            bool open = openMenu == id;
            bool folding = foldingMenu == id;
            bool byKey = false;
            if (!open && !folding && Focus == id)
                for (int i = 0; i < Events.Count; i++)
                    if (!Events[i].IsChar && (Events[i].Key == "Enter" || Events[i].Key == "Space")) { click = true; byKey = true; }
            bool hot = IsHot(id);
            int result = index;
            Color rim = Tween(id + ".r", hot ? Red : A(.6f, 255, 95, 88), GlassMoves.LightMs);
            PressScale(id, box, 1 - GlassMoves.SmallPunch, 0);
            G.Fill(box, A(.25f, 90, 18, 28));
            G.Inset(box, rim, 1);
            string shown = !string.IsNullOrEmpty(label) ? label : (options != null && index >= 0 && index < options.Length ? options[index] : "");
            Txt(shown, fDrop, Ink, new RectangleF(box.X + 10, box.Y, box.Width - 36, box.Height), GlassAlign.Left);
            
            float turn = Anim.Value(id + ".t", open || folding ? 1f : 0f, GlassMoves.RailMs + 20, GlassEase.Out, GlassKind.Move, Now);
            G.Save();
            G.RotateAt(GlassMoves.DropAngle * turn, box.Right - 10 - 4.5f, box.Y + box.Height / 2);
            try { GlassIconsPort.Plain(G, "chevron-down", new RectangleF(box.Right - 10 - 9, box.Y + (box.Height - 6) / 2, 9, 6), Ink); }
            catch (KeyNotFoundException) { }
            G.Restore();
            if (click)
            {
                if (open)
                {
                    
                    StartFold(id, lastMenu, lastOptions, lastCurrent, lastHot, false);
                }
                else if (folding) {  }
                else { openMenu = id; menuHot = byKey ? Math.Max(0, index) : -1; Anim.Play(id + ".drop", Now); }
                if (!open || !folding) return result;
            }
            if (!open)
            {
                if (!folding || options == null) return result;
                
                string foldKey = id; RectangleF foldRect = foldMenu; string[] foldList = foldOptions; int foldCur = foldCurrent, foldHotItem = foldHot; bool foldPick = foldChanged;
                float ox = offsetX, oy = offsetY;
                overlays.Add(new GlassOverlay { X = ox, Y = oy, Draw = delegate { DrawMenuFold(foldKey, foldRect, foldList, foldCur, foldHotItem, foldPick); } });
                return result;
            }
            float mw = box.Width, mh = 8 + options.Length * 28;
            RectangleF menu = new RectangleF(box.Right - mw, box.Y + 32, mw, mh);
            
            
            if (Pressed && !menu.Contains(Mouse) && !box.Contains(Mouse) && foldingMenu != id) { StartFold(id, menu, options, index, menuHot, false); return result; }
            if (Focus == id)
            {
                for (int i = 0; i < Events.Count; i++)
                {
                    GlassKeyEvent e = Events[i];
                    if (e.IsChar) continue;
                    if (e.Key == "Down") menuHot = Math.Min(options.Length - 1, menuHot + 1);
                    else if (e.Key == "Up") menuHot = Math.Max(0, menuHot - 1);
                    else if ((e.Key == "Enter" || e.Key == "Space") && menuHot >= 0 && menuHot < options.Length)
                    {
                        result = menuHot;
                        StartFold(id, menu, options, index, menuHot, menuHot != index);
                        return result;
                    }
                }
            }
            int hotItem = -1;
            for (int i = 0; i < options.Length; i++)
            {
                RectangleF o = new RectangleF(menu.X + 4, menu.Y + 4 + i * 28, mw - 8, 28);
                string oid = id + ".o" + i;
                bool oc = Interact(oid, o, false, KindButton);
                if (IsHot(oid)) hotItem = i;
                if (oc)
                {
                    result = i;
                    
                    StartFold(id, menu, options, index, i, i != index);
                    return result;
                }
            }
            if (hotItem >= 0) menuHot = hotItem;
            string[] list = options;
            int current = index;
            string key = id;
            float x = offsetX, y = offsetY;
            lastMenu = menu; lastOptions = options; lastCurrent = index; lastHot = menuHot;
            overlays.Add(new GlassOverlay { X = x, Y = y, Draw = delegate { DrawMenu(key, menu, list, current, menuHot); } });
            return result;
        }

        
        
        private void DrawMenu(string id, RectangleF menu, string[] options, int current, int hotItem)
        {
            float t = Anim.Run(id + ".drop", 0, Full ? GlassMoves.DropMs : GlassMoves.ReducedInMs, Now);
            GlassPose pose = t >= 0 && t < 1 ? (Full ? GlassMoves.Drop(t) : new GlassPose(GlassMoves.FadeIn(t))) : new GlassPose(1);
            G.PushOpacity(pose.Opacity);
            G.Save();
            G.Translate(0, pose.Y);
            if (pose.ScaleY != 1) G.ScaleAt(1, pose.ScaleY, menu.X + menu.Width * GlassMoves.DropOriginX, menu.Y);
            G.Blur(GlassPath.Rect(new RectangleF(menu.X, menu.Y + 10, menu.Width, menu.Height)), A(.55f, 0, 0, 0), 14);
            G.Fill(menu, Deep);
            G.Inset(menu, Red, 1);
            for (int i = 0; i < options.Length; i++)
            {
                RectangleF o = new RectangleF(menu.X + 4, menu.Y + 4 + i * 28, menu.Width - 8, 28);
                string oid = id + ".o" + i;
                float ot = Full ? Anim.Run(id + ".drop", GlassMoves.DropDelay(i), GlassMoves.DropItemMs, Now) : -1;
                GlassPose op = ot >= 0 && ot < 1 && Full ? GlassMoves.Up(ot) : new GlassPose(1);
                G.PushOpacity(op.Opacity);
                G.Save();
                G.Translate(0, op.Y);
                bool hovered = IsHot(oid) || hotItem == i;
                Color fill = Tween(oid + ".f", hovered ? A(.14f, 255, 95, 88) : A(0, 255, 95, 88), GlassMoves.LightMs);
                G.Fill(o, fill);
                Txt(options[i], fDrop, i == current ? Cyan : Ink, new RectangleF(o.X + 10, o.Y, o.Width - 10, o.Height), GlassAlign.Left);
                G.Restore();
                G.Pop();
            }
            G.Restore();
            G.Pop();
        }

        
        
        
        
        
        private void DrawMenuFold(string id, RectangleF menu, string[] options, int current, int hotItem, bool changed)
        {
            float t = Anim.Run(id + ".fold", 0, Full ? GlassMoves.DropMs : GlassMoves.ReducedInMs, Now);
            if (t < 0) t = 0;
            if (t >= 1) { foldingMenu = null; return; }   
            float k = 1 - t;
            GlassPose pose = Full ? GlassMoves.Drop(k) : new GlassPose(GlassMoves.FadeOut(t));
            G.PushOpacity(pose.Opacity);
            G.Save();
            G.Translate(0, pose.Y);
            if (pose.ScaleY != 1) G.ScaleAt(1, pose.ScaleY, menu.X + menu.Width * GlassMoves.DropOriginX, menu.Y);
            G.Blur(GlassPath.Rect(new RectangleF(menu.X, menu.Y + 10, menu.Width, menu.Height)), A(.55f, 0, 0, 0), 14);
            G.Fill(menu, Deep);
            G.Inset(menu, Red, 1);
            for (int i = 0; i < options.Length; i++)
            {
                RectangleF o = new RectangleF(menu.X + 4, menu.Y + 4 + i * 28, menu.Width - 8, 28);
                float itemT = 1;
                if (changed)
                {
                    
                    float ot = Full ? Anim.Run(id + ".fold", GlassMoves.DropDelay(i), GlassMoves.DropItemMs, Now) : -1;
                    if (ot >= 0) itemT = ot >= 1 ? 0 : 1 - ot;   
                    else if (Full) itemT = 0;
                }
                if (itemT <= 0) continue;
                GlassPose op = changed ? GlassMoves.Up(itemT) : new GlassPose(pose.Opacity);
                G.PushOpacity(op.Opacity);
                G.Save();
                G.Translate(0, op.Y);
                Color fill = A(0, 255, 95, 88);
                G.Fill(o, fill);
                Txt(options[i], fDrop, i == current ? Cyan : Ink, new RectangleF(o.X + 10, o.Y, o.Width - 10, o.Height), GlassAlign.Left);
                G.Restore();
                G.Pop();
            }
            G.Restore();
            G.Pop();
        }

        

        internal void BeginRise(string key, int index, float dir, float px)
        {
            float t = 1;
            float delay = GlassMoves.ChildDelay(index, Booting);
            GlassPose pose = new GlassPose(1);
            if (Full)
            {
                float r = Anim.Run(key, delay, GlassMoves.RiseMs, Now);
                t = r < 0 ? 1 : r;
                pose = GlassMoves.Rise(t, dir);
                pose.X = pose.X * (px / GlassMoves.RiseX);
            }
            else
            {
                float r = Anim.Run(key, 0, GlassMoves.ReducedInMs, Now);
                t = r < 0 ? 1 : r;
                pose = new GlassPose(GlassMoves.FadeIn(t));
            }
            G.PushOpacity(pose.Opacity);
            G.Save();
            G.Translate(pose.X, 0);
        }

        internal void EndRise()
        {
            G.Restore();
            G.Pop();
        }

        internal bool Rising(string key) { return Anim.Playing(key, Now); }

        

        private bool CtaCore(string id, RectangleF box, string text, bool small, string keyCap, bool lit)
        {
            GlassFont font = small ? fCtaSmall : fCta;
            float cut = small ? 8 : 10;
            float keyW = 0;
            if (keyCap != null) keyW = Math.Max(small ? 18 : 20, Measure(keyCap, fKey) + 10);
            if (box.Width <= 0) box = new RectangleF(box.X, box.Y, (float)Math.Ceiling(Measure(text, font)) + (small ? 22 : 28) + (keyCap != null ? 12 + keyW : 0), box.Height > 0 ? box.Height : (small ? 34 : 42));
            bool click = Interact(id, box, true, KindButton);
            bool hot = IsHot(id);
            Color fill = Tween(id + ".f", hot ? Color.FromArgb(162, 248, 251) : Cyan, GlassMoves.LightMs);
            if (Flag(id + ".lit", lit) && lit) Anim.Play(id + ".on", Now);
            PressScale(id, box, 1 - GlassMoves.WidePunch, 0);
            G.Save();
            G.Translate(box.X, box.Y);
            GlassPath shape = Shape("cut", box.Width, box.Height, cut);
            G.Fill(shape, fill);
            float t = Anim.Run(id + ".on", 0, GlassMoves.ChargeMs, Now);
            if (Full && t >= 0 && t < 1)
            {
                float x = GlassMoves.Charge(t, box.Width);
                G.PushClip(shape);
                G.Fill(new RectangleF(x, 0, box.Width, box.Height), charge, new RectangleF(x, 0, box.Width, box.Height));
                G.Pop();
            }
            Color ink = Color.FromArgb(6, 18, 26);
            float padL = small ? 12 : 14, padR = small ? 10 : 14;
            G.Text(text, font, ink, new RectangleF(padL, (box.Height - font.Line) / 2, box.Width, font.Line), GlassAlign.Left, 1, false);
            if (keyCap != null)
            {
                RectangleF k = new RectangleF(box.Width - padR - keyW, (box.Height - (small ? 18 : 20)) / 2, keyW, small ? 18 : 20);
                G.Inset(k, A(.65f, 6, 18, 26), 1);
                Txt(keyCap, fKey, ink, k, GlassAlign.Center);
            }
            G.Restore();
            G.Restore();
            return click;
        }

        private bool LinkCore(string id, RectangleF box, string text)
        {
            bool click = Interact(id, box, true, KindButton);
            Color ink = Tween(id + ".i", IsHot(id) ? SalmonHot : Soft, GlassMoves.LightMs);
            Txt(text, fLink, ink, box, GlassAlign.Left);
            if (IsHot(id))
            {
                float w = Math.Min(box.Width, Measure(text, fLink));
                float y = box.Y + (box.Height + fLink.Line) / 2 - 1.5f;
                G.Fill(new RectangleF(box.X, y, w, 1), ink);
            }
            return click;
        }

        internal float ButtonFit(string text, GlassButton style)
        {
            bool small = style == GlassButton.KSmall || style == GlassButton.ObSmall;
            GlassFont font = small ? fKSmall : fK;
            return (float)Math.Ceiling(Measure(text ?? "", font)) + (small ? 18 : 24);
        }

        

        internal bool Chip(string id, RectangleF box, string icon, string text, int count, bool on, GlassHue? hue = null)
        {
            bool click = Interact(id, box, true, KindStep);
            bool hot = IsHot(id);
            Color fill = Tween(id + ".f", on ? A(.08f, 94, 240, 246) : (hot ? A(.14f, 255, 95, 88) : A(.18f, 90, 18, 28)), GlassMoves.LightMs);
            Color ink = Tween(id + ".i", on ? Cyan : Red, GlassMoves.LightMs);
            if (Flag(id + ".on", on) && on) Anim.Play(id + ".pop", Now);
            PressScale(id, box, 1 - GlassMoves.SmallPunch, 0);
            G.Fill(box, fill);
            G.Inset(box, A(.35f, 255, 95, 88), 1);
            float pop = 1;
            float t = Anim.Run(id + ".pop", 0, GlassMoves.PopMs, Now);
            if (t >= 0 && t < 1 && Full) pop = GlassMoves.Pop(t);
            RectangleF ib = new RectangleF(box.X + (box.Width - 18) / 2, box.Y + 6.5f, 18, 18);
            G.Save();
            if (pop != 1) G.ScaleAt(pop, pop, ib.X + 9, ib.Y + 9);
            if (hue.HasValue && !string.IsNullOrEmpty(icon))
            {
                try { GlassIconsPort.Fill(G, icon, ib, hue.Value); }
                catch (KeyNotFoundException) { }
            }
            else if (!string.IsNullOrEmpty(icon))
            {
                
                
                
                try { GlassIconsPort.Plain(G, icon, ib, ink); }
                catch (KeyNotFoundException) { }
            }
            G.Restore();
            string number = count >= 0 ? count.ToString() : null;
            float lw = Measure(text, fChip), sp = number == null ? 0 : 4, nw = number == null ? 0 : Measure(number, fChip);
            float x = box.X + (box.Width - (lw + sp + nw)) / 2, y = box.Y + 28.5f;
            G.Text(text, fChip, ink, new RectangleF(x, y, lw + 4, 11), GlassAlign.Left, 1, false);
            if (number != null) G.Text(number, fChip, Fade(ink, .75f), new RectangleF(x + lw + sp, y, nw + 4, 11), GlassAlign.Left, 1, false);
            return click;
        }

        internal void ChipRing(string group, RectangleF target)
        {
            float x = Anim.Value(group + ".rx", target.X, GlassMoves.ChipSnapMs, GlassEase.Snap, GlassKind.Move, Now);
            float y = Anim.Value(group + ".ry", target.Y, GlassMoves.ChipSnapMs, GlassEase.Snap, GlassKind.Move, Now);
            RectangleF r = new RectangleF(x, y, target.Width, target.Height);
            G.Save();
            G.Translate(x, y);
            G.Blur(Shape("rect", r.Width, r.Height, 0), A(GlassMoves.ChipGlowAlpha, 94, 240, 246), GlassMoves.ChipGlow / 2);
            G.Restore();
            G.Inset(r, Cyan, 1);
        }

        private static Color Fade(Color c, float alpha) { return Color.FromArgb((int)(c.A * alpha), c.R, c.G, c.B); }

        
        private void Txt(string text, GlassFont font, Color colour, RectangleF box, GlassAlign align)
        {
            G.Text(text, font, colour, new RectangleF(box.X, box.Y + (box.Height - font.Line) / 2, box.Width, font.Line), align, 1, false);
        }

        

        internal bool KeyCap(string id, RectangleF box, string cap)
        {
            if (box.Width <= 0) box = new RectangleF(box.X, box.Y, Math.Max(20, Measure(cap, fKey) + 10), box.Height > 0 ? box.Height : 20);
            bool click = Interact(id, box, true, KindButton);
            G.Inset(box, A(.75f, 255, 95, 88), 1);
            Txt(cap, fKey, Red, box, GlassAlign.Center);
            return click;
        }

        internal bool DotButton(string id, RectangleF box, string text, bool on)
        {
            return CutCore(id, box, text, GlassButton.KSmall, false, false, on ? 1 : 0);
        }

        private bool CutCore(string id, RectangleF box, string text, GlassButton style, bool arrow, bool back = false, int dot = -1)
        {
            bool small = style == GlassButton.KSmall;
            GlassFont font = small ? fKSmall : fK;
            float pad = small ? 9 : 12;
            if (box.Width <= 0) box = new RectangleF(box.X, box.Y, (float)Math.Ceiling(Measure(text, font)) + pad * 2 + (arrow || back ? 12 : 0), box.Height > 0 ? box.Height : (small ? 24 : 30));
            bool click = Interact(id, box, true, KindButton);
            bool hot = IsHot(id), red = style == GlassButton.KRed || style == GlassButton.KRedWide;
            float h = box.Height;
            Color fill = red ? (hot ? Color.FromArgb(255, 106, 98) : Rim) : (hot ? A(.18f, 232, 66, 70) : A(0, 232, 66, 70));
            Color ink = red ? Deep : dot == 1 ? Cyan : (hot ? SalmonHot : Salmon);
            Color rim = dot == 1 ? Cyan : ButtonRim;
            fill = Tween(id + ".f", fill, GlassMoves.LightMs);
            ink = Tween(id + ".i", ink, GlassMoves.LightMs);
            rim = Tween(id + ".r", rim, GlassMoves.LightMs);
            PressScale(id, box, 1 - GlassMoves.SmallPunch, 0);
            G.Save();
            G.Translate(box.X, box.Y);
            G.Fill(Shape("cut", box.Width, h, 7), fill);
            if (!red) G.Fill(Shape("rim", box.Width, h, 7), rim);
            G.Restore();
            float tw = Measure(text, font) + (arrow || back || dot >= 0 ? 12 : 0);
            float x = box.X + (box.Width - tw) / 2;
            if (dot >= 0)
            {
                if (Flag(id + ".on", dot == 1) && dot == 1) Anim.Play(id + ".tick", Now);
                float cx = x + 3, cy = box.Y + h / 2;
                float lit = Anim.Value(id + ".d", dot == 1 ? 1f : 0f, GlassMoves.LightMs, GlassEase.Out, GlassKind.Look, Now);
                float tk = Full ? Anim.Run(id + ".tick", 0, GlassMoves.TickMs, Now) : -1;
                float scale = tk >= 0 && tk < 1 ? GlassMoves.Tick(tk) : 1;
                float angle = tk >= 0 && tk < 1 ? 45 * GlassEase.Back.At(tk) : 45;
                RectangleF sq = new RectangleF(cx - 3, cy - 3, 6, 6);
                G.Save();
                G.RotateAt(angle, cx, cy);
                if (scale != 1) G.ScaleAt(scale, scale, cx, cy);
                if (lit > 0)
                {
                    G.Blur(GlassPath.Rect(sq), A(.8f * lit, 94, 240, 246), 3);
                    G.Fill(sq, A(lit, 94, 240, 246));
                }
                if (lit < 1) G.Inset(sq, Color.FromArgb((int)(255 * (1 - lit)), ink), 1);
                G.Restore();
            }
            if (!string.IsNullOrEmpty(text)) G.Text(text, font, ink, new RectangleF(x + (back || dot >= 0 ? 12 : 0), box.Y + (h - font.Line) / 2, box.Width, font.Line), GlassAlign.Left, 1, false);
            if (arrow)
            {
                try { GlassIconsPort.Plain(G, "chevron-right", new RectangleF(x + tw - 6, box.Y + (h - 9) / 2, 6, 9), ink); }
                catch (KeyNotFoundException) { }
            }
            G.Restore();
            return click;
        }
    }
}

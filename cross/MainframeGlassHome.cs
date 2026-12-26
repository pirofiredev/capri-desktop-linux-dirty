using System;
using System.Collections.Generic;
using System.Drawing;
using SkiaSharp;
namespace CapriDesktop
{
    internal sealed class MainframeGlassHome : IGlassScene
    {
        public SizeF Size => new SizeF(544, 1002);
        internal static readonly GlassHomeTool[] All =
        {
            new GlassHomeTool("computer", "HER COMPUTER", 0, "computer", "Her own little PC. She looks things up there first."),
            new GlassHomeTool("scanner", "SCANNER", 0, "scan", "Tags every button, field and line of text on your screen."),
            new GlassHomeTool("weather", "WEATHER", 0, "weather", "Weather for your city from Open-Meteo. No key needed."),
            new GlassHomeTool("doomscroll", "DOOMSCROLL", 0, "hourglass", "She cuts your doomscrolling short. Say 5 more minutes and she gives you five."),
            new GlassHomeTool("games", "GAMES", 1, "games", "Chess, Connect four, Tic-tac-toe and RPS with her."),
            new GlassHomeTool("music", "MUSIC", 1, "music", "She plays your music."),
            new GlassHomeTool("clips", "CLIPS", 1, "clips", "Keeps the last two minutes of your game. Say clip that to save it."),
            new GlassHomeTool("workspace", "WORKSPACE", 2, "code", "Her coding workspace. Needs Claude Code. Beta."),
            new GlassHomeTool("editor", "FILE EDITOR", 2, "files", "Edit who she is and what she knows about you."),
            new GlassHomeTool("maker", "CHARACTERS", 2, "maker", "Switch characters, make one from a drawing or share a pack for review."),
            new GlassHomeTool("memories", "MEMORIES", 3, "brain", "What she remembers about you."),
            new GlassHomeTool("gifs", "HER GIFS", 3, "gifs", "Her reaction GIFs.")
        };
        internal static readonly string[] Cats = { "DO", "PLAY", "MAKE", "HER" };
        internal static readonly GlassHue[] Hues = { GlassHue.Cyan, GlassHue.Gold, GlassHue.Blue, GlassHue.Pink };
        internal static readonly Color Red = Color.FromArgb(255, 95, 88);
        internal static readonly Color Ink = Color.FromArgb(255, 138, 132);
        internal static readonly Color Cyan = Color.FromArgb(94, 240, 246);
        internal static readonly Color Gold = Color.FromArgb(244, 214, 70);
        internal static readonly Color CardFill = A(.32f, 24, 10, 16);
        internal static readonly Color CardRim = A(.6f, 232, 66, 70);
        internal static readonly Color ButtonRim = A(.85f, 232, 66, 70);
        private static readonly Color Salmon = Color.FromArgb(245, 128, 120);
        private static readonly Color LblRed = Color.FromArgb(240, 90, 94);
        private static readonly Color DimInk = Color.FromArgb(201, 116, 111);
        private static readonly Color Soft = Color.FromArgb(201, 116, 111);
        private static readonly Color Rule = Color.FromArgb(128, 232, 66, 70);
        private static readonly Color MeterRed = Color.FromArgb(232, 66, 63);
        private static readonly Color CardRed = Color.FromArgb(240, 96, 90);
        internal static Color A(float alpha, int r, int g, int b) { return Color.FromArgb(((int)(alpha * 255 + .5f) << 24) | (r << 16) | (g << 8) | b); }
        private static readonly GlassFont fCm = new GlassFont(GlassFace.Title, 700, 14, .12f, 16, false);
        private static readonly GlassFont fLbl = new GlassFont(GlassFace.Title, 700, 9.5f, .2f, 11.4f, true);
        private static readonly GlassFont fVal = new GlassFont(GlassFace.Mono, 400, 13, 0, 17.55f, false);
        private static readonly GlassFont fDim = new GlassFont(GlassFace.Mono, 400, 11.5f, 0, 15.525f, false);
        private static readonly GlassFont fNum = new GlassFont(GlassFace.Mono, 400, 12.5f, 0, 12.5f, false);
        private static readonly GlassFont fTitleRow = new GlassFont(GlassFace.Rajdhani, 700, 22, .08f, 28, true);
        private static readonly GlassFont fK = new GlassFont(GlassFace.Title, 700, 11, .12f, 11, true);
        private static readonly GlassFont fKSmall = new GlassFont(GlassFace.Title, 700, 10, .12f, 10, true);
        private static readonly GlassFont fCount = new GlassFont(GlassFace.Rajdhani, 700, 15, 0, 19, true);
        private static readonly GlassFont fSort = new GlassFont(GlassFace.Rajdhani, 600, 11, .18f, 12.1f, true);
        private static readonly GlassFont fName = new GlassFont(GlassFace.Rajdhani, 700, 10.5f, .08f, 12.075f, true);
        private static readonly GlassFont fTag = new GlassFont(GlassFace.Rajdhani, 700, 10, .16f, 10, false);
        private static readonly GlassFont fChip = new GlassFont(GlassFace.Rajdhani, 700, 11, .14f, 11, false);
        private static readonly GlassFont fDrop = new GlassFont(GlassFace.Rajdhani, 700, 13, .12f, 13, true);
        private static readonly GlassFont fCtaSmall = new GlassFont(GlassFace.Rajdhani, 700, 14, .16f, 14, false);
        private static readonly GlassFont fKey = new GlassFont(GlassFace.Rajdhani, 700, 11, .06f, 11, false);
        private static readonly GlassFont fLink = new GlassFont(GlassFace.Mono, 400, 12, 0, 14.4f, false);
        private static readonly GlassFont fCardTag = new GlassFont(GlassFace.Title, 700, 10, .18f, 12, true);
        private static readonly GlassFont fNameBig = new GlassFont(GlassFace.Rajdhani, 700, 16, .06f, 21, true);
        private static readonly GlassFont fType = new GlassFont(GlassFace.Rajdhani, 700, 11, .18f, 11, true);
        private static readonly GlassFont fCap = new GlassFont(GlassFace.Mono, 400, 12, 0, 15.6f, false);
        private static readonly GlassFont fKofiTitle = new GlassFont(GlassFace.Rajdhani, 700, 13, .08f, 14.5f, true);
        private static readonly GlassFont fKofiSub = new GlassFont(GlassFace.Mono, 400, 10.5f, 0, 13, false);
        private static readonly GlassGradient itemStripes = GlassGradient.Stripes(135, Color.FromArgb(23, 255, 95, 88), 2, 7);
        private static readonly GlassGradient itemStripesOn = GlassGradient.Stripes(135, Color.FromArgb(18, 94, 240, 246), 2, 7);
        private static readonly GlassGradient itemFade = GlassGradient.Linear(180, new GlassStop(0, Color.FromArgb(97, 110, 22, 34)), new GlassStop(1, Color.FromArgb(128, 40, 8, 14)));
        private static readonly GlassGradient itemFadeOn = GlassGradient.Linear(180, new GlassStop(0, Color.FromArgb(128, 60, 30, 44)), new GlassStop(1, Color.FromArgb(153, 20, 8, 14)));
        private static readonly GlassGradient stripBed = GlassGradient.Linear(180, new GlassStop(0, Color.FromArgb(140, 44, 10, 16)), new GlassStop(1, Color.FromArgb(184, 14, 5, 8)));
        private static readonly GlassGradient ibStripes = GlassGradient.Stripes(135, Color.FromArgb(26, 255, 95, 88), 1.5f, 5);
        private static readonly GlassPath arrow = GlassPath.Poly(0, 0, 0, 9, 6, 4.5f);
        private static readonly string[] tabNames = { "HOME", "CALLS", "MODS", "SETTINGS" };
        private static readonly string[] tabIcons = { "apps", "call", "mods", "sliders" };
        private static readonly GlassFont fHeadSmall = new GlassFont(GlassFace.Title, 700, 12, .12f, 14, false);
        private static readonly GlassFont fHeadBig = new GlassFont(GlassFace.Title, 700, 46, .05f, 46, false);
        private static readonly GlassFont fHeadBar = new GlassFont(GlassFace.Title, 700, 14, .12f, 16, false);
        private static readonly GlassFont fTitle = new GlassFont(GlassFace.Title, 700, 26, .05f, 29, true);
        private static readonly GlassFont fSpine = new GlassFont(GlassFace.Title, 700, 15, .1f, 18, false);
        private static readonly GlassFont fNav = new GlassFont(GlassFace.Rajdhani, 700, 12, .16f, 12, false);
        private static readonly Color headInk = Color.FromArgb(240, 90, 94), capriInk = Color.FromArgb(240, 96, 90), ruleInk = Color.FromArgb(232, 66, 70);
        private static readonly Color titleInk = Color.FromArgb(245, 128, 120), spineInk = Color.FromArgb(238, 90, 82);
        private static readonly GlassGradient grid = GlassGradient.Stripes(0, Color.FromArgb(8, 255, 95, 88), 1, 32);
        private static readonly GlassGradient gridX = GlassGradient.Stripes(90, Color.FromArgb(8, 255, 95, 88), 1, 32);
        private static readonly GlassGradient lines = GlassGradient.Stripes(0, Color.FromArgb(6, 255, 255, 255), 1, 3);
        private static readonly GlassGradient spineLines = GlassGradient.Stripes(0, Color.FromArgb(23, 40, 10, 14), 1, 3);
        private static readonly GlassGradient ruler = GlassGradient.Stripes(90, Color.FromArgb(128, 255, 95, 88), 1, 24);
        private static readonly GlassPath panelPath = GlassPath.Poly(0, 0, 462, 0, 484, 22, 484, 336, 476, 344, 476, 840, 456, 860, 0, 860);
        private static readonly GlassPath spinePath = GlassPath.Poly(0, 10, 10, 0, 30, 0, 30, 860, 0, 860);
        private static readonly PointF spineAt = new PointF(12, 130), panelAt = new PointF(48, 130);
        private const string version = "1.0.4";
        private void DrawHeader(GlassCanvas g)
        {
            g.Text(version, fHeadSmall, headInk, 12, 12);
            g.Text("CAPRI", fHeadBig, capriInk, 12, 28);
            g.Fill(new RectangleF(12, 80, 400, 2), ruleInk);
            g.Fill(new RectangleF(12, 94, 44, 12), ruleInk);
            g.Text("MAINFRAME", fHeadBar, headInk, 68, 92);
        }
        private void DrawSpine(GlassCanvas g)
        {
            g.Save();
            g.Translate(spineAt.X, spineAt.Y);
            g.Fill(spinePath, spineInk);
            g.PushClip(spinePath);
            g.Fill(new RectangleF(0, 0, 30, 860), spineLines, new RectangleF(0, 0, 30, 860));
            g.Fill(new RectangleF(9, 420, 12, 2), Color.FromArgb(58, 20, 24));
            g.Save();
            g.Translate(15, 844);
            g.RotateAt(-90, 0, 0);
            g.Text(version, fSpine, Color.FromArgb(42, 16, 21), new RectangleF(0, -fSpine.Line / 2, 100, fSpine.Line), GlassAlign.Left, 1, false);
            g.Restore();
            g.Pop();
            g.Restore();
        }
        private void DrawPanel(GlassCanvas g)
        {
            g.Save();
            g.Translate(panelAt.X, panelAt.Y);
            RectangleF all = new RectangleF(0, 0, 484, 860);
            g.Fill(panelPath, Color.FromArgb(199, 52, 30, 36));
            g.PushClip(panelPath);
            g.Fill(all, grid, all);
            g.Fill(all, gridX, all);
            g.Fill(all, lines, all);
            g.Text("HOME", fTitle, titleInk, new RectangleF(20, 16 + (34 - fTitle.Line) / 2, 250, fTitle.Line), GlassAlign.Left, 1, false);
            g.Fill(new RectangleF(20, 58, 438, 1), Color.FromArgb(191, 232, 66, 70));
            DrawNav(g);
            g.Fill(new RectangleF(20, 122, 438, 4), ruler, new RectangleF(20, 122, 438, 4));
            g.Fill(new RectangleF(20, 126, 438, 1), Color.FromArgb(115, 255, 95, 88));
            g.Pop();
            g.Restore();
        }
        private void DrawNav(GlassCanvas g)
        {
            KeyCap(g, new RectangleF(32, 82, 20, 20), "Q");
            KeyCap(g, new RectangleF(426, 82, 20, 20), "E");
            for (int i = 0; i < tabNames.Length; i++)
            {
                RectangleF box = new RectangleF(58 + 92 * i, 66, 86, 52);
                bool on = i == 0;
                Color ink = on ? Cyan : Red;
                GlassIconsPort.Plain(g, tabIcons[i], new RectangleF(box.X + (box.Width - 20) / 2, box.Y + 8, 20, 20), ink);
                g.Text(tabNames[i], fNav, ink, new RectangleF(box.X, box.Y + 32, box.Width, 12), GlassAlign.Center, 1, false);
            }
            float x = 58 + 92 * 0 + 16;
            RectangleF bar = new RectangleF(x, 116, 54, 2);
            g.Blur(GlassPath.Rect(bar), Color.FromArgb(179, 94, 240, 246), 6);
            g.Fill(bar, Cyan);
        }
        private static void KeyCap(GlassCanvas g, RectangleF box, string cap)
        {
            g.Inset(box, A(.75f, 255, 95, 88), 1);
            Txt(g, cap, fKey, Red, box, GlassAlign.Center);
        }
        public void Draw(GlassCanvas g, double now)
        {
            DrawHeader(g);
            DrawSpine(g);
            DrawPanel(g);
            DrawPage(g);
        }
        public bool Moving(double now) => false;
        private void DrawPage(GlassCanvas g)
        {
            g.Save();
            g.Translate(panelAt.X + 20, panelAt.Y + 140);
            g.PushClip(new RectangleF(-6, -6, 450, 716));
            DrawCard(g);
            DrawUsing(g);
            DrawTitleRow(g);
            DrawChips(g);
            DrawGrid(g);
            DrawStrip(g, All[0]);
            DrawKofi(g);
            DrawFooter(g);
            g.Pop();
            g.Restore();
        }
        private void DrawCard(GlassCanvas g)
        {
            RectangleF card = new RectangleF(0, 0, 438, 162.4f);
            g.Fill(GlassPath.CutBottomRight(card, 12), CardFill);
            g.Fill(GlassPath.RimBottomRight(card, 12, 1), CardRim);
            RectangleF pic = new RectangleF(10, 10, 100, 110);
            g.Save();
            g.Translate(pic.X, pic.Y);
            g.PushClip(GlassPath.CutBottomRight(new RectangleF(0, 0, pic.Width, pic.Height), 10));
            g.Fill(new RectangleF(0, 0, pic.Width, pic.Height), Color.FromArgb(255, 24, 10, 16));
            g.Fill(new RectangleF(0, 0, pic.Width, pic.Height), GlassGradient.Linear(160, new GlassStop(0, Color.FromArgb(255, 238, 90, 82)), new GlassStop(1, Color.FromArgb(255, 70, 20, 40))), new RectangleF(0, 0, pic.Width, pic.Height));
            g.Pop();
            g.Fill(GlassPath.RimBottomRight(new RectangleF(0, 0, pic.Width, pic.Height), 10, 1), CardRed);
            g.Fill(new RectangleF(0, 92, 100, 18), CardRed);
            g.Text("CAPRI", fCardTag, Color.FromArgb(30, 12, 16), new RectangleF(8, 95, 84, 12), GlassAlign.Left, 1, true);
            g.Restore();
            g.Text("CAPRI", fCm, Red, new RectangleF(124, 12, 56, 16), GlassAlign.Left, 1, false);
            Cell(g, "BRAIN", "NORMAL", 124, 48, true);
            Cell(g, "VOICE", "HER OWN \u00b7 LOCAL", 282, 48, true);
            Cell(g, "HEARING", "AUTO", 124, 79, false);
            Cell(g, "SECURITY", "TRUSTED", 282, 79, false);
            KSmall(g, new RectangleF(191, 49.5f, 79, 24), "TURN OFF", 0);
            g.Text("Motion:", fDim, DimInk, new RectangleF(124, 109.1f, 58, 15.5f), GlassAlign.Left, 1, true);
            KSmall(g, new RectangleF(184, 104.9f, 86, 24), "FULL", 0);
            g.Text("Set once:", fDim, DimInk, new RectangleF(282, 109.1f, 68, 15.5f), GlassAlign.Left, 1, true);
            float setupW = (float)Math.Ceiling(g.Measure("SETUP", fK, 100, 1).Width) + 18 + 12;
            KSmall(g, new RectangleF(428 - setupW, 104.9f, setupW, 24), "SETUP >", 0);
        }
        private static void Cell(GlassCanvas g, string label, string value, float x, float y, bool line)
        {
            g.Text(label, fLbl, LblRed, new RectangleF(x, y, 146, 11.4f), GlassAlign.Left, 1, false);
            g.Text(value, fVal, Salmon, new RectangleF(x, y + 11.4f, 146, 17.55f), GlassAlign.Left, 1, true);
            if (line) g.Fill(new RectangleF(x, y + 29, 146, 1), Rule);
        }
        private void DrawUsing(GlassCanvas g)
        {
            g.Fill(new RectangleF(10, 131.9f, 418, 1), Rule);
            g.Text("USING", fLbl, LblRed, new RectangleF(10, 140.4f, 45, 11.4f), GlassAlign.Left, 1, false);
            string[] names = { "CPU", "RAM", "GPU" };
            float[] slots = { 63, 171, 307 };
            string[] useNum = { "1.6%", "500 MB", "2%" };
            float[] hers = { 1.6f, 3.1f, 2 }, rest = { 20.4f, 46.9f, 7 };
            for (int i = 0; i < 3; i++)
            {
                float x = slots[i];
                g.Text(names[i], fLbl, LblRed, new RectangleF(x, 140.4f, 40, 11.4f), GlassAlign.Left, 1, false);
                RectangleF meter = new RectangleF(x + 26, 144.1f, 36, 4);
                Mini(g, meter, hers[i], rest[i]);
                g.Text(useNum[i], fNum, Salmon, new RectangleF(meter.Right + 6, 139.9f, 60, 12.5f), GlassAlign.Left, 1, true);
            }
            g.Save();
            g.Translate(422, 141.6f);
            g.PushOpacity(.75f);
            g.Fill(arrow, Salmon);
            g.Pop();
            g.Restore();
        }
        private static void Mini(GlassCanvas g, RectangleF box, float her, float rest)
        {
            g.Fill(box, A(.1f, 255, 255, 255));
            float a = Math.Max(0, Math.Min(1, her / 100f)), b = Math.Max(0, Math.Min(1 - a, rest / 100f));
            float hw = her > 0 ? Math.Min(box.Width, Math.Max(2f, box.Width * a)) : 0;
            float rw = Math.Min(box.Width - hw, box.Width * b);
            if (hw > 0) g.Fill(new RectangleF(box.X, box.Y, hw, box.Height), Cyan);
            if (rw > 0) g.Fill(new RectangleF(box.X + hw, box.Y, rw, box.Height), MeterRed);
        }
        private void DrawTitleRow(GlassCanvas g)
        {
            g.Text("TOOLS", fTitleRow, Red, new RectangleF(0, 173.4f, 80, 28), GlassAlign.Left, 1, false);
            g.Text("[12]", fCount, Cyan, new RectangleF(73.6f, 177.9f, 40, 19), GlassAlign.Left, 1, false);
            KSmall(g, new RectangleF(118, 174.4f, 108, 26), "NEONI PAD \u203a", 1);
            g.Text("SORTING", fSort, MeterRed, new RectangleF(237.1f, 181.3f, 60, 12.1f), GlassAlign.Left, 1, false);
            RectangleF drop = new RectangleF(298, 173.4f, 140, 28);
            g.Fill(drop, A(.25f, 90, 18, 28));
            g.Inset(drop, A(.6f, 255, 95, 88), 1);
            g.Text("CATEGORY", fDrop, Ink, new RectangleF(drop.X + 10, drop.Y + (drop.Height - fDrop.Line) / 2, drop.Width - 36, fDrop.Line), GlassAlign.Left, 1, false);
            g.Save();
            g.Translate(drop.Right - 19, drop.Y + (drop.Height - 6) / 2);
            g.Fill(GlassPath.Poly(0, 0, 9, 0, 4.5f, 6), Ink);
            g.Restore();
        }
        private static void KSmall(GlassCanvas g, RectangleF box, string text, int tone)
        {
            g.Save();
            g.Translate(box.X, box.Y);
            Color fill = tone > 0 ? A(.1f, 94, 240, 246) : A(0, 232, 66, 70);
            Color ink = tone > 0 ? Cyan : Salmon;
            Color rim = tone > 0 ? A(.8f, 94, 240, 246) : ButtonRim;
            g.Fill(GlassPath.CutBottomRight(new RectangleF(0, 0, box.Width, box.Height), 7), fill);
            g.Fill(GlassPath.RimBottomRight(new RectangleF(0, 0, box.Width, box.Height), 7, 1), rim);
            g.Restore();
            GlassFont font = new GlassFont(GlassFace.Title, 700, 10, .12f, 10, true);
            g.Text(text, font, ink, new RectangleF(box.X, box.Y + (box.Height - font.Line) / 2, box.Width, font.Line), GlassAlign.Center, 1, false);
        }
        private void DrawChips(GlassCanvas g)
        {
            string[] names = { "ALL", "DO", "PLAY", "MAKE", "HER" };
            string[] icons = { "apps", "computer", "games", "code", "gifs" };
            GlassHue[] chipHues = { GlassHue.Rose, GlassHue.Cyan, GlassHue.Gold, GlassHue.Blue, GlassHue.Pink };
            int[] counts = { 12, 4, 3, 3, 2 };
            for (int i = 0; i < 5; i++)
            {
                RectangleF box = new RectangleF(i * 77, 210.4f, 70, 46);
                bool on = i == 0;
                Color fill = on ? A(.08f, 94, 240, 246) : A(.18f, 90, 18, 28);
                Color inkc = on ? Cyan : Red;
                g.Fill(box, fill);
                g.Inset(box, A(.35f, 255, 95, 88), 1);
                RectangleF ib = new RectangleF(box.X + (box.Width - 18) / 2, box.Y + 6.5f, 18, 18);
                if (!string.IsNullOrEmpty(icons[i])) GlassIconsPort.Plain(g, icons[i], ib, inkc);
                string number = counts[i].ToString();
                float lw = g.Measure(names[i], fChip, 100, 1).Width, sp = 4;
                float nw = g.Measure(number, fChip, 100, 1).Width;
                float tx = box.X + (box.Width - (lw + sp + nw)) / 2, ty = box.Y + 28.5f;
                g.Text(names[i], fChip, inkc, new RectangleF(tx, ty, lw + 4, 11), GlassAlign.Left, 1, false);
                g.Text(number, fChip, Color.FromArgb(191, inkc.R, inkc.G, inkc.B), new RectangleF(tx + lw + sp, ty, nw + 4, 11), GlassAlign.Left, 1, false);
            }
        }
        private void DrawGrid(GlassCanvas g)
        {
            float top = 266.4f, tileW = 102, step = 112;
            for (int i = 0; i < All.Length; i++)
            {
                GlassHomeTool tool = All[i];
                RectangleF box = new RectangleF((i % 4) * step, top + (i / 4) * 102, tileW, 92);
                ItemBack(g, box, i == 0, 0);
                GlassIconsPort.Glow(g, box, Hues[tool.Cat], .5f);
                GlassIconsPort.Rich(g, tool.Icon, new RectangleF(box.X + (box.Width - 38) / 2, box.Y + 17, 38, 38), Hues[tool.Cat], .8f);
                g.Text(Cats[tool.Cat], fTag, HueColour(Hues[tool.Cat]), new RectangleF(box.X + 7, box.Y + 7, box.Width - 14, 10), GlassAlign.Left, 1, false);
                g.Text(tool.Name, fName, Ink, new RectangleF(box.X + 4, box.Bottom - 7 - fName.Line, box.Width - 8, fName.Line), GlassAlign.Center, 2, false);
                if (i == 0) Brackets(g, new RectangleF(box.X - 5, box.Y - 5, box.Width + 10, box.Height + 10), Cyan);
            }
        }
        private static void Txt(GlassCanvas g, string text, GlassFont font, Color colour, RectangleF box, GlassAlign align)
        {
            g.Text(text, font, colour, new RectangleF(box.X, box.Y + (box.Height - font.Line) / 2, box.Width, font.Line), align, 1, false);
        }
        private static void Brackets(GlassCanvas g, RectangleF b, Color c)
        {
            float l = 12, w = 2;
            g.Fill(new RectangleF(b.Left, b.Top, l, w), c); g.Fill(new RectangleF(b.Left, b.Top, w, l), c);
            g.Fill(new RectangleF(b.Right - l, b.Top, l, w), c); g.Fill(new RectangleF(b.Right - w, b.Top, w, l), c);
            g.Fill(new RectangleF(b.Left, b.Bottom - w, l, w), c); g.Fill(new RectangleF(b.Left, b.Bottom - l, w, l), c);
            g.Fill(new RectangleF(b.Right - l, b.Bottom - w, l, w), c); g.Fill(new RectangleF(b.Right - w, b.Bottom - l, w, l), c);
        }
        private static void ItemBack(GlassCanvas g, RectangleF box, bool on, float hover)
        {
            g.Fill(box, on ? itemFadeOn : itemFade, box);
            g.Fill(box, on ? itemStripesOn : itemStripes, box);
            Color rim = on ? Color.FromArgb(140, 94, 240, 246) : Color.FromArgb((int)Math.Round((.3f + .6f * hover) * 255), 255, 95, 88);
            g.Inset(box, rim, 1);
        }
        internal static Color HueColour(GlassHue hue)
        {
            switch (hue)
            {
                case GlassHue.Cyan: return Cyan;
                case GlassHue.Gold: return Gold;
                case GlassHue.Blue: return Color.FromArgb(56, 176, 255);
                default: return Color.FromArgb(255, 79, 156);
            }
        }
        private void DrawStrip(GlassCanvas g, GlassHomeTool tool)
        {
            RectangleF strip = new RectangleF(0, 514.4f, 438, 71.2f);
            g.Fill(GlassPath.CutTopLeft(strip, 10), stripBed, strip);
            g.Fill(GlassPath.RimTopLeft(strip, 10, 1), Color.FromArgb(140, 255, 95, 88));
            Color hue = HueColour(Hues[tool.Cat]);
            RectangleF ib = new RectangleF(12, 529, 42, 42);
            RectangleF glyph = new RectangleF(20, 537, 26, 26);
            g.Fill(ib, Color.FromArgb(153, 40, 8, 14));
            g.Fill(ib, ibStripes, ib);
            g.Inset(ib, Color.FromArgb(140, hue.R, hue.G, hue.B), 1);
            GlassIconsPort.Rich(g, tool.Icon, glyph, Hues[tool.Cat], .7f);
            g.Text(tool.Name, fNameBig, Red, new RectangleF(66, 522.4f, 130, 21), GlassAlign.Left, 1, false);
            float nw = g.Measure(tool.Name, fNameBig, 130, 1).Width;
            g.Text("TOOL \u00b7 " + Cats[tool.Cat], fType, hue, new RectangleF(66 + nw + 8, 529.4f, 120, 11), GlassAlign.Left, 1, false);
            g.Text(tool.Caption, fCap, Ink, new RectangleF(66, 546.4f, 259, 31.2f), GlassAlign.Left, 2, true);
            RectangleF cta = new RectangleF(337, 533, 91, 34);
            g.Fill(GlassPath.CutBottomRight(cta, 8), Cyan);
            Color ctaInk = Color.FromArgb(6, 18, 26);
            g.Text("OPEN", fCtaSmall, ctaInk, new RectangleF(cta.X + 12, cta.Y + (cta.Height - fCtaSmall.Line) / 2, cta.Width - 22, fCtaSmall.Line), GlassAlign.Left, 1, false);
            float keyW = Math.Max(18f, g.Measure("F", fKey, 100, 1).Width + 10);
            RectangleF keyCap = new RectangleF(cta.Right - 10 - keyW, cta.Y + (cta.Height - 18) / 2, keyW, 18);
            g.Inset(keyCap, A(.65f, 6, 18, 26), 1);
            Txt(g, "F", fKey, ctaInk, keyCap, GlassAlign.Center);
        }
        private void DrawKofi(GlassCanvas g)
        {
            RectangleF box = new RectangleF(0, 592.6f, 438, 44);
            g.Fill(GlassPath.CutBottomRight(box, 10), Color.FromArgb(24, 244, 214, 70));
            g.Fill(GlassPath.RimBottomRight(box, 10, 1), Color.FromArgb(196, 244, 214, 70));
            RectangleF badge = new RectangleF(10, box.Y + 9, 26, 26);
            g.Fill(badge, Color.FromArgb(40, 244, 214, 70));
            g.Inset(badge, Color.FromArgb(140, 244, 214, 70), 1);
            GlassPath heart = GlassPath.Svg("M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z").Placed(15f / 24f, badge.X + 5.5f, badge.Y + 5.5f);
            g.Blur(heart, Color.FromArgb(95, 244, 214, 70), 2.5f);
            g.Fill(heart, Gold);
            g.Text("KEEP CAPRI & FREE MAX ONLINE", fKofiTitle, Gold, new RectangleF(46, box.Y + 7.5f, 283, 14.5f), GlassAlign.Left, 1, false);
            g.Text("ko-fi.com/lachysdev \u00b7 optional support", fKofiSub, Color.FromArgb(214, 244, 224, 142), new RectangleF(46, box.Y + 23.5f, 283, 13), GlassAlign.Left, 1, true);
            RectangleF cta = new RectangleF(337, box.Y + 7, 91, 30);
            g.Fill(GlassPath.CutBottomRight(cta, 8), Gold);
            g.Text("KO-FI \u203a", fCtaSmall, Color.FromArgb(26, 16, 6), new RectangleF(cta.X + 12, cta.Y + (cta.Height - fCtaSmall.Line) / 2, cta.Width - 22, fCtaSmall.Line), GlassAlign.Left, 1, false);
        }
        private void DrawFooter(GlassCanvas g)
        {
            g.Fill(new RectangleF(0, 644.6f, 438, 1), Color.FromArgb(178, 232, 66, 70));
            g.Text("CAPRI", new GlassFont(GlassFace.Title, 700, 11, .16f, 11, true), LblRed, new RectangleF(0, 662.1f, 50, 11), GlassAlign.Left, 1, false);
            string[] labels = { "HIDE", "BRING HERE", "RIDE CURSOR", "HOLOGRAM" };
            float x = 55.8f;
            for (int i = 0; i < 4; i++)
            {
                float w = (float)Math.Ceiling(g.Measure(labels[i], fK, 200, 1).Width) + 18;
                KSmall(g, new RectangleF(x, 655.6f, w, 24), labels[i], 0);
                x += w + 8;
            }
            string[] links = { "Support", "Check for updates", "Help", "Legacy UI" };
            x = 0;
            for (int i = 0; i < 4; i++)
            {
                float w = links[i].Length * 6.485f;
                g.Text(links[i], fLink, Soft, new RectangleF(x, 689.6f, w, 14.4f), GlassAlign.Left, 1, false);
                x += w + 16;
            }
            float qw = "Quit Capri".Length * 6.485f;
            g.Text("Quit Capri", fLink, Soft, new RectangleF(438 - qw, 689.6f, qw, 14.4f), GlassAlign.Left, 1, false);
        }
    }
    internal sealed class GlassHomeTool
    {
        public readonly string Id, Name, Icon, Caption;
        public readonly int Cat;
        public GlassHomeTool(string id, string name, int cat, string icon, string caption) { Id = id; Name = name; Cat = cat; Icon = icon; Caption = caption; }
    }
}

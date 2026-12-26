using System;
using System.Drawing;

namespace CapriDesktop
{
    
    
    
    internal struct GlassPose
    {
        public float Opacity, X, Y, ScaleX, ScaleY, Rotation, SkewX, Brightness, SplitX;

        public GlassPose(float opacity)
        {
            this = new GlassPose();
            Opacity = Math.Max(0, Math.Min(1, opacity));
            ScaleX = ScaleY = Brightness = 1;
        }
    }

    internal static class GlassMoves
    {
        public const float ReducedLookMs = 120, ReducedInMs = 160, ReducedQuickInMs = 140, ReducedQuickOutMs = 120;

        public const float LightMs = 150, RowLightMs = 140, GlowMs = 200, GlowOpacity = .85f;
        public const float PunchMs = 60, BounceMs = 240, HoverY = -2, IconHoverX = 2;
        public const float SmallPunch = .94f, TilePunch = .965f, WidePunch = .985f;
        public const float NavPunchY = 1, NavPunchScale = .9f;
        public const float RailMs = 200, RailColourMs = 150, RailInset = 7, RailWidth = 2;
        public static readonly Color RailHover = Color.FromArgb(255, 95, 88), Cyan = Color.FromArgb(94, 240, 246);

        public const float NavSnapMs = 300, ChipSnapMs = 280, PopMs = 320, PopScale = .6f;
        public const float ChipWidth = 70, ChipHeight = 46, ChipRim = 1, ChipOnAlpha = .35f, ChipGlow = 10, ChipGlowAlpha = .25f;

        public const float BootMs = 300, RiseMs = 320, RiseX = 18, ChildStepMs = 30;
        public const int LastChildStep = 6;
        public const float UpMs = 260, UpY = 7, RowLeadMs = 50, RowStepMs = 20, RowCapMs = 270;
        public const float DealMs = 270, DealY = 10, DealScale = .94f, TileStepMs = 16;
        public const float LockMs = 280, LockScale = 1.16f, SweepMs = 480, SweepWidths = 3.45f;
        public const float SheenLeft = -.5f, SheenWidth = .45f, SheenAngle = 100, SheenMiddle = .5f, SheenAlpha = .3f;

        public const float TypeMs = 300, CountMs = 300, WipeMs = 560, RollMs = 380;
        public const int TypeSteps = 12;
        public const float FlickFirstAt = .2f, FlickDimAt = .32f, FlickOnAt = .48f, FlickFirst = .85f, FlickDim = .3f;

        public const float DropMs = 200, DropY = -6, DropScaleY = .6f, DropOriginX = .5f, DropOriginY = 0;
        public const float TickMs = 300, TickScale = .55f;

        public const float ChargeMs = 460, ChargeFrom = -1, ChargeTo = 1, ChargeAngle = 90, ChargeAlpha = .6f;

        private static readonly float[] flickOffsets = { 0, FlickFirstAt, FlickDimAt, FlickOnAt, 1 };
        private static readonly float[] flickOpacity = { 0, FlickFirst, FlickDim, 1, 1 };

        public static float BootDelay(bool boot) { return boot ? BootMs : 0; }
        public static float ChildDelay(int index, bool boot = false) { return BootDelay(boot) + Math.Min(index, LastChildStep) * ChildStepMs; }
        public static float TileDelay(int index, bool boot = false) { return BootDelay(boot) + index * TileStepMs; }

        private static float Mix(float from, float to, float p) { return from + (to - from) * p; }

        public static float FadeIn(float t, float restOpacity = 1) { return restOpacity * GlassEase.Linear.At(t); }
        public static float FadeOut(float t, float restOpacity = 1) { return restOpacity * (1 - GlassEase.Linear.At(t)); }

        private static GlassPose Enter(float p, float x, float y, float restOpacity = 1)
        {
            GlassPose pose = new GlassPose(restOpacity * p);
            pose.X = x * (1 - p);
            pose.Y = y * (1 - p);
            return pose;
        }

        public static float Pop(float t) { return Mix(PopScale, 1, GlassEase.Back.At(t)); }
        public static GlassPose Rise(float t, float dir = 1) { return Enter(GlassEase.Out.At(t), dir * RiseX, 0); }
        public static GlassPose Up(float t, float restOpacity = 1) { return Enter(GlassEase.Out.At(t), 0, UpY, restOpacity); }

        public static GlassPose Drop(float t)
        {
            float p = GlassEase.Out.At(t);
            GlassPose pose = Enter(p, 0, DropY);
            pose.ScaleY = Mix(DropScaleY, 1, p);
            return pose;
        }

        public static float Type(float t, int chars = TypeSteps) { return GlassCurve.Step(t, chars, false); }
        public static float Flick(float t) { return GlassAnim.Keys(t, flickOffsets, flickOpacity, GlassEase.Linear); }

        public static GlassPose Deal(float t, float restY = 0, float restScale = 1)
        {
            float p = GlassEase.Out.At(t);
            GlassPose pose = new GlassPose(p);
            pose.Y = Mix(DealY, restY, p);
            pose.ScaleX = pose.ScaleY = Mix(DealScale, restScale, p);
            return pose;
        }

        public static GlassPose Lock(float t)
        {
            float p = GlassEase.Back.At(t);
            GlassPose pose = new GlassPose(p);
            pose.ScaleX = pose.ScaleY = Mix(LockScale, 1, p);
            return pose;
        }

        public static float Sweep(float t, float width = 1) { return SweepWidths * width * GlassEase.Out.At(t); }
        public static float Charge(float t, float width = 1) { return width * Mix(ChargeFrom, ChargeTo, GlassEase.Out.At(t)); }
        public const float DropItemMs = 220, DropSecondMs = 35, DropThirdMs = 70, DropArrowMs = 220, DropAngle = 180;
        public static float DropDelay(int index) { return index == 1 ? DropSecondMs : index == 2 ? DropThirdMs : 0; }

        public static float Tick(float t) { return Mix(TickScale, 1, GlassEase.Back.At(t)); }
    }
}

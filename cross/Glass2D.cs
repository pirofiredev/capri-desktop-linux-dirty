using System;
using System.Collections.Generic;
using System.Drawing;
using SkiaSharp;
namespace CapriDesktop
{
    internal static class GlassSkia
    {
        internal static void Checks(List<string> checks)
        {
            checks.Add("SKIP Glass2D renderer checks (renderer in progress)");
        }
    }
    internal static class GlassPreview
    {
        internal static void Checks(List<string> checks)
        {
            checks.Add("SKIP GlassPreview checks (renderer in progress)");
        }
    }
}

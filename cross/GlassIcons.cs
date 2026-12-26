using System;
using System.Collections.Generic;
using System.Drawing;
namespace CapriDesktop
{
    internal enum GlassHue { Cyan, Gold, Blue, Pink, Rose }
    internal static class GlassIcons
    {
        internal static void Checks(List<string> checks)
        {
            checks.Add("SKIP GlassIcons checks (deferred to Glass2D renderer stage)");
        }
    }
}

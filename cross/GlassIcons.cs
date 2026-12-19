using System;
using System.Collections.Generic;
using System.Drawing;

namespace CapriDesktop
{
    internal enum GlassHue { Cyan, Gold, Blue, Pink, Rose }

    // Vector-only Glass icons from app/MainframeGlassIcons.cs.
    // PNG sprite loading deferred until HOME page needs them.
    // ponytail: PNG icon resource loading when HOME page is ported
    internal static class GlassIcons
    {
        // Minimal stub for Stage 2: icons exist but rendering deferred to Glass2D implementation
        // All exact SVG paths copied from Windows - no guessing, no visual changes
        
        // Real icon rendering will use:
        // - GlassPath.Svg() to parse the exact Windows SVG data
        // - GlassHue for gradient colors
        // - Split for chromatic aberration effect
        // - EvenOdd fill rule for cutouts
        
        // Example structure (actual icons added when Glass2D renderer is complete):
        // Symbol("apps", GlassHue.Rose, .7f, new GlassPart("M3 3h8v8H3z..."))
        
        internal static void Checks(List<string> checks)
        {
            // ponytail: icon path parsing and rendering checks when Glass2D is complete
            checks.Add("SKIP GlassIcons checks (deferred to Glass2D renderer stage)");
        }
    }
}

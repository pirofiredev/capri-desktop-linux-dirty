using System;
using System.Collections.Generic;

namespace CapriDesktop
{
    internal static class GlassUiChecks
    {
        internal static void Checks(List<string> checks)
        {
            (string name, Action run)[] suites =
            {
                ("glass ui phase 1", GlassUiTest.Run),
                ("glass ui coords", GlassUiCoordinateTest.Run),
                ("glass ui alpha", GlassUiAlphaTest.Run),
                ("glass ui 6.2", GlassUi6_2Test.Run),
                ("glass ui 6.3", GlassUi6_3Test.Run),
                ("glass home integration", MainframeGlassHomeTest.Run)
            };
            foreach ((string name, Action run) in suites)
            {
                try
                {
                    run();
                    checks.Add("PASS " + name + ": interaction suite green");
                }
                catch (Exception ex)
                {
                    checks.Add("FAIL " + name + ": " + ex.Message);
                }
            }
        }
    }
}
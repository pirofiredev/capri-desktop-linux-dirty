using System;
using System.Collections.Generic;
using CapriDesktop;

// Stage 4's standalone renderer fixture checks. cross/Smoke.cs runs the same GlassFixtureChecks inside
// the full smoke; ci/check-linux.sh runs this one headless, with no display and no profile.
internal static class Program
{
    private static int Main(string[] args)
    {
        List<string> checks = new List<string>();
        GlassFixtureChecks.Checks(checks);
        int failed = 0;
        foreach (string line in checks)
        {
            Console.WriteLine(line);
            if (line.StartsWith("FAIL", StringComparison.Ordinal)) failed++;
        }
        Console.WriteLine(failed == 0 ? "glass fixture: " + checks.Count + " checks pass" : "glass fixture: " + failed + " of " + checks.Count + " checks failed");
        return failed == 0 ? 0 : 1;
    }
}

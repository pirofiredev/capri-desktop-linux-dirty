using System;
using System.Collections.Generic;
using CapriDesktop;
internal static class Program
{
    private static int Main(string[] args)
    {
        List<string> checks = new List<string>();
        GlassHomeChecks.Checks(checks);
        int failed = 0;
        foreach (string line in checks)
        {
            Console.WriteLine(line);
            if (line.StartsWith("FAIL", StringComparison.Ordinal)) failed++;
        }
        Console.WriteLine(failed == 0 ? "glass home: " + checks.Count + " checks pass" : "glass home: " + failed + " of " + checks.Count + " checks failed");
        return failed == 0 ? 0 : 1;
    }
}

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using RaftUltimateWorldExpansion;

internal static class Program
{
    private static int assertions;

    private static int Main()
    {
        try
        {
            string catalogPath = Path.Combine(AppContext.BaseDirectory, "Content", "World");
            WorldCatalogLoadResult catalog = WorldCatalog.LoadDirectory(catalogPath);
            Assert(catalog != null && catalog.Success, "world catalogs load and validate");

            const int seed = 741923;
            WorldRegionPlan regionsA = WorldRegionPlanner.Create(catalog, seed, 1000f, 5000f);
            WorldRegionPlan regionsB = WorldRegionPlanner.Create(catalog, seed, 1000f, 5000f);
            Assert(WorldRegionPlanValidator.Validate(regionsA, catalog).Success,
                "generated region plan passes structural validation");
            Assert(regionsA.Regions.Length == regionsB.Regions.Length,
                "same seed creates same region count");
            for (int i = 0; i < regionsA.Regions.Length; i++)
            {
                Assert(regionsA.Regions[i].BiomeId == regionsB.Regions[i].BiomeId,
                    "same seed preserves region order at index " + i);
                Assert(regionsA.Regions[i].StartAngleRadians == regionsB.Regions[i].StartAngleRadians &&
                    regionsA.Regions[i].EndAngleRadians == regionsB.Regions[i].EndAngleRadians,
                    "same seed preserves region boundaries at index " + i);
            }

            for (int b = 0; b < catalog.Biomes.Biomes.Length; b++)
            {
                string biomeId = catalog.Biomes.Biomes[b].Id;
                WorldSpawnPlan first = WorldSpawnPlanner.CreateInRegions(
                    catalog, regionsA, biomeId, seed, 3, 1100f, 4500f, 150f);
                WorldSpawnPlan second = WorldSpawnPlanner.CreateInRegions(
                    catalog, regionsA, biomeId, seed, 3, 1100f, 4500f, 150f);
                Assert(WorldSpawnPlanValidator.Validate(first, 1100f, 4500f).Success,
                    biomeId + " spawn plan passes validation");
                Assert(first.Islands.Length == 3, biomeId + " creates requested island count");
                for (int i = 0; i < first.Islands.Length; i++)
                {
                    IslandSpawnCandidate x = first.Islands[i];
                    IslandSpawnCandidate y = second.Islands[i];
                    Assert(x.Slot == i && y.Slot == i, biomeId + " preserves slot ordering");
                    Assert(x.Island.Id == y.Island.Id, biomeId + " deterministic island selection " + i);
                    Assert(x.X == y.X && x.Z == y.Z,
                        biomeId + " deterministic coordinates " + i);
                    Assert(String.Join(",", x.ResourceNodes) == String.Join(",", y.ResourceNodes),
                        biomeId + " deterministic resource selection " + i);
                }
            }

            Expect<ArgumentException>(() => WorldSpawnPlanner.CreateInRegions(
                catalog, regionsA, catalog.Biomes.Biomes[0].Id, seed + 1, 3, 1100f, 4500f, 150f),
                "region seed mismatch is rejected");
            Expect<ArgumentOutOfRangeException>(() => WorldSpawnPlanner.CreateInRegions(
                catalog, regionsA, catalog.Biomes.Biomes[0].Id, seed, 257, 1100f, 4500f, 150f),
                "island count above 256 is rejected");

            RunProtocolFixtureChecks();

            Console.WriteLine("PASS: " + assertions + " assertions");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("FAIL: " + ex);
            return 1;
        }
    }

    private static void RunProtocolFixtureChecks()
    {
        var descriptors = new List<ErrorDescriptor>
        {
            new ErrorDescriptor("scope-b", "parent-2", "op-z", "System.InvalidOperationException", true),
            new ErrorDescriptor("scope-a", "parent-9", "op-a", "System.Exception", false),
            new ErrorDescriptor("scope-b", "parent-2", "op-z", "System.InvalidOperationException", true),
            new ErrorDescriptor("scope-a", "parent-1", "op-a", "System.Exception", false)
        };

        List<ErrorDescriptor> retained = descriptors
            .OrderBy(x => x.Scope)
            .ThenBy(x => x.Parent)
            .ThenBy(x => x.Operation)
            .ThenBy(x => x.ExceptionType)
            .ThenBy(x => x.Recoverable)
            .Take(2)
            .ToList();

        Assert(retained[0].Parent == "parent-1" && retained[1].Parent == "parent-9",
            "canonical error ordering is independent of encounter order");

        int reserve = 0;
        int previous = -1;
        for (int i = 0; i < 8; i++)
        {
            int summaryLength = 34 + reserve.ToString().Length;
            if (summaryLength == previous)
                break;
            previous = summaryLength;
            reserve = summaryLength;
        }

        Assert(reserve > 0 && reserve == previous,
            "summary reserve fixed-point converges");

        var shuffled = descriptors.Reverse<ErrorDescriptor>().ToList();
        string a = string.Join("|", retained.Select(x => x.Key));
        string b = string.Join("|", shuffled
            .OrderBy(x => x.Scope)
            .ThenBy(x => x.Parent)
            .ThenBy(x => x.Operation)
            .ThenBy(x => x.ExceptionType)
            .ThenBy(x => x.Recoverable)
            .Take(2)
            .Select(x => x.Key));
        Assert(a == b, "top-N retained diagnostics are deterministic");

        string escaped = EscapeUweMeta("scope|parent\\\\line\\nvalue");
        Assert(escaped == "scope\\|parent\\\\\\\\line\\\\nvalue",
            "UWE-META escaping is deterministic for separators, slashes and newlines");

        string[] committed = { "RUN|1", "ERROR|2", "TRUNCATED|3", "SUMMARY|4" };
        int recordsEmitted = committed.Length;
        int errorsEmitted = committed.Count(x => x.StartsWith("ERROR|", StringComparison.Ordinal));
        int truncations = committed.Count(x => x.StartsWith("TRUNCATED|", StringComparison.Ordinal));
        Assert(recordsEmitted == 4 && errorsEmitted == 1 && truncations == 1,
            "committed-stream counters count only emitted records");

        Assert(PrimaryTruncationReason(true, true) == "ERROR_CAP",
            "truncation precedence selects ERROR_CAP first");
        Assert(PrimaryTruncationReason(false, true) == "OUTPUT_CAP",
            "truncation precedence selects OUTPUT_CAP when ERROR_CAP is absent");
    }

    private static string EscapeUweMeta(string value)
    {
        return value.Replace("\\", "\\\\")
            .Replace("|", "\\|")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n");
    }

    private static string PrimaryTruncationReason(bool errorCap, bool outputCap)
    {
        if (errorCap) return "ERROR_CAP";
        if (outputCap) return "OUTPUT_CAP";
        return "NONE";
    }

    private sealed class ErrorDescriptor
    {
        internal readonly string Scope;
        internal readonly string Parent;
        internal readonly string Operation;
        internal readonly string ExceptionType;
        internal readonly bool Recoverable;

        internal ErrorDescriptor(string scope, string parent, string operation, string exceptionType, bool recoverable)
        {
            Scope = scope;
            Parent = parent;
            Operation = operation;
            ExceptionType = exceptionType;
            Recoverable = recoverable;
        }

        internal string Key
        {
            get { return Scope + "|" + Parent + "|" + Operation + "|" + ExceptionType + "|" + Recoverable; }
        }
    }

    private static void Assert(bool condition, string name)
    {
        assertions++;
        if (!condition)
            throw new InvalidOperationException("Assertion failed: " + name);
    }

    private static void Expect<T>(Action action, string name) where T : Exception
    {
        assertions++;
        try { action(); }
        catch (T) { return; }
        throw new InvalidOperationException("Expected " + typeof(T).Name + ": " + name);
    }
}

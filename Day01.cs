using System.Diagnostics;

namespace AdventOfCode2026;

public static class Day01
{
    public static void Solve()
    {
        var stopwatch = Stopwatch.StartNew();
        var input = File.ReadAllLines("Day01.txt")
            .Select(int.Parse)
            .GroupBy(i => i)
            .OrderByDescending(g => g.Count())
            .ToArray();

        Console.WriteLine($"Solution1: {MultiplyValues(input.Take(3))}");
        Console.WriteLine($"Solution2: {MultiplyValues(input.TakeLast(3))}");
        Console.WriteLine($"Took     : {stopwatch.Elapsed}");
    }

    private static int MultiplyValues(IEnumerable<IGrouping<int, int>> values) =>
        values.Select(a => a.Key).Aggregate((a, b) => a * b);
}

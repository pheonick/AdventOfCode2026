using System.Diagnostics;

namespace AdventOfCode2026;

public static class Day01
{
    public static void Solve()
    {
        var stopwatch = Stopwatch.StartNew();
        var input = File.ReadAllLines("Day01.txt").Select(int.Parse);

        var dict = new Dictionary<int, int>();
        foreach (var line in input)
        {
            if (!dict.TryAdd(line, 1))
            {
                dict[line]++;
            }
        }

        Console.WriteLine($"Solution1: {dict.OrderByDescending(d => d.Value).Take(3).Select(a => a.Key).Aggregate((a, b) => a * b)}");
        Console.WriteLine($"Solution2: {dict.OrderBy(d => d.Value).Take(3).Select(a => a.Key).Aggregate((a, b) => a * b)}");
        Console.WriteLine($"Took     : {stopwatch.Elapsed}");
    }
}

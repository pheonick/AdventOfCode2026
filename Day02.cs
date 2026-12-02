using System.Diagnostics;

namespace AdventOfCode2026;

public class Day02
{
    const string reversePattern = "rvbgyo";
    private static readonly Dictionary<char, int> patternDict = new Dictionary<char, int>
    {
        {'r',0},
        {'o',1},
        {'y',2},
        {'g',3},
        {'b',4},
        {'v',5},
    };

    public static void Solve()
    {
        var stopwatch = Stopwatch.StartNew();

        var input = File.ReadAllText("Day02.txt").Select(c => c);
        var sum1 = 0;
        var prev = 'r';
        foreach (var curr in input)
        {
            sum1 += GetDistance(prev, curr);
            prev = curr;
        }

        var groups = input.CountBy(a => a);
        var sum2 = 0;
        prev = 'r';
        foreach (var curr in reversePattern.Where(p => groups.Select(g => g.Key).Contains(p)))
        {
            sum2 += GetDistance(prev, curr) + (groups.First(g => g.Key == curr).Value - 1) * 6;
            prev = curr;
        }

        Console.WriteLine($"Solution1: {sum1}");
        Console.WriteLine($"Solution2: {sum2}");

        Console.WriteLine($"Took: {stopwatch.Elapsed}");
    }

    private static int GetDistance(char prev, char curr)
    {
        var p = patternDict[prev];
        var c = patternDict[curr];

        var step = c - p;
        var abs = 6 + step;
        var mod = abs % 6;
        var wrap = mod + (step == 0 ? 6 : 0);

        return wrap;
    }
}

using System.Diagnostics;

namespace AdventOfCode2026;

public class Day03
{
    public static void Solve()
    {
        var stopwatch = Stopwatch.StartNew();

        var map = File.ReadAllLines("Day03.txt").Select(line => line.Select(ch => ch).ToArray()).ToArray();

        var solution1 = 0;
        for (var y1 = 0; y1 < map.Length; y1++)
        {
            var line1 = map[y1];
            for (var x1 = 0; x1 < line1.Length; x1++)
            {
                var c1 = line1[x1];
                if (c1 == '#')
                {
                    for (var x2 = x1 + 1; x2 < line1.Length; x2++)
                    {
                        var c2 = line1.ElementAtOrDefault(x2);
                        if (c2 == '#')
                        {
                            var y2 = y1 + x2 - x1;
                            var line2 = map.ElementAtOrDefault(y2);
                            if (line2?[x1] == '#' && line2?[x2] == '#')
                            {
                                solution1++;
                            }
                        }
                    }
                }
            }
        }

        var solution2 = 0;
        for (var y1 = 0; y1 < map.Length; y1++)
        {
            for (var x1 = 0; x1 < map[0].Length; x1++)
            {
                if (map[y1][x1] == '#')
                {
                    for (var y2 = y1; y2 < map.Length; y2++)
                    {
                        var yDiff = y2 - y1;

                        for (var x2 = x1 + 1; x2 < map[0].Length; x2++)
                        {
                            if (map[y1 + yDiff][x2] == '#')
                            {
                                var xDiff = x2 - x1;

                                if (map.CharAtOrDefault(y1 + xDiff, x1 - yDiff) == '#' && map.CharAtOrDefault(y1 + yDiff + xDiff, x2 - yDiff) == '#')
                                {
                                    solution2++;
                                }
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Solution1: {solution1}");
        Console.WriteLine($"Solution2: {solution2}");

        Console.WriteLine($"Took: {stopwatch.Elapsed}");
    }
}

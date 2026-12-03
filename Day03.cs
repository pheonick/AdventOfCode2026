using System.Diagnostics;

namespace AdventOfCode2026;

public class Day03
{
    public static void Solve()
    {
        var stopwatch = Stopwatch.StartNew();

        var map = File.ReadAllLines("Day03.txt").Select(line => line.Select(ch => ch).ToArray()).ToArray();

        var solution1 = 0;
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
                                    if (yDiff == 0)
                                    {
                                        solution1++;
                                    }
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

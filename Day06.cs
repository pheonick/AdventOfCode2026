using System.Diagnostics;

namespace AdventOfCode2026;

public class Day06
{
    public static void Solve()
    {
        var stopwatch = Stopwatch.StartNew();

        var input = File.ReadAllLines("Day06.txt").Select(line =>
        {
            var split = line.Split('-');

            return (int.Parse(split[0]), split[1].Split(',').Select(item => int.Parse(item)));
        });

        var grid = ConnectAll(input);

        var solution1 = GetCenter(grid);

        Console.WriteLine($"Solution1: {solution1}");

        Console.WriteLine($"Took: {stopwatch.Elapsed}");
    }

    private static int GetCenter(Dictionary<int, HashSet<int>> grid)
    {
        while (grid.GroupBy(x => x.Value.Count).Count() == 3)
        {
            var groups = grid.GroupBy(x => x.Value.Count).Where(count => count.Key != 4).SelectMany(group => group.Select(items => items.Key));

            // remove all 2 and 3
        }

        return grid.First().Key;
    }

    private static Dictionary<int, HashSet<int>> ConnectAll(IEnumerable<(int Point, IEnumerable<int> Connections)> input)
    {
        var all = new Dictionary<int, HashSet<int>>();

        foreach (var (point, connections) in input)
        {
            all.TryAdd(point, []);

            foreach (var connection in connections)
            {
                all[point].Add(connection);

                all.TryAdd(connection, []);
                all[connection].Add(point);
            }
        }

        return all;
    }
}

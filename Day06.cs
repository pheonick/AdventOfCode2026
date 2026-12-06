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

        var solution1 = GetCenter(ConnectAll(input));
        var solution2 = FindCoordinate(ConnectAll(input), [(1, (47, 30)), (2, (29, 59)), (3, (56, 35))], 2026);

        Console.WriteLine($"Solution1: {solution1}");
        Console.WriteLine($"Solution2: {solution2}");

        Console.WriteLine($"Took: {stopwatch.Elapsed}");
    }

    private static (int, int) FindCoordinate(Dictionary<int, HashSet<int>> grid, (int id, (int x, int y) point)[] anchors, int target)
    {
        var corners = grid.GroupBy(x => x.Value.Count).Where(count => count.Key == 2).SelectMany(group => group.Select(items => items.Key));

        var cornerA = corners.First();
        var distancesA = GetDistances(grid, cornerA);

        var cornerB = corners.Where(c => c != cornerA).MinBy(a => distancesA[a]);
        var distancesB = GetDistances(grid, cornerB);

        var side = distancesA[cornerB];

        (int x, int y) Coordinate(int id)
        {
            var x = (distancesA[id] - distancesB[id] + side) / 2;
            return (x, distancesA[id] - x);
        }

        var anchor = anchors[0];

        foreach (var swap in new bool[] { false, true })
        {
            foreach (var sx in new int[] { -1, 1 })
            {
                foreach (var sy in new int[] { -1, 1 })
                {
                    (int x, int y) Transform((int x, int y) point)
                    {
                        var (x, y) = swap ? (point.y, point.x) : point;
                        return (x * sx, y * sy);
                    }

                    var (x, y) = Transform(Coordinate(anchor.id));
                    var offset = (anchor.point.x - x, anchor.point.y - y);
                    (int x, int y) Position(int id)
                    {
                        var (x, y) = Transform(Coordinate(id));
                        return (x + offset.Item1, y + offset.Item2);
                    }

                    if (anchors.All(anchor => Position(anchor.id) == (anchor.point.x, anchor.point.y)))
                    {
                        return Position(target);
                    }
                }
            }
        }

        throw new InvalidOperationException("Not found.");
    }

    private static Dictionary<int, int> GetDistances(Dictionary<int, HashSet<int>> grid, int corner)
    {
        var distances = new Dictionary<int, int> { { corner, 0 } };
        var queue = new Queue<int>([corner]);

        while (queue.TryDequeue(out var item))
        {
            foreach (var neighbor in grid[item])
            {
                if (distances.TryAdd(neighbor, distances[item] + 1))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        return distances;
    }

    private static int GetCenter(Dictionary<int, HashSet<int>> grid)
    {
        while (grid.GroupBy(x => x.Value.Count).Count() == 3)
        {
            var toRemove = grid.GroupBy(x => x.Value.Count).Where(count => count.Key != 4).SelectMany(group => group.Select(items => items.Key));

            foreach (var itemToRemove in toRemove)
            {
                grid.Remove(itemToRemove);
                foreach (var gridItem in grid)
                {
                    gridItem.Value.Remove(itemToRemove);
                }
            }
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

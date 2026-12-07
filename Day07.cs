using System.Collections;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

public partial class Day07
{
    public static void Solve()
    {
        var stopwatch = Stopwatch.StartNew();

        var input = File.ReadAllLines("Day07.txt");

        var (points, calculatables, betweens) = GetItems(input);

        var solution1 = FindCoordinates(points, calculatables, betweens, "SHOVEL");
        Console.WriteLine($"Solution1: {solution1.x},{solution1.y}");

        var solution2 = FindCoordinatesPart2(points, calculatables, betweens, "X");
        Console.WriteLine($"Solution2: {solution2.x},{solution2.y}");

        Console.WriteLine($"Took: {stopwatch.Elapsed}");
    }

    private static (int x, int y) FindCoordinates(
        Dictionary<string, (int x, int y)> points,
        IEnumerable<(string target, (int x, int y) distance, string from)> calculatables,
        IEnumerable<(string target, (string a, string b) between)> betweens,
        string targetName)
    {
        var toDo = TraversalPathTo(targetName, calculatables, betweens).Reverse();

        foreach (var item in toDo)
        {
            foreach (var calculatable in calculatables.Where(x => x.target == item))
            {
                points.Add(calculatable.target, (points[calculatable.from].x + calculatable.distance.x, points[calculatable.from].y + calculatable.distance.y));
            }

            foreach (var between in betweens.Where(x => x.target == item))
            {
                points.Add(between.target, ((points[between.between.a].x + points[between.between.b].x) / 2, (points[between.between.a].y + points[between.between.b].y) / 2));
            }
        }

        return points[targetName];
    }

    private static IEnumerable<string> TraversalPathTo(string targetName, IEnumerable<(string target, (int x, int y) distance, string from)> calculatables, IEnumerable<(string target, (string a, string b) between)> betweens)
    {
        var seen = new HashSet<string>([targetName]);
        var queue = new Queue<string>([targetName]);

        while (queue.TryDequeue(out var item))
        {
            foreach (var calculatable in calculatables.Where(x => x.target == item))
            {
                if (seen.Add(calculatable.from))
                {
                    queue.Enqueue(calculatable.from);
                }
            }

            foreach (var between in betweens.Where(x => x.target == item))
            {
                if (seen.Add(between.between.a))
                {
                    queue.Enqueue(between.between.a);
                }

                if (seen.Add(between.between.b))
                {
                    queue.Enqueue(between.between.b);
                }
            }
        }

        return seen;
    }

    private static (int x, int y) FindCoordinatesPart2(
        Dictionary<string, (int x, int y)> points,
        IEnumerable<(string target, (int x, int y) distance, string from)> calculatables,
        IEnumerable<(string target, (string a, string b) between)> betweens,
        string targetName)
    {
        while (!points.ContainsKey(targetName))
        {
            var toDo = new Queue<string>(TraversalPathToPart2(targetName, calculatables, betweens).Reverse());
            var unknowns = new HashSet<string>();

            while (toDo.TryDequeue(out var item))
            {
                if (points.ContainsKey(item))
                {
                    continue;
                }

                foreach (var calculatable in calculatables.Where(x => x.target == item))
                {
                    if (!points.ContainsKey(calculatable.from))
                    {
                        unknowns.Add(calculatable.from);
                        continue;
                    }

                    points.Add(calculatable.target, (points[calculatable.from].x + calculatable.distance.x, points[calculatable.from].y + calculatable.distance.y));
                }

                foreach (var between in betweens.Where(x => x.target == item))
                {
                    var anyUnknowns = false;

                    if (!points.ContainsKey(between.between.a))
                    {
                        unknowns.Add(between.between.a);
                        anyUnknowns = true;
                    }

                    if (!points.ContainsKey(between.between.b))
                    {
                        unknowns.Add(between.between.b);
                        anyUnknowns = true;
                    }

                    if (anyUnknowns)
                    {
                        continue;
                    }

                    points.Add(between.target, ((points[between.between.a].x + points[between.between.b].x) / 2, (points[between.between.a].y + points[between.between.b].y) / 2));
                }
            }

            var queue = new Queue<string>(unknowns);

            while (queue.TryDequeue(out var item))
            {
                foreach (var calculatable in calculatables.Where(x => x.from == item))
                {
                    if (points.ContainsKey(calculatable.target))
                    {
                        points.Add(calculatable.from, (points[calculatable.target].x - calculatable.distance.x, points[calculatable.target].y - calculatable.distance.y));
                        unknowns.Remove(item);
                    }
                }

                foreach (var between in betweens.Where(x => x.between.a == item || x.between.b == item))
                {
                    if (points.ContainsKey(between.target) && points.ContainsKey(between.between.a) && !points.ContainsKey(between.between.b))
                    {
                        points.Add(between.between.b, ((points[between.target].x * 2) - points[between.between.a].x, (points[between.target].y * 2) - points[between.between.a].y));
                        unknowns.Remove(item);
                    }

                    if (points.ContainsKey(between.target) && points.ContainsKey(between.between.b) && !points.ContainsKey(between.between.a))
                    {
                        points.Add(between.between.a, ((points[between.target].x * 2) - points[between.between.b].x, (points[between.target].y * 2) - points[between.between.b].y));
                        unknowns.Remove(item);
                    }
                }
            }
        }

        return points[targetName];
    }

    private static IEnumerable<string> TraversalPathToPart2(string targetName, IEnumerable<(string target, (int x, int y) distance, string from)> calculatables, IEnumerable<(string target, (string a, string b) between)> betweens)
    {
        var seen = new HashSet<string>([targetName]);
        var queue = new Queue<string>([targetName]);

        while (queue.TryDequeue(out var item))
        {
            foreach (var calculatable in calculatables.Where(x => x.target == item || x.from == item))
            {
                if (seen.Add(calculatable.from))
                {
                    queue.Enqueue(calculatable.from);
                }

                if (seen.Add(calculatable.target))
                {
                    queue.Enqueue(calculatable.target);
                }
            }

            foreach (var between in betweens.Where(x => x.target == item || x.between.a == item || x.between.b == item))
            {
                if (seen.Add(between.between.a))
                {
                    queue.Enqueue(between.between.a);
                }

                if (seen.Add(between.between.b))
                {
                    queue.Enqueue(between.between.b);
                }

                if (seen.Add(between.target))
                {
                    queue.Enqueue(between.target);
                }
            }
        }

        return seen;
    }

    private static (
        Dictionary<string, (int x, int y)> points,
        IEnumerable<(string target, (int x, int y) distance, string from)> calculatables,
        IEnumerable<(string target, (string a, string b) between)> betweens
        ) GetItems(string[] input)
    {
        var points = new Dictionary<string, (int x, int y)>();
        var calculatables = new List<(string target, (int x, int y) distance, string from)>();
        var betweens = new List<(string target, (string a, string b) between)>();

        foreach (var line in input)
        {
            var isAt = IsAtRegex().Matches(line);
            if (isAt.Count != 0)
            {
                var match = isAt[0];

                var name = match.Groups["name"].Value;
                var x = int.Parse(match.Groups["x"].Value);
                var y = int.Parse(match.Groups["y"].Value);

                points.Add(name, (x, y));

                continue;
            }

            var isFrom = IsFromRegex().Matches(line);
            if (isFrom.Count != 0)
            {
                var match = isFrom[0];

                var targetName = match.Groups["targetName"].Value;
                var sx = match.Groups["sx"].Value == "+" ? 1 : -1;
                var x = int.Parse(match.Groups["x"].Value);
                var sy = match.Groups["sy"].Value == "+" ? 1 : -1;
                var y = int.Parse(match.Groups["y"].Value);
                var fromName = match.Groups["fromName"].Value;

                calculatables.Add((targetName, (sx * x, sy * y), fromName));

                continue;
            }

            var isBetween = IsBetweenRegex().Matches(line);
            if (isBetween.Count != 0)
            {
                var match = isBetween[0];

                var targetName = match.Groups["targetName"].Value;
                var betweenA = match.Groups["betweenA"].Value;
                var betweenB = match.Groups["betweenB"].Value;

                betweens.Add((targetName, (betweenA, betweenB)));

                continue;
            }

            throw new Exception("Unhandled inupt");
        }

        return (points, calculatables, betweens);
    }

    [GeneratedRegex(@"(?<name>\w+) is at (?<x>\d+),(?<y>\d+)")]
    private static partial Regex IsAtRegex();


    [GeneratedRegex(@"(?<targetName>\w+) is (?<sx>(-|\+))(?<x>\d+),(?<sy>(-|\+))(?<y>\d+) from (?<fromName>\w+)")]
    private static partial Regex IsFromRegex();


    [GeneratedRegex(@"(?<targetName>\w+) is between (?<betweenA>\w+) and (?<betweenB>\w+)")]
    private static partial Regex IsBetweenRegex();
}
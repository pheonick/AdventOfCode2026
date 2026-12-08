using System.Diagnostics;

namespace AdventOfCode2026;

public class Day08
{
    public static void Solve()
    {
        var stopwatch = Stopwatch.StartNew();

        var input = File.ReadAllLines("Day08.txt");

        var seed = input[0].Split(": ")[1];
        var start = int.Parse(input[1].Split(": ")[1]);
        var length = int.Parse(input[2].Split(": ")[1]);

        var solution1 = GetPassword(seed, start, length);
        Console.WriteLine($"Solution1: {solution1}");

        Console.WriteLine($"Took: {stopwatch.Elapsed}");
    }

    private static string GetPassword(string seed, int start, int length)
    {
        var password = seed;

        var i = 0;
        while (password.Length < start + length)
        {
            password = $"{password}{string.Concat(password[i..(i + ++i)].Reverse())}";
        }

        var startIndex = start - 1;
        return password[startIndex..(startIndex + length)];
    }
}

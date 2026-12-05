using System.Diagnostics;

namespace AdventOfCode2026
{
    public class Day04
    {
        public static void Solve()
        {
            var stopwatch = Stopwatch.StartNew();

            var input = File.ReadAllLines("Day04.txt");
            var solution1 = input.Sum(GetCycleSize);

            var megaInput = string.Concat(input);
            var solution2 = GetCycleSize(megaInput);

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");

            Console.WriteLine($"Took: {stopwatch.Elapsed}");
        }

        private static int GetCycleSize(string line)
        {
            for (var size = 1; size <= line.Length; size++)
            {
                if (HasCycle(line, size))
                {
                    return size;
                }
            }

            return line.Length;
        }

        private static bool HasCycle(string line, int size) => line
            .Select((ch, index) => (ch, index))
            .Where(x => x.ch != '?')
            .GroupBy(x => x.index % size)
            .All(group => group.Select(x => x.ch).Distinct().Count() == 1);
    }
}

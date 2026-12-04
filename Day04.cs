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

        private static bool HasCycle(string line, int size)
        {
            for (var offset = 0; offset < size; offset++)
            {
                var group = line
                    .Skip(offset)
                    .Where((ch, index) => index % size == 0 && ch != '?');

                if (!group.Any())
                {
                    continue;
                }

                if (group.Distinct().Skip(1).Any())
                {
                    return false;
                }
            }

            return true;
        }
    }
}

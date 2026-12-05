using System.Diagnostics;

namespace AdventOfCode2026
{
    public class Day05
    {
        public static void Solve()
        {
            var stopwatch = Stopwatch.StartNew();

            var actions = File.ReadAllText("Day05.txt")
                .Split()
                .Select(input => input.Trim("[]").ToString())
                .Select(input => GetAction(input));

            var solution1 = Calculate(actions, 3);
            var solution2 = Calculate(actions);

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");

            Console.WriteLine($"Took: {stopwatch.Elapsed}");
        }

        private static int Calculate(IEnumerable<Func<int, int>> actions, int? maxDepth = default)
        {
            var seen = new HashSet<int> { 0 };
            const int valueLimit = 10000;

            var queue = new Queue<(int Value, int Depth)>([(0, 0)]);
            while (queue.TryDequeue(out var item))
            {
                var (value, depth) = item;

                foreach (var action in actions)
                {
                    var newValue = action(value);
                    var newDepth = depth + 1;

                    if (newValue < valueLimit && seen.Add(newValue) && (maxDepth == default || newDepth < maxDepth))
                    {
                        queue.Enqueue((newValue, newDepth));
                    }
                }
            }

            return seen.Sum();
        }

        private static Func<int, int> GetAction(string input)
        {
            if (input == "oct")
            {
                return Oct;
            }
            else if (input == "bksp")
            {
                return Bksp;
            }
            else if (input.Contains('/'))
            {
                return new Func<int, int>((x) => x / int.Parse(input[1..]));
            }
            else if (input.Contains('*'))
            {
                return new Func<int, int>((x) => x * int.Parse(input[1..]));
            }
            else if (input.Contains("->"))
            {
                return new Func<int, int>((x) => int.Parse(x.ToString().Replace(int.Parse(input[0..1]).ToString(), int.Parse(input[3..]).ToString())));
            }
            else
            {
                return new Func<int, int>((x) => int.Parse($"{x}{input}"));
            }
        }

        private static int Bksp(int arg)
        {
            return arg / 10;
        }

        private static int Oct(int arg)
        {
            return Convert.ToInt32(Convert.ToString(arg, 8));
        }
    }
}

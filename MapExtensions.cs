namespace AdventOfCode2026;

internal static class MapExtensions
{
    extension(char[][] map)
    {
        public char? CharAtOrDefault(int y, int x)
        {
            return map.ElementAtOrDefault(y)?.ElementAtOrDefault(x);
        }
    }
}

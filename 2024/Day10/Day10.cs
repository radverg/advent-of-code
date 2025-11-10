namespace aoc._2024.Day10;

public static class Day10
{
    public static void Solve()
    {
        using var input = new StreamReader("Day10/input_example.txt");
        
        var map = input.LoadMap();

        var result1 = map.FindTrailheads()
            .Sum(t => map.TrailheadScore(t));
        
        Console.WriteLine(result1);

        var result2 = map.FindTrailheads()
            .Select(t => map.FindPaths(t))
            .Sum(t => t.Count());
        
        Console.WriteLine(result2);
    }
    
    public static int TrailheadScore(this char[][] map, (int row, int col) trailhead)
    {
        var scr = map.Walk(trailhead)
            .Count(pos => map.At(pos) == '9');
 
        return scr;
    }
    
    public static IEnumerable<(int row, int col)[]> FindPaths(this char[][] map, (int row, int col) trailhead)
    {
        var visited = new HashSet<(int row, int col)>();
        var queue = new Queue<(int row, int col)[]>();
        
        queue.Enqueue(new[] { trailhead });
        
        while (queue.Count > 0)
        {
            var path = queue.Dequeue();
            var current = path.Last();
            if (!visited.Add(current)) continue;

            if (map.At(current) == '9')
            {
                yield return path;
            }

            foreach (var neighbor in map.Neighbors(current))
            {
                if (map.InBounds(neighbor) && 
                    map.IsUphill(current, neighbor))
                {
                    var newPath = new List<(int row, int col)>(path) { neighbor };
                    queue.Enqueue(newPath.ToArray());
                }
            }
        }
    }
    
    public static IEnumerable<(int row, int col)> Walk(this char[][] map, (int row, int col) @from)
    {
        var visited = new HashSet<(int row, int col)>();
        var queue = new Queue<(int row, int col)>();
        
        queue.Enqueue(from);
        
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!visited.Add(current)) continue;
            yield return current;

            foreach (var neighbor in map.Neighbors(current))
            {
                if (map.InBounds(neighbor) && 
                    map.IsUphill(current, neighbor))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }
        
    }
    
    public static IEnumerable<(int row, int col)> Neighbors(this char[][] map, (int row, int col) pos)
    {
        yield return (pos.row - 1, pos.col); // Up
        yield return (pos.row + 1, pos.col); // Down
        yield return (pos.row, pos.col - 1); // Left
        yield return (pos.row, pos.col + 1); // Right
    }
    
    public static bool InBounds(this char[][] map, (int row, int col) pos) =>
        pos.row >= 0 && pos.row < map.Length &&
        pos.col >= 0 && pos.col < map[pos.row].Length;

    public static bool IsUphill(this char[][] map, (int row, int col) from, (int row, int col) to) => 
        map.At(from) == map.At(to) - 1;

    public static char At(this char[][] map, (int row, int col) pos) =>
        map[pos.row][pos.col];
    
    public static IEnumerable<(int row, int col)> FindTrailheads(this char[][] map) =>
        from row in Enumerable.Range(0, map.Length) 
        from col in Enumerable.Range(0, map[row].Length)
        where map[row][col] == '0'
        select (row, col);

    public static char[][] LoadMap(this TextReader input) =>
        input.ReadLines()
            .Select(line => line.ToCharArray())
            .ToArray();
}
namespace aoc._2024.Day8;

public static class Day8
{

    public static void Solve()
    {
        using var input = new StreamReader("Day8/input.txt");

        var map = input.LoadMap();

        var result1 = map.FindCharacterGroups()
            .SelectMany(g => g.EnumeratePointPairs().Select(map.SingleLevelAntinodes))
            .SelectMany(x => x)
            .Distinct()
            .Count();
        
        Console.WriteLine(result1);
        
        var result2 = map.FindCharacterGroups()
            .SelectMany(g => g.EnumeratePointPairs().Select(map.SignalSpreadAntinodes))
            .SelectMany(x => x)
            .Distinct()
            .Count();
        
        Console.WriteLine(result2);

    }
    
    public static IEnumerable<(Point, Point)> EnumeratePointPairs(this IEnumerable<Point> points) =>
        from p1 in points
        from p2 in points
        where p1 != p2
        select (p1, p2);
    
    public static IEnumerable<IGrouping<char, Point>> FindCharacterGroups(this char[][] map) =>
        map.EnumerateMap()
            .Where(p => !map.IsFree(p))
            .GroupBy(map.At)
            .ToArray();

    public static IEnumerable<Point> SignalSpreadAntinodes(this char[][] map, (Point, Point) points) =>
    [
        ..SignalSpreadAntinodes(points.Item1, points.Item2).TakeWhile(map.InBounds), 
        ..SignalSpreadAntinodes(points.Item2, points.Item1).TakeWhile(map.InBounds)
    ];

    public static IEnumerable<Point> SingleLevelAntinodes(this char[][] map, (Point, Point) points) =>
    [
        ..SignalSpreadAntinodes(points.Item1, points.Item2).Skip(1).Take(1).Where(map.InBounds),
        ..SignalSpreadAntinodes(points.Item2, points.Item1).Skip(1).Take(1).Where(map.InBounds)
    ];
    
    public static IEnumerable<Point> SignalSpreadAntinodes(Point @from, Point over)
    {
        var dist = new Point(over.X - from.X, over.Y - from.Y);
        Point current = from;
        while (true)
        {
            current = new Point(@current.X + dist.X, @current.Y + dist.Y);
            yield return current;
        } 
    }
    
    public static bool InBounds(this char[][] map, Point point) =>
        point.Y >= 0 && point.Y < map.Length && point.X >= 0 && point.X < map[point.Y].Length;
    
    public static bool IsFree(this char[][] map, Point point) =>
        map.InBounds(point) && map.At(point) == '.';
    
    public static IEnumerable<Point> EnumerateMap(this char[][] map) =>
        from row in Enumerable.Range(0, map.Length)
        from col in Enumerable.Range(0, map[row].Length)
        select new Point(col, row);
    
    public static char At(this char[][] map, Point point) =>
        map[point.Y][point.X];


    public record Point(int X, int Y);
    
    public static char[][] LoadMap(this TextReader input) =>
        input.ReadLines()
            .Select(line => line.ToCharArray())
            .ToArray();
}

namespace aoc._2024.Day6;

public static class Day6
{

    public static void Solve()
    {
        
        using var input = new StreamReader("Day6/input.txt");

        var map = input.ReadLines()
            .Select(l => l.ToCharArray())
            .ToArray();

        var result1 = map
            .FindPosition()
            .Walk(map)
            .TakeWhile(p => map.InBounds(p.Point))
            .Distinct()
            .Count();
    
        Console.WriteLine(result1);

        var result2 = map.FindPosition()
            .PossibleObstacles(map)
            .Distinct()
            .Count();
        
        Console.WriteLine(result2);



    }
    
    public record Position(Point Point, char Direction)
    {
        public Position StepForward() => 
            this with {Point = Point.Move(Direction)};
    }

    public static bool ReachesSamePosition(this Position pos, char[][] map, Point obstacle)
    {
        var visited = new HashSet<Position>();
        Position current = pos;
        
        while (map.InBounds(current.Point) && visited.Add(current))
        {
            current = current.Step(map, obstacle);
        }

        return map.InBounds(current.Point);

    }
    
    public static IEnumerable<Point> PossibleObstacles(this Position position, char[][] map)
    {
        return position.Walk(map)
            .Skip(1)
            .TakeWhile(pos => map.InBounds(pos.Point))
            .Where(obstacle => position.ReachesSamePosition(map, obstacle.Point))
            .Select(pos => pos.Point);
    }
    
    public static bool InBounds(this char[][] map, Point point) =>
        point.X >= 0 && point.X < map.Length && point.Y >= 0 && point.Y < map[0].Length;

    public static IEnumerable<Position> Walk(this Position position, char[][] map)
    {
        yield return position;
        while (true)
        {
            position = position.Step(map);
            yield return position;
        }
    }

    public static Position FindPosition(this char[][] map)
        => map.Enumerate()
            .Where(pos => Directions.Contains(map.GetOnPoint(pos)))
            .Select(pos => new Position(pos, map.GetOnPoint(pos)))
            .First();

    public static Position Step(this Position position, char[][] map) =>
        position.StepForward() is { } next && !map.IsObstacle(next.Point)
            ? next
            : position.TurnRight();
    
    public static Position Step(this Position position, char[][] map, Point emplacedObstacle) =>
        position.StepForward() is { } next && (!map.IsObstacle(next.Point, emplacedObstacle)) 
            ? next
            : position.TurnRight();

    private static bool IsObstacle(this char[][] map, Point nextPoint, Point emplacedObstacle) => 
        map.InBounds(nextPoint) && map.GetOnPoint(nextPoint) == '#' || nextPoint == emplacedObstacle;

    public static bool IsObstacle(this char[][] map, Point point) =>
        map.InBounds(point) && map[point.X][point.Y] == '#';

    private static char TurnRight(this char direction) => 
        Directions[(Directions.IndexOf(direction) + 1) % Directions.Length];

    private static Position TurnRight(this Position position) =>
        position with {Direction = position.Direction.TurnRight()};

    public static char GetOnPoint(this char[][] map, Point point)
    {
        if (!map.InBounds(point))
            throw new ArgumentOutOfRangeException(nameof(point), "Point is out of bounds of the map.");
        return map[point.X][point.Y];
    }
    
    public static IEnumerable<Point> Enumerate(this char[][] map) => 
        from row in Enumerable.Range(0, map.Length)
        from col in Enumerable.Range(0, map[0].Length)
        select new Point(row, col);
    
    public static string Directions => "^>v<";
    public record Point(int X, int Y);
    
    public static Point Move(this Point point, char direction)
    {
        return direction switch
        {
            '^' => new Point(point.X - 1, point.Y),
            '>' => new Point(point.X, point.Y + 1),
            'v' => new Point(point.X + 1, point.Y),
            '<' => new Point(point.X, point.Y - 1),
            _ => throw new ArgumentException($"Invalid direction: {direction}")
        };
    }

    
}
namespace aoc.KesVosy;

public static class KesVosy
{
    public static void Run()
    {

        var board = new BoardState(
            new Point(9, 9), 9,
            [
                new Point(6, 0),
                new Point(3, 1),
                new Point(1, 2),
                new Point(7, 3),
                new Point(5, 4),
                new Point(0, 5),
                new Point(2, 6),
                new Point(4, 7),
                new Point(8, 8)
            ]);

        var bs = board.Bees.ToHashSet();
        var moves = 
            from b1 in bs
            from b2 in bs
            from b3 in bs
            from m1 in b1.Adjacent()
            from m2 in b2.Adjacent()
            from m3 in b3.Adjacent()
            select new Move((b1, m1), (b2, m2), (b3, m3));

        foreach (var move in moves.Where(board.TestMove))
        {
            Console.WriteLine(move);
        }
        
        // Result 
        // N 49 10.563
        // E 16 36.110
        // A = 5 
        // B = 6
        // C = 3
        // D = 1  
        // E = 1
        // F = 0 
    }
    
}

public record Move
{
    public (Point from, Point to)[] IndividualMoves { get; }

    public Move(params (Point @from, Point to)[] individualMoves)
    {
        IndividualMoves = individualMoves;
    }
    
    public Move Revert() => 
        new(IndividualMoves.Select(mv => (mv.to, mv.from)).ToArray());

    public override string ToString() => 
        string.Join(", ", IndividualMoves.Select(m => $"{m.from} -> {m.to}"));
}

public record Point(int X, int Y)
{
    public bool Attacks(Point other) => 
        !other.Equals(this) &&
        (X == other.X || Y == other.Y || Math.Abs(X - other.X) == Math.Abs(Y - other.Y));
    
    public IEnumerable<Point> Adjacent()
    {
        yield return new Point(X - 1, Y);
        yield return new Point(X + 1, Y);
        yield return new Point(X, Y - 1);
        yield return new Point(X, Y + 1);
        yield return new Point(X - 1, Y - 1);
        yield return new Point(X + 1, Y + 1);
        yield return new Point(X - 1, Y + 1);
        yield return new Point(X + 1, Y - 1);
    }
}

public record BoardState(Point Size, int BeeCount, HashSet<Point> Bees)
{
    // State evaluation
    public bool InBounds(Point pos) => 
        pos.X >= 0 && pos.X < Size.X && pos.Y >= 0 && pos.Y < Size.Y;
    
    public bool AllBeesAreThere() => Bees
        .Where(InBounds)
        .Count() == BeeCount;

    public bool NoBeesAttackEachOther() =>
        !Bees.SelectMany(_ => Bees, (b1, b2) => (b1, b2))
            .Any(b => b.b1.Attacks(b.b2));

    public bool IsValid() => 
        AllBeesAreThere() && NoBeesAttackEachOther();
    
    
    // Moving 
    private void ApplyMove(Move move)
    {
        foreach (var moveIndividualMove in move.IndividualMoves)
        {
            Bees.Remove(moveIndividualMove.from);
            Bees.Add(moveIndividualMove.to);
        }
    }

    public bool TestMove(Move move)
    {
        ApplyMove(move);
        var isValid = IsValid();
        ApplyMove(move.Revert());
        return isValid;
    }
}

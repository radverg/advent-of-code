namespace aoc._2024.Day1;

public static class Day1
{
    

    public static (List<int> right, List<int> left) ReadLists(this TextReader text)
    {
        (List<int> left, List<int> right) = (new(), new());

        while (text.ReadLine() is string line)
        {
            var vals = line.ParseInts();
            left.Add(vals[0]);
            right.Add(vals[1]);
        }
        
        return (left, right);
    }

    public static void Solve()
    {
        var (left, right) = Console.In.ReadLists();

        var (oleft, oright) = (left.Order(), right.Order());
        
        // Part 1
        var result = Enumerable.Zip(oleft, oright)
            .Aggregate(0, (i, tuple) => i + Math.Abs(tuple.First - tuple.Second));
        
        // Part 2
        var result2 = left.Select(l => right.Count(r => r == l) * l)
            .Sum();

        var result22 = left.Join(right, l => l, r => r, (l, r) => l)
            .Sum();
        
        
        Console.WriteLine(result);
        Console.WriteLine(result2);
        Console.WriteLine(result22);
    }

    
}
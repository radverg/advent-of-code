namespace aoc._2024.Day2;

public static class Day2
{
    public static void Solve()
    {
        var data = Console.In.LoadListOfLists();

        var result = data.Count(l => Enumerable.Range(0, l.Count).Any(s =>
        {
            var lst = l.Take(s).Concat(l.Skip(s + 1)).ToList();
            var tmp = lst.Zip(lst.Skip(1))
                .Select(x => x.First - x.Second)
                .ToList();

            var distanceOk = tmp.All(x => Math.Abs(x) <= 3);
            var incrDecr = tmp.All(x => x < 0) || tmp.All(x => x > 0);
            return distanceOk && incrDecr;
        }));
        
        Console.WriteLine(result);
    }

    public static List<List<int>> LoadListOfLists(this TextReader reader)
    {
        var l = new List<List<int>>();
        
        while (reader.ReadLine() is string line)
        {
            l.Add(line.ParseInts());    
        }
        
        return l;
    }
}
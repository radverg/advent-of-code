using System.Text.RegularExpressions;

namespace aoc._2024.Day5;

public static class Day5
{
    public static void Solve()
    {
        using var sr = new StreamReader("Day5/input.txt");
        
        var rules = LoadRules(sr).ToHashSet().ToComparison();
        var updates = LoadUpdates(sr).ToList();

        var result1 = updates
            .GetCorrectlyArranged(rules)
            .Sum(MiddleElement);

        Console.WriteLine(result1);
        
        var result2 = updates
            .Where(u => !u.IsCorrectlyArranged(rules))
            .Sum(u => MiddleElement(u.Order(Comparer<int>.Create(rules)).ToList()));
        
        Console.WriteLine(result2);
        
    }

    private static Comparison<int> ToComparison(this HashSet<(int, int)> rules) =>
        (a, b) => rules switch
        {
            _ when rules.Contains((a, b)) => -1,
            _ when rules.Contains((b, a)) => +1,
            _ => 0
        };
    
    private static int MiddleElement(List<int> arg) =>
        arg[arg.Count / 2];

    private static IEnumerable<List<int>> GetCorrectlyArranged(this List<List<int>> updates, Comparison<int> comparison )
        => updates.Where(u => u.IsCorrectlyArranged(comparison));

    private static bool IsCorrectlyArranged(this List<int> list,Comparison<int> comparison) =>
        !list.SelectPairs()
            .Any(p => comparison(p.Item1, p.Item2) > 0);

    private static bool ViolatedBy(this List<(int, int)> rules, (int, int) pair) => 
        rules.Contains((pair.Item2, pair.Item1));

    private static IEnumerable<(int, int)> SelectPairs(this List<int> values)
    {
        var selectPairs = values.Index()
            .SelectMany(v =>
                    values.Skip(v.Index + 1), (tuple, i) => (tuple.Item, i)
            ).ToList();
        
        return selectPairs;
    }

    private static IEnumerable<List<int>> LoadUpdates(this TextReader input)
    {
        while (input.ReadLine() is string line)
        {
            yield return Regex.Matches(line, "\\d+").Select(m => int.Parse(m.Value)).ToList();
        }
    }

    private static IEnumerable<(int, int)> LoadRules(this TextReader input)
    {
        while (input.ReadLine() is string line && !string.IsNullOrWhiteSpace(line))
        {
            var spl = line.Split("|");
            yield return (int.Parse(spl[0]), int.Parse(spl[1]));
        }
        
    }
}
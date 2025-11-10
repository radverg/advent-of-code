namespace aoc._2024.Day7;

public static class Day7
{

    public static void Solve()
    {
        using var input = new StreamReader("Day7/input.txt");
        
        var equations = input.LoadEquations().ToArray();

        var result1 = equations
            .Where(e => e.CanComputeResult())
            .Sum(e => e.Result);
        
        Console.WriteLine(result1);
        
        var result2 = equations
            .Where(e => e.CanComputeWithConcatenation())
            .Sum(e => e.Result);
        
        Console.WriteLine(result2);
        
    }



    public static IEnumerable<Equation> LoadEquations(this TextReader input) =>
        input.ReadLines()
            .Select(line => line.ParseLongs())
            .Select(nums => new Equation(nums.First(), nums.Skip(1).Select(Convert.ToInt32).ToArray()));
}

public record Equation(long Result, int[] Inputs)
{
    public bool CanComputeResult()
    {
        var computed = new HashSet<long>() { Inputs.First() };

        foreach (var input in Inputs.Skip(1))
        {
            var additions = computed
                .Select(c => c + input)
                .Where(r => r <= Result);
            
            var multiplications = computed
                .Select(c => c * input)
                .Where(r => r <= Result);
            
            computed = [ ..additions, ..multiplications ];
            if (computed.Contains(Result)) return true;
        }

        return false;
    }

    public bool CanComputeWithConcatenation()
    {
        var computed = new HashSet<long>() { Inputs.First() };
        foreach (var input in Inputs.Skip(1))
        {
            var additions = computed
                .Select(c => c + input)
                .Where(r => r <= Result);
            
            var multiplications = computed
                .Select(c => c * input)
                .Where(r => r <= Result);
            
            var concatenations = computed
                .Select(c => long.Parse($"{c}{input}"))
                .Where(r => r <= Result);
            
            computed = [ ..additions, ..multiplications, ..concatenations ];
            if (computed.Contains(Result)) return true;
        }

        return false;
    }
};

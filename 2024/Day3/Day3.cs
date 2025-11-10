using System.Text.RegularExpressions;

namespace aoc._2024.Day3;

public static class Day3
{
    public static void Solve()
    {
        var instructions = Console.In.GetInstructions().ToList(); 
        var result = instructions.OfType<MulInstruction>()
            .Sum(i => i.GetResult());

        Console.WriteLine(result);
        
        var result2 = instructions
            .Aggregate(
                (enabled: true, sum: 0), 
                (state, instruct) => instruct switch
                {
                    DoInstruction => (true, state.sum),
                    DontDoInstruction => (false, state.sum),
                    MulInstruction mul when state.enabled => (state.enabled, state.sum + mul.GetResult()),
                    _ => state
                }, 
                tuple => tuple.sum);
        
        
        Console.WriteLine(result2);
    }

    
    public abstract record Instruction();
    public record DoInstruction() : Instruction;
    public record DontDoInstruction() : Instruction;

    public record MulInstruction(int A, int B) : Instruction
    {
        public int GetResult() => A * B;
    };
    
    
    public static IEnumerable<Instruction> GetInstructions(this TextReader input)
    {
        var instructionRegex = new Regex(@"(?<do>do\(\))|(?<dont>don't\(\))|(?<mul>mul\((?<a>\d+),(?<b>\d+)\))");
        return instructionRegex.Matches(input.ReadToEnd())
            .Select(match => match switch
            {
                _ when match.Groups["do"].Success => (Instruction)new DoInstruction(),
                _ when match.Groups["dont"].Success => new DontDoInstruction(),
                _ => new MulInstruction(int.Parse(match.Groups["a"].Value), int.Parse(match.Groups["b"].Value))
            });
    }
    
    
}
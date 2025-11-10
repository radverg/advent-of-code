namespace aoc._2024.Day11;

public static class Day11
{
    public static void Solve()
    {
        using var input = new StreamReader("Day11/input.txt");
        var stoneArray = input.ReadToEnd().ParseLongs();
        
        LinkedList<long> stoneLine = new LinkedList<long>(stoneArray);
        // Part 1 - perform 25 blinks
        foreach (var _ in Enumerable.Range(0, 25))
        {
            stoneLine.Blink();
            // Console.WriteLine(string.Join(" ", stoneLine));
        }
        
        // Part 2 - perform 75 blinks
        var cnt2 = Blink2(stoneArray, 75);
        Console.WriteLine(cnt2);
        
    }

    public static long Blink2(this List<long> stones, int times)
    {
        Dictionary<long, long> stoneCounts = stones.GroupBy(s => s)
            .ToDictionary(g => g.Key, g => g.LongCount());

        foreach (var _ in Enumerable.Range(0, times))
        {
            stoneCounts = stoneCounts.Iter();
        }

        return stoneCounts.Values.Sum();
    }

    public static Dictionary<long, long> Iter(this Dictionary<long, long> stoneCounts)
    {
        var newStoneCounts = new Dictionary<long, long>();
        foreach (var (stn, cnt) in stoneCounts)
        {
            switch (stn)
            {
                case 0:
                    newStoneCounts.AddStn(1, cnt);
                    break;
                case not 0 when stn.HasEvenDigits(): 
                    var spl = stn.Split();
                    newStoneCounts.AddStn(spl.firstHalf, cnt);
                    newStoneCounts.AddStn(spl.secondHalf, cnt);
                    break;
                default:
                    newStoneCounts.AddStn(stn * 2024, cnt);
                    break;
            }
        }
        
        return newStoneCounts;
    }
    
    public static void AddStn(this Dictionary<long, long> dict, long stn, long count)
    {
        if (!dict.TryAdd(stn, count))
        {
            dict[stn] += count;
        }
    }
    
    public static void Blink(this LinkedList<long> stoneline)
    {
        var currentStone = stoneline.First;
        while (currentStone is not null)
        {
            currentStone = currentStone.Transform();
        }
    }

    public static LinkedListNode<long>? Transform(this LinkedListNode<long> stone)
    {
        switch (stone.Value)
        {
            case 0: 
                return stone.ReplaceWith(1).Next; 
            case not 0 when stone.Value.HasEvenDigits(): 
                return stone.Split().Next?.Next;
            default:
                return stone.ReplaceWith(stone.Value * 2024).Next;
        }
    }

    public static LinkedListNode<long> ReplaceWith(this LinkedListNode<long> stone, long newValue)
    {
        var newNode = new LinkedListNode<long>(newValue);
        stone.List!.AddAfter(stone, newNode);
        stone.List.Remove(stone);
        return newNode;
    }
    
    public static bool HasEvenDigits(this long number)
    {
        var digitCount = number.ToString().Length;
        return digitCount % 2 == 0;
    }
    
    public static LinkedListNode<long> Split(this LinkedListNode<long> stone)
    {
        var (firstHalf, secondHalf) = Split(stone.Value);

        var firstNode = new LinkedListNode<long>(firstHalf);
        var secondNode = new LinkedListNode<long>(secondHalf);
        
        stone.List!.AddBefore(stone, firstNode);
        stone.List.AddAfter(firstNode, secondNode);
        stone.List.Remove(stone);
        return firstNode;
    }

    private static (long firstHalf, long secondHalf) Split(this long stone)
    {
        var valueStr = stone.ToString();
        var mid = valueStr.Length / 2;
        var firstHalf = long.Parse(valueStr[..mid]);
        var secondHalf = long.Parse(valueStr[mid..]);
        return (firstHalf, secondHalf);
    }
}
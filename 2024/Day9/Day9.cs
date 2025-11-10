namespace aoc._2024.Day9;

public static class Day9
{
    public static void Solve()
    {
        using var input = new StreamReader("Day9/input.txt");

        var blocks = input.LoadDiskBlocks();
        var checksum = blocks.DefragmentFromRight()
            .Index()
            .Where(i => i.Item != -1)
            .Sum(i => i.Index * (long)i.Item);

        Console.WriteLine(checksum);
        
        var checksum2 = blocks.DefragmentFitFiles()
            .Index()
            .Where(i => i.Item != -1)
            .Sum(i => i.Index * (long)i.Item);

        Console.WriteLine(checksum2);
    }

    public record FileF(int Id, int Size, int Index);
    
    public static IEnumerable<int> DefragmentFitFiles(this int[] blocks)
    {
        // lets just work on copy
        var newBlocks = blocks.ToArray();
        int itercnt = 0;
        // For each file id block
        foreach (FileF file in blocks.FilesDescending())
        {
            // Check if we have any free space
            var free = newBlocks.FindFreeSpacesFast().FirstOrDefault(f => f.Size >= file.Size && f.Index < file.Index);
            if (free is { } space)
            {
                newBlocks.MoveFile(file, space);
            } 
            
            itercnt++;
        }

        return newBlocks;
    }
    
    public static void MoveFile(this int[] blocks, FileF file, FileF space)
    {
        // Move file to the free space
        for (int i = 0; i < file.Size; i++)
        {
            blocks[space.Index + i] = file.Id;
            blocks[file.Index + i] = -1;
        }
    }
    
    public static IEnumerable<FileF> FilesDescending(this int[] blocks) =>
        blocks
            .Select((item, index) => (item, index))
            .Where(i => i.item != -1)
            .GroupBy(i => i.item)
            .Select(g => new FileF(g.Key, g.Count(), g.Min(i => i.index)))
            .OrderByDescending(f => f.Id);

    public static IEnumerable<FileF> FindFreeSpaces(this int[] blocks) =>
        blocks.Index()
            .Where(i => i.Item == -1)
            .Select((x, i) => new {x.Index, Group = x.Index - i}) // Key: shifting index to group
            .GroupBy(x => x.Group)
            .Select(g => new FileF(-1, g.Count(), g.Min(x => x.Index)));

    public static IEnumerable<FileF> FindFreeSpacesFast(this int[] blocks)
    {
        int start = -1;
        for (int i = 0; i < blocks.Length; i++)
        {
            if (blocks[i] == -1)
            {
                if (start == -1) start = i; // Start of free space
            }
            else
            {
                if (start != -1)
                {
                    yield return new FileF(-1, i - start, start);
                    start = -1; // Reset start
                }
            }
        }
        if (start != -1) // If we ended with free space
        {
            yield return new FileF(-1, blocks.Length - start, start);
        }
        
    }
    
    
    public static IEnumerable<int> DefragmentFromRight(this int[] blocks)
    {
        using var backIterator = blocks.Index().Reverse().GetEnumerator();
        backIterator.MoveNext();
        
        foreach (var (index, item) in blocks.Index())
        {
            if (backIterator.Current.Index <= index - 1)
            {
                yield return -1;
            }
            else if (item != -1)
            {
                yield return item;
            }
            else
            {
                yield return backIterator.Current.Item;
                backIterator.FindNextDataBlock(index);
            }
        }
    }

    public static int FindNextDataBlock(this IEnumerator<(int, int)> enumerator, int minIndex)
    {
        while (enumerator.MoveNext())
        {
            if (enumerator.Current.Item2 != -1 && enumerator.Current.Item1 > minIndex)
            {
                return enumerator.Current.Item2;
            }
        }
        return -1; // No more data blocks found
    }
    
    public static int[] LoadDiskBlocks(this TextReader reader)
    {
        var blocks = new List<int>();

        reader.ReadToEnd()
            .Trim()
            .Aggregate((id: 0, isData: true), (state, c) =>
            {
                blocks.AddRange(Enumerable.Repeat(state.isData ? state.id : -1, int.Parse(c.ToString())));
                return (state.isData ? state.id + 1 : state.id, !state.isData);
            });

        return blocks.ToArray();
    }
}
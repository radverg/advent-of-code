namespace aoc._2024.Day4;

public static class Day4
{
    public static void Solve()
    {
        using var reader = new StreamReader(File.OpenRead("C:\\Users\\radek\\repos\\aoc24\\Day4\\input.txt"));
        
        var matrix = reader.ReadLetterMatrix().ToList();

        var result1 = matrix
            .EnumerateLetters('X')
            .SelectMany(pos => matrix.TakeRunsInAllDirections(pos, 4))
            .Count(str => str.EqualsWithReverse("XMAS"));
        
        Console.WriteLine(result1);

        var result2 = matrix
            .EnumerateLetters('A')
            .Select(pos => matrix.TakeCrossRunsTriplets(pos))
            .Count(r => r.All(x => EqualsWithReverse(x, "MAS")));
        
        
       Console.WriteLine(result2);
    }

    private static bool EqualsWithReverse(this string str1, string value) => 
        str1 == value || str1.Reverse().ToString() == value;

    public static IEnumerable<(int x, int y)> EnumerateLetters(this List<string> matrix, char letter) => 
        from row in Enumerable.Range(0, matrix.Count)
        from col in Enumerable.Range(0, matrix[0].Length)
        where matrix[row][col] == letter
        select (row,col);

    public static string[] TakeCrossRunsTriplets(this List<string> matrix, (int, int) position)
    {
        string[] kek =
        [
            matrix.TakeRun((position.Item1 + 1, position.Item2 - 1), (-1, 1), 3),
            matrix.TakeRun((position.Item1 + 1, position.Item2 + 1), (-1, -1), 3)
        ];
        return kek;
    }

    public static IEnumerable<string> TakeRunsInAllDirections(this List<string> matrix, (int, int) position, byte limit)
    {
        var directions = Enumerable.Range(-1, 3)
            .SelectMany(d => Enumerable.Range(-1, 3), (x, y) => (x, y))
            .Except([(0, 0)])
            .ToArray();

        return directions.Select(d => matrix.TakeRun(position, d, limit));
    } 

    public static string TakeRun(this List<string> matrix, (int, int) position, (int, int) direction, byte limit) =>
        new(Enumerable.Range(0, limit)
            .Select(x => (position.Item1 + x * direction.Item1, position.Item2 + x * direction.Item2))
            .Where(x => InBounds(matrix, x))
            .Select(x => matrix[x.Item1][x.Item2])
            .ToArray());

    public static bool InBounds(this List<string> matrix, (int, int) pos) => 
        pos.Item1 >= 0 && pos.Item1 < matrix.Count && pos.Item2 >= 0 && pos.Item2 < matrix[0].Length;

    public static IEnumerable<string> ReadLetterMatrix(this TextReader reader)
    {
        while (reader.ReadLine() is string line)
        {
            yield return line;
        }
    }
}
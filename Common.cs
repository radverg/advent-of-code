using System.Text.RegularExpressions;

namespace aoc;

public static class Common
{
    public static List<int> ParseInts(this string line) =>
        Regex.Matches(line, @"-?\d+").Select(match => int.Parse(match.Value)).ToList();
    
    public static List<long> ParseLongs(this string line) =>
        Regex.Matches(line, @"-?\d+").Select(match => long.Parse(match.Value)).ToList();
    
    public static IEnumerable<string> ReadLines(this TextReader reader)
    {
        while (reader.ReadLine() is string line)
        {
            yield return line;
        }
    }
}
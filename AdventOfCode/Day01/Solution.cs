using Utilities;

namespace AdventOfCode.Day01;

public class Solution : ISolution
{
    public void Run(string[] args)
    {
        ResultPrinter.Print(Part1(), Part2());
    }

    private static Dictionary<string, int> GetKeyValuePairs()
    {
        var lines = FileReader.ReadInputFile();
        var dict = new Dictionary<string, int>();
        foreach (var line in lines)
        {
            if (dict.ContainsKey(line))
            {
                dict[line] += 1;
                continue;
            }
            dict[line] = 1;
        }

        return dict;
    }

    private static string Part1()
    {
        List<string> sortedKeys = [.. GetKeyValuePairs()
            .OrderByDescending(kvp => kvp.Value)
            .Select(kvp => kvp.Key)];
        long result = 1;
        for (int i = 0; i < 3; i++)
        {
            result *= int.Parse(sortedKeys[i]);
        }
        return result.ToString();
    }

    private static string Part2()
    {
        List<string> sortedKeys = [.. GetKeyValuePairs()
            .OrderBy(kvp => kvp.Value)
            .Select(kvp => kvp.Key)];
        long result = 1;
        for (int i = 0; i < 3; i++)
        {
            result *= int.Parse(sortedKeys[i]);
        }
        return result.ToString();
    }
}

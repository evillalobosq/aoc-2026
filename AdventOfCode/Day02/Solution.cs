using System.Text;
using Utilities;

namespace AdventOfCode.Day02;

public class Solution : ISolution
{
    private static readonly string _waypointPattern = "roygbv";
    private static readonly string _sortingPattern = "rvbgyo";
    public void Run(string[] args)
    {
        ResultPrinter.Print(Part1(), Part2());
    }

    private static int StepsToNextWaypoint(char origin, char destination)
    {
        var indexOrigin = _waypointPattern.IndexOf(origin);
        var indexDestination = _waypointPattern.IndexOf(destination);

        if (indexDestination > indexOrigin)
        {
            return indexDestination - indexOrigin;
        }

        return 6 - indexOrigin + indexDestination;
    }

    private static string GetInstructions()
    {
        return FileReader.ReadInputFile()[0];
    }

    private static string Part1(string? instructions = null)
    {
        if (instructions is null)
        {
            instructions = GetInstructions();
        }

        long result = 0;
        char origin = 'r';
        foreach (var destination in instructions)
        {
            result += StepsToNextWaypoint(origin, destination);
            origin = destination;
        }

        return result.ToString();
    }

    private static string Part2()
    {
        var instructions = GetInstructions();
        string sortedInstructions = new([.. instructions.OrderBy(c =>
            {
                int index = _sortingPattern.IndexOf(c);
                return index == - 1 ? int.MaxValue : index;
            })
        .ThenBy(c => c)]);
        return Part1(sortedInstructions);
    }
}

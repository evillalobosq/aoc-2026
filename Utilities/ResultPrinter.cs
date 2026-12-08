namespace Utilities;

public static class ResultPrinter
{
    public static void Print(string part1, string? part2 = null)
    {
        Console.WriteLine("!--------------- PART 1 ---------------!");
        Console.WriteLine($"Result: {part1}");
        Console.WriteLine();
        if (part2 is not null)
        {
            Console.WriteLine("!--------------- PART 2 ---------------!");
            Console.WriteLine($"Result: {part2}");
        }
    }
}

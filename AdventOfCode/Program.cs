using AdventOfCode;

if (args.Length < 1 || !int.TryParse(args[0], out var day) || day < 1)
{
    Console.Error.WriteLine("Usage: AdventOfCode <day>");
    return 1;
}

var typeName = $"AdventOfCode.Day{day:D2}.Solution";
var type = Type.GetType(typeName);
if (type is null)
{
    Console.Error.WriteLine($"No solution found: {typeName}");
    return 1;
}

var solution = (ISolution)Activator.CreateInstance(type)!;
solution.Run(args[1..]);
return 0;

# Advent of Code 2027

My C# (.NET 10) solutions for Advent of Code 2027.

## Project layout

```
AoC2027.slnx
AdventOfCode/            Console app: entry point and solutions
  Program.cs             Picks which day to run from the command-line argument
  ISolution.cs           Interface every day's solution implements
  Day01/
    Solution.cs
    input.txt            Your puzzle input (not committed)
  Day02/
    ...
Utilities/               Shared helpers used by every day
  FileReader.cs
  ResultPrinter.cs
```

## Adding your puzzle input

Each day reads its input from a file named `input.txt` in that day's folder, for example `AdventOfCode/Day01/input.txt`. Paste your puzzle input from the Advent of Code website into that file.

The `.gitignore` excludes `input.txt` files, because the Advent of Code creator asks that puzzle inputs not be shared publicly. After cloning, you need to add your own.

## Running a day

From the `AdventOfCode` folder, run `dotnet run` and pass the day number:

```sh
cd AdventOfCode
dotnet run -- 1
```

The number can be given with or without a leading zero (`1` and `01` both run `Day01`). From the repository root you can run:

```sh
dotnet run --project AdventOfCode -- 1
```

Any extra arguments after the day number are passed to that day's `Run` method.

The program exits with an error message if the argument is missing or isn't a positive number, or if no solution exists for that day.

## Adding a new day

1. Create a folder `AdventOfCode/DayXX` (two digits, e.g. `Day04`).
2. Add a `Solution.cs` with a class named `Solution` in the namespace `AdventOfCode.DayXX` that implements `ISolution`.
3. Add your `input.txt` to the same folder.

```csharp
using Utilities;

namespace AdventOfCode.Day04;

public class Solution : ISolution
{
    public void Run(string[] args)
    {
        ResultPrinter.Print(Part1(), Part2());
    }

    private static string Part1()
    {
        var lines = FileReader.ReadInputFile();
        // ...
        return "";
    }

    private static string Part2()
    {
        // ...
        return "";
    }
}
```

`Program.cs` finds the class by its name, so you don't need to register new days anywhere.

## Utilities

The `Utilities` project holds helpers shared by all days.

### `FileReader.ReadInputFile()`

Returns the lines of the `input.txt` file that sits next to the source file that calls it, as a `string[]`. Calling it from `Day04/Solution.cs` reads `Day04/input.txt`.

It finds the folder using `[CallerFilePath]`, which records the source file's path when the code is compiled. That means:

- you don't need to copy `input.txt` to the build output, and it is read from the source folder;
- the project has to run on the machine it was built on, from a checkout where the source folders still exist.

### `ResultPrinter.Print(part1, part2)`

Prints the answers in a standard format. `part2` is optional, so you can print Part 1 before Part 2 is solved.

## Output

Running a day prints each part's answer under a header:

```
!--------------- PART 1 ---------------!
Result: 1234

!--------------- PART 2 ---------------!
Result: 5678
```

If `part2` is not passed to `ResultPrinter.Print`, only the Part 1 section is printed.

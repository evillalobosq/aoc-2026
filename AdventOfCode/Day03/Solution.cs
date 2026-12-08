using Utilities;

namespace AdventOfCode.Day03;

public class Solution : ISolution
{
    public void Run(string[] args)
    {
        var input = FileReader.ReadInputFile();
        ResultPrinter.Print(Part1(input));
    }

    private static string Part1(string[] input)
    {
        int squareCount = 0;
        for (int i = 0; i < input.Length; i++)
        {
            for(int j = 0;j < input[i].Length - 1; j++)
            {
                if (input[i][j] == '#')
                {
                    for(int k = j + 1; k < input[i].Length; k++)
                    {
                        if (i+k-j >= input.Length)
                        {
                            break;
                        }

                        if (input[i][k] == '#' &&
                            input[i+k-j][j] == '#' &&
                            input[i+k-j][k] == '#')
                        {
                            squareCount++;
                        }
                    }
                }
            }
        }

        return squareCount.ToString();
    }
}

using System.Runtime.CompilerServices;

namespace Utilities;

public static class FileReader
{
    public static string[] ReadInputFile([CallerFilePath] string callerPath = "")
    {
        string callerDirectory = Path.GetDirectoryName(callerPath)!;
        string fullPath = Path.Combine(callerDirectory, "input.txt");
        return File.ReadAllLines(fullPath);
    }
}

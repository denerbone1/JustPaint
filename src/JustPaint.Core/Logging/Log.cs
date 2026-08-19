using System.Diagnostics;

namespace JustPaint.Core.Logging;

public static class Log
{
    private static readonly string LogDirectory =
        Path.Combine(AppContext.BaseDirectory, "logs");

    private static readonly string LogFile =
        Path.Combine(LogDirectory, "justpaint.log");

    public static void Info(string message)
    {
        Write("INFO", message);
    }

    private static void Write(string level, string message)
    {
        string line =
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {message}";

        Directory.CreateDirectory(LogDirectory);

        File.AppendAllText(
            LogFile,
            line + Environment.NewLine);

        // Терминал
        Console.WriteLine(line);

        // Debug output для IDE
        Debug.WriteLine(line);
    }
}
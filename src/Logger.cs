using static SBEnemyRandomizer.src.GlobalSettings;

namespace SBEnemyRandomizer.src;

public static class Logger
{
    private static readonly string logFile = Path.Combine(logPath, $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}__{seed}.log");

    public static void Log(string text)
    {
        Console.WriteLine(text);
        if(basePath == AppContext.BaseDirectory || logToFileForDebug) {
            Directory.CreateDirectory(logPath);
            File.AppendAllText(logFile, $"{text}{Environment.NewLine}");
        }
    }
}
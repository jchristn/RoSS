namespace RoSS;

public static class AppConsole
{
    private static readonly object Sync = new();
    private const string UtcTimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffffff";

    public static void Info(string message)
    {
        lock (Sync)
        {
            Console.WriteLine($"[{UtcNowText()}] {message}");
        }
    }

    public static void Error(string message)
    {
        lock (Sync)
        {
            Console.Error.WriteLine($"[{UtcNowText()}] ERROR {message}");
        }
    }

    public static void NewItem(string feedName, FeedItem item)
    {
        var published = item.PublishedAt?.ToString("u") ?? "Unknown time";

        lock (Sync)
        {
            Console.WriteLine($"[{UtcNowText()}] NEW from {feedName}");
            Console.WriteLine();
            Console.WriteLine($"    Title: {item.Title}");
            Console.WriteLine($"    Published: {published}");
            Console.WriteLine($"    Link: {item.Link}");
            Console.WriteLine();
        }
    }

    public static void TryAlarm()
    {
        lock (Sync)
        {
            try
            {
                Console.Beep();
            }
            catch
            {
                Console.Write("\a");
            }
        }
    }

    private static string UtcNowText() => DateTime.UtcNow.ToString(UtcTimestampFormat);
}

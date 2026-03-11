namespace RoSS;

public static class ConfigBootstrap
{
    public static bool TryCreateDefaultConfigIfMissing(string path)
    {
        if (File.Exists(path))
        {
            return false;
        }

        try
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(path, DefaultConfigJson);
            AppConsole.Info($"Created starter config: {Path.GetFullPath(path)}");
            return true;
        }
        catch (Exception ex)
        {
            AppConsole.Error($"Unable to create config file at '{Path.GetFullPath(path)}': {ex.Message}");
            return false;
        }
    }

    private const string DefaultConfigJson =
        """
        {
          "Feed": {
            "OpenAI": {
              "Url": "https://status.openai.com/feed.rss",
              "IntervalSeconds": 30,
              "NotifyAlarm": false
            },
            "Claude": {
              "Url": "https://status.claude.com/history.rss",
              "IntervalSeconds": 30,
              "NotifyAlarm": false
            }
          }
        }
        """;
}

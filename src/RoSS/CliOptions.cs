namespace RoSS;

public sealed record CliOptions(string? ConfigPath, int DefaultIntervalSeconds, bool ShowUsage)
{
    public static CliOptions Parse(string[] args)
    {
        string? configPath = null;
        var defaultIntervalSeconds = GetDefaultIntervalFromEnvironment();
        var showUsage = false;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "--help":
                case "-h":
                    showUsage = true;
                    break;
                case "--config":
                    if (!TryReadValue(args, ref i, out var path))
                    {
                        showUsage = true;
                        break;
                    }

                    configPath = path;
                    break;
                case "--default-interval-seconds":
                    if (!TryReadValue(args, ref i, out var intervalText) || !int.TryParse(intervalText, out var interval) || interval < 1)
                    {
                        showUsage = true;
                        break;
                    }

                    defaultIntervalSeconds = interval;
                    break;
                default:
                    // Backwards-compatible positional config path.
                    if (arg.StartsWith('-'))
                    {
                        showUsage = true;
                    }
                    else
                    {
                        configPath = arg;
                    }
                    break;
            }
        }

        return new CliOptions(configPath, defaultIntervalSeconds, showUsage);
    }

    public static string ResolveDefaultConfigPath()
    {
        var candidates = new[]
        {
            Path.Combine(Environment.CurrentDirectory, "ross.json"),
            Path.Combine(Environment.CurrentDirectory, "src", "ross.json"),
            Path.Combine(AppContext.BaseDirectory, "ross.json"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ross.json"))
        };

        return candidates.FirstOrDefault(File.Exists) ?? candidates[0];
    }

    public static void PrintUsage()
    {
        Console.WriteLine("Usage: RoSS [--config <path>] [--default-interval-seconds <n>]");
        Console.WriteLine("  --config <path>                  Path to ross.json configuration file.");
        Console.WriteLine("  --default-interval-seconds <n>   Default interval for feeds missing IntervalSeconds.");
        Console.WriteLine("  Environment override: ROSS_DEFAULT_INTERVAL_SECONDS");
    }

    private static bool TryReadValue(string[] args, ref int index, out string value)
    {
        if (index + 1 >= args.Length)
        {
            value = string.Empty;
            return false;
        }

        index++;
        value = args[index];
        return true;
    }

    private static int GetDefaultIntervalFromEnvironment()
    {
        var fallback = 30;
        var raw = Environment.GetEnvironmentVariable("ROSS_DEFAULT_INTERVAL_SECONDS");
        if (int.TryParse(raw, out var parsed) && parsed > 0)
        {
            return parsed;
        }

        return fallback;
    }
}

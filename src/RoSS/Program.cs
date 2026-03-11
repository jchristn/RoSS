using RoSS;

Console.WriteLine(
    """
     ___     ___ ___ 
    | _ \___/ __/ __|
    |   / _ \__ \__ \
    |_|_\___/___/___/

    RSS - RSS/Atom feed monitor and notifier
    https://github.com/jchristn/ross

    """);

var options = CliOptions.Parse(args);
if (options.ShowUsage)
{
    CliOptions.PrintUsage();
    return;
}

var configPath = options.ConfigPath ?? CliOptions.ResolveDefaultConfigPath();
if (ConfigBootstrap.TryCreateDefaultConfigIfMissing(configPath))
{
    AppConsole.Info("Starting with default feeds: OpenAI and Claude, modify ross.json to update feed list");
}

var loadResult = ConfigLoader.LoadFromFile(configPath, options.DefaultIntervalSeconds);

if (loadResult.Errors.Count > 0)
{
    foreach (var error in loadResult.Errors)
    {
        AppConsole.Error(error);
    }
}

if (loadResult.Feeds.Count == 0)
{
    AppConsole.Error("No valid feeds configured. Exiting.");
    return;
}

AppConsole.Info("RoSS feed monitor starting.");
AppConsole.Info($"Config file: {Path.GetFullPath(configPath)}");
AppConsole.Info("Configured feeds:");
foreach (var feed in loadResult.Feeds)
{
    AppConsole.Info($"- {feed.Name}: {feed.Url} (interval={feed.IntervalSeconds}s, alarm={feed.NotifyAlarm})");
}

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    if (!cancellation.IsCancellationRequested)
    {
        AppConsole.Info("Ctrl+C received. Shutting down...");
        cancellation.Cancel();
    }
};

using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("RoSS/1.1 (+https://local)");

var monitor = new FeedMonitor(httpClient);
var workers = loadResult.Feeds
    .Select(feed => monitor.RunAsync(feed, cancellation.Token))
    .ToArray();

try
{
    await Task.WhenAll(workers);
}
catch (OperationCanceledException)
{
}

AppConsole.Info("RoSS stopped.");

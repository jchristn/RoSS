using System.Text.Json;

namespace RoSS;

public static class ConfigLoader
{
    private const int MinIntervalSeconds = 5;

    public static ConfigLoadResult LoadFromFile(string path, int defaultIntervalSeconds)
    {
        if (!File.Exists(path))
        {
            return new ConfigLoadResult([], [$"Config file not found: {Path.GetFullPath(path)}"]);
        }

        var json = File.ReadAllText(path);
        return Parse(json, defaultIntervalSeconds);
    }

    public static ConfigLoadResult Parse(string json, int defaultIntervalSeconds)
    {
        var errors = new List<string>();
        var feeds = new List<FeedSubscription>();

        RossConfigFile? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<RossConfigFile>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (JsonException ex)
        {
            return new ConfigLoadResult([], [$"Invalid JSON configuration: {ex.Message}"]);
        }

        if (parsed?.Feed is null || parsed.Feed.Count == 0)
        {
            return new ConfigLoadResult([], ["Configuration must contain a non-empty 'Feed' object."]);
        }

        foreach (var (name, feedConfig) in parsed.Feed)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("A feed entry has an empty name and was skipped.");
                continue;
            }

            var url = feedConfig?.Url?.Trim();
            if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                errors.Add($"Feed '{name}' has an invalid Url and was skipped.");
                continue;
            }

            var configuredInterval = feedConfig?.IntervalSeconds ?? defaultIntervalSeconds;
            if (configuredInterval < MinIntervalSeconds)
            {
                errors.Add($"Feed '{name}' interval {configuredInterval}s is too low; using {MinIntervalSeconds}s.");
                configuredInterval = MinIntervalSeconds;
            }

            feeds.Add(new FeedSubscription(
                name.Trim(),
                url,
                configuredInterval,
                feedConfig?.NotifyAlarm ?? false));
        }

        return new ConfigLoadResult(feeds, errors);
    }

    private sealed class RossConfigFile
    {
        public Dictionary<string, FeedConfigEntry>? Feed { get; set; }
    }

    private sealed class FeedConfigEntry
    {
        public string? Url { get; set; }

        public int? IntervalSeconds { get; set; }

        public bool? NotifyAlarm { get; set; }
    }
}

namespace RoSS;

public sealed record FeedSubscription(string Name, string Url, int IntervalSeconds, bool NotifyAlarm);

public sealed record FeedItem(string Id, string Title, string Link, DateTimeOffset? PublishedAt);

public sealed record FeedReadResult(bool Success, List<FeedItem> Items, string? ErrorMessage)
{
    public static FeedReadResult FromItems(List<FeedItem> items) => new(true, items, null);

    public static FeedReadResult FromError(string message) => new(false, [], message);
}

public sealed record ConfigLoadResult(List<FeedSubscription> Feeds, List<string> Errors);

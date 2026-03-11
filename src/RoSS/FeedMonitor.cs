namespace RoSS;

public sealed class FeedMonitor(HttpClient httpClient)
{
    private static readonly TimeSpan InitialBackoff = TimeSpan.FromSeconds(5);

    public async Task RunAsync(FeedSubscription feed, CancellationToken cancellationToken)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var backoff = InitialBackoff;
        var baselineEstablished = false;

        while (!cancellationToken.IsCancellationRequested)
        {
            var result = await FeedReader.TryFetchItemsAsync(httpClient, feed, cancellationToken);
            if (!result.Success)
            {
                var delay = backoff;
                AppConsole.Error($"{feed.Name}: fetch failed ({result.ErrorMessage}). Retrying in {delay.TotalSeconds:0}s.");
                await Delay(delay, cancellationToken);

                var maxBackoffSeconds = Math.Max(feed.IntervalSeconds, 60);
                var nextBackoffSeconds = Math.Min(backoff.TotalSeconds * 2, maxBackoffSeconds);
                backoff = TimeSpan.FromSeconds(nextBackoffSeconds);
                continue;
            }

            if (!baselineEstablished)
            {
                foreach (var item in result.Items)
                {
                    seen.Add(FeedReader.GetStableId(item));
                }

                baselineEstablished = true;
                backoff = InitialBackoff;
                AppConsole.Info($"Baseline loaded for {feed.Name}: {result.Items.Count} item(s).");
                await Delay(TimeSpan.FromSeconds(feed.IntervalSeconds), cancellationToken);
                continue;
            }

            var foundNewItem = false;
            foreach (var item in result.Items)
            {
                var itemId = FeedReader.GetStableId(item);
                if (!seen.Add(itemId))
                {
                    continue;
                }

                foundNewItem = true;
                AppConsole.NewItem(feed.Name, item);
            }

            if (feed.NotifyAlarm && foundNewItem)
            {
                AppConsole.TryAlarm();
            }

            backoff = InitialBackoff;
            await Delay(TimeSpan.FromSeconds(feed.IntervalSeconds), cancellationToken);
        }
    }

    private static async Task Delay(TimeSpan duration, CancellationToken cancellationToken)
    {
        if (duration <= TimeSpan.Zero)
        {
            return;
        }

        await Task.Delay(duration, cancellationToken);
    }
}

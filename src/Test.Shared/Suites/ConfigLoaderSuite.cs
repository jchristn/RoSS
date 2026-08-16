namespace RoSS.Test.Shared;

using RoSS;
using Touchstone.Core;

/// <summary>
/// Exhaustive coverage of <see cref="ConfigLoader.Parse"/> and
/// <see cref="ConfigLoader.LoadFromFile"/>: valid parsing, per-feed defaults, URL and scheme
/// validation, interval clamping, empty/whitespace names, and every error path.
/// </summary>
public static class ConfigLoaderSuite
{
    private const int MinInterval = 5;

    /// <summary>
    /// Build the config-loader suite.
    /// </summary>
    public static TestSuiteDescriptor Create()
    {
        List<TestCaseDescriptor> cases =
        [
            // ---- Positive parsing ----
            Case("PerFeedValuesAndDefaults", "per-feed values honored; missing fields fall back", () =>
            {
                string json = """
                {
                  "Feed": {
                    "site1": { "Url": "https://example.com/rss", "IntervalSeconds": 25, "NotifyAlarm": true },
                    "site2": { "Url": "https://example.org/atom" }
                  }
                }
                """;

                ConfigLoadResult result = ConfigLoader.Parse(json, 30);
                TestAssert.Empty(result.Errors);
                TestAssert.Count(2, result.Feeds);

                FeedSubscription site1 = result.Feeds.Single(f => f.Name == "site1");
                TestAssert.Equal("https://example.com/rss", site1.Url);
                TestAssert.Equal(25, site1.IntervalSeconds);
                TestAssert.True(site1.NotifyAlarm);

                FeedSubscription site2 = result.Feeds.Single(f => f.Name == "site2");
                TestAssert.Equal("https://example.org/atom", site2.Url);
                TestAssert.Equal(30, site2.IntervalSeconds);
                TestAssert.False(site2.NotifyAlarm);
            }),

            Case("CaseInsensitivePropertyNames", "lower-case JSON property names are accepted", () =>
            {
                string json = """
                { "feed": { "s": { "url": "https://example.com/x", "intervalseconds": 42, "notifyalarm": true } } }
                """;

                ConfigLoadResult result = ConfigLoader.Parse(json, 30);
                TestAssert.Empty(result.Errors);
                FeedSubscription feed = TestAssert.NotNull(result.Feeds.SingleOrDefault());
                TestAssert.Equal(42, feed.IntervalSeconds);
                TestAssert.True(feed.NotifyAlarm);
            }),

            Case("HttpSchemeAccepted", "plain http URLs are accepted", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "h": { "Url": "http://example.com/feed" } } }""", 30);
                TestAssert.Empty(result.Errors);
                TestAssert.Count(1, result.Feeds);
            }),

            Case("NameAndUrlAreTrimmed", "surrounding whitespace on name and url is trimmed", () =>
            {
                string json = """
                { "Feed": { "  spaced  ": { "Url": "  https://example.com/feed  " } } }
                """;

                ConfigLoadResult result = ConfigLoader.Parse(json, 30);
                TestAssert.Empty(result.Errors);
                FeedSubscription feed = TestAssert.NotNull(result.Feeds.SingleOrDefault());
                TestAssert.Equal("spaced", feed.Name);
                TestAssert.Equal("https://example.com/feed", feed.Url);
            }),

            Case("MultipleValidFeeds", "three valid feeds all load", () =>
            {
                string json = """
                {
                  "Feed": {
                    "a": { "Url": "https://a.example/feed" },
                    "b": { "Url": "https://b.example/feed" },
                    "c": { "Url": "https://c.example/feed" }
                  }
                }
                """;

                ConfigLoadResult result = ConfigLoader.Parse(json, 30);
                TestAssert.Empty(result.Errors);
                TestAssert.Count(3, result.Feeds);
            }),

            // ---- Interval clamping ----
            Case("IntervalBelowMinimumClamped", "interval below 5s is clamped to 5s with an error", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "f": { "Url": "https://example.com/feed", "IntervalSeconds": 2 } } }""", 30);
                FeedSubscription feed = TestAssert.NotNull(result.Feeds.SingleOrDefault());
                TestAssert.Equal(MinInterval, feed.IntervalSeconds);
                TestAssert.Contains(result.Errors, e => e.Contains("too low", StringComparison.OrdinalIgnoreCase));
            }),

            Case("IntervalExactlyMinimumKept", "interval of exactly 5s is kept with no error", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "f": { "Url": "https://example.com/feed", "IntervalSeconds": 5 } } }""", 30);
                FeedSubscription feed = TestAssert.NotNull(result.Feeds.SingleOrDefault());
                TestAssert.Equal(5, feed.IntervalSeconds);
                TestAssert.Empty(result.Errors);
            }),

            Case("NegativeIntervalClamped", "negative interval is clamped to 5s", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "f": { "Url": "https://example.com/feed", "IntervalSeconds": -10 } } }""", 30);
                FeedSubscription feed = TestAssert.NotNull(result.Feeds.SingleOrDefault());
                TestAssert.Equal(MinInterval, feed.IntervalSeconds);
            }),

            Case("LowDefaultIntervalClamped", "a below-minimum default interval is clamped for feeds that omit it", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "f": { "Url": "https://example.com/feed" } } }""", 3);
                FeedSubscription feed = TestAssert.NotNull(result.Feeds.SingleOrDefault());
                TestAssert.Equal(MinInterval, feed.IntervalSeconds);
                TestAssert.Contains(result.Errors, e => e.Contains("too low", StringComparison.OrdinalIgnoreCase));
            }),

            // ---- URL validation (negative) ----
            Case("InvalidUrlSkipped", "a non-URL value is skipped with an error, valid peers remain", () =>
            {
                string json = """
                { "Feed": { "bad": { "Url": "not a url" }, "ok": { "Url": "https://valid.example/feed" } } }
                """;

                ConfigLoadResult result = ConfigLoader.Parse(json, 30);
                TestAssert.Count(1, result.Feeds);
                TestAssert.Equal("ok", result.Feeds[0].Name);
                TestAssert.Contains(result.Errors, e => e.Contains("bad", StringComparison.OrdinalIgnoreCase));
            }),

            Case("NonHttpSchemeSkipped", "ftp/file schemes are rejected", () =>
            {
                string json = """
                { "Feed": { "ftp": { "Url": "ftp://example.com/feed" }, "file": { "Url": "file:///tmp/feed" } } }
                """;

                ConfigLoadResult result = ConfigLoader.Parse(json, 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Count(2, result.Errors);
            }),

            Case("NullFeedEntrySkipped", "a feed whose value is JSON null is skipped as invalid", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "nullentry": null, "ok": { "Url": "https://valid.example/feed" } } }""", 30);
                TestAssert.Count(1, result.Feeds);
                TestAssert.Equal("ok", result.Feeds[0].Name);
                TestAssert.Contains(result.Errors, e => e.Contains("nullentry", StringComparison.OrdinalIgnoreCase));
            }),

            Case("MissingUrlSkipped", "a feed with no Url is skipped", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "nourl": { "IntervalSeconds": 30 } } }""", 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("nourl", StringComparison.OrdinalIgnoreCase));
            }),

            Case("EmptyUrlSkipped", "an empty-string Url is skipped", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "empty": { "Url": "" } } }""", 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("empty", StringComparison.OrdinalIgnoreCase));
            }),

            Case("WhitespaceUrlSkipped", "a whitespace-only Url is skipped", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "ws": { "Url": "   " } } }""", 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("ws", StringComparison.OrdinalIgnoreCase));
            }),

            // ---- Name validation (negative) ----
            Case("EmptyFeedNameSkipped", "an empty feed name is skipped with an error", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "": { "Url": "https://example.com/feed" } } }""", 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("empty name", StringComparison.OrdinalIgnoreCase));
            }),

            Case("WhitespaceFeedNameSkipped", "a whitespace-only feed name is skipped", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse(
                    """{ "Feed": { "   ": { "Url": "https://example.com/feed" } } }""", 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("empty name", StringComparison.OrdinalIgnoreCase));
            }),

            // ---- Document-level errors ----
            Case("InvalidJsonReportsError", "malformed JSON yields a single parse error and no feeds", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse("{ this is not json ", 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("Invalid JSON", StringComparison.OrdinalIgnoreCase));
            }),

            Case("MissingFeedObjectReportsError", "no 'Feed' object yields the non-empty-Feed error", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse("""{ "Other": {} }""", 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("non-empty 'Feed'", StringComparison.OrdinalIgnoreCase));
            }),

            Case("EmptyFeedObjectReportsError", "an empty 'Feed' object yields the non-empty-Feed error", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse("""{ "Feed": {} }""", 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("non-empty 'Feed'", StringComparison.OrdinalIgnoreCase));
            }),

            Case("EmptyDocumentReportsError", "an empty JSON object yields the non-empty-Feed error", () =>
            {
                ConfigLoadResult result = ConfigLoader.Parse("{}", 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("non-empty 'Feed'", StringComparison.OrdinalIgnoreCase));
            }),

            // ---- LoadFromFile ----
            Case("LoadFromFileReadsValidConfig", "LoadFromFile parses an on-disk config", () =>
            {
                string path = Path.Combine(Path.GetTempPath(), $"ross-load-{Guid.NewGuid():N}.json");
                File.WriteAllText(path, """{ "Feed": { "disk": { "Url": "https://disk.example/feed" } } }""");
                try
                {
                    ConfigLoadResult result = ConfigLoader.LoadFromFile(path, 30);
                    TestAssert.Empty(result.Errors);
                    FeedSubscription feed = TestAssert.NotNull(result.Feeds.SingleOrDefault());
                    TestAssert.Equal("disk", feed.Name);
                }
                finally
                {
                    File.Delete(path);
                }
            }),

            Case("LoadFromFileMissingReportsError", "LoadFromFile on a missing path yields a not-found error", () =>
            {
                string path = Path.Combine(Path.GetTempPath(), $"ross-missing-{Guid.NewGuid():N}.json");
                ConfigLoadResult result = ConfigLoader.LoadFromFile(path, 30);
                TestAssert.Empty(result.Feeds);
                TestAssert.Contains(result.Errors, e => e.Contains("not found", StringComparison.OrdinalIgnoreCase));
            }),
        ];

        return new TestSuiteDescriptor("ConfigLoader", "Configuration loading & validation", cases);
    }

    private static TestCaseDescriptor Case(string id, string displayName, Action body) =>
        new("ConfigLoader", id, displayName, _ =>
        {
            body();
            return Task.CompletedTask;
        });
}

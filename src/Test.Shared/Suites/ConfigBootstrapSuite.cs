namespace RoSS.Test.Shared;

using RoSS;
using Touchstone.Core;

/// <summary>
/// Coverage of <see cref="ConfigBootstrap.TryCreateDefaultConfigIfMissing"/>: default creation,
/// idempotence when a file already exists, nested-directory creation, and the shape of the
/// generated default config.
/// </summary>
public static class ConfigBootstrapSuite
{
    /// <summary>
    /// Build the bootstrap suite.
    /// </summary>
    public static TestSuiteDescriptor Create()
    {
        List<TestCaseDescriptor> cases =
        [
            Case("CreatesDefaultWithOpenAiAndClaude", "missing file => creates OpenAI and Claude feeds", () =>
            {
                string path = Path.Combine(Path.GetTempPath(), $"ross-boot-{Guid.NewGuid():N}.json");
                try
                {
                    bool created = ConfigBootstrap.TryCreateDefaultConfigIfMissing(path);
                    TestAssert.True(created);

                    ConfigLoadResult result = ConfigLoader.LoadFromFile(path, 30);
                    TestAssert.Empty(result.Errors);
                    TestAssert.Contains(result.Feeds, f => f.Name == "OpenAI" && f.Url == "https://status.openai.com/feed.rss");
                    TestAssert.Contains(result.Feeds, f => f.Name == "Claude" && f.Url == "https://status.claude.com/history.rss");
                }
                finally
                {
                    if (File.Exists(path)) File.Delete(path);
                }
            }),

            Case("DefaultFeedsUseInterval30AndNoAlarm", "default feeds have 30s interval and alarm off", () =>
            {
                string path = Path.Combine(Path.GetTempPath(), $"ross-boot-{Guid.NewGuid():N}.json");
                try
                {
                    ConfigBootstrap.TryCreateDefaultConfigIfMissing(path);
                    ConfigLoadResult result = ConfigLoader.LoadFromFile(path, 30);
                    foreach (FeedSubscription feed in result.Feeds)
                    {
                        TestAssert.Equal(30, feed.IntervalSeconds);
                        TestAssert.False(feed.NotifyAlarm);
                    }
                }
                finally
                {
                    if (File.Exists(path)) File.Delete(path);
                }
            }),

            Case("DoesNotOverwriteExistingFile", "existing file => returns false and content is preserved", () =>
            {
                string path = Path.Combine(Path.GetTempPath(), $"ross-boot-{Guid.NewGuid():N}.json");
                const string original = """{ "Feed": { "keep": { "Url": "https://keep.example/feed" } } }""";
                File.WriteAllText(path, original);
                try
                {
                    bool created = ConfigBootstrap.TryCreateDefaultConfigIfMissing(path);
                    TestAssert.False(created);
                    TestAssert.Equal(original, File.ReadAllText(path));
                }
                finally
                {
                    File.Delete(path);
                }
            }),

            Case("CreatesMissingParentDirectory", "nested path => parent directory is created", () =>
            {
                string dir = Path.Combine(Path.GetTempPath(), $"ross-boot-{Guid.NewGuid():N}");
                string path = Path.Combine(dir, "nested", "ross.json");
                try
                {
                    bool created = ConfigBootstrap.TryCreateDefaultConfigIfMissing(path);
                    TestAssert.True(created);
                    TestAssert.True(File.Exists(path), "Expected the config file to be created inside a new directory.");
                }
                finally
                {
                    if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
                }
            }),
        ];

        return new TestSuiteDescriptor("ConfigBootstrap", "Default config bootstrap", cases);
    }

    private static TestCaseDescriptor Case(string id, string displayName, Action body) =>
        new("ConfigBootstrap", id, displayName, _ =>
        {
            body();
            return Task.CompletedTask;
        });
}

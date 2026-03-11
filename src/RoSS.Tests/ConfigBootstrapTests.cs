using RoSS;

namespace RoSS.Tests;

public sealed class ConfigBootstrapTests
{
    [Fact]
    public void TryCreateDefaultConfigIfMissing_CreatesOpenAiAndClaudeFeeds()
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"ross-{Guid.NewGuid():N}.json");

        try
        {
            var created = ConfigBootstrap.TryCreateDefaultConfigIfMissing(tempPath);
            Assert.True(created);

            var result = ConfigLoader.LoadFromFile(tempPath, defaultIntervalSeconds: 30);
            Assert.Empty(result.Errors);
            Assert.Contains(result.Feeds, feed => feed.Name == "OpenAI" && feed.Url == "https://status.openai.com/feed.rss");
            Assert.Contains(result.Feeds, feed => feed.Name == "Claude" && feed.Url == "https://status.claude.com/history.rss");
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }
}

using RoSS;

namespace RoSS.Tests;

public sealed class ConfigLoaderTests
{
    [Fact]
    public void Parse_UsesPerFeedValuesAndDefaults()
    {
        var json = """
        {
          "Feed": {
            "site1": {
              "Url": "https://example.com/rss",
              "IntervalSeconds": 25,
              "NotifyAlarm": true
            },
            "site2": {
              "Url": "https://example.org/atom"
            }
          }
        }
        """;

        var result = ConfigLoader.Parse(json, defaultIntervalSeconds: 30);

        Assert.Empty(result.Errors);
        Assert.Equal(2, result.Feeds.Count);

        var site1 = result.Feeds.Single(f => f.Name == "site1");
        Assert.Equal("https://example.com/rss", site1.Url);
        Assert.Equal(25, site1.IntervalSeconds);
        Assert.True(site1.NotifyAlarm);

        var site2 = result.Feeds.Single(f => f.Name == "site2");
        Assert.Equal("https://example.org/atom", site2.Url);
        Assert.Equal(30, site2.IntervalSeconds);
        Assert.False(site2.NotifyAlarm);
    }

    [Fact]
    public void Parse_SkipsInvalidFeedUrl()
    {
        var json = """
        {
          "Feed": {
            "bad": {
              "Url": "not a url"
            },
            "ok": {
              "Url": "https://valid.example/feed"
            }
          }
        }
        """;

        var result = ConfigLoader.Parse(json, defaultIntervalSeconds: 30);

        Assert.Single(result.Feeds);
        Assert.Equal("ok", result.Feeds[0].Name);
        Assert.Contains(result.Errors, message => message.Contains("bad", StringComparison.OrdinalIgnoreCase));
    }
}

using RoSS;

namespace RoSS.Tests;

public sealed class FeedReaderTests
{
    [Fact]
    public void GetStableId_PrefersIdThenLinkThenTitle()
    {
        var withId = new FeedItem("abc", "title", "https://example.com/item", null);
        var withLinkOnly = new FeedItem("", "title", "https://example.com/item", null);
        var withTitleOnly = new FeedItem("", "title", "", null);

        Assert.Equal("abc", FeedReader.GetStableId(withId));
        Assert.Equal("https://example.com/item", FeedReader.GetStableId(withLinkOnly));
        Assert.Equal("title", FeedReader.GetStableId(withTitleOnly));
    }
}

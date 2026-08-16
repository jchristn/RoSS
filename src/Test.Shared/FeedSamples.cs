namespace RoSS.Test.Shared;

/// <summary>
/// Canned RSS and Atom documents used by the feed-reader test suites.
/// </summary>
public static class FeedSamples
{
    /// <summary>
    /// A well-formed RSS 2.0 document with two items, exercising guid/link/pubDate parsing.
    /// </summary>
    public const string Rss = """
        <?xml version="1.0" encoding="UTF-8"?>
        <rss version="2.0">
          <channel>
            <title>Example Status</title>
            <item>
              <title>First incident</title>
              <link>https://example.com/incident/1</link>
              <guid>guid-1</guid>
              <pubDate>2026-03-11T15:42:44Z</pubDate>
            </item>
            <item>
              <title>Second incident</title>
              <link>https://example.com/incident/2</link>
              <guid>guid-2</guid>
              <pubDate>2026-03-12T09:00:00Z</pubDate>
            </item>
          </channel>
        </rss>
        """;

    /// <summary>
    /// A well-formed RSS 2.0 document with a single item (guid-1). Used as a monitoring
    /// baseline so that <see cref="Rss"/> (which adds guid-2) presents exactly one new item.
    /// </summary>
    public const string RssSingleItem = """
        <?xml version="1.0" encoding="UTF-8"?>
        <rss version="2.0">
          <channel>
            <title>Example Status</title>
            <item>
              <title>First incident</title>
              <link>https://example.com/incident/1</link>
              <guid>guid-1</guid>
              <pubDate>2026-03-11T15:42:44Z</pubDate>
            </item>
          </channel>
        </rss>
        """;

    /// <summary>
    /// An Atom entry with no link element at all, exercising the reader's empty-link fallback.
    /// </summary>
    public const string AtomNoLink = """
        <?xml version="1.0" encoding="UTF-8"?>
        <feed xmlns="http://www.w3.org/2005/Atom">
          <entry>
            <title>No link entry</title>
            <id>atom-nolink</id>
            <updated>2026-02-02T00:00:00Z</updated>
          </entry>
        </feed>
        """;

    /// <summary>
    /// An RSS item that omits title, link, guid and has an unparseable pubDate,
    /// exercising the reader's fallback defaults.
    /// </summary>
    public const string RssWithMissingFields = """
        <?xml version="1.0" encoding="UTF-8"?>
        <rss version="2.0">
          <channel>
            <title>Sparse</title>
            <item>
              <pubDate>not-a-real-date</pubDate>
            </item>
          </channel>
        </rss>
        """;

    /// <summary>
    /// A valid RSS document whose channel contains no items.
    /// </summary>
    public const string RssEmptyChannel = """
        <?xml version="1.0" encoding="UTF-8"?>
        <rss version="2.0">
          <channel>
            <title>Empty</title>
          </channel>
        </rss>
        """;

    /// <summary>
    /// An RSS document that has no channel element at all.
    /// </summary>
    public const string RssNoChannel = """
        <?xml version="1.0" encoding="UTF-8"?>
        <rss version="2.0">
        </rss>
        """;

    /// <summary>
    /// A well-formed Atom 1.0 document with two entries. The first entry has multiple links
    /// (the first without href) to exercise link selection, and uses 'updated' for the timestamp.
    /// </summary>
    public const string Atom = """
        <?xml version="1.0" encoding="UTF-8"?>
        <feed xmlns="http://www.w3.org/2005/Atom">
          <title>Example Atom Status</title>
          <entry>
            <title>Atom incident one</title>
            <link rel="self" />
            <link href="https://example.com/atom/1" />
            <id>atom-id-1</id>
            <updated>2026-03-11T15:42:44Z</updated>
          </entry>
          <entry>
            <title>Atom incident two</title>
            <link href="https://example.com/atom/2" />
            <id>atom-id-2</id>
            <published>2026-03-12T10:00:00Z</published>
          </entry>
        </feed>
        """;

    /// <summary>
    /// An Atom entry whose only timestamp is 'published' (no 'updated'), to verify the fallback.
    /// </summary>
    public const string AtomPublishedOnly = """
        <?xml version="1.0" encoding="UTF-8"?>
        <feed xmlns="http://www.w3.org/2005/Atom">
          <entry>
            <title>Published only</title>
            <link href="https://example.com/atom/pub" />
            <id>atom-pub</id>
            <published>2026-01-05T00:00:00Z</published>
          </entry>
        </feed>
        """;

    /// <summary>
    /// A document whose root element is neither 'rss' nor 'feed'.
    /// </summary>
    public const string UnknownRoot = """
        <?xml version="1.0" encoding="UTF-8"?>
        <html><body>Not a feed</body></html>
        """;

    /// <summary>
    /// Malformed XML that cannot be parsed.
    /// </summary>
    public const string MalformedXml = "<rss><channel><item>unterminated";
}

namespace RoSS.Test.Shared;

using RoSS;
using Touchstone.Core;

/// <summary>
/// Coverage of <see cref="FeedReader.GetStableId"/>, which chooses a stable identity for an
/// item, preferring Id, then Link, then Title.
/// </summary>
public static class FeedReaderSuite
{
    /// <summary>
    /// Build the stable-id suite.
    /// </summary>
    public static TestSuiteDescriptor Create()
    {
        List<TestCaseDescriptor> cases =
        [
            Case("PrefersId", "id present => id is used", () =>
            {
                FeedItem item = new("abc", "title", "https://example.com/item", null);
                TestAssert.Equal("abc", FeedReader.GetStableId(item));
            }),

            Case("FallsBackToLinkWhenIdEmpty", "empty id => link is used", () =>
            {
                FeedItem item = new("", "title", "https://example.com/item", null);
                TestAssert.Equal("https://example.com/item", FeedReader.GetStableId(item));
            }),

            Case("FallsBackToLinkWhenIdWhitespace", "whitespace id => link is used", () =>
            {
                FeedItem item = new("   ", "title", "https://example.com/item", null);
                TestAssert.Equal("https://example.com/item", FeedReader.GetStableId(item));
            }),

            Case("FallsBackToTitleWhenIdAndLinkEmpty", "empty id and link => title is used", () =>
            {
                FeedItem item = new("", "title", "", null);
                TestAssert.Equal("title", FeedReader.GetStableId(item));
            }),

            Case("FallsBackToTitleWhenIdAndLinkWhitespace", "whitespace id and link => title is used", () =>
            {
                FeedItem item = new("  ", "title", "  ", null);
                TestAssert.Equal("title", FeedReader.GetStableId(item));
            }),
        ];

        return new TestSuiteDescriptor("FeedReaderId", "Feed item stable identity", cases);
    }

    private static TestCaseDescriptor Case(string id, string displayName, Action body) =>
        new("FeedReaderId", id, displayName, _ =>
        {
            body();
            return Task.CompletedTask;
        });
}

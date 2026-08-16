namespace RoSS.Test.Shared;

using System.Net;
using RoSS;
using Touchstone.Core;

/// <summary>
/// Coverage of <see cref="FeedReader.TryFetchItemsAsync"/> including RSS and Atom parsing, field
/// fallbacks, unknown/empty documents, HTTP failures, malformed XML, transport exceptions, and
/// cancellation propagation. All I/O is served by <see cref="StubHttpMessageHandler"/>.
/// </summary>
public static class FeedFetchSuite
{
    private static readonly FeedSubscription Feed = new("Example", "https://example.com/feed", 30, false);

    /// <summary>
    /// Build the feed-fetch suite.
    /// </summary>
    public static TestSuiteDescriptor Create()
    {
        List<TestCaseDescriptor> cases =
        [
            AsyncCase("ParsesRssItems", "RSS => two items with id/title/link/date", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.Rss);
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);

                TestAssert.True(result.Success);
                TestAssert.Null(result.ErrorMessage);
                TestAssert.Count(2, result.Items);

                FeedItem first = result.Items[0];
                TestAssert.Equal("guid-1", first.Id);
                TestAssert.Equal("First incident", first.Title);
                TestAssert.Equal("https://example.com/incident/1", first.Link);
                TestAssert.Equal(new DateTimeOffset(2026, 3, 11, 15, 42, 44, TimeSpan.Zero), TestAssert.NotNull(first.PublishedAt));
            }),

            AsyncCase("RssMissingFieldsUseDefaults", "RSS item with no title/link/guid => defaults, null date", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.RssWithMissingFields);
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);

                TestAssert.True(result.Success);
                FeedItem item = TestAssert.NotNull(result.Items.SingleOrDefault());
                TestAssert.Equal("(untitled)", item.Title);
                TestAssert.Equal(string.Empty, item.Link);
                TestAssert.Equal(string.Empty, item.Id);
                TestAssert.Null(item.PublishedAt);
            }),

            AsyncCase("RssEmptyChannelYieldsNoItems", "RSS channel with no items => empty success", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.RssEmptyChannel);
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);
                TestAssert.True(result.Success);
                TestAssert.Empty(result.Items);
            }),

            AsyncCase("RssWithoutChannelYieldsNoItems", "RSS without a channel element => empty success", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.RssNoChannel);
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);
                TestAssert.True(result.Success);
                TestAssert.Empty(result.Items);
            }),

            AsyncCase("ParsesAtomEntries", "Atom => two entries; link href selected; updated used", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.Atom);
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);

                TestAssert.True(result.Success);
                TestAssert.Count(2, result.Items);

                FeedItem first = result.Items[0];
                TestAssert.Equal("atom-id-1", first.Id);
                TestAssert.Equal("Atom incident one", first.Title);
                TestAssert.Equal("https://example.com/atom/1", first.Link);
                TestAssert.Equal(new DateTimeOffset(2026, 3, 11, 15, 42, 44, TimeSpan.Zero), TestAssert.NotNull(first.PublishedAt));
            }),

            AsyncCase("AtomFallsBackToPublished", "Atom entry with only 'published' uses it for the date", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.AtomPublishedOnly);
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);

                FeedItem item = TestAssert.NotNull(result.Items.SingleOrDefault());
                TestAssert.Equal(new DateTimeOffset(2026, 1, 5, 0, 0, 0, TimeSpan.Zero), TestAssert.NotNull(item.PublishedAt));
            }),

            AsyncCase("AtomEntryWithoutLinkYieldsEmptyLink", "Atom entry with no link element => empty link, id/title kept", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.AtomNoLink);
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);

                TestAssert.True(result.Success);
                FeedItem item = TestAssert.NotNull(result.Items.SingleOrDefault());
                TestAssert.Equal(string.Empty, item.Link);
                TestAssert.Equal("atom-nolink", item.Id);
                TestAssert.Equal("No link entry", item.Title);
            }),

            AsyncCase("UnknownRootYieldsNoItems", "non-feed root element => empty success", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.UnknownRoot);
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);
                TestAssert.True(result.Success);
                TestAssert.Empty(result.Items);
            }),

            AsyncCase("HttpErrorStatusYieldsFailure", "500 response => failure with an error message", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.InternalServerError, "oops", "text/plain");
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);
                TestAssert.False(result.Success);
                TestAssert.Empty(result.Items);
                TestAssert.NotNull(result.ErrorMessage);
            }),

            AsyncCase("MalformedXmlYieldsFailure", "unparseable XML => failure with an error message", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.MalformedXml);
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);
                TestAssert.False(result.Success);
                TestAssert.NotNull(result.ErrorMessage);
            }),

            AsyncCase("TransportExceptionYieldsFailure", "HttpRequestException => failure, not thrown", async ct =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientThrowing(new HttpRequestException("connection refused"));
                FeedReadResult result = await FeedReader.TryFetchItemsAsync(client, Feed, ct);
                TestAssert.False(result.Success);
                TestAssert.ContainsText(TestAssert.NotNull(result.ErrorMessage), "connection refused");
            }),

            AsyncCase("CancellationIsPropagated", "a cancelled token surfaces OperationCanceledException", async _ =>
            {
                using HttpClient client = StubHttpMessageHandler.ClientReturning(HttpStatusCode.OK, FeedSamples.Rss);
                using CancellationTokenSource cts = new();
                cts.Cancel();

                await TestAssert.ThrowsAsync<OperationCanceledException>(
                    () => FeedReader.TryFetchItemsAsync(client, Feed, cts.Token));
            }),

            new TestCaseDescriptor(
                "FeedFetch",
                "ConditionalGetNotImplemented",
                "Conditional GET / ETag revalidation (future)",
                _ => Task.CompletedTask,
                skip: true,
                skipReason: "Conditional GET is not yet implemented in FeedReader."),
        ];

        return new TestSuiteDescriptor("FeedFetch", "Feed fetching & parsing", cases);
    }

    private static TestCaseDescriptor AsyncCase(string id, string displayName, Func<CancellationToken, Task> body) =>
        new("FeedFetch", id, displayName, body);
}

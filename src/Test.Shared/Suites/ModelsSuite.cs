namespace RoSS.Test.Shared;

using RoSS;
using Touchstone.Core;

/// <summary>
/// Coverage of the record models and their factory helpers: <see cref="FeedReadResult"/>,
/// <see cref="ConfigLoadResult"/>, and value equality for <see cref="FeedSubscription"/> and
/// <see cref="FeedItem"/>.
/// </summary>
public static class ModelsSuite
{
    /// <summary>
    /// Build the models suite.
    /// </summary>
    public static TestSuiteDescriptor Create()
    {
        List<TestCaseDescriptor> cases =
        [
            Case("FromItemsIsSuccess", "FeedReadResult.FromItems => success, no error", () =>
            {
                List<FeedItem> items = [new("a", "t", "l", null)];
                FeedReadResult result = FeedReadResult.FromItems(items);
                TestAssert.True(result.Success);
                TestAssert.Null(result.ErrorMessage);
                TestAssert.Count(1, result.Items);
            }),

            Case("FromErrorIsFailure", "FeedReadResult.FromError => failure, empty items, message set", () =>
            {
                FeedReadResult result = FeedReadResult.FromError("boom");
                TestAssert.False(result.Success);
                TestAssert.Empty(result.Items);
                TestAssert.Equal("boom", result.ErrorMessage);
            }),

            Case("FeedSubscriptionValueEquality", "identical FeedSubscription records are equal", () =>
            {
                FeedSubscription a = new("N", "https://example.com/f", 30, true);
                FeedSubscription b = new("N", "https://example.com/f", 30, true);
                FeedSubscription c = a with { IntervalSeconds = 60 };

                TestAssert.Equal(a, b);
                TestAssert.NotEqual(a, c);
            }),

            Case("FeedItemValueEquality", "identical FeedItem records are equal", () =>
            {
                DateTimeOffset when = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
                FeedItem a = new("id", "t", "l", when);
                FeedItem b = new("id", "t", "l", when);
                FeedItem c = a with { Title = "other" };

                TestAssert.Equal(a, b);
                TestAssert.NotEqual(a, c);
            }),

            Case("ConfigLoadResultHoldsFeedsAndErrors", "ConfigLoadResult exposes its feeds and errors", () =>
            {
                ConfigLoadResult result = new([new("N", "https://example.com/f", 30, false)], ["an error"]);
                TestAssert.Count(1, result.Feeds);
                TestAssert.Count(1, result.Errors);
            }),
        ];

        return new TestSuiteDescriptor("Models", "Record models & factories", cases);
    }

    private static TestCaseDescriptor Case(string id, string displayName, Action body) =>
        new("Models", id, displayName, _ =>
        {
            body();
            return Task.CompletedTask;
        });
}

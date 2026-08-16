namespace RoSS.Test.Shared;

using System.Net;
using System.Text;
using RoSS;
using Touchstone.Core;

/// <summary>
/// Coverage of <see cref="FeedMonitor.RunAsync"/>, the long-running per-feed monitoring loop:
/// the first successful fetch establishes a silent baseline, subsequent fetches report only
/// genuinely new items (dedup by stable id), the alarm branch is exercised when enabled, and a
/// fetch failure is logged and scheduled for retry.
///
/// Feeds are constructed with an interval of zero so the loop's between-poll delays return
/// immediately; the loop is driven and terminated deterministically by the stub HTTP handler,
/// which cancels the run's token once the desired number of polls has been served.
/// </summary>
public static class FeedMonitorSuite
{
    /// <summary>
    /// Build the feed-monitor suite.
    /// </summary>
    public static TestSuiteDescriptor Create()
    {
        List<TestCaseDescriptor> cases =
        [
            // ---- Baseline + new-item detection (positive) ----
            Case("BaselineIsSilentThenNewItemReported",
                "first poll is a silent baseline; a later new item is reported as NEW", () =>
            {
                FeedSubscription feed = new("Test", "https://example.com/feed", 0, NotifyAlarm: false);
                string output = RunCapturingStdOut(feed, cancelAfterPoll: 2,
                    poll => poll == 1 ? FeedSamples.RssSingleItem : FeedSamples.Rss);

                // The baseline poll (single item) announces a count but reports nothing as NEW.
                TestAssert.ContainsText(output, "Baseline loaded for Test: 1 item(s).");
                // The second poll surfaces guid-2 ("Second incident") as the only new item.
                TestAssert.ContainsText(output, "NEW from Test");
                TestAssert.ContainsText(output, "Second incident");
                // The baseline item (guid-1 / "First incident") must never be announced as NEW.
                TestAssert.False(output.Contains("First incident", StringComparison.Ordinal),
                    "The baseline item must not be reported as a new item.");
            }),

            // ---- Dedup: nothing new across polls (negative) ----
            Case("UnchangedFeedReportsNoNewItems",
                "when a later poll returns only already-seen items, nothing is reported as NEW", () =>
            {
                FeedSubscription feed = new("Test", "https://example.com/feed", 0, NotifyAlarm: false);
                string output = RunCapturingStdOut(feed, cancelAfterPoll: 2, _ => FeedSamples.Rss);

                TestAssert.ContainsText(output, "Baseline loaded for Test: 2 item(s).");
                TestAssert.False(output.Contains("NEW from Test", StringComparison.Ordinal),
                    "No new items should be reported when the feed is unchanged.");
            }),

            // ---- Alarm branch is exercised when enabled and a new item arrives ----
            Case("NewItemWithAlarmEnabledStillReportsAndDoesNotThrow",
                "NotifyAlarm=true with a new item exercises the alarm branch without throwing", () =>
            {
                FeedSubscription feed = new("Test", "https://example.com/feed", 0, NotifyAlarm: true);
                string output = RunCapturingStdOut(feed, cancelAfterPoll: 2,
                    poll => poll == 1 ? FeedSamples.RssSingleItem : FeedSamples.Rss);

                TestAssert.ContainsText(output, "NEW from Test");
                TestAssert.ContainsText(output, "Second incident");
            }),

            // ---- Fetch failure is logged and a retry is scheduled (negative) ----
            Case("FetchFailureIsLoggedAndRetryScheduled",
                "a failed fetch logs an error and schedules a backoff retry", () =>
            {
                FeedSubscription feed = new("Test", "https://example.com/feed", 0, NotifyAlarm: false);
                (string stderr, Exception? error) = RunFailureCapturingStdErr(feed);

                // The backoff delay is cancelled by the stub, so the loop unwinds via cancellation.
                TestAssert.NotNull(error);
                TestAssert.True(error is OperationCanceledException,
                    $"Expected the run to unwind via cancellation but got {error?.GetType().Name}.");
                TestAssert.ContainsText(stderr, "fetch failed");
                TestAssert.ContainsText(stderr, "Retrying");
            }),
        ];

        return new TestSuiteDescriptor("FeedMonitor", "Feed monitoring loop", cases);
    }

    /// <summary>
    /// Run the monitor against a stubbed feed, capturing stdout. The stub serves
    /// <paramref name="bodyForPoll"/> for each poll (1-based) and cancels the run's token once
    /// <paramref name="cancelAfterPoll"/> polls have been served, so the loop exits cleanly.
    /// </summary>
    private static string RunCapturingStdOut(FeedSubscription feed, int cancelAfterPoll, Func<int, string> bodyForPoll) =>
        TestEnvironment.CaptureStdOut(() =>
        {
            using CancellationTokenSource cts = new();
            int polls = 0;
            StubHttpMessageHandler handler = new((_, _) =>
            {
                polls++;
                string body = bodyForPoll(polls);
                if (polls >= cancelAfterPoll)
                {
                    cts.Cancel();
                }

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/xml"),
                };
            });

            using HttpClient client = new(handler);
            FeedMonitor monitor = new(client);
            monitor.RunAsync(feed, cts.Token).GetAwaiter().GetResult();
        });

    /// <summary>
    /// Run the monitor against a stub that always fails and cancels the token, capturing stderr
    /// and returning any exception the run unwinds with.
    /// </summary>
    private static (string Stderr, Exception? Error) RunFailureCapturingStdErr(FeedSubscription feed)
    {
        Exception? caught = null;
        string stderr = TestEnvironment.CaptureStdErr(() =>
        {
            using CancellationTokenSource cts = new();
            StubHttpMessageHandler handler = new((_, _) =>
            {
                cts.Cancel();
                return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent("boom", Encoding.UTF8, "text/plain"),
                };
            });

            using HttpClient client = new(handler);
            FeedMonitor monitor = new(client);
            try
            {
                monitor.RunAsync(feed, cts.Token).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                caught = ex;
            }
        });

        return (stderr, caught);
    }

    private static TestCaseDescriptor Case(string id, string displayName, Action body) =>
        new("FeedMonitor", id, displayName, _ =>
        {
            body();
            return Task.CompletedTask;
        });
}

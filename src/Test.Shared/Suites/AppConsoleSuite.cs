namespace RoSS.Test.Shared;

using RoSS;
using Touchstone.Core;

/// <summary>
/// Coverage of <see cref="AppConsole"/> output formatting. Console streams are captured and
/// restored per case via <see cref="TestEnvironment"/>.
/// </summary>
public static class AppConsoleSuite
{
    /// <summary>
    /// Build the console-output suite.
    /// </summary>
    public static TestSuiteDescriptor Create()
    {
        List<TestCaseDescriptor> cases =
        [
            Case("InfoWritesMessageToStdOut", "Info writes a timestamped message to stdout", () =>
            {
                string output = TestEnvironment.CaptureStdOut(() => AppConsole.Info("hello world"));
                TestAssert.ContainsText(output, "hello world");
                TestAssert.ContainsText(output, "[");
            }),

            Case("ErrorWritesToStdErrWithPrefix", "Error writes an ERROR-prefixed message to stderr", () =>
            {
                string output = TestEnvironment.CaptureStdErr(() => AppConsole.Error("something broke"));
                TestAssert.ContainsText(output, "ERROR");
                TestAssert.ContainsText(output, "something broke");
            }),

            Case("NewItemRendersTitleLinkAndPublished", "NewItem renders title, link and formatted date", () =>
            {
                FeedItem item = new("id", "Big News", "https://example.com/news", new DateTimeOffset(2026, 3, 11, 15, 42, 44, TimeSpan.Zero));
                string output = TestEnvironment.CaptureStdOut(() => AppConsole.NewItem("MyFeed", item));

                TestAssert.ContainsText(output, "NEW from MyFeed");
                TestAssert.ContainsText(output, "Big News");
                TestAssert.ContainsText(output, "https://example.com/news");
                TestAssert.ContainsText(output, "2026-03-11 15:42:44Z");
            }),

            Case("NewItemUnknownTimeWhenDateMissing", "NewItem shows 'Unknown time' when PublishedAt is null", () =>
            {
                FeedItem item = new("id", "No Date", "https://example.com/x", null);
                string output = TestEnvironment.CaptureStdOut(() => AppConsole.NewItem("MyFeed", item));
                TestAssert.ContainsText(output, "Unknown time");
            }),

            Case("TryAlarmDoesNotThrow", "TryAlarm never throws even when the console cannot beep", () =>
                TestEnvironment.CaptureStdOut(AppConsole.TryAlarm)),
        ];

        return new TestSuiteDescriptor("AppConsole", "Console output formatting", cases);
    }

    private static TestCaseDescriptor Case(string id, string displayName, Action body) =>
        new("AppConsole", id, displayName, _ =>
        {
            body();
            return Task.CompletedTask;
        });
}

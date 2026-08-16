namespace RoSS.Test.Shared;

using Touchstone.Core;

/// <summary>
/// Central source of truth for the RoSS test corpus. Every runner — the Touchstone CLI
/// (Test.Automated), the xUnit adapter (Test.Xunit) and the NUnit adapter (Test.Nunit) —
/// executes exactly these descriptors, so behaviour coverage stays identical across hosts.
/// </summary>
public static class RossTestSuites
{
    /// <summary>
    /// When true, an intentionally failing case is appended so the CLI runner's failure
    /// rendering (and non-zero exit code) can be verified on demand via <c>--fail</c>.
    /// Off by default so the standard suite is all-green.
    /// </summary>
    public static bool IncludeFailureToggle { get; set; }

    /// <summary>
    /// All suites, in a stable order.
    /// </summary>
    public static IReadOnlyList<TestSuiteDescriptor> All
    {
        get
        {
            List<TestSuiteDescriptor> suites =
            [
                CliOptionsSuite.Create(),
                ConfigLoaderSuite.Create(),
                ConfigBootstrapSuite.Create(),
                FeedReaderSuite.Create(),
                FeedFetchSuite.Create(),
                FeedMonitorSuite.Create(),
                AppConsoleSuite.Create(),
                ModelsSuite.Create(),
            ];

            if (IncludeFailureToggle)
            {
                suites.Add(FailureToggleSuite.Create());
            }

            return suites;
        }
    }
}

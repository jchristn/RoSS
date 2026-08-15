namespace RoSS.Test.Shared;

using Touchstone.Core;

/// <summary>
/// An opt-in suite (enabled via <see cref="RossTestSuites.IncludeFailureToggle"/>) containing a
/// single intentionally failing case. It exists so the CLI runner's failure rendering and
/// non-zero exit code can be demonstrated with <c>Test.Automated --fail</c>. It is never part of
/// the default, all-green corpus.
/// </summary>
public static class FailureToggleSuite
{
    /// <summary>
    /// Build the intentional-failure suite.
    /// </summary>
    public static TestSuiteDescriptor Create()
    {
        List<TestCaseDescriptor> cases =
        [
            new TestCaseDescriptor(
                "FailureToggle",
                "IntentionalFailure",
                "Intentional failure for verifying failure rendering",
                _ => throw new InvalidOperationException("This test intentionally fails.")),
        ];

        return new TestSuiteDescriptor("FailureToggle", "Intentional failure (opt-in)", cases);
    }
}

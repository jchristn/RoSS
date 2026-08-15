namespace RoSS.Test.Xunit;

using RoSS.Test.Shared;
using Touchstone.Core;
using global::Xunit;
using global::Xunit.Abstractions;

/// <summary>
/// Theory-driven host: every non-skipped Touchstone descriptor from <see cref="RossTestSuites"/>
/// becomes an individual xUnit theory row. Skipped descriptors are reported through xUnit's own
/// skip mechanism.
/// </summary>
public sealed class RossTheoryTests
{
    private readonly ITestOutputHelper _output;

    /// <summary>
    /// Initialize with the xUnit output helper.
    /// </summary>
    public RossTheoryTests(ITestOutputHelper output)
    {
        _output = output;
    }

    /// <summary>
    /// All executable (non-skipped) descriptors.
    /// </summary>
    public static TheoryData<TestCaseDescriptor> TestCases()
    {
        TheoryData<TestCaseDescriptor> data = new();
        foreach (TestSuiteDescriptor suite in RossTestSuites.All)
        {
            foreach (TestCaseDescriptor testCase in suite.Cases)
            {
                if (!testCase.Skip)
                {
                    data.Add(testCase);
                }
            }
        }

        return data;
    }

    /// <summary>
    /// All skipped descriptors.
    /// </summary>
    public static TheoryData<TestCaseDescriptor> SkippedCases()
    {
        TheoryData<TestCaseDescriptor> data = new();
        foreach (TestSuiteDescriptor suite in RossTestSuites.All)
        {
            foreach (TestCaseDescriptor testCase in suite.Cases)
            {
                if (testCase.Skip)
                {
                    data.Add(testCase);
                }
            }
        }

        return data;
    }

    /// <summary>
    /// Execute a single Touchstone descriptor.
    /// </summary>
    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task RunCase(TestCaseDescriptor testCase)
    {
        await testCase.ExecuteAsync(CancellationToken.None);
    }

    /// <summary>
    /// Report skipped descriptors through xUnit's skip mechanism.
    /// </summary>
    [Theory(Skip = "Dynamically skipped Touchstone cases")]
    [MemberData(nameof(SkippedCases))]
    public Task Skipped(TestCaseDescriptor testCase)
    {
        _output.WriteLine("Skipped: " + testCase.SkipReason);
        return Task.CompletedTask;
    }
}

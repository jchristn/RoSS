namespace RoSS.Test.Nunit;

using System.Collections;
using NUnit.Framework;
using Touchstone.Core;
using Touchstone.NunitAdapter;
using RoSS.Test.Shared;

/// <summary>
/// TestCaseSource-driven host: every non-skipped Touchstone descriptor from
/// <see cref="RossTestSuites"/> becomes an individual NUnit test case.
/// </summary>
[TestFixture]
public sealed class RossNunitTests
{
    private static IEnumerable TestCases()
    {
        return new TouchstoneTestCaseSource(RossTestSuites.All);
    }

    /// <summary>
    /// Execute a single Touchstone descriptor.
    /// </summary>
    [Test]
    [TestCaseSource(nameof(TestCases))]
    public async Task RunCase(TestCaseDescriptor testCase)
    {
        await testCase.ExecuteAsync(CancellationToken.None);
    }
}

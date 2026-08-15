namespace RoSS.Test.Xunit;

using RoSS.Test.Shared;
using Touchstone.Core;
using Touchstone.XunitAdapter;
using global::Xunit;

/// <summary>
/// Fact-style host: every suite and case runs inside a single [Fact] with full suite lifecycle
/// support. Complements <see cref="RossTheoryTests"/>, which surfaces one test per case.
/// </summary>
public sealed class RossFactTests : TouchstoneFactBase
{
    /// <inheritdoc />
    protected override IReadOnlyList<TestSuiteDescriptor> Suites
    {
        get { return RossTestSuites.All; }
    }

    /// <summary>
    /// Run the entire RoSS test corpus.
    /// </summary>
    [Fact]
    public async Task RunAll()
    {
        await RunAllAsync();
    }
}

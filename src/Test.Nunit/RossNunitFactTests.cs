namespace RoSS.Test.Nunit;

using NUnit.Framework;
using Touchstone.Core;
using Touchstone.NunitAdapter;
using RoSS.Test.Shared;

/// <summary>
/// Fact-style host: every suite and case runs inside a single [Test] with full suite lifecycle
/// support. Complements <see cref="RossNunitTests"/>, which surfaces one test per case.
/// </summary>
[TestFixture]
public sealed class RossNunitFactTests : TouchstoneNunitBase
{
    /// <inheritdoc />
    protected override IReadOnlyList<TestSuiteDescriptor> Suites
    {
        get { return RossTestSuites.All; }
    }

    /// <summary>
    /// Run the entire RoSS test corpus.
    /// </summary>
    [Test]
    public async Task RunAll()
    {
        await RunAllAsync();
    }
}

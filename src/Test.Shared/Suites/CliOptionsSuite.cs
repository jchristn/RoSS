namespace RoSS.Test.Shared;

using RoSS;
using Touchstone.Core;

/// <summary>
/// Exhaustive coverage of <see cref="CliOptions.Parse"/> including flags, values,
/// the positional config path, malformed input and the interval environment variable.
/// </summary>
public static class CliOptionsSuite
{
    /// <summary>
    /// Build the CLI options suite.
    /// </summary>
    public static TestSuiteDescriptor Create()
    {
        List<TestCaseDescriptor> cases =
        [
            Case("EmptyArgsUsesDefaults", "no args => null config, default 30, no usage", () =>
                TestEnvironment.WithIntervalEnvVar(null, () =>
                {
                    CliOptions options = CliOptions.Parse([]);
                    TestAssert.Null(options.ConfigPath);
                    TestAssert.Equal(30, options.DefaultIntervalSeconds);
                    TestAssert.False(options.ShowUsage);
                })),

            Case("HelpLongFlag", "--help sets ShowUsage", () =>
            {
                CliOptions options = CliOptions.Parse(["--help"]);
                TestAssert.True(options.ShowUsage);
            }),

            Case("HelpShortFlag", "-h sets ShowUsage", () =>
            {
                CliOptions options = CliOptions.Parse(["-h"]);
                TestAssert.True(options.ShowUsage);
            }),

            Case("ConfigFlagCapturesPath", "--config <path> captures the path", () =>
            {
                CliOptions options = CliOptions.Parse(["--config", "/etc/ross.json"]);
                TestAssert.Equal("/etc/ross.json", options.ConfigPath);
                TestAssert.False(options.ShowUsage);
            }),

            Case("ConfigFlagMissingValueShowsUsage", "--config with no value => usage", () =>
            {
                CliOptions options = CliOptions.Parse(["--config"]);
                TestAssert.True(options.ShowUsage);
            }),

            Case("PositionalConfigPath", "bare token is treated as config path", () =>
            {
                CliOptions options = CliOptions.Parse(["myconfig.json"]);
                TestAssert.Equal("myconfig.json", options.ConfigPath);
                TestAssert.False(options.ShowUsage);
            }),

            Case("UnknownDashFlagShowsUsage", "unknown -flag => usage", () =>
            {
                CliOptions options = CliOptions.Parse(["--bogus"]);
                TestAssert.True(options.ShowUsage);
            }),

            Case("IntervalFlagValid", "--default-interval-seconds 45 => 45", () =>
            {
                CliOptions options = CliOptions.Parse(["--default-interval-seconds", "45"]);
                TestAssert.Equal(45, options.DefaultIntervalSeconds);
                TestAssert.False(options.ShowUsage);
            }),

            Case("IntervalFlagMissingValueShowsUsage", "--default-interval-seconds with no value => usage", () =>
            {
                CliOptions options = CliOptions.Parse(["--default-interval-seconds"]);
                TestAssert.True(options.ShowUsage);
            }),

            Case("IntervalFlagNonIntegerShowsUsage", "--default-interval-seconds abc => usage", () =>
            {
                CliOptions options = CliOptions.Parse(["--default-interval-seconds", "abc"]);
                TestAssert.True(options.ShowUsage);
            }),

            Case("IntervalFlagZeroShowsUsage", "--default-interval-seconds 0 (below 1) => usage", () =>
            {
                CliOptions options = CliOptions.Parse(["--default-interval-seconds", "0"]);
                TestAssert.True(options.ShowUsage);
            }),

            Case("IntervalFlagNegativeShowsUsage", "--default-interval-seconds -5 => usage", () =>
            {
                CliOptions options = CliOptions.Parse(["--default-interval-seconds", "-5"]);
                TestAssert.True(options.ShowUsage);
            }),

            Case("CombinedFlags", "--config and --default-interval-seconds together", () =>
            {
                CliOptions options = CliOptions.Parse(["--config", "a.json", "--default-interval-seconds", "12"]);
                TestAssert.Equal("a.json", options.ConfigPath);
                TestAssert.Equal(12, options.DefaultIntervalSeconds);
                TestAssert.False(options.ShowUsage);
            }),

            Case("LastConfigWins", "later --config overrides positional path", () =>
            {
                CliOptions options = CliOptions.Parse(["first.json", "--config", "second.json"]);
                TestAssert.Equal("second.json", options.ConfigPath);
            }),

            Case("ConfigFlagConsumesNextTokenVerbatim", "--config takes the following token as-is, even if dash-like", () =>
            {
                CliOptions options = CliOptions.Parse(["--config", "-weird-name"]);
                TestAssert.Equal("-weird-name", options.ConfigPath);
                TestAssert.False(options.ShowUsage);
            }),

            Case("LaterPositionalOverridesEarlier", "a second bare token overrides the first positional path", () =>
            {
                CliOptions options = CliOptions.Parse(["first.json", "second.json"]);
                TestAssert.Equal("second.json", options.ConfigPath);
                TestAssert.False(options.ShowUsage);
            }),

            Case("EnvVarProvidesDefaultInterval", "env var sets the default interval", () =>
                TestEnvironment.WithIntervalEnvVar("77", () =>
                {
                    CliOptions options = CliOptions.Parse([]);
                    TestAssert.Equal(77, options.DefaultIntervalSeconds);
                })),

            Case("ExplicitIntervalOverridesEnvVar", "--default-interval-seconds beats env var", () =>
                TestEnvironment.WithIntervalEnvVar("77", () =>
                {
                    CliOptions options = CliOptions.Parse(["--default-interval-seconds", "15"]);
                    TestAssert.Equal(15, options.DefaultIntervalSeconds);
                })),

            Case("InvalidEnvVarFallsBackTo30", "non-numeric env var => default 30", () =>
                TestEnvironment.WithIntervalEnvVar("nonsense", () =>
                {
                    CliOptions options = CliOptions.Parse([]);
                    TestAssert.Equal(30, options.DefaultIntervalSeconds);
                })),

            Case("ZeroEnvVarFallsBackTo30", "env var of 0 (not > 0) => default 30", () =>
                TestEnvironment.WithIntervalEnvVar("0", () =>
                {
                    CliOptions options = CliOptions.Parse([]);
                    TestAssert.Equal(30, options.DefaultIntervalSeconds);
                })),

            Case("ResolveDefaultConfigPathReturnsRossJson", "default path resolves to a ross.json candidate", () =>
            {
                string path = CliOptions.ResolveDefaultConfigPath();
                TestAssert.True(path.EndsWith("ross.json", StringComparison.OrdinalIgnoreCase),
                    $"Expected a ross.json path but got '{path}'.");
            }),

            Case("PrintUsageDoesNotThrow", "PrintUsage writes without throwing", () =>
                TestEnvironment.CaptureStdOut(CliOptions.PrintUsage)),
        ];

        return new TestSuiteDescriptor("CliOptions", "CLI option parsing", cases);
    }

    private static TestCaseDescriptor Case(string id, string displayName, Action body) =>
        new("CliOptions", id, displayName, _ =>
        {
            body();
            return Task.CompletedTask;
        });
}

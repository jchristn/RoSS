namespace RoSS.Test.Shared;

using System.Text;

/// <summary>
/// Helpers for tests that must manipulate process-global state (environment variables and the
/// console streams). The Touchstone runners and the xUnit/NUnit adapters used here execute cases
/// sequentially, so save/restore around a single case is safe.
/// </summary>
public static class TestEnvironment
{
    /// <summary>
    /// Name of the environment variable read by <see cref="RoSS.CliOptions"/> for the default interval.
    /// </summary>
    public const string IntervalEnvVar = "ROSS_DEFAULT_INTERVAL_SECONDS";

    private static readonly object Sync = new();

    /// <summary>
    /// Run an action with <see cref="IntervalEnvVar"/> set to the given value (or cleared when null),
    /// restoring the previous value afterwards.
    /// </summary>
    public static void WithIntervalEnvVar(string? value, Action body)
    {
        lock (Sync)
        {
            string? original = Environment.GetEnvironmentVariable(IntervalEnvVar);
            try
            {
                Environment.SetEnvironmentVariable(IntervalEnvVar, value);
                body();
            }
            finally
            {
                Environment.SetEnvironmentVariable(IntervalEnvVar, original);
            }
        }
    }

    /// <summary>
    /// Capture everything written to <see cref="Console.Out"/> while the action runs.
    /// </summary>
    public static string CaptureStdOut(Action body)
    {
        lock (Sync)
        {
            TextWriter original = Console.Out;
            StringBuilder buffer = new();
            using StringWriter writer = new(buffer);
            try
            {
                Console.SetOut(writer);
                body();
            }
            finally
            {
                Console.SetOut(original);
            }

            return buffer.ToString();
        }
    }

    /// <summary>
    /// Capture everything written to <see cref="Console.Error"/> while the action runs.
    /// </summary>
    public static string CaptureStdErr(Action body)
    {
        lock (Sync)
        {
            TextWriter original = Console.Error;
            StringBuilder buffer = new();
            using StringWriter writer = new(buffer);
            try
            {
                Console.SetError(writer);
                body();
            }
            finally
            {
                Console.SetError(original);
            }

            return buffer.ToString();
        }
    }
}

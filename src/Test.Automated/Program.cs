using RoSS.Test.Shared;
using Touchstone.Cli;

// Touchstone CLI runner for the RoSS test corpus.
//
//   Test.Automated                      Run every suite; exit non-zero if any case fails.
//   Test.Automated --results out.json   Additionally export results as JSON.
//   Test.Automated --fail               Append an intentionally failing case (demo failure output).

string? resultsPath = null;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--results" when i + 1 < args.Length:
            resultsPath = args[i + 1];
            i++;
            break;
        case "--fail":
            RossTestSuites.IncludeFailureToggle = true;
            break;
    }
}

return await ConsoleRunner.RunAsync(RossTestSuites.All, resultsPath: resultsPath);

using Xunit;

// Several RoSS test cases exercise process-global state (the ROSS_DEFAULT_INTERVAL_SECONDS
// environment variable and the console streams). Disable cross-class parallelism so those
// save/restore windows never overlap.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

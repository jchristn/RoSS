# RoSS

<pre>
  ___     ___ ___ 
 | _ \___/ __/ __|
 |   / _ \__ \__ \
 |_|_\___/___/___/
</pre>

RoSS is a .NET console app that monitors RSS/Atom feeds and prints new items as they appear.

## Requirements

- .NET 10 SDK

## Project Layout

- `src/RoSS.sln` - solution
- `src/RoSS/` - main console app
- `src/Test.Shared/` - central source of truth for tests (Touchstone descriptors)
- `src/Test.Automated/` - Touchstone CLI test runner
- `src/Test.Xunit/` - Touchstone xUnit adapter
- `src/Test.Nunit/` - Touchstone NUnit adapter
- `src/ross.json` - feed configuration file

## Run

```powershell
dotnet run --project src\RoSS\RoSS.csproj -- --config src\ross.json
```

You can also run without `--config`; RoSS will try common default locations for `ross.json`.

## Install As dotnet Tool (`ross`)

From the repo root:

1. Pack the tool:

```powershell
dotnet pack src\RoSS\RoSS.csproj -c Release -o .\nupkg
```

2. Install globally from the local package source:

```powershell
dotnet tool install --global --add-source .\nupkg RoSS
```

3. Run it from any shell:

```powershell
ross
```

Useful follow-ups:

- Reinstall after code changes:

```powershell
dotnet pack src\RoSS\RoSS.csproj -c Release -o .\nupkg
dotnet tool update --global --add-source .\nupkg RoSS
```

- Uninstall:

```powershell
dotnet tool uninstall --global RoSS
```

If `ross` is not recognized, open a new shell so your PATH refreshes.

## First Start Behavior

If the config file does not exist, RoSS creates one with default feeds:

- OpenAI: `https://status.openai.com/feed.rss`
- Claude: `https://status.claude.com/history.rss`

It logs:

`Starting with default feeds: OpenAI and Claude, modify ross.json to update feed list`

Then it starts monitoring immediately.

## Configuration

`ross.json` format:

```json
{
  "Feed": {
    "OpenAI": {
      "Url": "https://status.openai.com/feed.rss",
      "IntervalSeconds": 30,
      "NotifyAlarm": false
    },
    "Claude": {
      "Url": "https://status.claude.com/history.rss",
      "IntervalSeconds": 30,
      "NotifyAlarm": false
    }
  }
}
```

Notes:

- Each feed has its own polling interval.
- `NotifyAlarm` rings once per polling cycle when one or more new items are found.
- Minimum allowed interval is 5 seconds.

## CLI Options

```text
RoSS [--config <path>] [--default-interval-seconds <n>]
```

- `--config <path>`: path to `ross.json`
- `--default-interval-seconds <n>`: used when a feed omits `IntervalSeconds`
- `-h`, `--help`: print usage

Environment variable:

- `ROSS_DEFAULT_INTERVAL_SECONDS`

## Output Format

Startup logs include configured feeds and baseline counts.

New item logs are printed like:

```text
[2026-03-11T08:42:58.3377214-07:00] NEW from Hacker News Frontpage

    Title: Show HN: My fast SQLite sync engine in C#
    Published: 2026-03-11 15:42:44Z
    Link: https://news.ycombinator.com/item?id=43999999

```

## Test

Tests are built on [Touchstone](https://www.nuget.org/packages/Touchstone.Core): every test case
is defined once as a runner-agnostic descriptor in `src/Test.Shared` and then executed by three
interchangeable hosts, so coverage is identical no matter how you run it.

- `Test.Shared` - the single source of truth; all suites and cases live here.
- `Test.Automated` - a standalone Touchstone CLI runner (console output + optional JSON export).
- `Test.Xunit` - runs the same descriptors under xUnit via `dotnet test`.
- `Test.Nunit` - runs the same descriptors under NUnit via `dotnet test`.

Run everything under xUnit and NUnit:

```powershell
dotnet test src\RoSS.sln
```

Run the standalone Touchstone CLI runner (tabular pass/fail/skip output, non-zero exit on failure):

```powershell
dotnet run --project src\Test.Automated\Test.Automated.csproj
```

Optionally export results as JSON, or append an intentionally failing case to see failure rendering:

```powershell
dotnet run --project src\Test.Automated\Test.Automated.csproj -- --results results.json
dotnet run --project src\Test.Automated\Test.Automated.csproj -- --fail
```

The suites cover the whole library - CLI option parsing, configuration loading and validation,
default-config bootstrap, RSS/Atom fetching and parsing (via an in-memory HTTP stub), the
per-feed monitoring loop (baseline, new-item detection, dedup, alarm, and failure/backoff),
console output formatting, and the record models - in both positive and negative cases.

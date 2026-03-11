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
- `src/RoSS.Tests/` - xUnit tests
- `src/ross.json` - feed configuration file

## Run

```powershell
dotnet run --project src\RoSS\RoSS.csproj -- --config src\ross.json
```

You can also run without `--config`; RoSS will try common default locations for `ross.json`.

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

```powershell
dotnet test src\RoSS.sln
```

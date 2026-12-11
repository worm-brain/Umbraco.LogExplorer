# Sample sites

Three Umbraco sites for developing and testing the package, one per major. Each references the package as a
project, install themselves unattended on first run (SQLite), and are never packed.

| Site | Umbraco | Build with | URL |
| --- | --- | --- | --- |
| `LogExplorer.Site17` | 17.9.0 | default (`UmbracoMajor=17`) | https://localhost:44370/umbraco |
| `LogExplorer.Site18` | 18.2.0 | `-p:UmbracoMajor=18` | https://localhost:44380/umbraco |
| `LogExplorer.Site19` | 19.0.0 | `-p:UmbracoMajor=19` | https://localhost:44390/umbraco |

The package is built once per Umbraco major (ADR 0010, ADR 0031), selected by the `UmbracoMajor` MSBuild
property; versions per major live in `Directory.Packages.props`. Each site refuses to start on the
wrong major, so its database is never upgraded or downgraded by accident. So a build never produces a
site that cannot start, a solution build for another major skips the site with a message, and
building or running the site on its own for the other major fails with the switch to use
(`Directory.Build.targets` here).

Backoffice login on every site: `admin@example.com` / `1234567890` (development only, set in
`appsettings.Development.json`).

## Running

```sh
# Build the backoffice client once (its output is gitignored), then run a site.
cd src/Umbraco.Community.LogExplorer/Client && bun install && bun run build
dotnet run --project samples/LogExplorer.Site17
dotnet run --project samples/LogExplorer.Site18 -p:UmbracoMajor=18
dotnet run --project samples/LogExplorer.Site19 -p:UmbracoMajor=19
```

For client work, keep `bun run watch` running in `src/Umbraco.Community.LogExplorer/Client` and
refresh the backoffice after each rebuild. Static web asset folders are discovered when the site
starts, so restart the site once after the very first client build on a fresh clone.

## End-to-end tests

The Playwright suite (ADR 0020) starts the sites itself, on https://localhost:44374 (17),
https://localhost:44384 (18) and https://localhost:44394 (19), with the log generator on:

```sh
cd src/Umbraco.Community.LogExplorer/Client
bunx playwright install chromium   # once
bun run e2e                        # builds the client and every site, then runs every spec on each
E2E_SITES=18 bun run e2e           # one site only
bun run e2e:report                 # the HTML report of the last run
```

`E2E_SITE17_PORT` / `E2E_SITE18_PORT` / `E2E_SITE19_PORT` change the ports. A site already running on its e2e port is
reused; run with `E2E_SKIP_BUILD=1` then, because the build cannot replace its locked DLLs.

## Package smoke test

The release workflow installs the packed nupkgs on clean spawned sites before publishing (ADR 0022).
To run it locally (needs uv; sites go in a temp folder, on ports from 44800):

```sh
dotnet pack Umbraco.Community.LogExplorer.slnx -o <pkgs17> -p:UmbracoMajor=17 -p:Version=17.0.0-alpha.0
uv run tests/package-smoke/smoke_nupkg.py --packages <pkgs17> --major 17       # 17.0.0 and the newest 17
dotnet pack Umbraco.Community.LogExplorer.slnx -o <pkgs18> -p:UmbracoMajor=18 -p:Version=18.0.0-alpha.0
uv run tests/package-smoke/smoke_nupkg.py --packages <pkgs18> --major 18 --umbraco 18.1.1   # one version
dotnet pack Umbraco.Community.LogExplorer.slnx -o <pkgs19> -p:UmbracoMajor=19 -p:Version=19.0.0-alpha.0
uv run tests/package-smoke/smoke_nupkg.py --packages <pkgs19> --major 19
```

Use a separate output folder per major. `--keep` leaves the sites running for a look (admin
`admin@example.com` / `Password1234!`); `--root` puts them in a folder of your choice, where the
harness's `umbraco-spawn-harness remove <name> --root <root>` deletes them afterwards.

## Sample sources

`appsettings.Development.json` configures the site's own log files as the default source and two
`Fake` sources (in-memory sample data, UI brief §12):

| Alias | Data | Use |
| --- | --- | --- |
| `files` (default) | This site's Umbraco log files (`umbraco/Logs`); turn on the log generator below to fill them | Checking the real files provider |
| `sample` | The prototype's sample hour (238 entries), ending now | Everyday UI work |
| `sample-48h` | The same hour repeated 48 times (11,424 entries); `Settings: { "SampleHours": "48" }` | Volume checks such as scrolling 10,000 rows: open `...?src=sample-48h&range=7d` |

## Log generator

Both sites compile in `samples/Shared/LogGenerator` (BRIEF Appendix C), which writes realistic
Umbraco-style events through `ILogger` into the site's real log files. It is off by default; turn
it on in `appsettings.Development.json` or with environment variables:

| Setting | Default | Effect |
| --- | --- | --- |
| `LogGenerator:Enabled` | `false` | Live events while the site runs: requests (2% slow, nested `Cart` and `Tags[]` on `/api/basket`), a noisy job every 5 s, content publishes (some failing) every 30 s, a surface-controller `NullReferenceException` every 45 s, a SQL timeout every 60 s and a 404 storm on `/wp-login.php` every 120 s. Request events share a trace id and `RequestId`. |
| `LogGenerator:RequestsPerSecond` | `2` | Average simulated request rate. |
| `LogGenerator:WriteFileScenarios` | `false` | Once per day at start-up: about 1.5 MB of events under a second machine name (`LOGEXPLORER-NODE2`), so `UmbracoTraceLog.LOGEXPLORER-NODE2.{date}.json` and its `_001` roll both exist, with a truncated last line. |
| `LogGenerator:SecondMachineName` | `LOGEXPLORER-NODE2` | Machine name for the scenario files. |

```sh
LogGenerator__Enabled=true LogGenerator__WriteFileScenarios=true dotnet run --project samples/LogExplorer.Site17
dotnet run --project samples/LogExplorer.Site18 -p:UmbracoMajor=18
```

### Bulk mode and the first-page benchmark

For the performance check (BRIEF §17, #36) the generator also writes about 2 GB of logs covering
7 days, ending now, in seconds: lines go straight to disk as Umbraco's compact JSON (not through
`ILogger`) under two machines, `BULK-NODE1` and `BULK-NODE2`, named and rolled like Umbraco's own
files (`UmbracoTraceLog.BULK-NODE1.20261001.json`, then `_001`, ...). The mix is mostly requests
(2% slow), a noisy job, content publishes, surface-controller and SQL timeout exceptions, rare 404
storms and one fatal boot failure an hour in.

| Setting | Default | Effect |
| --- | --- | --- |
| `LogGenerator:BulkGigabytes` | `0` (off) | Size of the set, written once at start-up in the background; skipped if `BULK-NODE1` files already exist in the directory. |
| `LogGenerator:BulkDirectory` | the site's log directory | Where to write it. |
| `LogGenerator:BulkDays` | `7` | Simulated days, ending now. |
| `LogGenerator:BulkRollMegabytes` | `100` | Size at which a day's file rolls to `_001` and on. |

```sh
LogGenerator__BulkGigabytes=2 dotnet run --project samples/LogExplorer.Site17
```

The benchmark needs no site: it writes the set itself into
`%TEMP%/LogExplorer.Benchmarks/bulk` (reused on later runs), then times the first page of the
files provider over the last 7 days. It is a console app, built by CI but never run there.

```sh
dotnet run -c Release --project tests/Umbraco.Community.LogExplorer.Benchmarks
dotnet run -c Release --project tests/Umbraco.Community.LogExplorer.Benchmarks -- --delete   # remove the 2 GB set
```

Other arguments: `--data <dir>`, `--gigabytes <n>`, `--runs <n>`, `--regenerate`; set
`LOG_EXPLORER_BENCHMARK_VERBOSE=1` to print every run's time. It exits 1 if a budgeted case's
median is 500 ms or more. ADR 0017 has the last recorded numbers.

Runtime state (`umbraco/` with the SQLite database and logs, `wwwroot/media/`, generated schema
files) is gitignored. Delete a site's `umbraco/` folder to reinstall it from scratch.

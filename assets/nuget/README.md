# Umbraco Log Explorer

A rich log explorer for the Umbraco backoffice and a drop-in replacement for the built-in Log
Viewer. Install the package and it takes the Log Viewer's place under Settings, reading the same
log files with no configuration. You get far more on top: click values, fields, histogram bars
and patterns to build filters without knowing a query language, follow a request in one click,
and see the query it runs whenever you want it.

## Install

One package line per Umbraco major: `17.x` for Umbraco 17 and `18.x` for Umbraco 18 (both .NET 10),
`19.x` for Umbraco 19 (.NET 11; 19 is a short-term-support release).

```sh
# Umbraco 17
dotnet add package Umbraco.Community.LogExplorer --version 17.0.0

# Umbraco 18
dotnet add package Umbraco.Community.LogExplorer --version 18.0.0

# Umbraco 19
dotnet add package Umbraco.Community.LogExplorer --version 19.0.0
```

Use the newest version of your line. Without `--version`, the newest overall is the `19.x` line.

## Quick start

1. Run the site and sign in as a user with access to the Settings section.
2. Open **Settings > Advanced > Log Explorer**.
3. Click a histogram bar to zoom in, open an entry, and choose **Same request** to see everything
   that request logged.

No configuration is needed. The core Log Viewer menu item is hidden by default; set
`LogExplorer:HideCoreLogViewer` to `false` to keep it.

## Features

- A forgiving search box: `field:value`, `-field:value`, wildcards, comparisons, `has:field` and
  `level:warn` become filter chips; anything else is a text search.
- A fields panel with the top values of each field: click to include, minus to exclude.
- A histogram stacked by level, whose toggles are the level filter; click or drag to zoom.
- An entry drawer with typed properties and the exception, plus Same request, Around this, Same
  pattern and Copy as JSON.
- Patterns (entries grouped by message template) and an Overview of the time range.
- Show generated query in Serilog Expressions, and a native mode that accepts it.
- The whole view in the URL, a copy-link button and keyboard shortcuts.
- Reads every machine's log files, rolled files included, newest first, so large logs open quickly.

## Documentation

- [README with screenshots](https://github.com/worm-brain/Umbraco.LogExplorer#readme)
- [Documentation](https://github.com/worm-brain/Umbraco.LogExplorer/blob/main/docs/index.md)
- [Configuration reference](https://github.com/worm-brain/Umbraco.LogExplorer/blob/main/docs/reference/configuration.md)
- [Changelog](https://github.com/worm-brain/Umbraco.LogExplorer/blob/main/CHANGELOG.md)

Writing a provider for another log store? Reference `Umbraco.Community.LogExplorer.Core`; the
[documentation](https://github.com/worm-brain/Umbraco.LogExplorer/blob/main/docs/index.md) shows how.

## Support and licence

Questions and bugs: [GitHub issues](https://github.com/worm-brain/Umbraco.LogExplorer/issues).
MIT licence.

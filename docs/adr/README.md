# Architecture decision records

One file per decision, numbered in order, never renumbered. A superseded ADR stays in place with
`Status: Superseded by NNNN`.

Write a new ADR when a decision changes a contract, a dependency, a supported version, a §2 choice
in the build brief, or when a **Verify** item in the briefs turns out differently from what the
brief assumed. Update the brief in the same change.

| ADR | Decision | Status |
| --- | --- | --- |
| [0001](0001-one-source-for-umbraco-17-and-18.md) | One source tree serves Umbraco 17 and 18 | Superseded by 0010 |
| [0002](0002-organise-by-feature.md) | Organise code by feature (vertical slices) | Accepted |
| [0003](0003-read-stores-directly.md) | Read log stores directly, never query through `ILogViewerService` | Accepted |
| [0004](0004-level-filter-is-a-set.md) | The level filter is a set of levels, not a minimum | Accepted |
| [0005](0005-one-simple-syntax-parser-on-the-server.md) | One simple-syntax parser, in Core, called over the API | Accepted |
| [0006](0006-tooling.md) | Tooling: Bun, Vitest, Prettier, xUnit v3, NSubstitute, CSharpier | Accepted |
| [0007](0007-hide-core-log-viewer-by-default.md) | Hide the core Log Viewer by default | Accepted |
| [0008](0008-core-contract-refinements.md) | Core contract refinements from Phase 0 | Accepted |
| [0009](0009-package-api-route.md) | The package API lives at `/umbraco/log-explorer/api/v1` | Accepted |
| [0010](0010-one-package-per-umbraco-major.md) | Build one package per Umbraco major from one source tree | Accepted, amended by 0031 |
| [0011](0011-settings-endpoint.md) | The client reads its settings from `GET /settings` | Accepted |
| [0012](0012-file-cursor-per-machine-stream.md) | The files cursor holds one position per machine stream; record ids are base64url | Accepted |
| [0013](0013-files-native-dialect-is-the-core-viewers.md) | The files source's native dialect is the core Log Viewer's own Serilog.Expressions setup | Accepted, amended by 0031 |
| [0014](0014-package-api-json-and-query-errors.md) | The package API formats JSON with `LogJson`; malformed queries return `invalid_query` | Accepted |
| [0015](0015-results-list-virtual-window.md) | The results list virtualises with its own fixed-height row window | Accepted |
| [0016](0016-show-query-and-native-mode.md) | Show query compiles on every change; native mode is gated by `allowNativeQuery` | Accepted |
| [0017](0017-files-filter-on-partial-records.md) | The files pager tests filters on partially mapped records, not on a LogEvent predicate | Accepted |
| [0019](0019-overview-from-existing-endpoints-and-minimum-levels.md) | The Overview reuses the query endpoints; sink minimum levels come from `GET /minimum-levels` | Accepted |
| [0020](0020-e2e-suite-with-plain-playwright.md) | The e2e suite runs plain Playwright from the client, against both sample sites | Accepted |
| [0021](0021-menus-patch-uui-aria.md) | Menus and toggles patch the ARIA UUI does not expose | Accepted |
| [0022](0022-smoke-test-packed-nupkgs.md) | The release smoke-tests the packed nupkgs on spawned sites of the floor and latest Umbraco versions | Accepted |
| [0023](0023-results-text-at-default-size.md) | Results text uses the default type size; the 1440 x 900 row count is a guide | Accepted |
| [0024](0024-search-box-chips-wrap.md) | Search box chips wrap onto up to three rows instead of scrolling on one line | Accepted |
| [0025](0025-resizable-fields-panel.md) | The fields panel is resized by a custom separator in the gap, not `umb-split-panel` | Accepted |
| [0026](0026-files-aggregations-parse-across-cores.md) | Files aggregations parse and evaluate entries across cores, aggregating in stream order | Accepted |
| [0027](0027-histogram-scanned-range.md) | The histogram reports its scanned range and shades the part it did not read | Accepted |
| [0028](0028-public-docs-layout-and-nuget-readme.md) | `docs/` holds the public documentation, and NuGet gets its own readme | Accepted |
| [0029](0029-release-the-files-explorer-as-1-0.md) | Release the log files explorer as 1.0 (`17.0.0` and `18.0.0`) | Accepted |
| [0030](0030-briefs-live-in-a-private-planning-repo.md) | The maintainer briefs live in a private planning repository | Accepted |
| [0031](0031-add-an-umbraco-19-line-on-net-11.md) | Add an Umbraco 19 package line on .NET 11, sharing the 18 code where 19 agrees | Accepted |

## Template

```markdown
# ADR NNNN: <decision as a sentence>

- Status: Proposed | Accepted | Superseded by NNNN
- Date: YYYY-MM-DD
- Issue: #n

## Context

## Decision

## Consequences
```

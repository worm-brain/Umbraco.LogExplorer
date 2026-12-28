# ADR 0031: Add an Umbraco 19 package line on .NET 11, sharing the 18 code where 19 agrees

- Status: Accepted, amended 2026-12-11 (planning#119: the 18 line follows the running minor's plain-text search)
- Date: 2026-12-11
- Amends: ADR 0010
- Issue: planning#96 (standard: planning#94, client auth spike: planning#93)

## Context

Umbraco 19 was released on 2026-12-10. It targets `net11.0` and is a short-term-support (STS)
release, supported to December 2027; 17 is the LTS, supported to November 2028, and stays on
`net10.0` with 18. The package standard (planning, v1.1) gives every package a 19 line built from
the same source tree, so ADR 0010's scheme needs a third major.

What a 19 build of this repository showed:

1. **The package compiles against 19.0.0 unchanged** apart from `LogExplorerApiDocument.V18.cs`,
   which was guarded `#if UMBRACO_18` alone, so a 19 build had no body for the partial `Register`
   (CS8795). 19 registers the API document exactly as 18 does (`AddBackOfficeOpenApiDocument`).
   None of the ~400 obsolete members 19 removed is used here: `GetLogLevelsFromSinks()`,
   `UmbracoFileConfiguration`, `SerilogLegacyNameResolver` and the core `ExpressionFilter` the
   dialect tests reflect over all still exist.
2. **Serilog:** `Umbraco.Cms.Infrastructure` 19.0.0 depends on the same `Serilog.Expressions`
   5.0.0, `Serilog.Formatting.Compact.Reader` 4.0.0, `Serilog.Formatting.Compact` 3.0.0 and
   `Serilog.Sinks.File` 7.0.0 that ADR 0013 pins, so one set of pins serves every major.
3. **One dialect difference:** 19's core Log Viewer searches plain text (an input with no space
   and none of `()+=*<>%-`) case-insensitively: its `ExpressionFilter` builds
   `@Message like '%text%' ci`. 17 and 18.0-18.3 have no `ci`; 18.4.0 added it too.
4. **Security pins:** the 10.0.x pins of `System.Security.Cryptography.Pkcs`/`.Xml`,
   `Microsoft.Extensions.Identity.Core` and `MessagePack` would be NuGet downgrades on 19 (NU1605,
   an error under `-warnaserror`), because 19 resolves the 11.0.x versions. The one advisory a 19
   restore flags is GHSA-jhxf-6qff-p2jg in `Microsoft.Bcl.Cryptography` 10.0.2, fixed in 11.0.1.
5. **SDK 11** builds `net10.0` and `net11.0` alike, and its new CA2026 analyzer rule failed the
   17/18 test builds until `JsonDocument.Parse(...).RootElement` became `JsonElement.Parse`.
6. **Client auth:** 19 authenticates the backoffice with a session cookie and deprecates
   `getOpenApiConfiguration().token` (it returns `undefined` and logs a deprecation on every
   call), while 17 and 18 still need the placeholder `Authorization` header (planning#93).
7. **Samples:** Umbraco 19's project template has no `Views` folder, defaults ModelsBuilder to
   `Nothing`, and no longer reads `AllowEditInvariantFromNonDefault`, `SanitizeTinyMce` or
   `MacroErrors`. 19 resolves ImageSharp 4.1.4, which has the fixes the 17/18 sites suppress.

## Decision

- **A third line.** `-p:UmbracoMajor=19` builds `19.x.y` against `[19.0.0, 20.0.0)`, with tests and
  samples on 19.0.0. `Directory.Build.props` switches the target framework to `net11.0` for 19 and
  keeps `net10.0` for 17 and 18. `global.json` pins SDK 11.0.101 for every major; CI installs the
  .NET 10 SDK alongside it for the 17/18 runtime and CSharpier.
- **Paired files, widened guards.** A `*.V<n>.cs` file is named after the earliest major it serves,
  and its guard lists every major it serves. Code that 18 and 19 share stays in the `*.V18.cs` file
  under `#if UMBRACO_18 || UMBRACO_19` (`LogExplorerApiDocument`); a `*.V19.cs` file exists only
  where 19 differs. Where 19 differs and 17 and 18 agree, the pair is `*.V17.cs`
  (`#if UMBRACO_17 || UMBRACO_18`) and `*.V19.cs` (`#if UMBRACO_19`). Every major compiles exactly
  one body of each partial member, and there is still no inline `#if` in shared files.
- **The files dialect follows each major's core viewer (amends ADR 0013).** `NativeFilter`'s
  plain-text search is `@Message like '%text%'` on 17 and 18 (`NativeFilter.V17.cs`) and
  `@Message like '%text%' ci` on 19 (`NativeFilter.V19.cs`), so a core saved search selects the
  same entries in both viewers. On 18 it follows the minor the site runs (see the amendment below).
- **Security pins per major.** The 10.0.x pins and their references carry
  `'$(UmbracoMajor)' == '17' or '$(UmbracoMajor)' == '18'`. `Microsoft.Bcl.Cryptography` is pinned
  on every major at a version per major (10.0.16 for 17/18, 11.0.1 for 19), so its references are
  unconditional. A skipped sample site (the other majors' sites in a solution build) restores with
  its NuGet audit off, because that graph is never built or run; each site is audited on its own
  major.
- **One client bundle.** The entry point hands the generated client to the auth context's
  `configureClient` when it exists (17.3+, every 18 and 19), which sets the right auth for the
  running major and binds core's default response interceptors, and falls back to
  `getOpenApiConfiguration()` on 17.0-17.2. The check is structural, so the client still
  typechecks against the 17.0.0 floor.
- **Site19** at https://localhost:44390 (e2e 44394) follows the 19 template: no `Views`, no
  generated models, none of the dropped settings, and no ImageSharp audit suppressions.
- **CI, e2e, security and release** run 17, 18 and 19; a `v19.*` tag releases the 19 line, and the
  smoke test accepts `--major 19` (harness v0.2.0 signs in to 19 by cookie).

## Amendment: the 18 line follows the running minor (planning#119)

Context: Umbraco 18.4.0 added `ci` to the core viewer's plain-text search (verified in the
`Umbraco.Infrastructure` 18.3.1 and 18.4.0 assemblies: only 18.4.0 has `%' ci`). The 18 line's
package range is `[18.0.0, 19.0.0)`, so a single 18 build has to serve both behaviours.

Options considered:

1. Raise the 18 line's floor to 18.4 and ignore case on all of 18. Rejected: it drops 18.0-18.3
   sites from new package versions only to make their search differ from their own core viewer.
2. Ignore case on all of 18 without raising the floor. Rejected: 18.0-18.3 sites would then
   differ from their core viewer, which is the mismatch this change exists to remove.
3. **Detect the running minor (chosen).** `NativeFilter.V18.cs` (`#if UMBRACO_18`) reads the
   assembly version of the running `Umbraco.Infrastructure`, the assembly that holds the core
   viewer's `ExpressionFilter`, once per process, and adds `ci` from 18.4.0. An unknown version
   counts as case-sensitive, the floor's behaviour.

Decision: option 3. `NativeFilter.V17.cs` narrows to `#if UMBRACO_17`; 17 and 19 are unchanged.
The 18 dev version (tests, sample site and e2e) moves to 18.4.0, so CI runs the case-insensitive
path against the real 18.4 viewer (`NativeQueryCompileTests` compares with core's
`ExpressionFilter`); the version check is unit-tested either side of 18.4, and the 18.0-18.3 path
was checked locally by running the 18 tests against 18.3.1. The floor stays 18.0.0.

Consequence: a later 18 minor that changes the search again needs another version check here, and
the version is read once, so it takes effect at the next site restart, as any Umbraco upgrade does.

## Consequences

- Three packages to release per version, and roughly a third more CI time.
- 19 is STS: its line is supported until Umbraco ends 19's support (December 2027), then dropped by
  a decision recorded here first.
- Behind `configureClient`, core's interceptors also apply to the package's client: 403 responses
  raise the backoffice's own notification, and a 404 or 403 body reaches the package as core's
  generic problem details rather than the package's `detail`.
- A future difference between 18 and 19 moves that code out of the `*.V18.cs` file into a new
  `*.V19.cs` file and narrows the `*.V18.cs` guard back to `#if UMBRACO_18`.

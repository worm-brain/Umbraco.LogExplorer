#if UMBRACO_18
using Umbraco.Cms.Infrastructure.Logging.Viewer;

namespace Umbraco.Community.LogExplorer.Features.Sources.Files;

/// <summary>
/// Umbraco 18: the core viewer's plain-text search is case-sensitive on 18.0 to 18.3 and ignores
/// capitalisation from 18.4 (its <c>ExpressionFilter</c> adds <c>ci</c>), so the 18 line follows
/// the minor the site runs (ADR 0031).
/// </summary>
internal static partial class NativeFilter
{
    // The first 18 minor whose core viewer searches plain text case-insensitively.
    private static readonly Version FirstCaseInsensitiveVersion = new(18, 4);

    // Read once: the running Umbraco cannot change without a restart. The version is taken from
    // Umbraco.Infrastructure, the assembly that holds the core viewer's ExpressionFilter, so it is
    // the version of the code whose behaviour this matches.
    private static readonly bool PlainTextIgnoresCase = PlainTextIgnoresCaseOn(
        typeof(SerilogLegacyNameResolver).Assembly.GetName().Version
    );

    /// <summary>
    /// Whether the core Log Viewer of this Umbraco 18 version searches plain text ignoring case.
    /// </summary>
    /// <param name="umbracoVersion">
    /// The running Umbraco.Infrastructure assembly version; null (unknown) counts as case-sensitive,
    /// the 18.0 floor's behaviour.
    /// </param>
    /// <returns>True from 18.4.0, false before it.</returns>
    internal static bool PlainTextIgnoresCaseOn(Version? umbracoVersion) =>
        umbracoVersion is not null && umbracoVersion >= FirstCaseInsensitiveVersion;

    /// <inheritdoc cref="MessageSearch" />
    private static partial string MessageSearch(string escapedText) =>
        PlainTextIgnoresCase
            ? $"@Message like '%{escapedText}%' ci"
            : $"@Message like '%{escapedText}%'";
}
#endif

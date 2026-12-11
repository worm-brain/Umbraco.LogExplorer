#if UMBRACO_17 || UMBRACO_18
namespace Umbraco.Community.LogExplorer.Features.Sources.Files;

/// <summary>
/// Umbraco 17 and 18: the core viewer's plain-text search is case-sensitive (ADR 0013). Umbraco
/// 18.4 made it case-insensitive, as 19 is; the 18 line keeps the 18.0 floor's behaviour.
/// </summary>
internal static partial class NativeFilter
{
    /// <inheritdoc cref="MessageSearch" />
    private static partial string MessageSearch(string escapedText) =>
        $"@Message like '%{escapedText}%'";
}
#endif

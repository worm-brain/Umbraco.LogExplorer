#if UMBRACO_17
namespace Umbraco.Community.LogExplorer.Features.Sources.Files;

/// <summary>
/// Umbraco 17: the core viewer's plain-text search is case-sensitive (ADR 0013).
/// </summary>
internal static partial class NativeFilter
{
    /// <inheritdoc cref="MessageSearch" />
    private static partial string MessageSearch(string escapedText) =>
        $"@Message like '%{escapedText}%'";
}
#endif

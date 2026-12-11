#if UMBRACO_19
namespace Umbraco.Community.LogExplorer.Features.Sources.Files;

/// <summary>
/// Umbraco 19: the core viewer's plain-text search ends in <c>ci</c>, so it ignores capitalisation
/// (<c>ExpressionFilter</c> in 19.0.0, ADR 0031).
/// </summary>
internal static partial class NativeFilter
{
    /// <inheritdoc cref="MessageSearch" />
    private static partial string MessageSearch(string escapedText) =>
        $"@Message like '%{escapedText}%' ci";
}
#endif

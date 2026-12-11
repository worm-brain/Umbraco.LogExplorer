#if UMBRACO_19
using Serilog.Events;
using Umbraco.Community.LogExplorer.Core.Query;
using Umbraco.Community.LogExplorer.Features.Sources.Files;
using Umbraco.Community.LogExplorer.Files.Tests.TestSupport;

namespace Umbraco.Community.LogExplorer.Files.Tests.Features.Sources.Files;

/// <summary>
/// Umbraco 19: like the core viewer, plain text is a case-insensitive message search (ADR 0031).
/// </summary>
public class NativeFilterPlainTextTests
{
    [Fact]
    public void Compile_PlainText_SearchesTheMessageIgnoringCase()
    {
        // Arrange
        Func<LogEvent, bool> filter = NativeFilter.Compile("timeout");

        // Act
        string[] templates =
        [
            .. DialectFixtures
                .Events.Where(pair => filter(pair.Event))
                .Select(pair => pair.Event.MessageTemplate.Text),
        ];

        // Assert
        Assert.Equal(["Timeout check after {Elapsed} ms", "Request timeout for {Name}"], templates);
    }

    [Fact]
    public void Compile_PlainTextNativeQuery_AppendsTheMessageSearchItStandsFor()
    {
        // Arrange
        LogQuery query = new() { Range = new TimeRange(null, null, "1h"), NativeQuery = "timeout" };

        // Act
        string? native = FileQueryCompiler.Compile(query).Native;

        // Assert
        Assert.Equal("(@Message like '%timeout%' ci)", native);
    }
}
#endif

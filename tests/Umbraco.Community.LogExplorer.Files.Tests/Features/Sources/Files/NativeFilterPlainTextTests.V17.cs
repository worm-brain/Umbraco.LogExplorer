#if UMBRACO_17 || UMBRACO_18
using Serilog.Events;
using Umbraco.Community.LogExplorer.Core.Query;
using Umbraco.Community.LogExplorer.Features.Sources.Files;
using Umbraco.Community.LogExplorer.Files.Tests.TestSupport;

namespace Umbraco.Community.LogExplorer.Files.Tests.Features.Sources.Files;

/// <summary>
/// Umbraco 17 and 18: like the core viewer, plain text is a case-sensitive message search (ADR 0013).
/// </summary>
public class NativeFilterPlainTextTests
{
    [Fact]
    public void Compile_PlainText_SearchesTheMessageCaseSensitively()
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
        Assert.Equal(["Request timeout for {Name}"], templates);
    }

    [Fact]
    public void Compile_PlainTextNativeQuery_AppendsTheMessageSearchItStandsFor()
    {
        // Arrange
        LogQuery query = new() { Range = new TimeRange(null, null, "1h"), NativeQuery = "timeout" };

        // Act
        string? native = FileQueryCompiler.Compile(query).Native;

        // Assert
        Assert.Equal("(@Message like '%timeout%')", native);
    }
}
#endif

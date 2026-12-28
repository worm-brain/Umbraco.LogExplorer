#if UMBRACO_18
using Serilog.Events;
using Umbraco.Community.LogExplorer.Core.Query;
using Umbraco.Community.LogExplorer.Features.Sources.Files;
using Umbraco.Community.LogExplorer.Files.Tests.TestSupport;

namespace Umbraco.Community.LogExplorer.Files.Tests.Features.Sources.Files;

/// <summary>
/// Umbraco 18: plain text follows the running minor's core viewer, case-sensitive before 18.4 and
/// ignoring case from it (ADR 0031). The tests run on the 18 dev version (18.4 or later), so the
/// behaviour tests see the case-insensitive search; the version tests cover the minors either side.
/// </summary>
public class NativeFilterPlainTextTests
{
    [Theory]
    [InlineData("18.0.0.0")]
    [InlineData("18.3.1.0")]
    public void PlainTextIgnoresCaseOn_Before18Point4_IsFalse(string version)
    {
        // Arrange
        Version umbracoVersion = Version.Parse(version);

        // Act
        bool ignoresCase = NativeFilter.PlainTextIgnoresCaseOn(umbracoVersion);

        // Assert
        Assert.False(ignoresCase);
    }

    [Theory]
    [InlineData("18.4.0.0")]
    [InlineData("18.10.0.0")]
    public void PlainTextIgnoresCaseOn_From18Point4_IsTrue(string version)
    {
        // Arrange
        Version umbracoVersion = Version.Parse(version);

        // Act
        bool ignoresCase = NativeFilter.PlainTextIgnoresCaseOn(umbracoVersion);

        // Assert
        Assert.True(ignoresCase);
    }

    [Fact]
    public void PlainTextIgnoresCaseOn_UnknownVersion_IsFalse()
    {
        // Arrange
        Version? umbracoVersion = null;

        // Act
        bool ignoresCase = NativeFilter.PlainTextIgnoresCaseOn(umbracoVersion);

        // Assert
        Assert.False(ignoresCase);
    }

    [Fact]
    public void Compile_PlainTextOnUmbraco18Point4_SearchesTheMessageIgnoringCase()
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
    public void Compile_PlainTextNativeQueryOnUmbraco18Point4_AppendsTheMessageSearchItStandsFor()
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

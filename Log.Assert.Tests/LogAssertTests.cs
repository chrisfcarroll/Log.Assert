#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogAssertTests
{
    TestLogger logged = null!;
    ILogger log = null!;

    [SetUp]
    public void SetUp()
    {
        logged = new TestLogger();
        log = logged.Log;
    }

    [Test]
    public void Assert_WhenTrue_DoesNotLog()
    {
        log.Assert(true, "state");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void Assert_WhenFalse_LogsError()
    {
        log.Assert(false, "state");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Assertion Failed");
    }

    [Test]
    public void Assert_WhenFalse_IncludesLoggableState()
    {
        log.Assert(false, "context-value");

        logged.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void Assert_WhenFalse_NullState_LogsEmpty()
    {
        log.Assert(false);

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void Assert_WhenTrue_ReturnsTrue()
    {
        var result = log.Assert(true);

        result.ShouldBeTrue();
    }

    [Test]
    public void Assert_WhenFalse_ReturnsFalse()
    {
        var result = log.Assert(false);

        result.ShouldBeFalse();
    }

    [Test]
    public void AssertNotNull_WhenNotNull_ReturnsValue()
    {
        var result = log.AssertNotNull("hello");

        result.AsString.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNull_WhenNull_ReturnsNullAndLogs()
    {
        string? value = null;
        var result = log.AssertNotNull(value);

        result.AsAsBool.ShouldBeFalse();
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void AssertNotNull_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        log.AssertNotNull(value, "custom message");

        logged.Entries.ShouldNotBeEmpty();
    }
}

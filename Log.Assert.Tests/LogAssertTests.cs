#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogAssertTests
{
    TestLogger log = null!;

    [SetUp]
    public void SetUp() => log = new TestLogger();

    [Test]
    public void Assert_WhenTrue_DoesNotLog()
    {
        log.Log.Assert(true, "state");

        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void Assert_WhenFalse_LogsError()
    {
        log.Log.Assert(false, "state");

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Message.ShouldContain("Assertion Failed");
    }

    [Test]
    public void Assert_WhenFalse_IncludesLoggableState()
    {
        log.Log.Assert(false, "context-value");

        log.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void Assert_WhenFalse_NullState_LogsEmpty()
    {
        log.Log.Assert(false);

        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void AssertNotNull_WhenNotNull_ReturnsValue()
    {
        var result = log.Log.AssertNotNull("hello");

        result.ShouldBe("hello");
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNull_WhenNull_ReturnsNullAndLogs()
    {
        string? value = null;
        var result = log.Log.AssertNotNull(value);

        result.ShouldBe(value);
        log.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void AssertNotNull_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        log.Log.AssertNotNull(value, "custom message");

        log.Entries.ShouldNotBeEmpty();
    }
}

#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogPreconditionTests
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
    public void Precondition_WhenTrue_DoesNotLog()
    {
        log.Precondition(true, "state");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void Precondition_WhenFalse_LogsError()
    {
        log.Precondition(false, "state");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Precondition Failed");
    }

    [Test]
    public void Precondition_WhenFalse_IncludesLoggableState()
    {
        log.Precondition(false, "context-value");

        logged.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void Precondition_WhenFalse_NullState_LogsEmpty()
    {
        log.Precondition(false);

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void Precondition_WhenTrue_ReturnsTrue()
    {
        var result = log.Precondition(true);

        result.ShouldBeTrue();
    }

    [Test]
    public void Precondition_WhenFalse_ReturnsFalse()
    {
        var result = log.Precondition(false);

        result.ShouldBeFalse();
    }

    [Test]
    public void PreconditionNotNull_WhenNotNull_ReturnsValue()
    {
        var result = log.PreconditionNotNull("hello");

        result.AsString.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNull_WhenNull_ReturnsNullAndLogs()
    {
        string? value = null;
        var result = log.PreconditionNotNull(value);

        result.AsAsBool.ShouldBeFalse();
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PreconditionNotNull_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        log.PreconditionNotNull(value, "custom message");

        logged.Entries.ShouldNotBeEmpty();
    }
}

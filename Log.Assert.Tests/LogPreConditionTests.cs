#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogPreconditionTests
{
    TestLogger log = null!;

    [SetUp]
    public void SetUp() => log = new TestLogger();

    [Test]
    public void Precondition_WhenTrue_DoesNotLog()
    {
        log.Log.Precondition(true, "state");

        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void Precondition_WhenFalse_LogsError()
    {
        log.Log.Precondition(false, "state");

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Message.ShouldContain("Precondition Failed");
    }

    [Test]
    public void Precondition_WhenFalse_IncludesLoggableState()
    {
        log.Log.Precondition(false, "context-value");

        log.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void Precondition_WhenFalse_NullState_LogsEmpty()
    {
        log.Log.Precondition(false);

        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void PreconditionNotNull_WhenNotNull_ReturnsValue()
    {
        var result = log.Log.PreconditionNotNull("hello");

        result.ShouldBe("hello");
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNull_WhenNull_ReturnsNullAndLogs()
    {
        string? value = null;
        var result = log.Log.PreconditionNotNull(value);

        result.ShouldBe(value);
        log.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PreconditionNotNull_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        log.Log.PreconditionNotNull(value, "custom message");

        log.Entries.ShouldNotBeEmpty();
    }
}

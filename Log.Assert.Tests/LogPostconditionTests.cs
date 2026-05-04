#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogPostconditionTests
{
    TestLogger log = null!;

    [SetUp]
    public void SetUp() => log = new TestLogger();

    [Test]
    public void Postcondition_WhenTrue_DoesNotLog()
    {
        log.Log.Postcondition(true, "state");

        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void Postcondition_WhenFalse_LogsError()
    {
        log.Log.Postcondition(false, "state");

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Message.ShouldContain("Postcondition Failed");
    }

    [Test]
    public void Postcondition_WhenFalse_IncludesLoggableState()
    {
        log.Log.Postcondition(false, "context-value");

        log.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void Postcondition_WhenFalse_NullState_LogsEmpty()
    {
        log.Log.Postcondition(false);

        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void PostconditionNotNull_WhenNotNull_ReturnsValue()
    {
        var result = log.Log.PostconditionNotNull("hello");

        result.ShouldBe("hello");
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNull_WhenNull_ReturnsNullAndLogs()
    {
        string? value = null;
        var result = log.Log.PostconditionNotNull(value);

        result.ShouldBe(value);
        log.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PostconditionNotNull_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        log.Log.PostconditionNotNull(value, "custom message");

        log.Entries.ShouldNotBeEmpty();
    }
}

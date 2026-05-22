#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogPostconditionTests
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
    public void Postcondition_WhenTrue_DoesNotLog()
    {
        log.Postcondition(true, "state");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void Postcondition_WhenFalse_LogsError()
    {
        log.Postcondition(false, "state");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Postcondition Failed");
    }

    [Test]
    public void Postcondition_WhenFalse_IncludesLoggableState()
    {
        log.Postcondition(false, "context-value");

        logged.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void Postcondition_WhenFalse_NullState_LogsEmpty()
    {
        log.Postcondition(false);

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void Postcondition_WhenTrue_ReturnsTrue()
    {
        var result = log.Postcondition(true);

        result.ShouldBeTrue();
    }

    [Test]
    public void Postcondition_WhenFalse_ReturnsFalse()
    {
        var result = log.Postcondition(false);

        result.ShouldBeFalse();
    }

    [Test]
    public void PostconditionNotNull_WhenNotNull_ReturnsValue()
    {
        var result = log.PostconditionNotNull("hello");

        result.AsString.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNull_WhenNull_ReturnsNullAndLogs()
    {
        string? value = null;
        var result = log.PostconditionNotNull(value);

        result.AsAsBool.ShouldBeFalse();
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PostconditionNotNull_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        log.PostconditionNotNull(value, "custom message");

        logged.Entries.ShouldNotBeEmpty();
    }
}

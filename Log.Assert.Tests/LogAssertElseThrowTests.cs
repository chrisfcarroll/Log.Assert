#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogAssertElseThrowTests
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
    public void AssertElseThrow_WhenTrue_DoesNotLog()
    {
        log.AssertElseThrow(true, "state");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertElseThrow_WhenFalse_LogsError()
    {
        log.AssertElseThrow(false, "state");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Assertion Failed");
    }

    [Test]
    public void AssertElseThrow_WhenFalse_IncludesLoggableState()
    {
        log.AssertElseThrow(false, "context-value");

        logged.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void AssertElseThrow_WhenFalse_NullState_LogsEmpty()
    {
        log.AssertElseThrow(false);

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void AssertNotNullElseThrow_WhenNotNull_ReturnsValue()
    {
        var result = log.AssertNotNullElseThrow("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullElseThrow_WhenNull_ReturnsNullAndLogs()
    {
        string? value = null;
        var result = log.AssertNotNullElseThrow(value);

        result.ShouldBe(value);
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void AssertNotNullElseThrow_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        log.AssertNotNullElseThrow(value, "custom message");

        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PreconditionElseThrow_WhenTrue_DoesNotLog()
    {
        log.PreconditionElseThrow(true, "state");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionElseThrow_WhenFalse_LogsError()
    {
        log.PreconditionElseThrow(false, "state");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Precondition Failed");
    }

    [Test]
    public void PreconditionElseThrow_WhenFalse_IncludesLoggableState()
    {
        log.PreconditionElseThrow(false, "context-value");

        logged.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void PreconditionElseThrow_WhenFalse_NullState_LogsEmpty()
    {
        log.PreconditionElseThrow(false);

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void PreconditionNotNullElseThrow_WhenNotNull_ReturnsValue()
    {
        var result = log.PreconditionNotNullElseThrow("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullElseThrow_WhenNull_ReturnsNullAndLogs()
    {
        string? value = null;
        var result = log.PreconditionNotNullElseThrow(value);

        result.ShouldBe(value);
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PreconditionNotNullElseThrow_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        log.PreconditionNotNullElseThrow(value, "custom message");

        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PostconditionElseThrow_WhenTrue_DoesNotLog()
    {
        log.PostconditionElseThrow(true, "state");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionElseThrow_WhenFalse_LogsError()
    {
        log.PostconditionElseThrow(false, "state");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Postcondition Failed");
    }

    [Test]
    public void PostconditionElseThrow_WhenFalse_IncludesLoggableState()
    {
        log.PostconditionElseThrow(false, "context-value");

        logged.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void PostconditionElseThrow_WhenFalse_NullState_LogsEmpty()
    {
        log.PostconditionElseThrow(false);

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void PostconditionNotNullElseThrow_WhenNotNull_ReturnsValue()
    {
        var result = log.PostconditionNotNullElseThrow("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullElseThrow_WhenNull_ReturnsNullAndLogs()
    {
        string? value = null;
        var result = log.PostconditionNotNullElseThrow(value);

        result.ShouldBe(value);
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PostconditionNotNullElseThrow_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        log.PostconditionNotNullElseThrow(value, "custom message");

        logged.Entries.ShouldNotBeEmpty();
    }
}

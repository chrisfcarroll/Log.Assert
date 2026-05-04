#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogAssertNotNullTests
{
    TestLogger logged = null!;
    ILogger log = null!;

    [SetUp]
    public void SetUp()
    {
        logged = new TestLogger();
        log = logged.Log;
    }

    // ── AssertNotNullOrEmpty ────────────────────────────────────────────

    [Test]
    public void AssertNotNullOrEmpty_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.AssertNotNullOrEmpty("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrEmpty_WhenNull_LogsError()
    {
        string? value = null;
        log.AssertNotNullOrEmpty(value);

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Assertion Not Null Or Empty Failed");
    }

    [Test]
    public void AssertNotNullOrEmpty_WhenEmpty_LogsError()
    {
        log.AssertNotNullOrEmpty("");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── AssertNotNullOrWhitespace ───────────────────────────────────────

    [Test]
    public void AssertNotNullOrWhitespace_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.AssertNotNullOrWhitespace("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrWhitespace_WhenNull_LogsError()
    {
        string? value = null;
        log.AssertNotNullOrWhitespace(value);

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Assertion Not Null Or Whitespace Failed");
    }

    [Test]
    public void AssertNotNullOrWhitespace_WhenWhitespace_LogsError()
    {
        log.AssertNotNullOrWhitespace("   ");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void AssertNotNullOrWhitespace_WhenEmpty_LogsError()
    {
        log.AssertNotNullOrWhitespace("");

        logged.Entries.ShouldHaveCount(1);
    }

    // ── PreconditionNotNullOrEmpty ──────────────────────────────────────

    [Test]
    public void PreconditionNotNullOrEmpty_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.PreconditionNotNullOrEmpty("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullOrEmpty_WhenNull_LogsError()
    {
        string? value = null;
        log.PreconditionNotNullOrEmpty(value);

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Precondition Not Null Or Empty Failed");
    }

    [Test]
    public void PreconditionNotNullOrEmpty_WhenEmpty_LogsError()
    {
        log.PreconditionNotNullOrEmpty("");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── PreconditionNotNullOrWhitespace ─────────────────────────────────

    [Test]
    public void PreconditionNotNullOrWhitespace_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.PreconditionNotNullOrWhitespace("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullOrWhitespace_WhenNull_LogsError()
    {
        string? value = null;
        log.PreconditionNotNullOrWhitespace(value);

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Precondition Not Null Or Whitespace Failed");
    }

    [Test]
    public void PreconditionNotNullOrWhitespace_WhenWhitespace_LogsError()
    {
        log.PreconditionNotNullOrWhitespace("   ");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── PostconditionNotNullOrEmpty ─────────────────────────────────────

    [Test]
    public void PostconditionNotNullOrEmpty_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.PostconditionNotNullOrEmpty("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullOrEmpty_WhenNull_LogsError()
    {
        string? value = null;
        log.PostconditionNotNullOrEmpty(value);

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Postcondition Not Null Or Empty Failed");
    }

    [Test]
    public void PostconditionNotNullOrEmpty_WhenEmpty_LogsError()
    {
        log.PostconditionNotNullOrEmpty("");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── PostconditionNotNullOrWhitespace ────────────────────────────────

    [Test]
    public void PostconditionNotNullOrWhitespace_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.PostconditionNotNullOrWhitespace("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullOrWhitespace_WhenNull_LogsError()
    {
        string? value = null;
        log.PostconditionNotNullOrWhitespace(value);

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Postcondition Not Null Or Whitespace Failed");
    }

    [Test]
    public void PostconditionNotNullOrWhitespace_WhenWhitespace_LogsError()
    {
        log.PostconditionNotNullOrWhitespace("   ");

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
    }
}

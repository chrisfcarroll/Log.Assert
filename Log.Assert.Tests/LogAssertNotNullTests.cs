#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogAssertNotNullTests
{
    TestLogger log = null!;

    [SetUp]
    public void SetUp() => log = new TestLogger();

    // ── AssertNotNullOrEmpty ────────────────────────────────────────────

    [Test]
    public void AssertNotNullOrEmpty_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.Log.AssertNotNullOrEmpty("hello");

        result.ShouldBe("hello");
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrEmpty_WhenNull_LogsError()
    {
        string? value = null;
        log.Log.AssertNotNullOrEmpty(value);

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Message.ShouldContain("Assertion Not Null Or Empty Failed");
    }

    [Test]
    public void AssertNotNullOrEmpty_WhenEmpty_LogsError()
    {
        log.Log.AssertNotNullOrEmpty("");

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── AssertNotNullOrWhitespace ───────────────────────────────────────

    [Test]
    public void AssertNotNullOrWhitespace_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.Log.AssertNotNullOrWhitespace("hello");

        result.ShouldBe("hello");
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrWhitespace_WhenNull_LogsError()
    {
        string? value = null;
        log.Log.AssertNotNullOrWhitespace(value);

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Message.ShouldContain("Assertion Not Null Or Whitespace Failed");
    }

    [Test]
    public void AssertNotNullOrWhitespace_WhenWhitespace_LogsError()
    {
        log.Log.AssertNotNullOrWhitespace("   ");

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void AssertNotNullOrWhitespace_WhenEmpty_LogsError()
    {
        log.Log.AssertNotNullOrWhitespace("");

        log.Entries.ShouldHaveCount(1);
    }

    // ── PreconditionNotNullOrEmpty ──────────────────────────────────────

    [Test]
    public void PreconditionNotNullOrEmpty_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.Log.PreconditionNotNullOrEmpty("hello");

        result.ShouldBe("hello");
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullOrEmpty_WhenNull_LogsError()
    {
        string? value = null;
        log.Log.PreconditionNotNullOrEmpty(value);

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Message.ShouldContain("Precondition Not Null Or Empty Failed");
    }

    [Test]
    public void PreconditionNotNullOrEmpty_WhenEmpty_LogsError()
    {
        log.Log.PreconditionNotNullOrEmpty("");

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── PreconditionNotNullOrWhitespace ─────────────────────────────────

    [Test]
    public void PreconditionNotNullOrWhitespace_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.Log.PreconditionNotNullOrWhitespace("hello");

        result.ShouldBe("hello");
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullOrWhitespace_WhenNull_LogsError()
    {
        string? value = null;
        log.Log.PreconditionNotNullOrWhitespace(value);

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Message.ShouldContain("Precondition Not Null Or Whitespace Failed");
    }

    [Test]
    public void PreconditionNotNullOrWhitespace_WhenWhitespace_LogsError()
    {
        log.Log.PreconditionNotNullOrWhitespace("   ");

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── PostconditionNotNullOrEmpty ─────────────────────────────────────

    [Test]
    public void PostconditionNotNullOrEmpty_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.Log.PostconditionNotNullOrEmpty("hello");

        result.ShouldBe("hello");
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullOrEmpty_WhenNull_LogsError()
    {
        string? value = null;
        log.Log.PostconditionNotNullOrEmpty(value);

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Message.ShouldContain("Postcondition Not Null Or Empty Failed");
    }

    [Test]
    public void PostconditionNotNullOrEmpty_WhenEmpty_LogsError()
    {
        log.Log.PostconditionNotNullOrEmpty("");

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── PostconditionNotNullOrWhitespace ────────────────────────────────

    [Test]
    public void PostconditionNotNullOrWhitespace_WhenValid_ReturnsValueAndDoesNotLog()
    {
        var result = log.Log.PostconditionNotNullOrWhitespace("hello");

        result.ShouldBe("hello");
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullOrWhitespace_WhenNull_LogsError()
    {
        string? value = null;
        log.Log.PostconditionNotNullOrWhitespace(value);

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Message.ShouldContain("Postcondition Not Null Or Whitespace Failed");
    }

    [Test]
    public void PostconditionNotNullOrWhitespace_WhenWhitespace_LogsError()
    {
        log.Log.PostconditionNotNullOrWhitespace("   ");

        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Error);
    }
}

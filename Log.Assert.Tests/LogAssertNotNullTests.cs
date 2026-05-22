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

    // ── AssertNotNull (string → BoolString) ──────────────────────────────

    [Test]
    public void AssertNotNull_String_WhenValid_ReturnsTrueAndDoesNotLog()
    {
        var result = log.AssertNotNull("hello");

        result.AsAsBool.ShouldBeTrue();
        result.AsString.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNull_String_WhenNull_ReturnsFalseAndLogs()
    {
        string? value = null;
        var result = log.AssertNotNull(value);

        result.AsAsBool.ShouldBeFalse();
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Assertion Not Null Failed");
    }

    // ── PreconditionNotNull (string → BoolString) ─────────────────────

    [Test]
    public void PreconditionNotNull_String_WhenValid_ReturnsTrueAndDoesNotLog()
    {
        var result = log.PreconditionNotNull("hello");

        result.AsAsBool.ShouldBeTrue();
        result.AsString.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNull_String_WhenNull_ReturnsFalseAndLogs()
    {
        string? value = null;
        var result = log.PreconditionNotNull(value);

        result.AsAsBool.ShouldBeFalse();
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Precondition Not Null Failed");
    }

    // ── PostconditionNotNull (string → BoolString) ────────────────────

    [Test]
    public void PostconditionNotNull_String_WhenValid_ReturnsTrueAndDoesNotLog()
    {
        var result = log.PostconditionNotNull("hello");

        result.AsAsBool.ShouldBeTrue();
        result.AsString.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNull_String_WhenNull_ReturnsFalseAndLogs()
    {
        string? value = null;
        var result = log.PostconditionNotNull(value);

        result.AsAsBool.ShouldBeFalse();
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Postcondition Not Null Failed");
    }

    // ── AssertNotNullOrEmpty ────────────────────────────────────────────

    [Test]
    public void AssertNotNullOrEmpty_WhenValid_ReturnsTrueAndDoesNotLog()
    {
        var result = log.AssertNotNullOrEmpty("hello");

        result.AsAsBool.ShouldBeTrue();
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrEmpty_WhenNull_ReturnsFalse()
    {
        string? value = null;
        var result = log.AssertNotNullOrEmpty(value);

        result.AsAsBool.ShouldBeFalse();
    }

    [Test]
    public void AssertNotNullOrEmpty_WhenEmpty_ReturnsFalse()
    {
        var result = log.AssertNotNullOrEmpty("");

        result.AsAsBool.ShouldBeFalse();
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
    public void AssertNotNullOrWhitespace_WhenValid_ReturnsTrueAndDoesNotLog()
    {
        var result = log.AssertNotNullOrWhitespace("hello");

        result.AsAsBool.ShouldBeTrue();
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrWhitespace_WhenNull_ReturnsFalse()
    {
        string? value = null;
        var result = log.AssertNotNullOrWhitespace(value);

        result.AsAsBool.ShouldBeFalse();
    }

    [Test]
    public void AssertNotNullOrWhitespace_WhenWhitespace_ReturnsFalse()
    {
        var result = log.AssertNotNullOrWhitespace("   ");

        result.AsAsBool.ShouldBeFalse();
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
    public void PreconditionNotNullOrEmpty_WhenValid_ReturnsTrueAndDoesNotLog()
    {
        var result = log.PreconditionNotNullOrEmpty("hello");

        result.AsAsBool.ShouldBeTrue();
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullOrEmpty_WhenNull_ReturnsFalse()
    {
        string? value = null;
        var result = log.PreconditionNotNullOrEmpty(value);

        result.AsAsBool.ShouldBeFalse();
    }

    [Test]
    public void PreconditionNotNullOrEmpty_WhenEmpty_ReturnsFalse()
    {
        var result = log.PreconditionNotNullOrEmpty("");

        result.AsAsBool.ShouldBeFalse();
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
    public void PreconditionNotNullOrWhitespace_WhenValid_ReturnsTrueAndDoesNotLog()
    {
        var result = log.PreconditionNotNullOrWhitespace("hello");

        result.AsAsBool.ShouldBeTrue();
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullOrWhitespace_WhenNull_ReturnsFalse()
    {
        string? value = null;
        var result = log.PreconditionNotNullOrWhitespace(value);

        result.AsAsBool.ShouldBeFalse();
    }

    [Test]
    public void PreconditionNotNullOrWhitespace_WhenWhitespace_ReturnsFalse()
    {
        var result = log.PreconditionNotNullOrWhitespace("   ");

        result.AsAsBool.ShouldBeFalse();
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
    public void PostconditionNotNullOrEmpty_WhenValid_ReturnsTrueAndDoesNotLog()
    {
        var result = log.PostconditionNotNullOrEmpty("hello");

        result.AsAsBool.ShouldBeTrue();
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullOrEmpty_WhenNull_ReturnsFalse()
    {
        string? value = null;
        var result = log.PostconditionNotNullOrEmpty(value);

        result.AsAsBool.ShouldBeFalse();
    }

    [Test]
    public void PostconditionNotNullOrEmpty_WhenEmpty_ReturnsFalse()
    {
        var result = log.PostconditionNotNullOrEmpty("");

        result.AsAsBool.ShouldBeFalse();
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
    public void PostconditionNotNullOrWhitespace_WhenValid_ReturnsTrueAndDoesNotLog()
    {
        var result = log.PostconditionNotNullOrWhitespace("hello");

        result.AsAsBool.ShouldBeTrue();
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullOrWhitespace_WhenNull_ReturnsFalse()
    {
        string? value = null;
        var result = log.PostconditionNotNullOrWhitespace(value);

        result.AsAsBool.ShouldBeFalse();
    }

    [Test]
    public void PostconditionNotNullOrWhitespace_WhenWhitespace_ReturnsFalse()
    {
        var result = log.PostconditionNotNullOrWhitespace("   ");

        result.AsAsBool.ShouldBeFalse();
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

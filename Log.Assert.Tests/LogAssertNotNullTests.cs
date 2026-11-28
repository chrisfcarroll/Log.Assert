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

    // ── AssertNotNull (reference / string / struct + out) ────────────────

    [Test]
    public void AssertNotNull_Reference_WhenValid_NarrowsNullabilityAndDoesNotLog()
    {
        string? s = "hello";
        if (log.AssertNotNull(s))
            s.Length.ShouldBe(5);
        else
            NUnit.Framework.Assert.Fail("Expected non-null");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNull_Reference_WhenNull_ReturnsFalseAndLogs()
    {
        string? value = null;
        log.AssertNotNull(value).ShouldBeFalse();

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Assertion Not Null Failed");
    }

    [Test]
    public void AssertNotNull_Out_Reference_BindsNonNullValue()
    {
        static string? GetValue() => "hello";

        if (log.AssertNotNull(GetValue(), out var bound))
            bound.Length.ShouldBe(5);
        else
            NUnit.Framework.Assert.Fail("Expected non-null");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNull_Out_Reference_WhenNull_LogsAndReturnsFalse()
    {
        static string? GetValue() => null;

        log.AssertNotNull(GetValue(), out var bound).ShouldBeFalse();
        bound.ShouldBeNull();
        logged.Last.Message.ShouldContain("Assertion Not Null Failed");
    }

    [Test]
    public void AssertNotNull_NullableStruct_UnwrapsValueWithOut()
    {
        int? maybe = 42;
        log.AssertNotNull(maybe).ShouldBeTrue();

        if (log.AssertNotNull(maybe, out var unwrapped))
        {
            // Compile-time type of `unwrapped` is `int`, not `int?`
            int typed = unwrapped;
            typed.ShouldBe(42);
        }
        else
            NUnit.Framework.Assert.Fail("Expected value");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNull_NullableStruct_WhenNull_LogsAndReturnsFalse()
    {
        int? maybe = null;
        log.AssertNotNull(maybe).ShouldBeFalse();
        log.AssertNotNull(maybe, out var unwrapped).ShouldBeFalse();

        unwrapped.ShouldBe(0);
        logged.Entries.ShouldHaveCount(2);
        logged.Last.Message.ShouldContain("Assertion Not Null Failed");
    }

    // ── PreconditionNotNull ──────────────────────────────────────────────

    [Test]
    public void PreconditionNotNull_Reference_AndOut_AndStruct()
    {
        string? s = "hello";
        log.PreconditionNotNull(s).ShouldBeTrue();
        log.PreconditionNotNull(s, out var bound).ShouldBeTrue();
        bound!.ShouldBe("hello");

        Guid? id = Guid.NewGuid();
        log.PreconditionNotNull(id, out var unwrapped).ShouldBeTrue();
        unwrapped.ShouldBe(id.Value);
        logged.Entries.ShouldBeEmpty();

        string? missing = null;
        log.PreconditionNotNull(missing).ShouldBeFalse();
        logged.Last.Message.ShouldContain("Precondition Not Null Failed");

        int? missingInt = null;
        log.PreconditionNotNull(missingInt, out var n).ShouldBeFalse();
        n.ShouldBe(0);
        logged.Entries.ShouldHaveCount(2);
    }

    // ── PostconditionNotNull ─────────────────────────────────────────────

    [Test]
    public void PostconditionNotNull_Reference_AndOut_AndStruct()
    {
        string? s = "hello";
        log.PostconditionNotNull(s).ShouldBeTrue();
        log.PostconditionNotNull(s, out var bound).ShouldBeTrue();
        bound!.ShouldBe("hello");

        int? count = 7;
        log.PostconditionNotNull(count, out var unwrapped).ShouldBeTrue();
        unwrapped.ShouldBe(7);
        logged.Entries.ShouldBeEmpty();

        string? missing = null;
        log.PostconditionNotNull(missing).ShouldBeFalse();
        logged.Last.Message.ShouldContain("Postcondition Not Null Failed");

        int? missingInt = null;
        log.PostconditionNotNull(missingInt, out var n).ShouldBeFalse();
        n.ShouldBe(0);
        logged.Entries.ShouldHaveCount(2);
    }

    // ── AssertNotNullOrEmpty ─────────────────────────────────────────────

    [Test]
    public void AssertNotNullOrEmpty_WhenValid_ReturnsTrueAndBindsOut()
    {
        log.AssertNotNullOrEmpty("hello").ShouldBeTrue();
        if (log.AssertNotNullOrEmpty("hello", out var s))
            s.Length.ShouldBe(5);
        else
            NUnit.Framework.Assert.Fail("Expected valid");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrEmpty_WhenNullOrEmpty_ReturnsFalseAndLogs()
    {
        string? value = null;
        log.AssertNotNullOrEmpty(value).ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Assertion Not Null Or Empty Failed");

        log.AssertNotNullOrEmpty("", out var bound).ShouldBeFalse();
        bound.ShouldBe("");
        logged.Entries.ShouldHaveCount(2);
    }

    // ── AssertNotNullOrWhitespace ────────────────────────────────────────

    [Test]
    public void AssertNotNullOrWhitespace_WhenValid_ReturnsTrueAndBindsOut()
    {
        log.AssertNotNullOrWhitespace("hello").ShouldBeTrue();
        if (log.AssertNotNullOrWhitespace("hello", out var s))
            s.Length.ShouldBe(5);
        else
            NUnit.Framework.Assert.Fail("Expected valid");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrWhitespace_WhenNullEmptyOrWhitespace_ReturnsFalseAndLogs()
    {
        string? value = null;
        log.AssertNotNullOrWhitespace(value).ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Assertion Not Null Or Whitespace Failed");

        log.AssertNotNullOrWhitespace("").ShouldBeFalse();
        log.AssertNotNullOrWhitespace("   ", out var bound).ShouldBeFalse();
        bound.ShouldBe("   ");
        logged.Entries.ShouldHaveCount(3);
    }

    // ── PreconditionNotNullOrEmpty / PreconditionNotNullOrWhitespace ─────

    [Test]
    public void PreconditionNotNullOrEmpty_ValidNullAndEmpty()
    {
        log.PreconditionNotNullOrEmpty("hello").ShouldBeTrue();
        log.PreconditionNotNullOrEmpty("hello", out var bound).ShouldBeTrue();
        bound!.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();

        string? value = null;
        log.PreconditionNotNullOrEmpty(value).ShouldBeFalse();
        logged.Last.Message.ShouldContain("Precondition Not Null Or Empty Failed");

        log.PreconditionNotNullOrEmpty("", out var empty).ShouldBeFalse();
        empty.ShouldBe("");
        logged.Entries.ShouldHaveCount(2);
    }

    [Test]
    public void PreconditionNotNullOrWhitespace_ValidNullAndWhitespace()
    {
        log.PreconditionNotNullOrWhitespace("hello").ShouldBeTrue();
        log.PreconditionNotNullOrWhitespace("hello", out var bound).ShouldBeTrue();
        bound!.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();

        string? value = null;
        log.PreconditionNotNullOrWhitespace(value).ShouldBeFalse();
        logged.Last.Message.ShouldContain("Precondition Not Null Or Whitespace Failed");

        log.PreconditionNotNullOrWhitespace("   ", out var ws).ShouldBeFalse();
        ws.ShouldBe("   ");
        logged.Entries.ShouldHaveCount(2);
    }

    // ── PostconditionNotNullOrEmpty / PostconditionNotNullOrWhitespace ───

    [Test]
    public void PostconditionNotNullOrEmpty_ValidNullAndEmpty()
    {
        log.PostconditionNotNullOrEmpty("hello").ShouldBeTrue();
        log.PostconditionNotNullOrEmpty("hello", out var bound).ShouldBeTrue();
        bound!.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();

        string? value = null;
        log.PostconditionNotNullOrEmpty(value).ShouldBeFalse();
        logged.Last.Message.ShouldContain("Postcondition Not Null Or Empty Failed");

        log.PostconditionNotNullOrEmpty("", out var empty).ShouldBeFalse();
        empty.ShouldBe("");
        logged.Entries.ShouldHaveCount(2);
    }

    [Test]
    public void PostconditionNotNullOrWhitespace_ValidNullAndWhitespace()
    {
        log.PostconditionNotNullOrWhitespace("hello").ShouldBeTrue();
        log.PostconditionNotNullOrWhitespace("hello", out var bound).ShouldBeTrue();
        bound!.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();

        string? value = null;
        log.PostconditionNotNullOrWhitespace(value).ShouldBeFalse();
        logged.Last.Message.ShouldContain("Postcondition Not Null Or Whitespace Failed");

        log.PostconditionNotNullOrWhitespace("   ", out var ws).ShouldBeFalse();
        ws.ShouldBe("   ");
        logged.Entries.ShouldHaveCount(2);
    }

#if NET6_0_OR_GREATER
    [Test]
    public void AssertNotNull_NullableStructWithOutAndValueTupleState_DoesNotAllocateOnPass()
    {
        int? val = 99;
        log.AssertNotNull(val, out _, (1, "a"));

        var before = GC.GetAllocatedBytesForCurrentThread();
        log.AssertNotNull(val, out var unwrapped, (1, "a"));
        log.PreconditionNotNull(val, out _, (1, "a"));
        log.PostconditionNotNull(val, out _, (1, "a"));
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        unwrapped.ShouldBe(99);
        allocated.ShouldBe(0L);
    }
#endif
}

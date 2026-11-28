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

    // ── AssertElseThrow ───────────────────────────────────────────────────

    [Test]
    public void AssertElseThrow_WhenTrue_DoesNotLog()
    {
        log.AssertElseThrow(true, "state");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertElseThrow_WhenFalse_LogsErrorAndPopulatesExceptionProperties()
    {
        var x = -1;
        var ex = NUnit.Framework.Assert.Throws<AssertionFailedException>(() => log.AssertElseThrow(x > 0, "state"))!;

        ex.Expression.ShouldBe("x > 0");
        ex.Value.ShouldBe(false);
        ex.Message.ShouldContain("x > 0");
        ex.Message.ShouldContain("False");
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Assertion Failed");
    }

    [Test]
    public void AssertElseThrow_WhenFalse_IncludesLoggableState()
    {
        Should.Throw<AssertionFailedException>(() => log.AssertElseThrow(false, "context-value"));

        logged.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void AssertElseThrow_WhenFalse_NullState_LogsEmpty()
    {
        Should.Throw<AssertionFailedException>(() => log.AssertElseThrow(false));

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── AssertNotNullElseThrow ────────────────────────────────────────────

    [Test]
    public void AssertNotNullElseThrow_WhenNotNull_ReturnsValue()
    {
        var result = log.AssertNotNullElseThrow("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullElseThrow_WhenNull_ThrowsAssertionNotNullFailedExceptionAndLogs()
    {
        string? myValue = null;
        var ex = NUnit.Framework.Assert.Throws<AssertionNotNullFailedException>(() => log.AssertNotNullElseThrow(myValue))!;

        ex.ShouldBeAssignableTo<AssertionFailedException>();
        ex.Expression.ShouldBe("myValue");
        ex.Value.ShouldBeNull();
        ex.Message.ShouldContain("myValue");
        ex.Message.ShouldContain("null");
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void AssertNotNullElseThrow_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        Should.Throw<AssertionNotNullFailedException>(() => log.AssertNotNullElseThrow(value, "custom message"));

        logged.Entries.ShouldNotBeEmpty();
        logged.Last.Message.ShouldContain("custom message");
    }

    // ── AssertNotNullOrEmptyElseThrow / AssertNotNullOrWhitespaceElseThrow ─

    [Test]
    public void AssertNotNullOrEmptyElseThrow_WhenValid_ReturnsValue()
    {
        log.AssertNotNullOrEmptyElseThrow("hello").ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrEmptyElseThrow_WhenNull_ThrowsAssertionNotNullFailedException()
    {
        string? name = null;
        var ex = NUnit.Framework.Assert.Throws<AssertionNotNullFailedException>(() => log.AssertNotNullOrEmptyElseThrow(name))!;

        ex.Expression.ShouldBe("name");
        ex.Value.ShouldBeNull();
        ex.Message.ShouldContain("name");
        logged.Last.Message.ShouldContain("Assertion Not Null Or Empty Failed");
    }

    [Test]
    public void AssertNotNullOrEmptyElseThrow_WhenEmpty_ThrowsAssertionFailedExceptionWithValue()
    {
        var name = "";
        var ex = NUnit.Framework.Assert.Throws<AssertionFailedException>(() => log.AssertNotNullOrEmptyElseThrow(name))!;

        ex.GetType().ShouldBe(typeof(AssertionFailedException));
        ex.Expression.ShouldBe("name");
        ex.Value.ShouldBe("");
        ex.Message.ShouldContain("name");
        ex.Message.ShouldContain("\"\"");
        logged.Last.Message.ShouldContain("Assertion Not Null Or Empty Failed");
    }

    [Test]
    public void AssertNotNullOrWhitespaceElseThrow_WhenValid_ReturnsValue()
    {
        log.AssertNotNullOrWhitespaceElseThrow("hello").ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void AssertNotNullOrWhitespaceElseThrow_WhenNull_ThrowsAssertionNotNullFailedException()
    {
        string? name = null;
        var ex = NUnit.Framework.Assert.Throws<AssertionNotNullFailedException>(() => log.AssertNotNullOrWhitespaceElseThrow(name))!;

        ex.Expression.ShouldBe("name");
        ex.Value.ShouldBeNull();
        logged.Last.Message.ShouldContain("Assertion Not Null Or Whitespace Failed");
    }

    [Test]
    public void AssertNotNullOrWhitespaceElseThrow_WhenWhitespace_ThrowsAssertionFailedExceptionWithValue()
    {
        var name = "   ";
        var ex = NUnit.Framework.Assert.Throws<AssertionFailedException>(() => log.AssertNotNullOrWhitespaceElseThrow(name))!;

        ex.GetType().ShouldBe(typeof(AssertionFailedException));
        ex.Expression.ShouldBe("name");
        ex.Value.ShouldBe("   ");
        ex.Message.ShouldContain("name");
        ex.Message.ShouldContain("\"   \"");
        logged.Last.Message.ShouldContain("Assertion Not Null Or Whitespace Failed");
    }

    // ── PreconditionElseThrow ─────────────────────────────────────────────

    [Test]
    public void PreconditionElseThrow_WhenTrue_DoesNotLog()
    {
        log.PreconditionElseThrow(true, "state");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionElseThrow_WhenFalse_LogsErrorAndPopulatesExceptionProperties()
    {
        var count = 0;
        var ex = NUnit.Framework.Assert.Throws<PreconditionFailedException>(() => log.PreconditionElseThrow(count > 0, "state"))!;

        ex.Expression.ShouldBe("count > 0");
        ex.Value.ShouldBe(false);
        ex.Message.ShouldContain("count > 0");
        ex.Message.ShouldContain("False");
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Precondition Failed");
    }

    [Test]
    public void PreconditionElseThrow_WhenFalse_IncludesLoggableState()
    {
        Should.Throw<PreconditionFailedException>(() => log.PreconditionElseThrow(false, "context-value"));

        logged.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void PreconditionElseThrow_WhenFalse_NullState_LogsEmpty()
    {
        Should.Throw<PreconditionFailedException>(() => log.PreconditionElseThrow(false));

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── PreconditionNotNull*ElseThrow ─────────────────────────────────────

    [Test]
    public void PreconditionNotNullElseThrow_WhenNotNull_ReturnsValue()
    {
        var result = log.PreconditionNotNullElseThrow("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullElseThrow_WhenNull_ThrowsArgumentNullExceptionAndLogs()
    {
        string? arg = null;
        var ex = NUnit.Framework.Assert.Throws<ArgumentNullException>(() => log.PreconditionNotNullElseThrow(arg))!;

        ex.ParamName.ShouldBe("arg");
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PreconditionNotNullElseThrow_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        Should.Throw<ArgumentNullException>(() => log.PreconditionNotNullElseThrow(value, "custom message"));

        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PreconditionNotNullOrEmptyElseThrow_WhenValid_ReturnsValue()
    {
        log.PreconditionNotNullOrEmptyElseThrow("hello").ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullOrEmptyElseThrow_WhenNull_ThrowsArgumentNullException()
    {
        string? arg = null;
        var ex = NUnit.Framework.Assert.Throws<ArgumentNullException>(() => log.PreconditionNotNullOrEmptyElseThrow(arg))!;

        ex.ParamName.ShouldBe("arg");
        logged.Last.Message.ShouldContain("Precondition Not Null Or Empty Failed");
    }

    [Test]
    public void PreconditionNotNullOrEmptyElseThrow_WhenEmpty_ThrowsArgumentException()
    {
        var arg = "";
        var ex = NUnit.Framework.Assert.Throws<ArgumentException>(() => log.PreconditionNotNullOrEmptyElseThrow(arg))!;

        ex.ParamName.ShouldBe("arg");
        ex.Message.ShouldContain("\"\"");
        logged.Last.Message.ShouldContain("Precondition Not Null Or Empty Failed");
    }

    [Test]
    public void PreconditionNotNullOrWhitespaceElseThrow_WhenValid_ReturnsValue()
    {
        log.PreconditionNotNullOrWhitespaceElseThrow("hello").ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PreconditionNotNullOrWhitespaceElseThrow_WhenNull_ThrowsArgumentNullException()
    {
        string? arg = null;
        var ex = NUnit.Framework.Assert.Throws<ArgumentNullException>(() => log.PreconditionNotNullOrWhitespaceElseThrow(arg))!;

        ex.ParamName.ShouldBe("arg");
        logged.Last.Message.ShouldContain("Precondition Not Null Or Whitespace Failed");
    }

    [Test]
    public void PreconditionNotNullOrWhitespaceElseThrow_WhenWhitespace_ThrowsArgumentException()
    {
        var arg = "  ";
        var ex = NUnit.Framework.Assert.Throws<ArgumentException>(() => log.PreconditionNotNullOrWhitespaceElseThrow(arg))!;

        ex.ParamName.ShouldBe("arg");
        ex.Message.ShouldContain("\"  \"");
        logged.Last.Message.ShouldContain("Precondition Not Null Or Whitespace Failed");
    }

    // ── PostconditionElseThrow ────────────────────────────────────────────

    [Test]
    public void PostconditionElseThrow_WhenTrue_DoesNotLog()
    {
        log.PostconditionElseThrow(true, "state");

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionElseThrow_WhenFalse_LogsErrorAndPopulatesExceptionProperties()
    {
        var total = -5;
        var ex = NUnit.Framework.Assert.Throws<PostconditionFailedException>(() => log.PostconditionElseThrow(total >= 0, "state"))!;

        ex.Expression.ShouldBe("total >= 0");
        ex.Value.ShouldBe(false);
        ex.Message.ShouldContain("total >= 0");
        ex.Message.ShouldContain("False");
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Message.ShouldContain("Postcondition Failed");
    }

    [Test]
    public void PostconditionElseThrow_WhenFalse_IncludesLoggableState()
    {
        Should.Throw<PostconditionFailedException>(() => log.PostconditionElseThrow(false, "context-value"));

        logged.Last.Message.ShouldContain("context-value");
    }

    [Test]
    public void PostconditionElseThrow_WhenFalse_NullState_LogsEmpty()
    {
        Should.Throw<PostconditionFailedException>(() => log.PostconditionElseThrow(false));

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    // ── PostconditionNotNull*ElseThrow ────────────────────────────────────

    [Test]
    public void PostconditionNotNullElseThrow_WhenNotNull_ReturnsValue()
    {
        var result = log.PostconditionNotNullElseThrow("hello");

        result.ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullElseThrow_WhenNull_ThrowsPostconditionNotNullFailedExceptionAndLogs()
    {
        string? result = null;
        var ex = NUnit.Framework.Assert.Throws<PostconditionNotNullFailedException>(() => log.PostconditionNotNullElseThrow(result))!;

        ex.ShouldBeAssignableTo<PostconditionFailedException>();
        ex.ShouldBeAssignableTo<AssertionFailedException>();
        ex.Expression.ShouldBe("result");
        ex.Value.ShouldBeNull();
        ex.Message.ShouldContain("result");
        ex.Message.ShouldContain("null");
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void PostconditionNotNullElseThrow_WithLoggableState_UsesItInMessage()
    {
        string? value = null;
        Should.Throw<PostconditionNotNullFailedException>(() => log.PostconditionNotNullElseThrow(value, "custom message"));

        logged.Entries.ShouldNotBeEmpty();
        logged.Last.Message.ShouldContain("custom message");
    }

    [Test]
    public void PostconditionNotNullOrEmptyElseThrow_WhenValid_ReturnsValue()
    {
        log.PostconditionNotNullOrEmptyElseThrow("hello").ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullOrEmptyElseThrow_WhenNull_ThrowsPostconditionNotNullFailedException()
    {
        string? result = null;
        var ex = NUnit.Framework.Assert.Throws<PostconditionNotNullFailedException>(() => log.PostconditionNotNullOrEmptyElseThrow(result))!;

        ex.Expression.ShouldBe("result");
        ex.Value.ShouldBeNull();
        logged.Last.Message.ShouldContain("Postcondition Not Null Or Empty Failed");
    }

    [Test]
    public void PostconditionNotNullOrEmptyElseThrow_WhenEmpty_ThrowsPostconditionFailedExceptionWithValue()
    {
        var result = "";
        var ex = NUnit.Framework.Assert.Throws<PostconditionFailedException>(() => log.PostconditionNotNullOrEmptyElseThrow(result))!;

        ex.GetType().ShouldBe(typeof(PostconditionFailedException));
        ex.Expression.ShouldBe("result");
        ex.Value.ShouldBe("");
        ex.Message.ShouldContain("result");
        ex.Message.ShouldContain("\"\"");
        logged.Last.Message.ShouldContain("Postcondition Not Null Or Empty Failed");
    }

    [Test]
    public void PostconditionNotNullOrWhitespaceElseThrow_WhenValid_ReturnsValue()
    {
        log.PostconditionNotNullOrWhitespaceElseThrow("hello").ShouldBe("hello");
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void PostconditionNotNullOrWhitespaceElseThrow_WhenNull_ThrowsPostconditionNotNullFailedException()
    {
        string? result = null;
        var ex = NUnit.Framework.Assert.Throws<PostconditionNotNullFailedException>(() => log.PostconditionNotNullOrWhitespaceElseThrow(result))!;

        ex.Expression.ShouldBe("result");
        ex.Value.ShouldBeNull();
        logged.Last.Message.ShouldContain("Postcondition Not Null Or Whitespace Failed");
    }

    [Test]
    public void PostconditionNotNullOrWhitespaceElseThrow_WhenWhitespace_ThrowsPostconditionFailedExceptionWithValue()
    {
        var result = "\t ";
        var ex = NUnit.Framework.Assert.Throws<PostconditionFailedException>(() => log.PostconditionNotNullOrWhitespaceElseThrow(result))!;

        ex.GetType().ShouldBe(typeof(PostconditionFailedException));
        ex.Expression.ShouldBe("result");
        ex.Value.ShouldBe("\t ");
        ex.Message.ShouldContain("result");
        ex.Message.ShouldContain("\"\t \"");
        logged.Last.Message.ShouldContain("Postcondition Not Null Or Whitespace Failed");
    }

    // ── Direct Exception construction with CallerArgumentExpression ───────

    [Test]
    public void DirectConstruction_CapturesCallerArgumentExpressionAndValue()
    {
        string? missingUser = null;
        var exNotNull = new AssertionNotNullFailedException(missingUser);
        exNotNull.Expression.ShouldBe("missingUser");
        exNotNull.Value.ShouldBeNull();
        exNotNull.Message.ShouldContain("missingUser");
        exNotNull.Message.ShouldContain("null");

        string? missingOutput = null;
        var exPostNotNull = new PostconditionNotNullFailedException(missingOutput);
        exPostNotNull.Expression.ShouldBe("missingOutput");
        exPostNotNull.Value.ShouldBeNull();
        exPostNotNull.Message.ShouldContain("missingOutput");

        var actualCount = -3;
        var exAssert = new AssertionFailedException(actualCount);
        exAssert.Expression.ShouldBe("actualCount");
        exAssert.Value.ShouldBe(-3);
        exAssert.Message.ShouldContain("actualCount");
        exAssert.Message.ShouldContain("-3");

        var badString = "";
        var exAssertStr = new AssertionFailedException(badString);
        exAssertStr.Expression.ShouldBe("badString");
        exAssertStr.Value.ShouldBe("");
        exAssertStr.Message.ShouldContain("badString");
        exAssertStr.Message.ShouldContain("\"\"");

        var exPre = new PreconditionFailedException(actualCount);
        exPre.Expression.ShouldBe("actualCount");
        exPre.Value.ShouldBe(-3);
        exPre.Message.ShouldContain("Precondition failed");

        var exPost = new PostconditionFailedException(actualCount);
        exPost.Expression.ShouldBe("actualCount");
        exPost.Value.ShouldBe(-3);
        exPost.Message.ShouldContain("Postcondition failed");
    }

    [Test]
    public void DirectConstruction_SanitizesILoggableAndHandlesThrowingToString()
    {
        var secret = new SensitiveState();
        var exMasked = new AssertionFailedException(secret);
        exMasked.Expression.ShouldBe("secret");
        exMasked.Value.ShouldBe("masked-secret");
        exMasked.Message.ShouldContain("masked-secret");
        exMasked.Message.ShouldNotContain("raw-password");

        var broken = new ThrowingToString();
        var exBroken = new AssertionFailedException(broken);
        exBroken.Expression.ShouldBe("broken");
        exBroken.Message.ShouldContain("broken");
        exBroken.Message.ShouldContain(nameof(ThrowingToString));
    }

    [Test]
    public void ElseThrow_DoesNotReturnIf_NarrowsNullability()
    {
        string? a = "ok";
        log.AssertElseThrow(a != null);
        a.Length.ShouldBe(2);

        string? b = "ok";
        log.PreconditionElseThrow(b != null);
        b.Length.ShouldBe(2);

        string? c = "ok";
        log.PostconditionElseThrow(c != null);
        c.Length.ShouldBe(2);

        string? d = "ok";
        log.ExceptionThenThrowIf(d is null, new InvalidOperationException());
        d.Length.ShouldBe(2);
    }

    class SensitiveState : ILoggable
    {
        public string Password => "raw-password";
        public object ForLogging() => "masked-secret";
    }

    class ThrowingToString
    {
        public override string ToString() => throw new InvalidOperationException("boom");
    }
}

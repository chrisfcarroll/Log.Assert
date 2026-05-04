#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogIfTests
{
    TestLogger log = null!;

    [SetUp]
    public void SetUp() => log = new TestLogger();

    // ── If base ─────────────────────────────────────────────────────────

    [Test]
    public void If_WhenTrue_Logs()
    {
        var result = log.Log.If(true, "some state");

        result.ShouldBeTrue();
        log.Entries.ShouldHaveCount(1);
        log.Last.Level.ShouldBe(LogLevel.Information);
        log.Last.Message.ShouldContain("some state");
    }

    [Test]
    public void If_WhenFalse_DoesNotLog()
    {
        var result = log.Log.If(false, "some state");

        result.ShouldBeFalse();
        log.Entries.ShouldBeEmpty();
    }

    [Test]
    public void If_NullState_LogsEmpty()
    {
        log.Log.If(true);

        log.Entries.ShouldHaveCount(1);
    }

    [Test]
    public void If_RespectsLogLevel()
    {
#if EXTENSIONS_LOGGING
        log.Log.If(true, "state", logLevel: LogLevel.Critical);
        log.Last.Level.ShouldBe(LogLevel.Critical);
#elif SERILOG
        log.Log.If(true, "state", logLevel: LogLevel.Fatal);
        log.Last.Level.ShouldBe(LogLevel.Fatal);
#endif
    }

    [Test]
    public void If_IncludesStateName_WhenDistinctFromAction()
    {
        log.Log.If(true, "myValue", label: "myLabel");

        log.Last.Message.ShouldContain("myLabel=");
        log.Last.Message.ShouldContain("myValue");
    }

    // ── WarnIf ──────────────────────────────────────────────────────────

    [Test]
    public void WarnIf_WhenTrue_LogsAtWarning()
    {
        var result = log.Log.WarnIf(true, "warning state");

        result.ShouldBeTrue();
        log.Last.Level.ShouldBe(LogLevel.Warning);
        log.Last.Message.ShouldContain("warning state");
    }

    [Test]
    public void WarnIf_WhenFalse_DoesNotLog()
    {
        log.Log.WarnIf(false, "x").ShouldBeFalse();
        log.Entries.ShouldBeEmpty();
    }

    // ── ErrorIf ─────────────────────────────────────────────────────────

    [Test]
    public void ErrorIf_WhenTrue_LogsAtError()
    {
        var result = log.Log.ErrorIf(true, "err state");

        result.ShouldBeTrue();
        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void ErrorIf_WhenFalse_DoesNotLog()
    {
        log.Log.ErrorIf(false, "x").ShouldBeFalse();
        log.Entries.ShouldBeEmpty();
    }

    // ── InformationIf ─────────────────────────────────────────────────

    [Test]
    public void InformationIf_WhenTrue_LogsAtInformation()
    {
        var result = log.Log.InformationIf(true, "info state");

        result.ShouldBeTrue();
        log.Last.Level.ShouldBe(LogLevel.Information);
        log.Last.Message.ShouldContain("info state");
    }

    [Test]
    public void InformationIf_WhenFalse_DoesNotLog()
    {
        log.Log.InformationIf(false, "x").ShouldBeFalse();
        log.Entries.ShouldBeEmpty();
    }

    // ── DebugIf ─────────────────────────────────────────────────────────

    [Test]
    public void DebugIf_WhenTrue_LogsAtDebug()
    {
        log.Log.DebugIf(true, "debug state");

        log.Last.Level.ShouldBe(LogLevel.Debug);
    }

    // ── TraceIf / VerboseIf ─────────────────────────────────────────────

#if EXTENSIONS_LOGGING
    [Test]
    public void TraceIf_WhenTrue_LogsAtTrace()
    {
        log.Log.TraceIf(true, "trace state");

        log.Last.Level.ShouldBe(LogLevel.Trace);
    }
#elif SERILOG
    [Test]
    public void VerboseIf_WhenTrue_LogsAtVerbose()
    {
        log.Log.VerboseIf(true, "verbose state");

        log.Last.Level.ShouldBe(LogLevel.Verbose);
    }
#endif

    // ── ExceptionIf ─────────────────────────────────────────────────────

    [Test]
    public void ExceptionIf_WhenTrue_LogsExceptionAtError()
    {
        var ex = new InvalidOperationException("boom");
        var result = log.Log.ExceptionIf(true, ex, "ctx");

        result.ShouldBeTrue();
        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Exception.ShouldBe(ex);
    }

    [Test]
    public void ExceptionIf_WhenFalse_DoesNotLog()
    {
        log.Log.ExceptionIf(false, new Exception("x"), "ctx");

        log.Entries.ShouldBeEmpty();
    }

    // ── ExceptionAndThrowIf ─────────────────────────────────────────────

    [Test]
    public void ExceptionAndThrowIf_WhenTrue_ThrowsAndLogs()
    {
        var ex = new InvalidOperationException("boom");
        NUnit.Framework.Assert.Throws<InvalidOperationException>(() =>
                                                                     log.Log.ExceptionAndThrowIf(true, ex, "ctx"));
        log.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void ExceptionAndThrowIf_WhenFalse_DoesNothing()
    {
        log.Log.ExceptionAndThrowIf(false, new Exception("x"));

        log.Entries.ShouldBeEmpty();
    }

    // ── Return value semantics ──────────────────────────────────────────

    [Test]
    public void If_ReturnsTrueWhenConditionTrue()
    {
        log.Log.If(true).ShouldBeTrue();
    }

    [Test]
    public void If_ReturnsFalseWhenConditionFalse()
    {
        log.Log.If(false).ShouldBeFalse();
    }

    // ── ILoggable / ForLogging integration ─────────────────────────

    [Test]
    public void If_UsesForLogging()
    {
        var loggableValue = new HasForLogging();
        log.Log.If(true, loggableValue);

        log.Last.Message.ShouldContain("custom-loggable");
    }

    class HasForLogging
    {
        // ReSharper disable UnusedMember.Local
        public object ForLogging() => "custom-loggable";
        // ReSharper restore UnusedMember.Local
    }
}

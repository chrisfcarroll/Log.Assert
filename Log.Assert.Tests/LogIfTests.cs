#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogIfTests
{
    TestLogger logged = null!;
    ILogger log = null!;

    [SetUp]
    public void SetUp()
    {
        logged = new TestLogger();
        log = logged.Log;
    }

    // ── If base ─────────────────────────────────────────────────────────

    [Test]
    public void If_WhenTrue_Logs()
    {
        var result = log.If(true, "some state");

        result.ShouldBeTrue();
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Information);
        logged.Last.Message.ShouldContain("some state");
    }

    [Test]
    public void If_WhenFalse_DoesNotLog()
    {
        var result = log.If(false, "some state");

        result.ShouldBeFalse();
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void If_NullState_LogsEmpty()
    {
        log.If(true);

        logged.Entries.ShouldHaveCount(1);
    }

    [Test]
    public void If_RespectsLogLevel()
    {
#if EXTENSIONS_LOGGING
        log.If(true, "state", logLevel: LogLevel.Critical);
        logged.Last.Level.ShouldBe(LogLevel.Critical);
#elif SERILOG
        log.If(true, "state", logLevel: LogLevel.Fatal);
        logged.Last.Level.ShouldBe(LogLevel.Fatal);
#endif
    }

    [Test]
    public void If_IncludesStateName_WhenDistinctFromAction()
    {
        log.If(true, "myValue", label: "myLabel");

        logged.Last.Message.ShouldContain("myLabel=");
        logged.Last.Message.ShouldContain("myValue");
    }

    // ── WarnIf ──────────────────────────────────────────────────────────

    [Test]
    public void WarnIf_WhenTrue_LogsAtWarning()
    {
        var result = log.WarnIf(true, "warning state");

        result.ShouldBeTrue();
        logged.Last.Level.ShouldBe(LogLevel.Warning);
        logged.Last.Message.ShouldContain("warning state");
    }

    [Test]
    public void WarnIf_WhenFalse_DoesNotLog()
    {
        log.WarnIf(false, "x").ShouldBeFalse();
        logged.Entries.ShouldBeEmpty();
    }

    // ── ErrorIf ─────────────────────────────────────────────────────────

    [Test]
    public void ErrorIf_WhenTrue_LogsAtError()
    {
        var result = log.ErrorIf(true, "err state");

        result.ShouldBeTrue();
        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void ErrorIf_WhenFalse_DoesNotLog()
    {
        log.ErrorIf(false, "x").ShouldBeFalse();
        logged.Entries.ShouldBeEmpty();
    }

    // ── InformationIf ─────────────────────────────────────────────────

    [Test]
    public void InformationIf_WhenTrue_LogsAtInformation()
    {
        var result = log.InformationIf(true, "info state");

        result.ShouldBeTrue();
        logged.Last.Level.ShouldBe(LogLevel.Information);
        logged.Last.Message.ShouldContain("info state");
    }

    [Test]
    public void InformationIf_WhenFalse_DoesNotLog()
    {
        log.InformationIf(false, "x").ShouldBeFalse();
        logged.Entries.ShouldBeEmpty();
    }

    // ── DebugIf ─────────────────────────────────────────────────────────

    [Test]
    public void DebugIf_WhenTrue_LogsAtDebug()
    {
        log.DebugIf(true, "debug state");

        logged.Last.Level.ShouldBe(LogLevel.Debug);
    }

    // ── TraceIf / VerboseIf ─────────────────────────────────────────────

#if EXTENSIONS_LOGGING
    [Test]
    public void TraceIf_WhenTrue_LogsAtTrace()
    {
        log.TraceIf(true, "trace state");

        logged.Last.Level.ShouldBe(LogLevel.Trace);
    }
#elif SERILOG
    [Test]
    public void VerboseIf_WhenTrue_LogsAtVerbose()
    {
        log.VerboseIf(true, "verbose state");

        logged.Last.Level.ShouldBe(LogLevel.Verbose);
    }
#endif

    // ── ExceptionIf ─────────────────────────────────────────────────────

    [Test]
    public void ExceptionIf_WhenTrue_LogsExceptionAtError()
    {
        var ex = new InvalidOperationException("boom");
        var result = log.ExceptionIf(true, ex, "ctx");

        result.ShouldBeTrue();
        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Exception.ShouldBe(ex);
    }

    [Test]
    public void ExceptionIf_WhenFalse_DoesNotLog()
    {
        log.ExceptionIf(false, new Exception("x"), "ctx");

        logged.Entries.ShouldBeEmpty();
    }

    // ── ExceptionThenThrowIf ─────────────────────────────────────────────

    [Test]
    public void ExceptionThenThrowIf_WhenTrue_ThrowsAndLogs()
    {
        var ex = new InvalidOperationException("boom");
        NUnit.Framework.Assert.Throws<InvalidOperationException>(() =>
                                                                     log.ExceptionThenThrowIf(true, ex, "ctx"));
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void ExceptionThenThrowIf_WhenFalse_DoesNothing()
    {
        log.ExceptionThenThrowIf(false, new Exception("x"));

        logged.Entries.ShouldBeEmpty();
    }

    // ── Return value semantics ──────────────────────────────────────────

    [Test]
    public void If_ReturnsTrueWhenConditionTrue()
    {
        log.If(true).ShouldBeTrue();
    }

    [Test]
    public void If_ReturnsFalseWhenConditionFalse()
    {
        log.If(false).ShouldBeFalse();
    }

    // ── ILoggable / ForLogging integration ─────────────────────────

    [Test]
    public void If_UsesForLogging()
    {
        var loggableValue = new HasForLogging();
        log.If(true, loggableValue);

        logged.Last.Message.ShouldContain("custom-loggable");
    }

    class HasForLogging
    {
        // ReSharper disable UnusedMember.Local
        public object ForLogging() => "custom-loggable";
        // ReSharper restore UnusedMember.Local
    }
}

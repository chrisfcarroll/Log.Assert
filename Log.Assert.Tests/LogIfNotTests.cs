#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogIfNotTests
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
    public void IfNot_WhenFalse_LogsAndReturnsFalse()
    {
        var result = log.IfNot(false, "some state");

        result.ShouldBeFalse();
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Information);
        logged.Last.Message.ShouldContain("some state");
    }

    [Test]
    public void IfNot_WhenTrue_DoesNotLogAndReturnsTrue()
    {
        var result = log.IfNot(true, "some state");

        result.ShouldBeTrue();
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void InformationIfNot_WhenFalse_LogsAtInformation()
    {
        log.InformationIfNot(false, "info").ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Information);
    }

    [Test]
    public void WarnIfNot_WhenFalse_LogsAtWarning()
    {
        log.WarnIfNot(false, "warn").ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Warning);
    }

    [Test]
    public void ErrorIfNot_WhenFalse_LogsAtError()
    {
        log.ErrorIfNot(false, "err").ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void DebugIfNot_WhenFalse_LogsAtDebugWithLine()
    {
        log.DebugIfNot(false, "dbg").ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Debug);
        logged.Last.Properties!.ContainsKey("Line").ShouldBeTrue();
    }

#if EXTENSIONS_LOGGING
    [Test]
    public void TraceIfNot_WhenFalse_LogsAtTraceWithLine()
    {
        log.TraceIfNot(false, "trc").ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Trace);
        logged.Last.Properties!.ContainsKey("Line").ShouldBeTrue();
    }

    [Test]
    public void CriticalIfNot_WhenFalse_LogsAtCritical()
    {
        log.CriticalIfNot(false, "crit").ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Critical);
    }
#elif SERILOG
    [Test]
    public void VerboseIfNot_WhenFalse_LogsAtVerboseWithLine()
    {
        log.VerboseIfNot(false, "verb").ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Verbose);
        logged.Last.Properties!.ContainsKey("Line").ShouldBeTrue();
    }

    [Test]
    public void FatalIfNot_WhenFalse_LogsAtFatal()
    {
        log.FatalIfNot(false, "fatal").ShouldBeFalse();
        logged.Last.Level.ShouldBe(LogLevel.Fatal);
    }
#endif
}

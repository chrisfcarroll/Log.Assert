#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogMeTests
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
    public void Call_DefaultsToInformation()
    {
        log.Me("state");

        TestContext.Out.WriteLine(logged.Last.Message);

        logged.Last.Level.ShouldBe(LogLevel.Information);
        logged.Last.Message.ShouldContain("state");
    }

    [Test]
    public void Call_RespectsLogLevel()
    {
#if EXTENSIONS_LOGGING
        log.Me("s", logLevel: LogLevel.Critical);
        logged.Last.Level.ShouldBe(LogLevel.Critical);
#elif SERILOG
        log.Me("s", logLevel: LogLevel.Fatal);
        logged.Last.Level.ShouldBe(LogLevel.Fatal);
#endif
    }

    [Test]
    public void CallAsDebug_LogsAtDebug()
    {
        log.MeDebug("state");

        logged.Last.Level.ShouldBe(LogLevel.Debug);
    }

#if EXTENSIONS_LOGGING
    [Test]
    public void CallAsTrace_LogsAtTrace()
    {
        log.MeTrace("state");

        logged.Last.Level.ShouldBe(LogLevel.Trace);
    }
#elif SERILOG
    [Test]
    public void CallAsVerbose_LogsAtVerbose()
    {
        log.MeVerbose("state");

        logged.Last.Level.ShouldBe(LogLevel.Verbose);
    }
#endif

    [Test]
    public void CallAsWarning_LogsAtWarning()
    {
        log.MeWarning("state");

        logged.Last.Level.ShouldBe(LogLevel.Warning);
    }

    [Test]
    public void CallAsError_LogsAtError()
    {
        log.MeError("state");

        logged.Last.Level.ShouldBe(LogLevel.Error);
    }

#if EXTENSIONS_LOGGING
    [Test]
    public void CallAsCritical_LogsAtCritical()
    {
        log.MeCritical("state");

        logged.Last.Level.ShouldBe(LogLevel.Critical);
    }
#elif SERILOG
    [Test]
    public void CallAsFatal_LogsAtFatal()
    {
        log.MeFatal("state");

        logged.Last.Level.ShouldBe(LogLevel.Fatal);
    }
#endif

    [Test]
    public void CallWithException_LogsExceptionAtError()
    {
        var ex = new InvalidOperationException("boom");
        log.Exception(ex, "ctx");

        logged.Last.Level.ShouldBe(LogLevel.Error);
        logged.Last.Exception.ShouldBe(ex);
    }

    [Test]
    public void CallWithExceptionAndThrow_LogsThenThrows()
    {
        var ex = new InvalidOperationException("boom");
        NUnit.Framework.Assert.Throws<InvalidOperationException>(() =>
                                                                     log.ExceptionAndThrow(ex, usefulState: "ctx"));
        logged.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void Call_NullState_LogsEmptyString()
    {
        log.Me();

        logged.Entries.ShouldHaveCount(1);
    }

    [Test]
    public void Call_WithStateName_IncludesLabel()
    {
        log.Me("val", label: "myParam");

        logged.Last.Message.ShouldContain("myParam=");
    }

    [Test]
    public void Call_UsesForLogging()
    {
        var obj = new CustomLoggable();
        log.Me(obj);

        logged.Last.Message.ShouldContain("custom-log-output");
    }

    class CustomLoggable
    {
        // ReSharper disable UnusedMember.Local
        public object ForLogging() => "custom-log-output";
        // ReSharper restore UnusedMember.Local
    }
}

#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LogMemberTests
{
    TestLogger log = null!;

    [SetUp]
    public void SetUp() => log = new TestLogger();

    [Test]
    public void Call_DefaultsToInformation()
    {
        log.Log.Member("state");

        TestContext.Out.WriteLine(log.Last.Message);

        log.Last.Level.ShouldBe(LogLevel.Information);
        log.Last.Message.ShouldContain("state");
    }

    [Test]
    public void Call_RespectsLogLevel()
    {
#if EXTENSIONS_LOGGING
        log.Log.Member("s", logLevel: LogLevel.Critical);
        log.Last.Level.ShouldBe(LogLevel.Critical);
#elif SERILOG
        log.Log.Member("s", logLevel: LogLevel.Fatal);
        log.Last.Level.ShouldBe(LogLevel.Fatal);
#endif
    }

    [Test]
    public void CallAsDebug_LogsAtDebug()
    {
        log.Log.MemberDebug("state");

        log.Last.Level.ShouldBe(LogLevel.Debug);
    }

#if EXTENSIONS_LOGGING
    [Test]
    public void CallAsTrace_LogsAtTrace()
    {
        log.Log.MemberTrace("state");

        log.Last.Level.ShouldBe(LogLevel.Trace);
    }
#elif SERILOG
    [Test]
    public void CallAsVerbose_LogsAtVerbose()
    {
        log.Log.MemberVerbose("state");

        log.Last.Level.ShouldBe(LogLevel.Verbose);
    }
#endif

    [Test]
    public void CallAsWarning_LogsAtWarning()
    {
        log.Log.MemberWarning("state");

        log.Last.Level.ShouldBe(LogLevel.Warning);
    }

    [Test]
    public void CallAsError_LogsAtError()
    {
        log.Log.MemberError("state");

        log.Last.Level.ShouldBe(LogLevel.Error);
    }

    [Test]
    public void CallWithException_LogsExceptionAtError()
    {
        var ex = new InvalidOperationException("boom");
        log.Log.MemberException(ex, "ctx");

        log.Last.Level.ShouldBe(LogLevel.Error);
        log.Last.Exception.ShouldBe(ex);
    }

    [Test]
    public void CallWithExceptionThenThrow_LogsThenThrows()
    {
        var ex = new InvalidOperationException("boom");
        NUnit.Framework.Assert.Throws<InvalidOperationException>(() =>
                                                                     log.Log.MemberExceptionThenThrow(ex, helpfulInformation: "ctx"));
        log.Entries.ShouldNotBeEmpty();
    }

    [Test]
    public void Call_NullState_LogsEmptyString()
    {
        log.Log.Member();

        log.Entries.ShouldHaveCount(1);
    }

    [Test]
    public void Call_WithStateName_IncludesLabel()
    {
        log.Log.Member("val", label: "myParam");

        log.Last.Message.ShouldContain("myParam=");
    }

    [Test]
    public void Call_UsesForLogging()
    {
        var obj = new CustomLoggable();
        log.Log.Member(obj);

        log.Last.Message.ShouldContain("custom-log-output");
    }

    class CustomLoggable
    {
        // ReSharper disable UnusedMember.Local
        public object ForLogging() => "custom-log-output";
        // ReSharper restore UnusedMember.Local
    }
}

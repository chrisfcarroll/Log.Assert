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

        NUnit.Framework.Assert.That(log.Last.Level, Is.EqualTo(LogLevel.Information));
        NUnit.Framework.Assert.That(log.Last.Message, Does.Contain("state"));
    }

    [Test]
    public void Call_RespectsLogLevel()
    {
#if EXTENSIONS_LOGGING
        log.Log.Member("s", logLevel: LogLevel.Critical);
        NUnit.Framework.Assert.That(log.Last.Level, Is.EqualTo(LogLevel.Critical));
#elif SERILOG
        log.Log.Member("s", logLevel: LogLevel.Fatal);
        NUnit.Framework.Assert.That(log.Last.Level, Is.EqualTo(LogLevel.Fatal));
#endif
    }

    [Test]
    public void CallAsDebug_LogsAtDebug()
    {
        log.Log.MemberDebug("state");

        NUnit.Framework.Assert.That(log.Last.Level, Is.EqualTo(LogLevel.Debug));
    }

#if EXTENSIONS_LOGGING
    [Test]
    public void CallAsTrace_LogsAtTrace()
    {
        log.Log.MemberTrace("state");

        NUnit.Framework.Assert.That(log.Last.Level, Is.EqualTo(LogLevel.Trace));
    }
#elif SERILOG
    [Test]
    public void CallAsVerbose_LogsAtVerbose()
    {
        log.Log.MemberVerbose("state");

        NUnit.Framework.Assert.That(log.Last.Level, Is.EqualTo(LogLevel.Verbose));
    }
#endif

    [Test]
    public void CallAsWarning_LogsAtWarning()
    {
        log.Log.MemberWarning("state");

        NUnit.Framework.Assert.That(log.Last.Level, Is.EqualTo(LogLevel.Warning));
    }

    [Test]
    public void CallAsError_LogsAtError()
    {
        log.Log.MemberError("state");

        NUnit.Framework.Assert.That(log.Last.Level, Is.EqualTo(LogLevel.Error));
    }

    [Test]
    public void CallWithException_LogsExceptionAtError()
    {
        var ex = new InvalidOperationException("boom");
        log.Log.MemberException(ex, "ctx");

        NUnit.Framework.Assert.That(log.Last.Level, Is.EqualTo(LogLevel.Error));
        NUnit.Framework.Assert.That(log.Last.Exception, Is.SameAs(ex));
    }

    [Test]
    public void CallWithExceptionThenThrow_LogsThenThrows()
    {
        var ex = new InvalidOperationException("boom");
        NUnit.Framework.Assert.Throws<InvalidOperationException>(() =>
                                                                     log.Log.MemberExceptionThenThrow(ex, helpfulInformation: "ctx"));
        NUnit.Framework.Assert.That(log.Entries, Has.Count.GreaterThanOrEqualTo(1));
    }

    [Test]
    public void Call_NullState_LogsEmptyString()
    {
        log.Log.Member();

        NUnit.Framework.Assert.That(log.Entries, Has.Count.EqualTo(1));
    }

    [Test]
    public void Call_WithStateName_IncludesLabel()
    {
        log.Log.Member("val", label: "myParam");

        NUnit.Framework.Assert.That(log.Last.Message, Does.Contain("myParam="));
    }

    [Test]
    public void Call_UsesForLogging()
    {
        var obj = new CustomLoggable();
        log.Log.Member(obj);

        NUnit.Framework.Assert.That(log.Last.Message, Does.Contain("custom-log-output"));
    }

    class CustomLoggable
    {
        // ReSharper disable UnusedMember.Local
        public object ForLogging() => "custom-log-output";
        // ReSharper restore UnusedMember.Local
    }
}

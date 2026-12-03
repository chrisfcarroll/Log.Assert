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

    [TearDown]
    public void RestorePackageDefaults()
    {
#if EXTENSIONS_LOGGING
        TemplateStrings.UseDefaults();
#elif SERILOG
        TemplateStrings.UseDestructureHintedDefaultMessageTemplates();
#endif
    }

    [Test]
    public void IfNot_WhenFalse_LogsNegatedConditionDistinctFromIf()
    {
        var orderReady = false;
        var result = log.IfNot(orderReady, "some state");

        result.ShouldBeFalse();
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Level.ShouldBe(LogLevel.Information);
        logged.Last.Message.ShouldContain("!(");
        logged.Last.Message.ShouldContain("orderReady");
        logged.Last.Message.ShouldContain("some state");
        logged.Last.Properties!["Condition"].ShouldBe("orderReady");
    }

    [Test]
    public void IfNot_CustomConditionalNotTemplate_DoesNotAffectIf()
    {
        TemplateStrings.ConditionalNot = "{Action}:NOT {Condition}:{Label}{State}";
        var ready = false;

        log.IfNot(ready);
        log.If(!ready);

        logged.Entries[0].Message.ShouldContain(":NOT ");
        logged.Entries[0].Properties!["Condition"].ShouldBe("ready");
        logged.Entries[1].Message.ShouldNotContain(":NOT ");
    }

    [Test]
    public void DebugIfNot_WhenFalse_LogsNegatedConditionWithLine()
    {
        var ok = false;
        log.DebugIfNot(ok, "dbg").ShouldBeFalse();

        logged.Last.Level.ShouldBe(LogLevel.Debug);
        logged.Last.Message.ShouldContain("!(");
        logged.Last.Message.ShouldContain("ok");
        logged.Last.Properties!.ContainsKey("Line").ShouldBeTrue();
        logged.Last.Properties!["Condition"].ShouldBe("ok");
    }

    [Test]
    public void DebugIfNot_CustomConditionalNotWithLineTemplate_IsUsed()
    {
        TemplateStrings.ConditionalNotWithLine = "{Action}@{Line}:NOT {Condition}:{Label}{State}";
        var ok = false;

        log.DebugIfNot(ok);

        logged.Last.Message.ShouldContain(":NOT ");
        logged.Last.Properties!["Condition"].ShouldBe("ok");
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

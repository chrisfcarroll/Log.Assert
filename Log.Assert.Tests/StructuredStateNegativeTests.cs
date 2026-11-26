#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class StructuredStateNegativeTests
{
    TestLogger logged = null!;
    ILogger log = null!;

    [SetUp]
    public void SetUp()
    {
        logged = new TestLogger();
        log = logged.Log;
    }

    // ── Single property anonymous type ────────────────────────────────

    [Test]
    public void If_SinglePropertyAnonymous_LogsAsNamedProperty()
    {
        log.If(true, new { CorrelationId = "abc-123" });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!["CorrelationId"].ShouldBe("abc-123");
        logged.Last.Properties!.ContainsKey("State").ShouldBeFalse();
    }

    // ── Null property values ──────────────────────────────────────────

    [Test]
    public void If_AnonymousTypeWithNullProperty_LogsNullValue()
    {
        string? name = null;
        log.If(true, new { Name = name, Age = 30 });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("Name").ShouldBeTrue();
        logged.Last.Properties!["Age"].ShouldBe(30);
    }

    // ── Action property is always present ─────────────────────────────

    [Test]
    public void If_AnonymousType_StillLogsAction()
    {
        log.If(true, new { X = 1 });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("Action").ShouldBeTrue();
    }

    // ── Exception methods with anonymous state ────────────────────────

    [Test]
    public void ExceptionIf_AnonymousType_LogsProperties()
    {
        var ex = new InvalidOperationException("boom");
        log.ExceptionIf(true, ex, new { Context = "checkout", UserId = 99 });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!["Context"].ShouldBe("checkout");
        logged.Last.Properties!["UserId"].ShouldBe(99);
        logged.Last.Exception.ShouldBe(ex);
    }

    [Test]
    public void Me_StateWhoseToStringThrows_DoesNotThrow()
    {
        log.Me(new ThrowingToString(), label: "bad");

        logged.Entries.ShouldHaveCount(1);
    }

    class ThrowingToString
    {
        public override string ToString() => throw new InvalidOperationException("bad ToString");
    }
}

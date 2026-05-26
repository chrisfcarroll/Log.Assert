#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class StructuredStateTests
{
    TestLogger logged = null!;
    ILogger log = null!;

    [SetUp]
    public void SetUp()
    {
        logged = new TestLogger();
        log = logged.Log;
    }

    // ── Anonymous type expands properties ──────────────────────────────

    [Test]
    public void If_AnonymousType_LogsEachPropertySeparately()
    {
        log.If(true, new { UserId = 42, OrderId = "ABC" });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!["UserId"].ShouldBe(42);
        logged.Last.Properties!["OrderId"].ShouldBe("ABC");
    }

    [Test]
    public void If_AnonymousType_MessageContainsPropertyNamesAndValues()
    {
        log.If(true, new { UserId = 42, OrderId = "ABC" });

        logged.Last.Message.ShouldContain("UserId=42");
        logged.Last.Message.ShouldContain("OrderId=");
        logged.Last.Message.ShouldContain("ABC");
    }

    [Test]
    public void If_AnonymousType_DoesNotLogLabelOrState()
    {
        log.If(true, new { UserId = 42 });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("Label").ShouldBeFalse();
        logged.Last.Properties!.ContainsKey("State").ShouldBeFalse();
    }

    [Test]
    public void Me_AnonymousType_LogsEachPropertySeparately()
    {
        log.Me(new { RequestId = "req-1", Elapsed = 123 });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!["RequestId"].ShouldBe("req-1");
        logged.Last.Properties!["Elapsed"].ShouldBe(123);
    }

    [Test]
    public void Me_AnonymousType_MessageContainsPropertyValues()
    {
        log.Me(new { RequestId = "req-1", Elapsed = 123 });

        logged.Last.Message.ShouldContain("RequestId=");
        logged.Last.Message.ShouldContain("req-1");
        logged.Last.Message.ShouldContain("Elapsed=123");
    }

    [Test]
    public void Assert_AnonymousType_LogsPropertiesOnFailure()
    {
        log.Assert(false, new { ItemId = 7, Reason = "expired" });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!["ItemId"].ShouldBe(7);
        logged.Last.Properties!["Reason"].ShouldBe("expired");
    }

    [Test]
    public void Assert_AnonymousType_DoesNotLogOnSuccess()
    {
        log.Assert(true, new { ItemId = 7 });

        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void Precondition_AnonymousType_LogsPropertiesOnFailure()
    {
        log.Precondition(false, new { Expected = "active", Actual = "closed" });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!["Expected"].ShouldBe("active");
        logged.Last.Properties!["Actual"].ShouldBe("closed");
    }

    [Test]
    public void IfNot_AnonymousType_LogsProperties()
    {
        log.IfNot(false, new { Count = 0, Threshold = 5 });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!["Count"].ShouldBe(0);
        logged.Last.Properties!["Threshold"].ShouldBe(5);
    }

    // ── Non-anonymous types still work as before ──────────────────────

    [Test]
    public void If_PlainObject_LogsAsState()
    {
        log.If(true, "some value");

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("State").ShouldBeTrue();
    }

    [Test]
    public void If_Null_LogsEmptyState()
    {
        log.If(true);

        logged.Entries.ShouldHaveCount(1);
    }

    [Test]
    public void If_ValueTuple_LogsAsState()
    {
        log.If(true, (1, "two", 3.0));

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("State").ShouldBeTrue();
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
}

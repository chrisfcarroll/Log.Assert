#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;

#elif SERILOG
using Serilog.Events;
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

    // ── Non-anonymous types log as single {State} with {Label} ────────

    [Test]
    public void If_NoState_LogsWithoutStateOrLabel()
    {
        log.If(true);

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("Action").ShouldBeTrue();
    }

    [Test]
    public void If_String_LogsAsSingleStateProperty()
    {
        log.If(true, "some value", label: "context");

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties.ContainsKey("State").ShouldBeTrue();
        logged.Last.Properties.ContainsKey("Label").ShouldBeTrue();
        logged.Last.Message.ShouldContain("some value");
        logged.Last.Message.ShouldContain("context=");
    }

    [Test]
    public void If_ValueTuple_LogsAsSingleStateProperty()
    {
        log.If(true, (42, "hello"), label: "pair");

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties.ContainsKey("State").ShouldBeTrue();
        logged.Last.Properties.ContainsKey("Label").ShouldBeTrue();
        logged.Last.Properties.ContainsKey("Item1").ShouldBeFalse();
        logged.Last.Properties.ContainsKey("Item2").ShouldBeFalse();
        #if SERILOG
        (logged.Last.Properties["State"] as SequenceValue)
            .ShouldNotBeNull()
            .Elements
            .Select(e=>e.ToString())
            .ShouldEqualByValue( new []{"42", "\"hello\""} );
        #elif EXTENSIONS_LOGGING
        logged.Last.Properties["State"].ShouldEqualByValue( (42, "hello") );
        #endif
    }

    [Test]
    public void If_Record_LogsAsSingleStateProperty()
    {
        var info = new OrderInfo(99, "shipped");
        log.If(true, info, label: "order");

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties.ContainsKey("State").ShouldBeTrue();
        logged.Last.Properties.ContainsKey("Label").ShouldBeTrue();
        logged.Last.Properties.ContainsKey("Id").ShouldBeFalse();
        logged.Last.Properties.ContainsKey("Status").ShouldBeFalse();
        #if SERILOG
        var state = (logged.Last.Properties["State"] as StructureValue).ShouldNotBeNull();
        state.Properties.Single(p => p.Name == "Id").Value.ToString().ShouldBe("99");
        state.Properties.Single(p => p.Name == "Status").Value.ToString().ShouldBe("\"shipped\"");
        #elif EXTENSIONS_LOGGING
        logged.Last.Properties["State"]
            .ShouldNotBeNull()
            .ToString()
            .ShouldEqualByValue( info.ToString() );
        #endif
    }

    #if SERILOG
    [Test]
    public void If_Class_SerilogDestructuresState()
    {
        log.If(true, new PlainOptions { Name = "opt", Size = 3 }, label: "options");

        var state = (logged.Last.Properties!["State"] as StructureValue).ShouldNotBeNull();
        state.Properties.Single(p => p.Name == "Name").Value.ToString().ShouldBe("\"opt\"");
        state.Properties.Single(p => p.Name == "Size").Value.ToString().ShouldBe("3");
    }

    [Test]
    public void If_ClassWithForLogging_SerilogLogsForLoggingResult()
    {
        log.If(true, new OptionsWithForLogging(), label: "options");

        logged.Last.Properties!["State"].ShouldBe("masked");
    }

    [Test]
    public void If_AnonymousTypeWithComplexProperty_SerilogDestructuresProperty()
    {
        log.If(true, new { Options = new PlainOptions { Name = "opt", Size = 3 } });

        logged.Last.Properties!["Options"].ShouldBeOfType<StructureValue>();
    }

    class PlainOptions
    {
        public string Name { get; set; } = "";
        public int Size { get; set; }
    }

    class OptionsWithForLogging
    {
        public string Secret { get; set; } = "hunter2";
        public object ForLogging() => "masked";
    }
    #endif

    [Test]
    public void If_Enumerable_LogsAsSingleStateProperty()
    {
        var items = new List<int> { 1, 2, 3 };
        log.If(true, items, label: "ids");

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("State").ShouldBeTrue();
        logged.Last.Properties!.ContainsKey("Label").ShouldBeTrue();
    }

    [Test]
    public void Me_Record_LogsAsSingleStateProperty()
    {
        log.Me(new OrderInfo(5, "pending"), label: "order");

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("State").ShouldBeTrue();
        logged.Last.Properties!.ContainsKey("Id").ShouldBeFalse();
    }

    [Test]
    public void Assert_ValueTuple_LogsAsSingleStateOnFailure()
    {
        log.Assert(false, (1, "two"), label: "pair");

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("State").ShouldBeTrue();
        logged.Last.Properties!.ContainsKey("Item1").ShouldBeFalse();
    }

    record OrderInfo(int Id, string Status);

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

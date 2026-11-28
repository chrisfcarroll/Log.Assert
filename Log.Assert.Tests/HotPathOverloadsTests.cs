#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class HotPathOverloadsTests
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
    public void GenericTState_ValueType_LogsOnFailureAndPassesCleanly()
    {
        log.Assert(true, (1, "ok")).ShouldBeTrue();
        logged.Entries.ShouldBeEmpty();

        log.Assert(false, (2, "fail")).ShouldBeFalse();
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Message.ShouldContain("2");
        logged.Last.Message.ShouldContain("fail");
    }

    [Test]
    public void NullLiteralState_StillCompilesUnambiguously()
    {
        log.Assert(false, null);
        log.If(true, null);
        log.IfNot(false, null);
        log.Me(null);

        logged.Entries.ShouldHaveCount(4);
    }

#if NET6_0_OR_GREATER
    [Test]
    public void GenericTState_PassingAssertWithValueTuple_DoesNotAllocate()
    {
        // Warm up JIT
        log.Assert(true, (42, "hello"));
        log.If(false, (42, "hello"));
        log.IfNot(true, (42, "hello"));

        var before = GC.GetAllocatedBytesForCurrentThread();
        log.Assert(true, (42, "hello"));
        log.Precondition(true, (42, "hello"));
        log.Postcondition(true, (42, "hello"));
        log.If(false, (42, "hello"));
        log.IfNot(true, (42, "hello"));
        log.AssertElseThrow(true, (42, "hello"));
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        allocated.ShouldBe(0L);
    }
#endif

#if NET9_0_OR_GREATER
    [Test]
    public void FuncState_NotInvokedOnPassPath()
    {
        var calls = 0;
        Func<object> factory = () => { calls++; return new { Value = calls }; };

        log.Assert(true, factory);
        log.Precondition(true, () => { calls++; return 1; });
        log.Postcondition(true, () => { calls++; return 2; });
        log.If(false, () => { calls++; return 3; });
        log.IfNot(true, () => { calls++; return 4; });
        log.AssertElseThrow(true, () => { calls++; return 5; });
        log.ExceptionIf(false, new InvalidOperationException(), () => { calls++; return 6; });

        calls.ShouldBe(0);
        logged.Entries.ShouldBeEmpty();
    }

    [Test]
    public void FuncState_InvokedOnFailureAndExpandsAnonymousObject()
    {
        var calls = 0;

        log.Assert(false, () => { calls++; return new { UserId = 99, Tag = "lazy" }; });

        calls.ShouldBe(1);
        logged.Entries.ShouldHaveCount(1);
        logged.Last.Properties!["UserId"].ShouldBe(99);
        logged.Last.Properties!["Tag"].ShouldBe("lazy");
    }

    [Test]
    public void FuncState_FactoryVariable_ResolvesToLazyOverload()
    {
        var calls = 0;
        Func<int> factory = () => ++calls;

        log.If(false, factory);
        calls.ShouldBe(0);

        log.If(true, factory);
        calls.ShouldBe(1);
        logged.Last.Properties!["State"].ShouldBe(1);
    }

    [Test]
    public void FuncState_WhenFactoryThrows_DoesNotThrow()
    {
        log.Assert(false, (Func<object>)(() => throw new InvalidOperationException("boom")));

        logged.Entries.ShouldHaveCount(1);
    }
#endif
}

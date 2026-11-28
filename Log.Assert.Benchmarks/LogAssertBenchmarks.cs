using BenchmarkDotNet.Attributes;
using Log.Assert;
using Microsoft.Extensions.Logging;

namespace Log.Assert.Benchmarks;

/// <summary>
/// Compares Log.Assert methods against equivalent bare logging code.
/// Covers both reflection paths: ForLogging and anonymous-type expansion.
/// </summary>
[MemoryDiagnoser]
public class LogAssertBenchmarks
{
    ILogger log = null!;

    [GlobalSetup]
    public void Setup() => log = NullLogger.Instance;

    // ── Assertion pass-through (true → no logging) ─────────────────────

    [Benchmark(Description = "Assert(true) — pass")]
    public bool Assert_Pass()
        => log.Assert(true, "context");

    [Benchmark(Description = "Assert(true, tuple) — pass (TState)")]
    public bool Assert_Pass_ValueTuple()
        => log.Assert(true, (42, "context"));

    [Benchmark(Description = "Assert(true, Func) — pass (lazy)")]
    public bool Assert_Pass_LazyFunc()
        => log.Assert(true, static () => new { UserId = 42, OrderId = "ABC" });

    [Benchmark(Description = "Bare if(!true) — pass")]
    public bool Bare_Assert_Pass()
    {
        var assertion = true;
        if (!assertion) log.LogError("{Action}:Assertion Failed:{Assertion}:{Label}{State}",
            "Bare_Assert_Pass", "true", "", "context");
        return assertion;
    }

    // ── Assertion failure (false → logs) ───────────────────────────────

    [Benchmark(Description = "Assert(false) — fail")]
    public bool Assert_Fail()
        => log.Assert(false, "context");

    [Benchmark(Description = "Bare if(!false) — fail")]
    public bool Bare_Assert_Fail()
    {
        var assertion = false;
        if (!assertion) log.LogError("{Action}:Assertion Failed:{Assertion}:{Label}{State}",
            "Bare_Assert_Fail", "false", "", "context");
        return assertion;
    }

    // ── If(true) with string state ─────────────────────────────────────

    [Benchmark(Description = "If(true, string)")]
    public bool If_String()
        => log.If(true, "some value", label: "ctx");

    [Benchmark(Description = "Bare if(true) log string")]
    public bool Bare_If_String()
    {
        if (true) log.LogInformation("{Action}:{Condition}:{Label}{State}",
            "Bare_If_String", "true", "ctx=", "some value");
        return true;
    }

    // ── If(true) with anonymous type (StructuredState reflection) ──────

    [Benchmark(Description = "If(true, new{A,B}) — anon")]
    public bool If_Anonymous()
        => log.If(true, new { UserId = 42, OrderId = "ABC" });

    [Benchmark(Description = "Bare if(true) log 2 props")]
    public bool Bare_If_TwoProps()
    {
        if (true) log.LogInformation("{Action}:{Condition}:UserId={UserId}, OrderId={OrderId}",
            "Bare_If_TwoProps", "true", 42, "ABC");
        return true;
    }

    // ── ForLogging reflection: object with ForLogging() method ─────────

    [Benchmark(Description = "If(true, ILoggable)")]
    public bool If_Loggable()
        => log.If(true, loggable);

    [Benchmark(Description = "Bare if(true) + manual ForLogging")]
    public bool Bare_If_Loggable()
    {
        if (true) log.LogInformation("{Action}:{Condition}:{Label}{State}",
            "Bare_If_Loggable", "true", "", loggable.ForLogging());
        return true;
    }

    static readonly HasForLogging loggable = new();

    class HasForLogging
    {
        public object ForLogging() => "custom-output";
    }
}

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
    public void Me_StateWhoseToStringThrows_DoesNotThrow()
    {
        log.Me(new ThrowingToString(), label: "bad");

        logged.Entries.ShouldHaveCount(1);
    }

    [Test]
    public void If_AnonymousTypeWithILoggableProperty_InvokesForLogging()
    {
        log.If(true, new { User = new MaskedUser(), Id = 7 });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!["User"].ShouldBe("masked-user");
        logged.Last.Properties!["Id"].ShouldBe(7);
        logged.Last.Message.ShouldNotContain("super-secret");
    }

    [Test]
    public void If_AnonymousTypeWithExplicitILoggableProperty_InvokesForLogging()
    {
        log.If(true, new { Secret = new ExplicitMasked() });

        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!["Secret"].ShouldBe("explicit-masked");
    }

    [Test]
    public void If_AnonymousTypeWithThrowingToStringProperty_DoesNotThrow()
    {
        log.If(true, new { Bad = new ThrowingToString(), Ok = 1 });

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Properties!["Ok"].ShouldBe(1);
    }

    [Test]
    public void Me_CustomTemplateWithoutLabelState_WithAnonymousType_FallsBackWithoutMismatch()
    {
        TemplateStrings.Me = "{MethodName}({Title}{Info})";

        log.Me(new { A = 1, B = 2 });

        logged.Entries.ShouldHaveCount(1);
        logged.Last.Properties.ShouldNotBeNull();
        logged.Last.Properties!.ContainsKey("MethodName").ShouldBeTrue();
        logged.Last.Properties!.ContainsKey("Title").ShouldBeTrue();
        logged.Last.Properties!.ContainsKey("Info").ShouldBeTrue();
    }

    [Test]
    public void Assert_WhenErrorDisabled_DoesNotInvokeForLogging()
    {
        var disabled = CreateDisabledLogger();
        var probe = new CountingLoggable();

        disabled.Assert(false, probe);
        disabled.AssertNotNull((object?)null, probe);
        disabled.AssertNotNull((string?)null, probe);
        Should.Throw<AssertionFailedException>(() => disabled.AssertElseThrow(false, probe));
        Should.Throw<InvalidOperationException>(() => disabled.ExceptionThenThrow(new InvalidOperationException("x"), probe));

        probe.CallCount.ShouldBe(0);
    }

    static ILogger CreateDisabledLogger()
    {
#if EXTENSIONS_LOGGING
        return new DisabledLogger();
#elif SERILOG
        return Serilog.Core.Logger.None;
#endif
    }

#if EXTENSIONS_LOGGING
    class DisabledLogger : ILogger
    {
#if NET8_0_OR_GREATER
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
#else
        public IDisposable? BeginScope<TState>(TState state) => null;
#endif
        public bool IsEnabled(LogLevel logLevel) => false;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) { }
    }
#endif

    class ThrowingToString
    {
        public override string ToString() => throw new InvalidOperationException("bad ToString");
    }

    class MaskedUser : ILoggable
    {
        public string Password { get; } = "super-secret";
        public object ForLogging() => "masked-user";
    }

    class ExplicitMasked : ILoggable
    {
        object ILoggable.ForLogging() => "explicit-masked";
    }

    class CountingLoggable : ILoggable
    {
        public int CallCount { get; private set; }
        public object ForLogging()
        {
            CallCount++;
            return "counted";
        }
    }
}

#if EXTENSIONS_LOGGING
using Log.Assert.Formatting;
namespace Log.Assert.Tests;
#elif SERILOG
using Serilog.Assert.Formatting;
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LoggableStateTests
{
    [Test]
    public void ForLogging_Null_ReturnsNull()
    {
        object? x = null;
        x.ForLogging().ShouldBeNull();
    }

    [Test]
    public void ForLogging_ValueType_ReturnsSelf()
    {
        42.ForLogging().ShouldBe(42);
    }

    [Test]
    public void ForLogging_String_ReturnsToString()
    {
        "hello".ForLogging().ShouldBe("hello");
    }

    [Test]
    public void ForLogging_ObjectWithMethod_CallsMethod()
    {
        var obj = new WithForLogging();
        obj.ForLogging().ShouldBe("custom-output");
    }

    [Test]
    public void ForLogging_ObjectWithoutMethod_ReturnsToString()
    {
        var obj = new WithoutForLogging();
        obj.ForLogging().ShouldBe("WithoutForLogging.ToString");
    }

    [Test]
    public void ForLogging_ILoggable_CallsForLogging()
    {
        var obj = new LoggableWithInterface();
        obj.ForLogging().ShouldBe("from-interface");
    }

    [Test]
    public void ForLogging_ExplicitILoggable_CallsForLogging()
    {
        var obj = new ExplicitLoggable();
        obj.ForLogging().ShouldBe("from-explicit-interface");
    }

    class WithForLogging
    {
        public object ForLogging() => "custom-output";
    }

    class WithoutForLogging
    {
        public override string ToString() => "WithoutForLogging.ToString";
    }

    class LoggableWithInterface : ILoggable
    {
        public object ForLogging() => "from-interface";
    }

    class ExplicitLoggable : ILoggable
    {
        object ILoggable.ForLogging() => "from-explicit-interface";
    }
}

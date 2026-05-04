#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class LoggableStateTests
{
    [Test]
    public void ForLogging_Null_ReturnsNull()
    {
        object? x = null;
        NUnit.Framework.Assert.That(x.ForLogging(), Is.Null);
    }

    [Test]
    public void ForLogging_ValueType_ReturnsSelf()
    {
        var result = 42.ForLogging();
        NUnit.Framework.Assert.That(result, Is.EqualTo(42));
    }

    [Test]
    public void ForLogging_String_ReturnsToString()
    {
        var result = "hello".ForLogging();
        NUnit.Framework.Assert.That(result, Is.EqualTo("hello"));
    }

    [Test]
    public void ForLogging_ObjectWithMethod_CallsMethod()
    {
        var obj = new WithForLogging();
        var result = obj.ForLogging();
        NUnit.Framework.Assert.That(result, Is.EqualTo("custom-output"));
    }

    [Test]
    public void ForLogging_ObjectWithoutMethod_ReturnsToString()
    {
        var obj = new WithoutForLogging();
        var result = obj.ForLogging();
        NUnit.Framework.Assert.That(result, Is.EqualTo("WithoutForLogging.ToString"));
    }

    [Test]
    public void ForLogging_ILoggable_CallsForLogging()
    {
        var obj = new LoggableWithInterface();
        var result = obj.ForLogging();
        NUnit.Framework.Assert.That(result, Is.EqualTo("from-interface"));
    }

    class WithForLogging
    {
        public object ForLogging() => "custom-output";
    }

    class WithoutForLogging
    {
        public override string ToString() => "WithoutForLogging.ToString";
    }

    class LoggableWithMethod
    {
        public object ForLogging() => "from-method";
    }

    class LoggableWithInterface : ILoggable
    {
        public object ForLogging() => "from-interface";
    }
}

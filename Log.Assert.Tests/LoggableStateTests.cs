namespace Log.Assert.Tests;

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
    public void ForLogging_ILoggable_CallsForLoggingNotForLogging()
    {
        // ILoggable.ForLogging() is not called by ForLogging — the interface
        // is just a reminder. But if the class also has ForLogging(), that IS called.
        var obj = new LoggableWithMethod();
        var result = obj.ForLogging();
        NUnit.Framework.Assert.That(result, Is.EqualTo("from-method"));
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

using System.Collections;
using System.Collections.Concurrent;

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

    [Test]
    public void ForLogging_UnconstrainedGenericHelper_WorksWithObjectOverload()
    {
        FormatGeneric(42).ShouldBe(42);
        FormatGeneric(new WithForLogging()).ShouldBe("custom-output");
        FormatGeneric(new ExplicitLoggable()).ShouldBe("from-explicit-interface");
        FormatGeneric<object?>(null).ShouldBeNull();
    }

    static object? FormatGeneric<T>(T value) => value.ForLogging();

    // ── Collection overload resolution when Formatting namespace IS imported ──

    [Test]
    public void ForLogging_ListAndArray_NoArgs_NotShadowedByLoggableState()
    {
        var list = new List<int> { 1, 2, 3 };
        IList<int> ilist = list;
        var arr = new[] { "a", "b" };
        object listAsObj = new List<int> { 1, 2 };

        list.ForLogging().ShouldBe("{Count=3, Items=1\n2\n3}");
        ilist.ForLogging().ShouldBe("{Count=3, Items=1\n2\n3}");
        arr.ForLogging().ShouldBe("{Count=2, Items=a\nb}");
        listAsObj.ForLogging().ShouldBe("{Count=2, Items=1\n2}");
    }

    [Test]
    public void ForLogging_Dictionaries_NoArgs_NotShadowedByLoggableState()
    {
        var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        IDictionary<string, int> idict = dict;
        var sorted = new SortedDictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        var concurrent = new ConcurrentDictionary<string, int>();
        concurrent["x"] = 42;
        IReadOnlyDictionary<string, int> readOnly = dict;
        var hashtable = new Hashtable { ["k"] = "v" };
        object dictAsObj = dict;

        dict.ForLogging().ShouldBe("{Count=2, Items=a=1\nb=2}");
        idict.ForLogging().ShouldBe("{Count=2, Items=a=1\nb=2}");
        sorted.ForLogging().ShouldBe("{Count=2, Items=a=1\nb=2}");
        concurrent.ForLogging().ShouldBe("{Count=1, Items=x=42}");
        readOnly.ForLogging().ShouldBe("{Count=2, Items=a=1\nb=2}");
        hashtable.ForLogging().ShouldBe("{Count=1, Items=k=v}");
        dictAsObj.ForLogging().ShouldBe("{Count=2, Items=a=1\nb=2}");
    }

    [Test]
    public void ForLogging_CollectionSubclassesWithForLogging_UseInstanceMethodAsObject()
    {
        object list = new LoggableList { "secret" };
        object dict = new LoggableDictionary { ["password"] = "hunter2" };

        list.ForLogging().ShouldBe("redacted-list");
        dict.ForLogging().ShouldBe("redacted-dict");
    }

    [Test]
    public void ForLogging_SelfReferentialCollectionsAsObject_DoNotStackOverflow()
    {
        var list = new List<object>();
        list.Add(list);
        ((object)list).ForLogging().ShouldNotBeNull();

        var dict = new Dictionary<string, object>();
        dict["self"] = dict;
        ((object)dict).ForLogging().ShouldNotBeNull();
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

    class LoggableList : List<string>, ILoggable
    {
        public object ForLogging() => "redacted-list";
    }

    class LoggableDictionary : Dictionary<string, string>, ILoggable
    {
        public object ForLogging() => "redacted-dict";
    }
}

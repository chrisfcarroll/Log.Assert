using System.Collections.Concurrent;

// Deliberately does NOT import Log.Assert.Formatting / Serilog.Assert.Formatting
#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class ForLoggingExtensionsTests
{
    // ── ILoggable (including explicit interface implementation) ─────────

    [Test]
    public void ForLogging_ExplicitILoggable_WorksWithoutFormattingNamespace()
    {
        var obj = new ExplicitLoggable();
        obj.ForLogging().ShouldBe("from-explicit-interface");

        ExplicitLoggable? nullObj = null;
        nullObj.ForLogging().ShouldBeNull();
    }

    // ── IList<T> / List<T> / array ──────────────────────────────────────

    [Test]
    public void ForLogging_List_NoArgs_FormatsItems()
    {
        var list = new List<int> { 1, 2, 3 };
        list.ForLogging().ShouldBe("{Count=3, Items=1\n2\n3}");
    }

    [Test]
    public void ForLogging_IList_NoArgs_FormatsItems()
    {
        IList<int> list = new List<int> { 1, 2, 3 };
        list.ForLogging().ShouldBe("{Count=3, Items=1\n2\n3}");
    }

    [Test]
    public void ForLogging_Array_FormatsItems()
    {
        var arr = new[] { "a", "b", "c" };
        arr.ForLogging().ShouldBe("{Count=3, Items=a\nb\nc}");
        arr.ForLogging(2).ShouldBe("{Count=3, Items=a\nb}");
        arr.ForLogging(s => s.ToUpperInvariant(), 2).ShouldBe("{Count=3, Items=A\nB}");
    }

    [Test]
    public void ForLogging_List_TruncatesAtDefaultNineItems()
    {
        var list = Enumerable.Range(1, 12).ToList();
        list.ForLogging().ShouldBe("{Count=12, Items=1\n2\n3\n4\n5\n6\n7\n8\n9}");
    }

    [Test]
    public void ForLogging_List_WithMaxItems_Truncates()
    {
        var list = new List<int> { 1, 2, 3, 4 };
        list.ForLogging(2).ShouldBe("{Count=4, Items=1\n2}");
        ((IList<int>)list).ForLogging(maxItemsToShow: 2).ShouldBe("{Count=4, Items=1\n2}");
    }

    [Test]
    public void ForLogging_List_WithZeroOrNegativeMaxItems_ShowsNoItems()
    {
        var list = new List<int> { 1, 2 };
        list.ForLogging(0).ShouldBe("{Count=2, Items=}");
        list.ForLogging(-5).ShouldBe("{Count=2, Items=}");
    }

    [Test]
    public void ForLogging_List_Empty_FormatsZeroCount()
    {
        new List<int>().ForLogging().ShouldBe("{Count=0, Items=}");
    }

    [Test]
    public void ForLogging_List_Null_ReturnsNull()
    {
        List<int>? list = null;
        IList<int>? ilist = null;
        list.ForLogging().ShouldBeNull();
        list.ForLogging(5).ShouldBeNull();
        list.ForLogging(x => x).ShouldBeNull();
        ilist.ForLogging().ShouldBeNull();
        ilist.ForLogging(5).ShouldBeNull();
        ilist.ForLogging(x => x).ShouldBeNull();
    }

    [Test]
    public void ForLogging_List_WithProjection_FormatsProjectedItems()
    {
        var list = new List<int> { 1, 2, 3 };
        list.ForLogging(x => x * 10).ShouldBe("{Count=3, Items=10\n20\n30}");
        list.ForLogging(x => x * 10, 2).ShouldBe("{Count=3, Items=10\n20}");
        ((IList<int>)list).ForLogging(x => $"#{x}", 2).ShouldBe("{Count=3, Items=#1\n#2}");
    }

    [Test]
    public void ForLogging_List_RespectsItemForLoggingAndThrowingToString()
    {
        var list = new List<object?> { new WithForLogging(), new ExplicitLoggable(), new ThrowingToString(), null };
        list.ForLogging().ShouldBe("{Count=4, Items=custom-output\nfrom-explicit-interface\n\n}");
    }

    [Test]
    public void ForLogging_ListSubclassWithForLogging_UsesInstanceMethod()
    {
        var list = new LoggableList { "secret" };
        list.ForLogging().ShouldBe("redacted-list");
        ((List<string>)list).ForLogging().ShouldBe("redacted-list");
        ((IList<string>)list).ForLogging().ShouldBe("redacted-list");
    }

    // ── IDictionary<K, V> / Dictionary<K, V> ────────────────────────────

    [Test]
    public void ForLogging_Dictionary_NoArgs_FormatsEntries()
    {
        var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        dict.ForLogging().ShouldBe("{Count=2, Items=a=1\nb=2}");
    }

    [Test]
    public void ForLogging_IDictionary_NoArgs_FormatsEntries()
    {
        IDictionary<string, int> dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        dict.ForLogging().ShouldBe("{Count=2, Items=a=1\nb=2}");
    }

    [Test]
    public void ForLogging_Dictionary_TruncatesAtDefaultNineItems()
    {
        var dict = Enumerable.Range(1, 12).ToDictionary(i => $"k{i}", i => i);
        var result = dict.ForLogging() as string;
        result.ShouldNotBeNull();
        result!.ShouldContain("{Count=12, Items=");
        result.Split('\n').Length.ShouldBe(9);
    }

    [Test]
    public void ForLogging_Dictionary_WithMaxItems_Truncates()
    {
        var sorted = new SortedDictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
        sorted.ForLogging().ShouldBe("{Count=3, Items=a=1\nb=2\nc=3}");
        sorted.ForLogging(2).ShouldBe("{Count=3, Items=a=1\nb=2}");
        ((IDictionary<string, int>)sorted).ForLogging(maxItemsToShow: 2).ShouldBe("{Count=3, Items=a=1\nb=2}");

        var concrete = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
        concrete.ForLogging(2).ShouldBe("{Count=3, Items=a=1\nb=2}");
    }

    [Test]
    public void ForLogging_Dictionary_WithZeroOrNegativeMaxItems_ShowsNoItems()
    {
        var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };
        dict.ForLogging(0).ShouldBe("{Count=2, Items=}");
        dict.ForLogging(-3).ShouldBe("{Count=2, Items=}");
    }

    [Test]
    public void ForLogging_Dictionary_Empty_FormatsZeroCount()
    {
        new Dictionary<string, int>().ForLogging().ShouldBe("{Count=0, Items=}");
    }

    [Test]
    public void ForLogging_Dictionary_Null_ReturnsNull()
    {
        Dictionary<string, int>? dict = null;
        IDictionary<string, int>? idict = null;
        dict.ForLogging().ShouldBeNull();
        dict.ForLogging(5).ShouldBeNull();
        dict.ForLogging(kv => kv.Key).ShouldBeNull();
        dict.ForLogging((k, v) => k).ShouldBeNull();
        idict.ForLogging().ShouldBeNull();
        idict.ForLogging(5).ShouldBeNull();
        idict.ForLogging(kv => kv.Key).ShouldBeNull();
        idict.ForLogging((k, v) => k).ShouldBeNull();
    }

    [Test]
    public void ForLogging_Dictionary_WithKeyValuePairProjection_FormatsProjectedEntries()
    {
        var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
        dict.ForLogging(kv => $"{kv.Key}:{kv.Value}").ShouldBe("{Count=3, Items=a:1\nb:2\nc:3}");
        dict.ForLogging(kv => kv.Key, 2).ShouldBe("{Count=3, Items=a\nb}");
        ((IDictionary<string, int>)dict).ForLogging(kv => kv.Value * 10, 2).ShouldBe("{Count=3, Items=10\n20}");
    }

    [Test]
    public void ForLogging_Dictionary_WithKeyValueProjection_FormatsProjectedEntries()
    {
        var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
        dict.ForLogging((k, v) => $"{k}->{v}").ShouldBe("{Count=3, Items=a->1\nb->2\nc->3}");
        dict.ForLogging((k, v) => $"{k}={v * 2}", 2).ShouldBe("{Count=3, Items=a=2\nb=4}");
        ((IDictionary<string, int>)dict).ForLogging((k, v) => $"{k}:{v}", 2).ShouldBe("{Count=3, Items=a:1\nb:2}");
    }

    [Test]
    public void ForLogging_ConcurrentDictionary_FormatsEntries()
    {
        var concurrent = new ConcurrentDictionary<string, int>();
        concurrent["x"] = 42;
        concurrent.ForLogging().ShouldBe("{Count=1, Items=x=42}");
        concurrent.ForLogging(1).ShouldBe("{Count=1, Items=x=42}");
        concurrent.ForLogging(kv => kv.Key).ShouldBe("{Count=1, Items=x}");
        concurrent.ForLogging((k, v) => $"{k}:{v}").ShouldBe("{Count=1, Items=x:42}");
    }

    [Test]
    public void ForLogging_Dictionary_RespectsValueForLoggingNullAndThrowingToString()
    {
        var dict = new Dictionary<string, object?>
        {
            ["loggable"] = new WithForLogging(),
            ["explicit"] = new ExplicitLoggable(),
            ["throws"] = new ThrowingToString(),
            ["empty"] = null
        };
        dict.ForLogging().ShouldBe("{Count=4, Items=loggable=custom-output\nexplicit=from-explicit-interface\nthrows=\nempty=}");
    }

    [Test]
    public void ForLogging_DictionarySubclassWithForLogging_UsesInstanceMethod()
    {
        var dict = new LoggableDictionary { ["password"] = "hunter2" };
        dict.ForLogging().ShouldBe("redacted-dict");
        ((Dictionary<string, string>)dict).ForLogging().ShouldBe("redacted-dict");
        ((IDictionary<string, string>)dict).ForLogging().ShouldBe("redacted-dict");
    }

    [Test]
    public void ForLogging_SelfReferentialCollections_DoNotStackOverflow()
    {
        var list = new List<object>();
        list.Add(list);
        list.ForLogging().ShouldNotBeNull();

        var dict = new Dictionary<string, object>();
        dict["self"] = dict;
        dict.ForLogging().ShouldNotBeNull();
    }

    class WithForLogging
    {
        public object ForLogging() => "custom-output";
    }

    class ExplicitLoggable : ILoggable
    {
        object ILoggable.ForLogging() => "from-explicit-interface";
    }

    class ThrowingToString
    {
        public override string ToString() => throw new InvalidOperationException("boom");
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

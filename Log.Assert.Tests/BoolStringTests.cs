#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class BoolStringTests
{
    // ── Implicit conversions ─────────────────────────────────────────────

    [Test]
    public void ImplicitToBool_True_IsTrue()
    {
        BoolString bws = new BoolString(true, "");
        bool b = bws;

        b.ShouldBeTrue();
    }

    [Test]
    public void ImplicitToBool_False_IsFalse()
    {
        BoolString bws = new BoolString(false, "");
        bool b = bws;

        b.ShouldBeFalse();
    }

    [Test]
    public void ImplicitFromBool_True_AsBoolIsTrue()
    {
        BoolString bws = true;

        bws.AsBool.ShouldBeTrue();
    }

    [Test]
    public void ImplicitFromBool_False_AsBoolIsFalse()
    {
        BoolString bws = false;

        bws.AsBool.ShouldBeFalse();
    }

    [Test]
    public void ImplicitToString_ReturnsAsString()
    {
        var bws = new BoolString(true, "hello");
        string s = bws;

        s.ShouldBe("hello");
    }

    // ── ToString ─────────────────────────────────────────────────────────

    [Test]
    public void ToString_WithMessage_Is_String()
    {
        var bws = new BoolString(true, "everything ok");

        bws.ToString().ShouldBe("everything ok");
    }

    [Test]
    public void ToString_WithEmptyMessage_ReturnsEmpty()
    {
        var bws = new BoolString(false, "");

        bws.ToString().ShouldBe("");
    }

    // ── Equals ───────────────────────────────────────────────────────────

    [Test]
    public void Equals_SameValueAndMessage_IsTrue()
    {
        var a = new BoolString(true, "msg");
        var b = new BoolString(true, "msg");

        a.Equals(b).ShouldBeTrue();
    }

    [Test]
    public void Equals_DifferentMessage_IsFalse()
    {
        var a = new BoolString(true, "msg1");
        var b = new BoolString(true, "msg2");

        a.Equals(b).ShouldBeFalse();
    }

    [Test]
    public void Equals_DifferentValue_IsFalse()
    {
        var a = new BoolString(true, "msg");
        var b = new BoolString(false, "msg");

        a.Equals(b).ShouldBeFalse();
    }

    [Test]
    public void Equals_Bool_TrueWhenValueMatches()
    {
        var bws = new BoolString(true, "msg");

        bws.Equals(true).ShouldBeTrue();
        bws.Equals(false).ShouldBeFalse();
    }

    // ── Equality operators ───────────────────────────────────────────────

    [Test]
    public void EqualityOperator_TwoBoolWithString_EqualWhenSame()
    {
        var a = new BoolString(true, "msg");
        var b = new BoolString(true, "msg");

        (a == b).ShouldBeTrue();
        (a != b).ShouldBeFalse();
    }

    [Test]
    public void EqualityOperator_BoolWithStringAndBool_TrueWhenValueMatches()
    {
        var bws = new BoolString(true, "msg");

        (bws == true).ShouldBeTrue();
        (bws != false).ShouldBeTrue();
        (true == bws).ShouldBeTrue();
        (false != bws).ShouldBeTrue();
    }
}

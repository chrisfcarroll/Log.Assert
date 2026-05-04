#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class StateLabelIfHelpfulTests
{
    [Test]
    public void ReturnsEmpty_WhenNull()
    {
        LogAssert.StateLabelIfHelpful("action", null).ShouldBe("");
    }

    [Test]
    public void ReturnsEmpty_WhenEmpty()
    {
        LogAssert.StateLabelIfHelpful("action", "").ShouldBe("");
    }

    [Test]
    public void ReturnsEmpty_WhenSameAsAction()
    {
        LogAssert.StateLabelIfHelpful("DoStuff", "DoStuff").ShouldBe("");
    }

    [Test]
    public void ReturnsEmpty_WhenEndsWithForLogging()
    {
        LogAssert.StateLabelIfHelpful("action", "obj.ForLogging()").ShouldBe("");
    }

    [Test]
    public void ReturnsNameWithColon_WhenHelpful()
    {
        LogAssert.StateLabelIfHelpful("action", "userId").ShouldBe("userId=");
    }

    [Test]
    public void ReturnsEmpty_WhenHelpfulInformationIsStringMatchingTrimmedLabel()
    {
        LogAssert.StateLabelIfHelpful("action", "\"Comment\"", "Comment").ShouldBe("");
    }

    [Test]
    public void ReturnsLabel_WhenHelpfulInformationIsStringNotMatchingLabel()
    {
        LogAssert.StateLabelIfHelpful("action", "\"myLabel\"", "different").ShouldBe("myLabel=");
    }
}

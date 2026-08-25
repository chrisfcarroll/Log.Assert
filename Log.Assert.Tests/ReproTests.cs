#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class ReproTests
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
    public void MeWarning_WithExplicitLabel_ShouldUseLabel()
    {
        string state = "my state value";
        log.MeWarning(state, "label");

        TestContext.Out.WriteLine($"MESSAGE: {logged.Last.Message}");
        TestContext.Out.WriteLine($"PROPS: {string.Join(", ", (logged.Last.Properties ?? new()).Select(kv => $"{kv.Key}={kv.Value}"))}");

        logged.Last.Message.ShouldContain("label=my state value");
    }
}
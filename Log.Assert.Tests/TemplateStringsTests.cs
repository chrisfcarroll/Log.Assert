#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

[TestFixture]
public class TemplateStringsTests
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
    public void PackageDefault_IsAsDocumented()
    {
#if EXTENSIONS_LOGGING
        TemplateStrings.Me.ShouldBe(TemplateStrings.Defaults.Me);
        TemplateStrings.Exception.ShouldBe(TemplateStrings.Defaults.Exception);
        TemplateStrings.ConditionalNot.ShouldBe(TemplateStrings.Defaults.ConditionalNot);
        TemplateStrings.ConditionalNotWithLine.ShouldBe(TemplateStrings.Defaults.ConditionalNotWithLine);
#elif SERILOG
        TemplateStrings.Me.ShouldBe(TemplateStrings.DefaultsHintedToDestructureState.Me);
        TemplateStrings.Exception.ShouldBe(TemplateStrings.DefaultsHintedToDestructureState.Exception);
        TemplateStrings.ConditionalNot.ShouldBe(TemplateStrings.DefaultsHintedToDestructureState.ConditionalNot);
        TemplateStrings.ConditionalNotWithLine.ShouldBe(TemplateStrings.DefaultsHintedToDestructureState.ConditionalNotWithLine);
#endif
    }

    [Test]
    public void UseDestructureHintedDefaultMessageTemplates_SetsAtState()
    {
        TemplateStrings.UseDestructureHintedDefaultMessageTemplates();

        TemplateStrings.Me.ShouldContain("{@State}");
        TemplateStrings.ConditionalNot.ShouldContain("{@State}");
        TemplateStrings.ConditionalNotWithLine.ShouldContain("{@State}");
        TemplateStrings.ExceptionConditional.ShouldContain("{@State}");
    }

    [Test]
    public void UseDefaults_SetsPlainState()
    {
        TemplateStrings.UseDestructureHintedDefaultMessageTemplates();
        TemplateStrings.UseDefaults();

        TemplateStrings.Me.ShouldBe(TemplateStrings.Defaults.Me);
        TemplateStrings.ConditionalNot.ShouldBe(TemplateStrings.Defaults.ConditionalNot);
        TemplateStrings.ConditionalNotWithLine.ShouldBe(TemplateStrings.Defaults.ConditionalNotWithLine);
        TemplateStrings.ExceptionConditional.ShouldBe(TemplateStrings.Defaults.ExceptionConditional);
    }

    [Test]
    public void UseDefaults_OverwritesCustomTemplate()
    {
        TemplateStrings.Me = "{MethodName}({Title}{Info})";
        TemplateStrings.UseDefaults();

        TemplateStrings.Me.ShouldBe(TemplateStrings.Defaults.Me);
    }

    [Test]
    public void UseDefaultsHinted_AnonymousType_HintsEachProperty()
    {
        TemplateStrings.UseDestructureHintedDefaultMessageTemplates();

        log.If(true, new { UserId = 42 });

#if EXTENSIONS_LOGGING
        // MEL's own providers keep the @ in the property name
        logged.Last.Properties!["@UserId"].ShouldBe(42);
#elif SERILOG
        logged.Last.Properties!["UserId"].ShouldBe(42);
#endif
    }

    [Test]
    public void UseDefaults_AnonymousType_DoesNotHintProperties()
    {
        TemplateStrings.UseDefaults();

        log.If(true, new { UserId = 42 });

        logged.Last.Properties!["UserId"].ShouldBe(42);
    }

#if EXTENSIONS_LOGGING
    [Test]
    public void UseDefaultsHinted_Mel_PassesObjectAsAtState()
    {
        TemplateStrings.UseDestructureHintedDefaultMessageTemplates();
        var options = new PlainOptions();

        log.If(true, options, label: "options");

        ReferenceEquals(logged.Last.Properties!["@State"], options).ShouldBeTrue();
    }
#elif SERILOG
    [Test]
    public void UseDefaults_Serilog_LogsToStringNotDestructured()
    {
        TemplateStrings.UseDefaults();

        log.If(true, new PlainOptions(), label: "options");

        logged.Last.Properties!["State"].ShouldBe(new PlainOptions().ToString());
    }
#endif

    [Test]
    public void InvalidAssignment_NullOrTooLong_IsIgnored()
    {
        var original = TemplateStrings.Me;

        TemplateStrings.Me = null!;
        TemplateStrings.Me.ShouldBe(original);

        TemplateStrings.Me = new string('x', 401);
        TemplateStrings.Me.ShouldBe(original);
    }

#if SERILOG
    [Test]
    public void InvalidAssignment_OnSerilog_LogsErrorToGlobalLogger()
    {
        var previous = Serilog.Log.Logger;
        var capture = new TestLogger();
        try
        {
            Serilog.Log.Logger = capture.Log;

            TemplateStrings.Me = null!;
            TemplateStrings.Conditional = new string('x', 401);

            capture.Entries.ShouldHaveCount(2);
            capture.Entries[0].Level.ShouldBe(LogLevel.Error);
            capture.Entries[0].Message.ShouldContain("Me");
            capture.Entries[1].Level.ShouldBe(LogLevel.Error);
            capture.Entries[1].Message.ShouldContain("Conditional");
        }
        finally
        {
            Serilog.Log.Logger = previous;
        }
    }
#endif

    class PlainOptions
    {
        public string Name { get; set; } = "opt";
    }
}

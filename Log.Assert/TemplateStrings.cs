#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// The structured log message templates used by Log.Assert methods.
///
/// <p>To use different templates, overwrite these properties with your own strings.
/// Logged arguments will be matched to structured logging Properties in the normal
/// left-to-right manner used by both extensions.logging and Serilog.</p>
///
/// <p>Examine the constant strings in <see cref="TemplateStrings.Defaults"/> to see in what order the
/// arguments are expected.</p>
///
/// <p>Log.Assert uses <see cref="Defaults"/>. Serilog.Assert uses <see cref="DefaultsHintedToDestructureState"/>,
/// which have <c>{@State}</c> in place of <c>{State}</c>. Switch with <see cref="UseDefaults"/> and
/// <see cref="UseDestructureHintedDefaultMessageTemplates"/>.</p>
///
/// <h3>Property names logged by the default templates</h3>
///
/// <b>All <c>Log.Assert</c> methods</b>
/// <list type="table">
/// <item>
/// <term>Action</term><description>The method or member name being logged.</description>
/// </item>
/// <item>
/// <term>State</term><description>The additional helpful state</description>
/// </item>
/// <item>
/// <term>Label</term><description>A description of the additional helpful state.</description>
/// </item>
/// </list>
/// <b>Assert(), Precondition(), Postcondition()</b>
/// <list type="table">
/// <item>
/// <term>Assertion</term><description>The literal code of the boolean being asserted.</description>
/// </item>
/// </list>
/// <b>AssertNotNull, AssertNotNullOrEmpty, etc.</b>
/// <list type="table">
/// <item>
/// <term>Subject</term><description>The literal code of the object being asserted as Null, Not Null, etc.</description>
/// </item>
/// </list>
/// <b>log.If(), log.IfNot() methods</b>
/// <list type="table">
/// <item>
/// <term>Condition</term><description>The literal code of the boolean condition being tested</description>
/// </item>
/// </list>
/// <b>Debug, Trace, and Verbose methods</b>
/// <list type="table">
/// <item>
/// <term>Line</term><description>The caller source line number.</description>
/// </item>
/// </list>
/// </summary>
public static class TemplateStrings
{
    internal static string me = Defaults.Me;
    internal static string meWithLine = Defaults.MeWithLine;
    internal static string exception = Defaults.Exception;

    internal static string assertionFailed = Defaults.AssertionFailed;
    internal static string assertionNotNullFailed = Defaults.AssertionNotNullFailed;
    internal static string assertionNotNullOrEmptyFailed = Defaults.AssertionNotNullOrEmptyFailed;
    internal static string assertionNotNullOrWhitespaceFailed = Defaults.AssertionNotNullOrWhitespaceFailed;

    internal static string preconditionFailed = Defaults.PreconditionFailed;
    internal static string preconditionNotNullFailed = Defaults.PreconditionNotNullFailed;
    internal static string preconditionNotNullOrEmptyFailed = Defaults.PreconditionNotNullOrEmptyFailed;
    internal static string preconditionNotNullOrWhitespaceFailed = Defaults.PreconditionNotNullOrWhitespaceFailed;

    internal static string postconditionFailed = Defaults.PostconditionFailed;
    internal static string postconditionNotNullFailed = Defaults.PostconditionNotNullFailed;
    internal static string postconditionNotNullOrEmptyFailed = Defaults.PostconditionNotNullOrEmptyFailed;
    internal static string postconditionNotNullOrWhitespaceFailed = Defaults.PostconditionNotNullOrWhitespaceFailed;

    internal static string conditional = Defaults.Conditional;
    internal static string conditionalWithLine = Defaults.ConditionalWithLine;
    internal static string conditionalNot = Defaults.ConditionalNot;
    internal static string conditionalNotWithLine = Defaults.ConditionalNotWithLine;
    internal static string exceptionConditional = Defaults.ExceptionConditional;

#if SERILOG
    static TemplateStrings() => UseDestructureHintedDefaultMessageTemplates();
#endif

    /// <summary>
    /// Set all templates to <see cref="Defaults"/>, which log usefulState as <c>{State}</c>.
    /// This is the default for Log.Assert. Overwrites any templates you have set.
    /// </summary>
    public static void UseDefaults()
    {
        me = Defaults.Me;
        meWithLine = Defaults.MeWithLine;
        exception = Defaults.Exception;
        assertionFailed = Defaults.AssertionFailed;
        assertionNotNullFailed = Defaults.AssertionNotNullFailed;
        assertionNotNullOrEmptyFailed = Defaults.AssertionNotNullOrEmptyFailed;
        assertionNotNullOrWhitespaceFailed = Defaults.AssertionNotNullOrWhitespaceFailed;
        preconditionFailed = Defaults.PreconditionFailed;
        preconditionNotNullFailed = Defaults.PreconditionNotNullFailed;
        preconditionNotNullOrEmptyFailed = Defaults.PreconditionNotNullOrEmptyFailed;
        preconditionNotNullOrWhitespaceFailed = Defaults.PreconditionNotNullOrWhitespaceFailed;
        postconditionFailed = Defaults.PostconditionFailed;
        postconditionNotNullFailed = Defaults.PostconditionNotNullFailed;
        postconditionNotNullOrEmptyFailed = Defaults.PostconditionNotNullOrEmptyFailed;
        postconditionNotNullOrWhitespaceFailed = Defaults.PostconditionNotNullOrWhitespaceFailed;
        conditional = Defaults.Conditional;
        conditionalWithLine = Defaults.ConditionalWithLine;
        conditionalNot = Defaults.ConditionalNot;
        conditionalNotWithLine = Defaults.ConditionalNotWithLine;
        exceptionConditional = Defaults.ExceptionConditional;
    }

    /// <summary>
    /// Set all templates to <see cref="DefaultsHintedToDestructureState"/>, which log usefulState as
    /// <c>{@State}</c>, and anonymous object properties as <c>{@Property}</c>. The <c>@</c> hints to
    /// providers such as Serilog and NLog that they should destructure the state into its properties.
    /// Call this once at startup if you use Log.Assert with Serilog or NLog as the provider.
    /// This is the default for Serilog.Assert. Overwrites any templates you have set.
    /// </summary>
    public static void UseDestructureHintedDefaultMessageTemplates()
    {
        me = DefaultsHintedToDestructureState.Me;
        meWithLine = DefaultsHintedToDestructureState.MeWithLine;
        exception = DefaultsHintedToDestructureState.Exception;
        assertionFailed = DefaultsHintedToDestructureState.AssertionFailed;
        assertionNotNullFailed = DefaultsHintedToDestructureState.AssertionNotNullFailed;
        assertionNotNullOrEmptyFailed = DefaultsHintedToDestructureState.AssertionNotNullOrEmptyFailed;
        assertionNotNullOrWhitespaceFailed = DefaultsHintedToDestructureState.AssertionNotNullOrWhitespaceFailed;
        preconditionFailed = DefaultsHintedToDestructureState.PreconditionFailed;
        preconditionNotNullFailed = DefaultsHintedToDestructureState.PreconditionNotNullFailed;
        preconditionNotNullOrEmptyFailed = DefaultsHintedToDestructureState.PreconditionNotNullOrEmptyFailed;
        preconditionNotNullOrWhitespaceFailed = DefaultsHintedToDestructureState.PreconditionNotNullOrWhitespaceFailed;
        postconditionFailed = DefaultsHintedToDestructureState.PostconditionFailed;
        postconditionNotNullFailed = DefaultsHintedToDestructureState.PostconditionNotNullFailed;
        postconditionNotNullOrEmptyFailed = DefaultsHintedToDestructureState.PostconditionNotNullOrEmptyFailed;
        postconditionNotNullOrWhitespaceFailed = DefaultsHintedToDestructureState.PostconditionNotNullOrWhitespaceFailed;
        conditional = DefaultsHintedToDestructureState.Conditional;
        conditionalWithLine = DefaultsHintedToDestructureState.ConditionalWithLine;
        conditionalNot = DefaultsHintedToDestructureState.ConditionalNot;
        conditionalNotWithLine = DefaultsHintedToDestructureState.ConditionalNotWithLine;
        exceptionConditional = DefaultsHintedToDestructureState.ExceptionConditional;
    }

    static void SetTemplate(ref string field, string? value, [CallerMemberName] string propertyName = "")
    {
        if (value is { Length: <= 400 })
        {
            field = value;
            return;
        }
#if SERILOG
        Serilog.Log.Logger.Error(
            "TemplateStrings.{PropertyName} rejected invalid template (must be non-null and <= 400 characters).",
            propertyName);
#endif
    }

    /// <summary>
    /// <p>Used by <see cref="LogMe.Me"/>, <see cref="LogMe.MeWarn"/>, <see cref="LogMe.MeError"/>,
    /// <c>MeCritical()</c>/<c>MeFatal()</c>.</p>
    /// <p>Default: <c>{Action}({Label}{State})</c> — expects 3 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string Me { get => me; set => SetTemplate(ref me, value); }

    /// <summary>
    /// <p>Used by <see cref="LogMe.MeDebug"/>, <c>MeTrace()</c>, <c>MeVerbose()</c>.</p>
    /// <p>Default: <c>{Action}:{Line}({Label}{State})</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string MeWithLine { get => meWithLine; set => SetTemplate(ref meWithLine, value); }

    /// <summary>
    /// <p>Used by <see cref="LogException.Exception"/>, <see cref="LogException.ExceptionThenThrow"/>,
    /// <c>CriticalExceptionThenThrow()</c>/<c>FatalExceptionThenThrow()</c>,
    /// <c>CriticalExceptionThenExitProcessWithCode()</c>/<c>FatalExceptionThenExitProcessWithCode()</c>.</p>
    /// <p>Default: <c>{Action}({Label}{State})</c> — expects 3 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string Exception { get => exception; set => SetTemplate(ref exception, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.Assert"/>.</p>
    /// <p>Default: <c>{Action}:Assertion Failed:{Assertion}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string AssertionFailed { get => assertionFailed; set => SetTemplate(ref assertionFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.AssertNotNull{T}(ILogger, T, object, string, string, string)"/>.</p>
    /// <p>Default: <c>{Action}:Assertion Not Null Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string AssertionNotNullFailed { get => assertionNotNullFailed; set => SetTemplate(ref assertionNotNullFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.AssertNotNullOrEmpty(ILogger, string, object, string, string, string)"/>.</p>
    /// <p>Default: <c>{Action}:Assertion Not Null Or Empty Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string AssertionNotNullOrEmptyFailed { get => assertionNotNullOrEmptyFailed; set => SetTemplate(ref assertionNotNullOrEmptyFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.AssertNotNullOrWhitespace(ILogger, string, object, string, string, string)"/>.</p>
    /// <p>Default: <c>{Action}:Assertion Not Null Or Whitespace Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string AssertionNotNullOrWhitespaceFailed { get => assertionNotNullOrWhitespaceFailed; set => SetTemplate(ref assertionNotNullOrWhitespaceFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.Precondition"/>.</p>
    /// <p>Default: <c>{Action}:Precondition Failed:{Assertion}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string PreconditionFailed { get => preconditionFailed; set => SetTemplate(ref preconditionFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PreconditionNotNull{T}(ILogger, T, object, string, string, string)"/>.</p>
    /// <p>Default: <c>{Action}:Precondition Not Null Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string PreconditionNotNullFailed { get => preconditionNotNullFailed; set => SetTemplate(ref preconditionNotNullFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PreconditionNotNullOrEmpty(ILogger, string, object, string, string, string)"/>.</p>
    /// <p>Default: <c>{Action}:Precondition Not Null Or Empty Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string PreconditionNotNullOrEmptyFailed { get => preconditionNotNullOrEmptyFailed; set => SetTemplate(ref preconditionNotNullOrEmptyFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PreconditionNotNullOrWhitespace(ILogger, string, object, string, string, string)"/>.</p>
    /// <p>Default: <c>{Action}:Precondition Not Null Or Whitespace Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string PreconditionNotNullOrWhitespaceFailed { get => preconditionNotNullOrWhitespaceFailed; set => SetTemplate(ref preconditionNotNullOrWhitespaceFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.Postcondition"/>.</p>
    /// <p>Default: <c>{Action}:Postcondition Failed:{Assertion}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string PostconditionFailed { get => postconditionFailed; set => SetTemplate(ref postconditionFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PostconditionNotNull{T}(ILogger, T, object, string, string, string)"/>.</p>
    /// <p>Default: <c>{Action}:Postcondition Not Null Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string PostconditionNotNullFailed { get => postconditionNotNullFailed; set => SetTemplate(ref postconditionNotNullFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PostconditionNotNullOrEmpty(ILogger, string, object, string, string, string)"/>.</p>
    /// <p>Default: <c>{Action}:Postcondition Not Null Or Empty Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string PostconditionNotNullOrEmptyFailed { get => postconditionNotNullOrEmptyFailed; set => SetTemplate(ref postconditionNotNullOrEmptyFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PostconditionNotNullOrWhitespace(ILogger, string, object, string, string, string)"/>.</p>
    /// <p>Default: <c>{Action}:Postcondition Not Null Or Whitespace Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string PostconditionNotNullOrWhitespaceFailed { get => postconditionNotNullOrWhitespaceFailed; set => SetTemplate(ref postconditionNotNullOrWhitespaceFailed, value); }

    /// <summary>
    /// <p>Used by <see cref="LogIf.If"/>, <c>InformationIf()</c>, <c>WarnIf()</c>,
    /// <c>ErrorIf()</c>, <c>CriticalIf()</c>/<c>FatalIf()</c>.</p>
    /// <p>Default: <c>{Action}:{Condition}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string Conditional { get => conditional; set => SetTemplate(ref conditional, value); }

    /// <summary>
    /// <p>Used by <see cref="LogIf.DebugIf"/>, <c>TraceIf()</c>/<c>VerboseIf()</c>.</p>
    /// <p>Default: <c>{Action}:{Line}:{Condition}:{Label}{State}</c> — expects 5 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string ConditionalWithLine { get => conditionalWithLine; set => SetTemplate(ref conditionalWithLine, value); }

    /// <summary>
    /// <p>Used by <see cref="LogIfNot.IfNot"/>, <c>InformationIfNot()</c>, <c>WarnIfNot()</c>,
    /// <c>ErrorIfNot()</c>, <c>CriticalIfNot()</c>/<c>FatalIfNot()</c>.</p>
    /// <p>Default: <c>{Action}:!({Condition}):{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string ConditionalNot { get => conditionalNot; set => SetTemplate(ref conditionalNot, value); }

    /// <summary>
    /// <p>Used by <see cref="LogIfNot.DebugIfNot"/>, <c>TraceIfNot()</c>/<c>VerboseIfNot()</c>.</p>
    /// <p>Default: <c>{Action}:{Line}:!({Condition}):{Label}{State}</c> — expects 5 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string ConditionalNotWithLine { get => conditionalNotWithLine; set => SetTemplate(ref conditionalNotWithLine, value); }

    /// <summary>
    /// <p>Used by <see cref="LogException.ExceptionIf"/>, <see cref="LogException.ExceptionThenThrowIf"/>.</p>
    /// <p>Default: <c>{Action}:Condition Failed:{Condition}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters is ignored (and logged as an Error in Serilog.Assert).</p>
    /// </summary>
    public static string ExceptionConditional { get => exceptionConditional; set => SetTemplate(ref exceptionConditional, value); }

    /// <summary>
    /// The default structured log message templates used by Log.Assert methods.
    /// </summary>
    /// <seealso cref="TemplateStrings"/>
    #pragma warning disable CS1591 // constant names are self-documenting
    public static class Defaults
    {
        // ReSharper disable MemberHidesStaticFromOuterClass
        public const string Me = "{Action}({Label}{State})";
        public const string MeWithLine = "{Action}:{Line}({Label}{State})";
        public const string Exception = "{Action}({Label}{State})";

        public const string AssertionFailed = "{Action}:Assertion Failed:{Assertion}:{Label}{State}";
        public const string AssertionNotNullFailed = "{Action}:Assertion Not Null Failed:{Subject}:{Label}{State}";
        public const string AssertionNotNullOrEmptyFailed = "{Action}:Assertion Not Null Or Empty Failed:{Subject}:{Label}{State}";
        public const string AssertionNotNullOrWhitespaceFailed = "{Action}:Assertion Not Null Or Whitespace Failed:{Subject}:{Label}{State}";

        public const string PreconditionFailed = "{Action}:Precondition Failed:{Assertion}:{Label}{State}";
        public const string PreconditionNotNullFailed = "{Action}:Precondition Not Null Failed:{Subject}:{Label}{State}";
        public const string PreconditionNotNullOrEmptyFailed = "{Action}:Precondition Not Null Or Empty Failed:{Subject}:{Label}{State}";
        public const string PreconditionNotNullOrWhitespaceFailed = "{Action}:Precondition Not Null Or Whitespace Failed:{Subject}:{Label}{State}";

        public const string PostconditionFailed = "{Action}:Postcondition Failed:{Assertion}:{Label}{State}";
        public const string PostconditionNotNullFailed = "{Action}:Postcondition Not Null Failed:{Subject}:{Label}{State}";
        public const string PostconditionNotNullOrEmptyFailed = "{Action}:Postcondition Not Null Or Empty Failed:{Subject}:{Label}{State}";
        public const string PostconditionNotNullOrWhitespaceFailed = "{Action}:Postcondition Not Null Or Whitespace Failed:{Subject}:{Label}{State}";

        public const string Conditional = "{Action}:{Condition}:{Label}{State}";
        public const string ConditionalWithLine = "{Action}:{Line}:{Condition}:{Label}{State}";
        public const string ConditionalNot = "{Action}:!({Condition}):{Label}{State}";
        public const string ConditionalNotWithLine = "{Action}:{Line}:!({Condition}):{Label}{State}";
        public const string ExceptionConditional = "{Action}:Condition Failed:{Condition}:{Label}{State}";
        // ReSharper restore MemberHidesStaticFromOuterClass
    }

    /// <summary>
    /// The same templates as <see cref="Defaults"/> but with <c>{@State}</c> in place of <c>{State}</c>.
    /// The <c>@</c> hints to providers such as Serilog and NLog that they should destructure the
    /// state into its properties, instead of logging its ToString().
    /// </summary>
    /// <seealso cref="UseDestructureHintedDefaultMessageTemplates"/>
    public static class DefaultsHintedToDestructureState
    {
        // ReSharper disable MemberHidesStaticFromOuterClass
        public const string Me = "{Action}({Label}{@State})";
        public const string MeWithLine = "{Action}:{Line}({Label}{@State})";
        public const string Exception = "{Action}({Label}{@State})";

        public const string AssertionFailed = "{Action}:Assertion Failed:{Assertion}:{Label}{@State}";
        public const string AssertionNotNullFailed = "{Action}:Assertion Not Null Failed:{Subject}:{Label}{@State}";
        public const string AssertionNotNullOrEmptyFailed = "{Action}:Assertion Not Null Or Empty Failed:{Subject}:{Label}{@State}";
        public const string AssertionNotNullOrWhitespaceFailed = "{Action}:Assertion Not Null Or Whitespace Failed:{Subject}:{Label}{@State}";

        public const string PreconditionFailed = "{Action}:Precondition Failed:{Assertion}:{Label}{@State}";
        public const string PreconditionNotNullFailed = "{Action}:Precondition Not Null Failed:{Subject}:{Label}{@State}";
        public const string PreconditionNotNullOrEmptyFailed = "{Action}:Precondition Not Null Or Empty Failed:{Subject}:{Label}{@State}";
        public const string PreconditionNotNullOrWhitespaceFailed = "{Action}:Precondition Not Null Or Whitespace Failed:{Subject}:{Label}{@State}";

        public const string PostconditionFailed = "{Action}:Postcondition Failed:{Assertion}:{Label}{@State}";
        public const string PostconditionNotNullFailed = "{Action}:Postcondition Not Null Failed:{Subject}:{Label}{@State}";
        public const string PostconditionNotNullOrEmptyFailed = "{Action}:Postcondition Not Null Or Empty Failed:{Subject}:{Label}{@State}";
        public const string PostconditionNotNullOrWhitespaceFailed = "{Action}:Postcondition Not Null Or Whitespace Failed:{Subject}:{Label}{@State}";

        public const string Conditional = "{Action}:{Condition}:{Label}{@State}";
        public const string ConditionalWithLine = "{Action}:{Line}:{Condition}:{Label}{@State}";
        public const string ConditionalNot = "{Action}:!({Condition}):{Label}{@State}";
        public const string ConditionalNotWithLine = "{Action}:{Line}:!({Condition}):{Label}{@State}";
        public const string ExceptionConditional = "{Action}:Condition Failed:{Condition}:{Label}{@State}";
        // ReSharper restore MemberHidesStaticFromOuterClass
    }
    #pragma warning restore CS1591
}

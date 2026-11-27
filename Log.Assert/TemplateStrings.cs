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
/// <see cref="UseDefaultsHintedToDestructureState"/>.</p>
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
    internal static string exception = Defaults.MeException;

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
    internal static string exceptionConditional = Defaults.ExceptionConditional;

#if SERILOG
    static TemplateStrings() => UseDefaultsHintedToDestructureState();
#endif

    /// <summary>
    /// Set all templates to <see cref="Defaults"/>, which log usefulState as <c>{State}</c>.
    /// This is the default for Log.Assert. Overwrites any templates you have set.
    /// </summary>
    public static void UseDefaults()
    {
        me = Defaults.Me;
        meWithLine = Defaults.MeWithLine;
        exception = Defaults.MeException;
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
        exceptionConditional = Defaults.ExceptionConditional;
    }

    /// <summary>
    /// Set all templates to <see cref="DefaultsHintedToDestructureState"/>, which log usefulState as
    /// <c>{@State}</c>, and anonymous object properties as <c>{@Property}</c>. The <c>@</c> hints to
    /// providers such as Serilog and NLog that they should destructure the state into its properties.
    /// Call this once at startup if you use Log.Assert with Serilog or NLog as the provider.
    /// This is the default for Serilog.Assert. Overwrites any templates you have set.
    /// </summary>
    public static void UseDefaultsHintedToDestructureState()
    {
        me = DefaultsHintedToDestructureState.Me;
        meWithLine = DefaultsHintedToDestructureState.MeWithLine;
        exception = DefaultsHintedToDestructureState.MeException;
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
        exceptionConditional = DefaultsHintedToDestructureState.ExceptionConditional;
    }

    /// <summary>
    /// <p>Used by <see cref="LogMe.Me"/>, <see cref="LogMe.MeWarning"/>, <see cref="LogMe.MeError"/>,
    /// <c>MeCritical()</c>/<c>MeFatal()</c>.</p>
    /// <p>Default: <c>{Action}({Label}{State})</c> — expects 3 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string Me { get => me; set { if (value is { Length: <= 400 }) me = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogMe.MeDebug"/>, <c>MeTrace()</c>, <c>MeVerbose()</c>.</p>
    /// <p>Default: <c>{Action}:{Line}({Label}{State})</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string MeWithLine { get => meWithLine; set { if (value is { Length: <= 400 }) meWithLine = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogException.Exception"/>, <see cref="LogException.ExceptionAndThrow"/>,
    /// <c>CriticalThenThrow()</c>/<c>FatalThenThrow()</c>,
    /// <c>CriticalExceptionThenExitProcessWithCode()</c>/<c>FatalExceptionThenExitProcessWithCode()</c>.</p>
    /// <p>Default: <c>{Action}({Label}{State})</c> — expects 3 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string Exception { get => exception; set { if (value is { Length: <= 400 }) exception = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.Assert"/>.</p>
    /// <p>Default: <c>{Action}:Assertion Failed:{Assertion}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string AssertionFailed { get => assertionFailed; set { if (value is { Length: <= 400 }) assertionFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.AssertNotNull{T}"/>.</p>
    /// <p>Default: <c>{Action}:Assertion Not Null Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string AssertionNotNullFailed { get => assertionNotNullFailed; set { if (value is { Length: <= 400 }) assertionNotNullFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.AssertNotNullOrEmpty"/>.</p>
    /// <p>Default: <c>{Action}:Assertion Not Null Or Empty Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string AssertionNotNullOrEmptyFailed { get => assertionNotNullOrEmptyFailed; set { if (value is { Length: <= 400 }) assertionNotNullOrEmptyFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.AssertNotNullOrWhitespace"/>.</p>
    /// <p>Default: <c>{Action}:Assertion Not Null Or Whitespace Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string AssertionNotNullOrWhitespaceFailed { get => assertionNotNullOrWhitespaceFailed; set { if (value is { Length: <= 400 }) assertionNotNullOrWhitespaceFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.Precondition"/>.</p>
    /// <p>Default: <c>{Action}:Precondition Failed:{Assertion}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string PreconditionFailed { get => preconditionFailed; set { if (value is { Length: <= 400 }) preconditionFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PreconditionNotNull{T}"/>.</p>
    /// <p>Default: <c>{Action}:Precondition Not Null Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string PreconditionNotNullFailed { get => preconditionNotNullFailed; set { if (value is { Length: <= 400 }) preconditionNotNullFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PreconditionNotNullOrEmpty"/>.</p>
    /// <p>Default: <c>{Action}:Precondition Not Null Or Empty Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string PreconditionNotNullOrEmptyFailed { get => preconditionNotNullOrEmptyFailed; set { if (value is { Length: <= 400 }) preconditionNotNullOrEmptyFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PreconditionNotNullOrWhitespace"/>.</p>
    /// <p>Default: <c>{Action}:Precondition Not Null Or Whitespace Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string PreconditionNotNullOrWhitespaceFailed { get => preconditionNotNullOrWhitespaceFailed; set { if (value is { Length: <= 400 }) preconditionNotNullOrWhitespaceFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.Postcondition"/>.</p>
    /// <p>Default: <c>{Action}:Postcondition Failed:{Assertion}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string PostconditionFailed { get => postconditionFailed; set { if (value is { Length: <= 400 }) postconditionFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PostconditionNotNull{T}"/>.</p>
    /// <p>Default: <c>{Action}:Postcondition Not Null Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string PostconditionNotNullFailed { get => postconditionNotNullFailed; set { if (value is { Length: <= 400 }) postconditionNotNullFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PostconditionNotNullOrEmpty"/>.</p>
    /// <p>Default: <c>{Action}:Postcondition Not Null Or Empty Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string PostconditionNotNullOrEmptyFailed { get => postconditionNotNullOrEmptyFailed; set { if (value is { Length: <= 400 }) postconditionNotNullOrEmptyFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PostconditionNotNullOrWhitespace"/>.</p>
    /// <p>Default: <c>{Action}:Postcondition Not Null Or Whitespace Failed:{Subject}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string PostconditionNotNullOrWhitespaceFailed { get => postconditionNotNullOrWhitespaceFailed; set { if (value is { Length: <= 400 }) postconditionNotNullOrWhitespaceFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogIf.If"/>, <c>InformationIf()</c>, <c>WarnIf()</c>,
    /// <c>ErrorIf()</c>, <c>CriticalIf()</c>/<c>FatalIf()</c>,
    /// <see cref="LogIfNot.IfNot"/>, <c>InformationIfNot()</c>, <c>WarnIfNot()</c>,
    /// <c>ErrorIfNot()</c>, <c>CriticalIfNot()</c>/<c>FatalIfNot()</c>.</p>
    /// <p>Default: <c>{Action}:{Condition}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string Conditional { get => conditional; set { if (value is { Length: <= 400 }) conditional = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogIf.DebugIf"/>, <c>TraceIf()</c>/<c>VerboseIf()</c>,
    /// <see cref="LogIfNot.DebugIfNot"/>, <c>TraceIfNot()</c>/<c>VerboseIfNot()</c>.</p>
    /// <p>Default: <c>{Action}:{Line}:{Condition}:{Label}{State}</c> — expects 5 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string ConditionalWithLine { get => conditionalWithLine; set { if (value is { Length: <= 400 }) conditionalWithLine = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogException.ExceptionIf"/>, <see cref="LogException.ExceptionAndThrowIf"/>.</p>
    /// <p>Default: <c>{Action}:Condition Failed:{Condition}:{Label}{State}</c> — expects 4 properties.</p>
    /// <p>Setting to null or longer than 400 characters will be silently ignored.</p>
    /// </summary>
    public static string ExceptionConditional { get => exceptionConditional; set { if (value is { Length: <= 400 }) exceptionConditional = value; } }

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
        public const string MeException = "{Action}({Label}{State})";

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
        public const string ExceptionConditional = "{Action}:Condition Failed:{Condition}:{Label}{State}";
        // ReSharper restore MemberHidesStaticFromOuterClass
    }

    /// <summary>
    /// The same templates as <see cref="Defaults"/> but with <c>{@State}</c> in place of <c>{State}</c>.
    /// The <c>@</c> hints to providers such as Serilog and NLog that they should destructure the
    /// state into its properties, instead of logging its ToString().
    /// </summary>
    /// <seealso cref="UseDefaultsHintedToDestructureState"/>
    public static class DefaultsHintedToDestructureState
    {
        // ReSharper disable MemberHidesStaticFromOuterClass
        public const string Me = "{Action}({Label}{@State})";
        public const string MeWithLine = "{Action}:{Line}({Label}{@State})";
        public const string MeException = "{Action}({Label}{@State})";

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
        public const string ExceptionConditional = "{Action}:Condition Failed:{Condition}:{Label}{@State}";
        // ReSharper restore MemberHidesStaticFromOuterClass
    }
    #pragma warning restore CS1591
}

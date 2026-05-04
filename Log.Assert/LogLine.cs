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
/// <p>Examine the constant strings in <see cref="LogLine.Defaults"/> to see in what order the
/// arguments are expected.</p>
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
/// </summary>
public static class LogLine
{
    internal static string me = Defaults.Me;
    internal static string meWithLine = Defaults.MeWithLine;
    internal static string meException = Defaults.MeException;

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

    /// <summary>
    /// <p>Used by <see cref="LogMe.Me"/>.</p>
    /// <p>This template should use 3 properties. The default names from left to right are: Action, Label, @State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string Me { get => me; set { if (value is { Length: <= 255 }) me = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogMe.MeDebug"/>, <c>MeTrace()</c>, <c>MeVerbose()</c>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Line, Label, @State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string MeWithLine { get => meWithLine; set { if (value is { Length: <= 255 }) meWithLine = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogMe.MeException"/>, <see cref="LogMe.MeExceptionThenThrow"/>,
    /// <c>MeCriticalExceptionThenExitProcessWithCode()</c>, <c>MeFatalExceptionThenExitProcessWithCode()</c>.</p>
    /// <p>This template should use 3 properties. The default names from left to right are: Action, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string MeException { get => meException; set { if (value is { Length: <= 255 }) meException = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.Assert"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Assertion, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string AssertionFailed { get => assertionFailed; set { if (value is { Length: <= 255 }) assertionFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.AssertNotNull{T}"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Subject, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string AssertionNotNullFailed { get => assertionNotNullFailed; set { if (value is { Length: <= 255 }) assertionNotNullFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.AssertNotNullOrEmpty"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Subject, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string AssertionNotNullOrEmptyFailed { get => assertionNotNullOrEmptyFailed; set { if (value is { Length: <= 255 }) assertionNotNullOrEmptyFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.AssertNotNullOrWhitespace"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Subject, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string AssertionNotNullOrWhitespaceFailed { get => assertionNotNullOrWhitespaceFailed; set { if (value is { Length: <= 255 }) assertionNotNullOrWhitespaceFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.Precondition"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Assertion, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string PreconditionFailed { get => preconditionFailed; set { if (value is { Length: <= 255 }) preconditionFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PreconditionNotNull{T}"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Subject, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string PreconditionNotNullFailed { get => preconditionNotNullFailed; set { if (value is { Length: <= 255 }) preconditionNotNullFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PreconditionNotNullOrEmpty"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Subject, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string PreconditionNotNullOrEmptyFailed { get => preconditionNotNullOrEmptyFailed; set { if (value is { Length: <= 255 }) preconditionNotNullOrEmptyFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PreconditionNotNullOrWhitespace"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Subject, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string PreconditionNotNullOrWhitespaceFailed { get => preconditionNotNullOrWhitespaceFailed; set { if (value is { Length: <= 255 }) preconditionNotNullOrWhitespaceFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.Postcondition"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Assertion, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string PostconditionFailed { get => postconditionFailed; set { if (value is { Length: <= 255 }) postconditionFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PostconditionNotNull{T}"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Subject, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string PostconditionNotNullFailed { get => postconditionNotNullFailed; set { if (value is { Length: <= 255 }) postconditionNotNullFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PostconditionNotNullOrEmpty"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Subject, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string PostconditionNotNullOrEmptyFailed { get => postconditionNotNullOrEmptyFailed; set { if (value is { Length: <= 255 }) postconditionNotNullOrEmptyFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogAssert.PostconditionNotNullOrWhitespace"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Subject, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string PostconditionNotNullOrWhitespaceFailed { get => postconditionNotNullOrWhitespaceFailed; set { if (value is { Length: <= 255 }) postconditionNotNullOrWhitespaceFailed = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogConditionally.If"/>, <c>InformationIf()</c>, <c>WarnIf()</c>,
    /// <c>ErrorIf()</c>, <c>CriticalIf()</c>/<c>FatalIf()</c>,
    /// <see cref="LogIfNot.IfNot"/>, <c>InformationIfNot()</c>, <c>WarnIfNot()</c>,
    /// <c>ErrorIfNot()</c>, <c>CriticalIfNot()</c>/<c>FatalIfNot()</c>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Condition, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string Conditional { get => conditional; set { if (value is { Length: <= 255 }) conditional = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogConditionally.DebugIf"/>, <c>TraceIf()</c>/<c>VerboseIf()</c>,
    /// <see cref="LogIfNot.DebugIfNot"/>, <c>TraceIfNot()</c>/<c>VerboseIfNot()</c>.</p>
    /// <p>This template should use 5 properties. The default names from left to right are: Action, Line, Condition, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string ConditionalWithLine { get => conditionalWithLine; set { if (value is { Length: <= 255 }) conditionalWithLine = value; } }

    /// <summary>
    /// <p>Used by <see cref="LogException.ExceptionIf"/>, <see cref="LogException.ExceptionAndThrowIf"/>.</p>
    /// <p>This template should use 4 properties. The default names from left to right are: Action, Condition, Label, State.</p>
    /// <p>Setting this property to null or to a string longer than 255 will be silently ignored.</p>
    /// </summary>
    public static string ExceptionConditional { get => exceptionConditional; set { if (value is { Length: <= 255 }) exceptionConditional = value; } }


    /// <summary>
    /// The default structured log message templates used by Log.Assert methods.
    /// </summary>
    /// <seealso cref="LogLine"/>
    #pragma warning disable CS1591 // constant names are self-documenting
    public static class Defaults
    {
        public const string Me = "{Action}({Label}{@State})";
        public const string MeWithLine = "{Action}:{Line}({Label}{@State})";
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
    }
}

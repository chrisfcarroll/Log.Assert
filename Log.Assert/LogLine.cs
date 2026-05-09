#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// The structured log message templates used by Log.Assert methods.
///
/// <p>To use different templates, overwrite these fields with your own strings.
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
#pragma warning disable CS1591 // field names are self-documenting
public static class LogLine
{
    public static string Me = Defaults.Me;
    public static string MeWithLine = Defaults.MeWithLine;
    public static string MeException = Defaults.MeException;

    public static string AssertionFailed = Defaults.AssertionFailed;
    public static string AssertionNotNullFailed = Defaults.AssertionNotNullFailed;
    public static string AssertionNotNullOrEmptyFailed = Defaults.AssertionNotNullOrEmptyFailed;
    public static string AssertionNotNullOrWhitespaceFailed = Defaults.AssertionNotNullOrWhitespaceFailed;

    public static string PreconditionFailed = Defaults.PreconditionFailed;
    public static string PreconditionNotNullFailed = Defaults.PreconditionNotNullFailed;
    public static string PreconditionNotNullOrEmptyFailed = Defaults.PreconditionNotNullOrEmptyFailed;
    public static string PreconditionNotNullOrWhitespaceFailed = Defaults.PreconditionNotNullOrWhitespaceFailed;

    public static string PostconditionFailed = Defaults.PostconditionFailed;
    public static string PostconditionNotNullFailed = Defaults.PostconditionNotNullFailed;
    public static string PostconditionNotNullOrEmptyFailed = Defaults.PostconditionNotNullOrEmptyFailed;
    public static string PostconditionNotNullOrWhitespaceFailed = Defaults.PostconditionNotNullOrWhitespaceFailed;

    public static string Conditional = Defaults.Conditional;
    public static string ConditionalWithLine = Defaults.ConditionalWithLine;
    public static string ExceptionConditional = Defaults.ExceptionConditional;


    /// <summary>
    /// The default structured log message templates used by Log.Assert methods.
    /// </summary>
    /// <seealso cref="LogLine"/>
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

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>Structured log message templates. Assign to override the defaults.</summary>
#pragma warning disable CS1591 // field names are self-documenting
public static class LogLine
{
    public static class Defaults
    {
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

        public const string Me = "{Action}({Label}{@State})";
        public const string MeWithLine = "{Action}:{Line}({Label}{@State})";
        public const string MeException = "{Action}({Label}{State})";

        public const string Conditional = "{Action}:{Condition}:{Label}{State}";
        public const string ConditionalWithLine = "{Action}:{Line}:{Condition}:{Label}{State}";

        public const string ExceptionConditional = "{Action}:Condition Failed:{Condition}:{Label}{State}";
    }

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

    public static string Me = Defaults.Me;
    public static string MeWithLine = Defaults.MeWithLine;
    public static string MeException = Defaults.MeException;

    public static string Conditional = Defaults.Conditional;
    public static string ConditionalWithLine = Defaults.ConditionalWithLine;

    public static string ExceptionConditional = Defaults.ExceptionConditional;
}

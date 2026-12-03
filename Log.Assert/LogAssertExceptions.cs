#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>Represents a failed assertion.</summary>
public class AssertionFailedException : Exception
{
    /// <summary>The source expression that failed the assertion, if captured.</summary>
    public string? Expression { get; }

    /// <summary>
    /// The value that failed the assertion, after applying <see cref="ILoggable.ForLogging"/>
    /// if the value defines one.
    /// </summary>
    public object? Value { get; }

    /// <summary>
    /// Initializes an assertion failure capturing the failing <paramref name="value"/>
    /// and its caller <paramref name="expression"/>.
    /// </summary>
    public AssertionFailedException(
        object? value,
        [CallerArgumentExpression(nameof(value))] string? expression = null,
        string? message = null)
        : this(BuildDetails("Assertion failed", value, expression, message)) { }

    private protected AssertionFailedException(FailureDetails details)
        : base(details.Message)
    {
        Expression = details.Expression;
        Value = details.Value;
    }

    private protected readonly struct FailureDetails
    {
        public string Message { get; }
        public string? Expression { get; }
        public object? Value { get; }

        public FailureDetails(string message, string? expression, object? value)
        {
            Message = message;
            Expression = expression;
            Value = value;
        }
    }

    private protected static FailureDetails BuildDetails(
        string kind,
        object? value,
        string? expression,
        string? customMessage,
        bool isNotNullFailure = false)
    {
        var sanitized = SanitizeValue(value);
        var message = customMessage ?? FormatDefaultMessage(kind, expression, sanitized, isNotNullFailure);
        return new FailureDetails(message, expression, sanitized);
    }

    static string FormatDefaultMessage(string kind, string? expression, object? sanitizedValue, bool isNotNullFailure)
    {
        if (isNotNullFailure && sanitizedValue is null)
            return string.IsNullOrEmpty(expression)
                ? $"{kind}: value is null."
                : $"{kind}: {expression} is null.";

        var formattedValue = FormatSanitizedValue(sanitizedValue);
        return string.IsNullOrEmpty(expression)
            ? $"{kind} (value: {formattedValue})."
            : $"{kind}: {expression} (value: {formattedValue}).";
    }

    internal static object? SanitizeValue(object? value)
    {
        if (value is null) return null;
        if (Formatting.LoggableState.TryInvokeInstanceForLogging(value, out var loggable)) return loggable;
        return value;
    }

    internal static string FormatValue(object? value)
        => FormatSanitizedValue(SanitizeValue(value));

    static string FormatSanitizedValue(object? sanitized)
    {
        if (sanitized is null) return "null";
        if (sanitized is string s) return $"\"{s}\"";
        try { return sanitized.ToString() ?? "null"; }
        catch { return sanitized.GetType().Name; }
    }
}

/// <summary>Represents a failed non-null assertion.</summary>
public class AssertionNotNullFailedException : AssertionFailedException
{
    /// <summary>
    /// Initializes a non-null assertion failure capturing the null <paramref name="value"/>
    /// and its caller <paramref name="expression"/>.
    /// </summary>
    public AssertionNotNullFailedException(
        object? value,
        [CallerArgumentExpression(nameof(value))] string? expression = null,
        string? message = null)
        : base(BuildDetails("Assertion failed", value, expression, message, isNotNullFailure: true)) { }
}

/// <summary>Represents a failed precondition.</summary>
public class PreconditionFailedException : AssertionFailedException
{
    /// <summary>
    /// Initializes a precondition failure capturing the failing <paramref name="value"/>
    /// and its caller <paramref name="expression"/>.
    /// </summary>
    public PreconditionFailedException(
        object? value,
        [CallerArgumentExpression(nameof(value))] string? expression = null,
        string? message = null)
        : base(BuildDetails("Precondition failed", value, expression, message)) { }
}

/// <summary>Represents a failed postcondition.</summary>
public class PostconditionFailedException : AssertionFailedException
{
    /// <summary>
    /// Initializes a postcondition failure capturing the failing <paramref name="value"/>
    /// and its caller <paramref name="expression"/>.
    /// </summary>
    public PostconditionFailedException(
        object? value,
        [CallerArgumentExpression(nameof(value))] string? expression = null,
        string? message = null)
        : base(BuildDetails("Postcondition failed", value, expression, message)) { }

    private protected PostconditionFailedException(FailureDetails details)
        : base(details) { }
}

/// <summary>Represents a failed non-null postcondition.</summary>
public class PostconditionNotNullFailedException : PostconditionFailedException
{
    /// <summary>
    /// Initializes a non-null postcondition failure capturing the null <paramref name="value"/>
    /// and its caller <paramref name="expression"/>.
    /// </summary>
    public PostconditionNotNullFailedException(
        object? value,
        [CallerArgumentExpression(nameof(value))] string? expression = null,
        string? message = null)
        : base(BuildDetails("Postcondition failed", value, expression, message, isNotNullFailure: true)) { }
}

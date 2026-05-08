#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

public static partial class LogAssert
{
    /// <summary>
    /// If <paramref name="label"/> is populated, and not the same as <paramref name="action"/>
    /// and not the same as <paramref name="subject"/>, then
    /// return it with quotes removed and appended with "=".
    /// If null, empty, or the same as <paramref name="action"/>, returns empty string.
    /// If <paramref name="subject"/> is a string and matches <paramref name="label"/>, returns empty string. Otherwise, returns <paramref name="label"/> with quotes removed and appended with "=".
    /// </summary>
    /// <param name="action">The method or member call being logged.</param>
    /// <param name="label">.</param>
    /// <param name="subject">The state to be described</param>
    /// <returns>
    /// <paramref name="label"/> if it is not null, empty, or the same as
    /// <paramref name="action"/>, otherwise empty string.
    /// </returns>
    internal static string StateLabelIfHelpful(string action,
                                               string? label,
                                               object? subject = null)
        => (label is null or ""
            || label.Trim('"') == action
            || label.EndsWith(".ToLoggableState()")
            || (subject is string s && label.Trim('"') == s)
            )
                ? ""
                : label.Trim('"') + "=";

    /// <summary>
    ///
    /// </summary>
    /// <param name="message"></param>
    /// <param name="args"></param>
    /// <returns>
    /// Messsage and args concatenated with comma, not actually formatted.
    /// </returns>
    internal static string PoorFormat(string message, object?[] args)
    {
        return args == null || args.Length==0
            ? message ?? ""
            : $"{message} args={string.Join(separator: ",", values: args.Select(a => a?.ToString()))}";
    }

    internal const string MessageThrew = "EnsureElseLogAndThrow threw during evaluation. {args}";
    internal const string MessageWasFalse = "EnsureElseLogAndThrow was false. {args}";
}

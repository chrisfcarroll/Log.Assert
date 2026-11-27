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
    {
        if (label is null or "" || label.EndsWith(".ForLogging()"))
            return "";

        var trimmed = UnwrapLiteralQuotes(label);
        if (trimmed == action || (subject is string s && trimmed == s))
            return "";

        return trimmed + "=";
    }

    static string UnwrapLiteralQuotes(string label)
    {
        if (label.Length >= 3 && label.StartsWith("@\"") && label.EndsWith("\""))
            return label.Substring(2, label.Length - 3).Replace("\"\"", "\"");
        return label.Trim('"');
    }
}

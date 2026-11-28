#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

public static partial class LogAssert
{
    /// <summary>
    /// If <paramref name="label"/> is populated, not the same as <paramref name="action"/>,
    /// not ending with <c>.ForLogging()</c>, and not a quoted string literal matching
    /// <paramref name="subject"/>, return it with surrounding quotes removed and appended with "=".
    /// Otherwise returns empty string.
    /// </summary>
    /// <param name="action">The method or member call being logged.</param>
    /// <param name="label">The caller argument expression or explicit label.</param>
    /// <param name="subject">The state to be described.</param>
    /// <returns>
    /// Formatted label ending with "=" when helpful, otherwise empty string.
    /// </returns>
    internal static string StateLabelIfHelpful(string action,
                                               string? label,
                                               object? subject = null)
    {
        if (label is null or "" || label.EndsWith(".ForLogging()"))
            return "";

        var isQuotedLiteral = TryUnwrapQuotedLiteral(label, out var unwrapped);
        if (unwrapped == action || (isQuotedLiteral && subject is string s && unwrapped == s))
            return "";

        return unwrapped + "=";
    }

    static bool TryUnwrapQuotedLiteral(string label, out string unwrapped)
    {
        if (label.Length >= 3 && label.StartsWith("@\"") && label.EndsWith("\""))
        {
            unwrapped = label.Substring(2, label.Length - 3).Replace("\"\"", "\"");
            return true;
        }
        if (label.Length >= 2 && label[0] == '"' && label[label.Length - 1] == '"')
        {
            unwrapped = label.Trim('"');
            return true;
        }
        unwrapped = label;
        return false;
    }
}

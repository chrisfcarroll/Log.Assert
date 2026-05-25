#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// ILogger extension methods for conditional logging when condition is false.
/// </summary>
public static class LogIfNot
{
    /// <summary>If <paramref name="condition"/> is false, log. Returns <paramref name="condition"/>.</summary>
    public static bool IfNot(this ILogger log,
                             bool condition,
                             object? usefulState = null,
                             [CallerArgumentExpression("usefulState")]
                             string? label = "",
                             LogLevel logLevel = LogLevel.Information,
                             [CallerArgumentExpression("condition")]
                             string? conditionExpression = "",
                             [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(logLevel)) return false;
        log.Write(logLevel,
                TemplateStrings.conditional,
                action,
                conditionExpression,
                LogAssert.StateLabelIfHelpful(action, label, usefulState),
                usefulState.ForLogging() ?? string.Empty);
        return false;
    }

    /// <summary>If <paramref name="condition"/> is false, log at Information.</summary>
    public static bool InformationIfNot(this ILogger log,
                                        bool condition,
                                        object? usefulState = null,
                                        [CallerArgumentExpression("usefulState")]
                                        string? label = "",
                                        [CallerArgumentExpression("condition")]
                                        string? conditionExpression = "",
                                        [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Information, conditionExpression, action);

    /// <summary>If <paramref name="condition"/> is false, log at Warning.</summary>
    public static bool WarnIfNot(this ILogger log,
                                 bool condition,
                                 object? usefulState = null,
                                 [CallerArgumentExpression("usefulState")]
                                 string? label = "",
                                 [CallerArgumentExpression("condition")]
                                 string? conditionExpression = "",
                                 [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Warning, conditionExpression, action);

    /// <summary>If <paramref name="condition"/> is false, log at Error.</summary>
    public static bool ErrorIfNot(this ILogger log,
                                  bool condition,
                                  object? usefulState = null,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  [CallerArgumentExpression("condition")]
                                  string? conditionExpression = "",
                                  [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Error, conditionExpression, action);

    /// <summary>If <paramref name="condition"/> is false, log at Debug.</summary>
    public static bool DebugIfNot(this ILogger log,
                                  bool condition,
                                  object? usefulState = null,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  [CallerArgumentExpression("condition")]
                                  string? conditionExpression = "",
                                  [CallerLineNumber] int line = 0,
                                  [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(LogLevel.Debug)) return false;
        log.Write(LogLevel.Debug,
                TemplateStrings.conditionalWithLine,
                action,
                line,
                conditionExpression,
                LogAssert.StateLabelIfHelpful(action, label, usefulState),
                usefulState.ForLogging() ?? string.Empty);
        return false;
    }

    #if EXTENSIONS_LOGGING
    /// <summary>If <paramref name="condition"/> is false, log at Trace.</summary>
    public static bool TraceIfNot(this ILogger log,
                                  bool condition,
                                  object? usefulState = null,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  [CallerArgumentExpression("condition")]
                                  string? conditionExpression = "",
                                  [CallerLineNumber] int line = 0,
                                  [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(LogLevel.Trace)) return false;
        log.Write(LogLevel.Trace,
                TemplateStrings.conditionalWithLine,
                action,
                line,
                conditionExpression,
                LogAssert.StateLabelIfHelpful(action, label, usefulState),
                usefulState.ForLogging() ?? string.Empty);
        return false;
    }

    /// <summary>If <paramref name="condition"/> is false, log at Critical.</summary>
    public static bool CriticalIfNot(this ILogger log,
                                     bool condition,
                                     object? usefulState = null,
                                     [CallerArgumentExpression("usefulState")]
                                     string? label = "",
                                     [CallerArgumentExpression("condition")]
                                     string? conditionExpression = "",
                                     [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Critical, conditionExpression, action);
    #elif SERILOG
    /// <summary>If <paramref name="condition"/> is false, log at Verbose.</summary>
    public static bool VerboseIfNot(this ILogger log,
                                    bool condition,
                                    object? usefulState = null,
                                    [CallerArgumentExpression("usefulState")]
                                    string? label = "",
                                    [CallerArgumentExpression("condition")]
                                    string? conditionExpression = "",
                                    [CallerLineNumber] int line = 0,
                                    [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(LogLevel.Verbose)) return false;
        log.Write(LogLevel.Verbose,
                TemplateStrings.conditionalWithLine,
                action,
                line,
                conditionExpression,
                LogAssert.StateLabelIfHelpful(action, label, usefulState),
                usefulState.ForLogging() ?? string.Empty);
        return false;
    }

    /// <summary>If <paramref name="condition"/> is false, log at Fatal.</summary>
    public static bool FatalIfNot(this ILogger log,
                                  bool condition,
                                  object? usefulState = null,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  [CallerArgumentExpression("condition")]
                                  string? conditionExpression = "",
                                  [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Fatal, conditionExpression, action);
    #endif
}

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
        log.WriteState(logLevel, TemplateStrings.conditionalNot,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, conditionExpression);
        return false;
    }

    /// <summary>If <paramref name="condition"/> is false, log typed state. Avoids boxing when true or disabled.</summary>
    public static bool IfNot<TState>(this ILogger log,
                                     bool condition,
                                     TState usefulState,
                                     [CallerArgumentExpression("usefulState")]
                                     string? label = "",
                                     LogLevel logLevel = LogLevel.Information,
                                     [CallerArgumentExpression("condition")]
                                     string? conditionExpression = "",
                                     [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(logLevel)) return false;
        object? boxed = usefulState;
        log.WriteState(logLevel, TemplateStrings.conditionalNot,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, conditionExpression);
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is false, lazily evaluate state and log.</summary>
    [OverloadResolutionPriority(1)]
    public static bool IfNot<TState>(this ILogger log,
                                     bool condition,
                                     Func<TState> usefulState,
                                     [CallerArgumentExpression("usefulState")]
                                     string? label = "",
                                     LogLevel logLevel = LogLevel.Information,
                                     [CallerArgumentExpression("condition")]
                                     string? conditionExpression = "",
                                     [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(logLevel)) return false;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(logLevel, TemplateStrings.conditionalNot,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, conditionExpression);
        return false;
    }
#endif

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

    /// <summary>If <paramref name="condition"/> is false, log typed state at Information. Avoids boxing when true or disabled.</summary>
    public static bool InformationIfNot<TState>(this ILogger log,
                                                bool condition,
                                                TState usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("condition")]
                                                string? conditionExpression = "",
                                                [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Information, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is false, lazily evaluate state and log at Information.</summary>
    [OverloadResolutionPriority(1)]
    public static bool InformationIfNot<TState>(this ILogger log,
                                                bool condition,
                                                Func<TState> usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("condition")]
                                                string? conditionExpression = "",
                                                [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Information, conditionExpression, action);
#endif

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

    /// <summary>If <paramref name="condition"/> is false, log typed state at Warning. Avoids boxing when true or disabled.</summary>
    public static bool WarnIfNot<TState>(this ILogger log,
                                         bool condition,
                                         TState usefulState,
                                         [CallerArgumentExpression("usefulState")]
                                         string? label = "",
                                         [CallerArgumentExpression("condition")]
                                         string? conditionExpression = "",
                                         [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Warning, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is false, lazily evaluate state and log at Warning.</summary>
    [OverloadResolutionPriority(1)]
    public static bool WarnIfNot<TState>(this ILogger log,
                                         bool condition,
                                         Func<TState> usefulState,
                                         [CallerArgumentExpression("usefulState")]
                                         string? label = "",
                                         [CallerArgumentExpression("condition")]
                                         string? conditionExpression = "",
                                         [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Warning, conditionExpression, action);
#endif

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

    /// <summary>If <paramref name="condition"/> is false, log typed state at Error. Avoids boxing when true or disabled.</summary>
    public static bool ErrorIfNot<TState>(this ILogger log,
                                          bool condition,
                                          TState usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Error, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is false, lazily evaluate state and log at Error.</summary>
    [OverloadResolutionPriority(1)]
    public static bool ErrorIfNot<TState>(this ILogger log,
                                          bool condition,
                                          Func<TState> usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Error, conditionExpression, action);
#endif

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
        log.WriteState(LogLevel.Debug, TemplateStrings.conditionalNotWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line, conditionExpression);
        return false;
    }

    /// <summary>If <paramref name="condition"/> is false, log typed state at Debug with line number. Avoids boxing when true or disabled.</summary>
    public static bool DebugIfNot<TState>(this ILogger log,
                                          bool condition,
                                          TState usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerLineNumber] int line = 0,
                                          [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(LogLevel.Debug)) return false;
        object? boxed = usefulState;
        log.WriteState(LogLevel.Debug, TemplateStrings.conditionalNotWithLine,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, line, conditionExpression);
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is false, lazily evaluate state and log at Debug with line number.</summary>
    [OverloadResolutionPriority(1)]
    public static bool DebugIfNot<TState>(this ILogger log,
                                          bool condition,
                                          Func<TState> usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerLineNumber] int line = 0,
                                          [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(LogLevel.Debug)) return false;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Debug, TemplateStrings.conditionalNotWithLine,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, line, conditionExpression);
        return false;
    }
#endif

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
        log.WriteState(LogLevel.Trace, TemplateStrings.conditionalNotWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line, conditionExpression);
        return false;
    }

    /// <summary>If <paramref name="condition"/> is false, log typed state at Trace with line number. Avoids boxing when true or disabled.</summary>
    public static bool TraceIfNot<TState>(this ILogger log,
                                          bool condition,
                                          TState usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerLineNumber] int line = 0,
                                          [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(LogLevel.Trace)) return false;
        object? boxed = usefulState;
        log.WriteState(LogLevel.Trace, TemplateStrings.conditionalNotWithLine,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, line, conditionExpression);
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is false, lazily evaluate state and log at Trace with line number.</summary>
    [OverloadResolutionPriority(1)]
    public static bool TraceIfNot<TState>(this ILogger log,
                                          bool condition,
                                          Func<TState> usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerLineNumber] int line = 0,
                                          [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(LogLevel.Trace)) return false;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Trace, TemplateStrings.conditionalNotWithLine,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, line, conditionExpression);
        return false;
    }
#endif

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

    /// <summary>If <paramref name="condition"/> is false, log typed state at Critical. Avoids boxing when true or disabled.</summary>
    public static bool CriticalIfNot<TState>(this ILogger log,
                                             bool condition,
                                             TState usefulState,
                                             [CallerArgumentExpression("usefulState")]
                                             string? label = "",
                                             [CallerArgumentExpression("condition")]
                                             string? conditionExpression = "",
                                             [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Critical, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is false, lazily evaluate state and log at Critical.</summary>
    [OverloadResolutionPriority(1)]
    public static bool CriticalIfNot<TState>(this ILogger log,
                                             bool condition,
                                             Func<TState> usefulState,
                                             [CallerArgumentExpression("usefulState")]
                                             string? label = "",
                                             [CallerArgumentExpression("condition")]
                                             string? conditionExpression = "",
                                             [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Critical, conditionExpression, action);
#endif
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
        log.WriteState(LogLevel.Verbose, TemplateStrings.conditionalNotWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line, conditionExpression);
        return false;
    }

    /// <summary>If <paramref name="condition"/> is false, log typed state at Verbose with line number. Avoids boxing when true or disabled.</summary>
    public static bool VerboseIfNot<TState>(this ILogger log,
                                            bool condition,
                                            TState usefulState,
                                            [CallerArgumentExpression("usefulState")]
                                            string? label = "",
                                            [CallerArgumentExpression("condition")]
                                            string? conditionExpression = "",
                                            [CallerLineNumber] int line = 0,
                                            [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(LogLevel.Verbose)) return false;
        object? boxed = usefulState;
        log.WriteState(LogLevel.Verbose, TemplateStrings.conditionalNotWithLine,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, line, conditionExpression);
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is false, lazily evaluate state and log at Verbose with line number.</summary>
    [OverloadResolutionPriority(1)]
    public static bool VerboseIfNot<TState>(this ILogger log,
                                            bool condition,
                                            Func<TState> usefulState,
                                            [CallerArgumentExpression("usefulState")]
                                            string? label = "",
                                            [CallerArgumentExpression("condition")]
                                            string? conditionExpression = "",
                                            [CallerLineNumber] int line = 0,
                                            [CallerMemberName] string action = "")
    {
        if (condition) return true;
        if (!log.IsEnabled(LogLevel.Verbose)) return false;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Verbose, TemplateStrings.conditionalNotWithLine,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, line, conditionExpression);
        return false;
    }
#endif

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

    /// <summary>If <paramref name="condition"/> is false, log typed state at Fatal. Avoids boxing when true or disabled.</summary>
    public static bool FatalIfNot<TState>(this ILogger log,
                                          bool condition,
                                          TState usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Fatal, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is false, lazily evaluate state and log at Fatal.</summary>
    [OverloadResolutionPriority(1)]
    public static bool FatalIfNot<TState>(this ILogger log,
                                          bool condition,
                                          Func<TState> usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerMemberName] string action = "")
        => IfNot(log, condition, usefulState, label, LogLevel.Fatal, conditionExpression, action);
#endif
#endif
}

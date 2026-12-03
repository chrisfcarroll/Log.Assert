#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// ILogger extension methods for logging the current Method call.
/// </summary>
public static class LogMe
{
    /// <summary>Log the current member name, optionally with state, at <paramref name="logLevel"/>.</summary>
    public static void Me(this ILogger log,
                          object? usefulState = null,
                          [CallerArgumentExpression("usefulState")]
                          string? label = "",
                          LogLevel logLevel = LogLevel.Information,
                          [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(logLevel)) return;
        log.WriteState(logLevel, TemplateStrings.me,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action);
    }

    /// <summary>Log the current member name with typed state, avoiding boxing when <paramref name="logLevel"/> is disabled.</summary>
    public static void Me<TState>(this ILogger log,
                                  TState usefulState,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  LogLevel logLevel = LogLevel.Information,
                                  [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(logLevel)) return;
        object? boxed = usefulState;
        log.WriteState(logLevel, TemplateStrings.me,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action);
    }

#if NET9_0_OR_GREATER
    /// <summary>Log the current member name with lazily evaluated state, only invoked when <paramref name="logLevel"/> is enabled.</summary>
    [OverloadResolutionPriority(1)]
    public static void Me<TState>(this ILogger log,
                                  Func<TState> usefulState,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  LogLevel logLevel = LogLevel.Information,
                                  [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(logLevel)) return;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(logLevel, TemplateStrings.me,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action);
    }
#endif

    /// <summary>Log the current member name at Debug. Also logs line number.</summary>
    public static void MeDebug(this ILogger log,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = null,
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(LogLevel.Debug)) return;
        log.WriteState(LogLevel.Debug, TemplateStrings.meWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line);
    }

    /// <summary>Log the current member name at Debug with typed state, avoiding boxing when Debug is disabled.</summary>
    public static void MeDebug<TState>(this ILogger log,
                                       TState usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = null,
                                       [CallerLineNumber] int line = 0,
                                       [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(LogLevel.Debug)) return;
        object? boxed = usefulState;
        log.WriteState(LogLevel.Debug, TemplateStrings.meWithLine,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, line);
    }

#if NET9_0_OR_GREATER
    /// <summary>Log the current member name at Debug with lazily evaluated state, only invoked when Debug is enabled.</summary>
    [OverloadResolutionPriority(1)]
    public static void MeDebug<TState>(this ILogger log,
                                       Func<TState> usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = null,
                                       [CallerLineNumber] int line = 0,
                                       [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(LogLevel.Debug)) return;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Debug, TemplateStrings.meWithLine,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, line);
    }
#endif

#if EXTENSIONS_LOGGING
    /// <summary>Log the current member name at Trace. Also logs line number.</summary>
    public static void MeTrace(this ILogger log,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = null,
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(LogLevel.Trace)) return;
        log.WriteState(LogLevel.Trace, TemplateStrings.meWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line);
    }

    /// <summary>Log the current member name at Trace with typed state, avoiding boxing when Trace is disabled.</summary>
    public static void MeTrace<TState>(this ILogger log,
                                       TState usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = null,
                                       [CallerLineNumber] int line = 0,
                                       [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(LogLevel.Trace)) return;
        object? boxed = usefulState;
        log.WriteState(LogLevel.Trace, TemplateStrings.meWithLine,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, line);
    }

#if NET9_0_OR_GREATER
    /// <summary>Log the current member name at Trace with lazily evaluated state, only invoked when Trace is enabled.</summary>
    [OverloadResolutionPriority(1)]
    public static void MeTrace<TState>(this ILogger log,
                                       Func<TState> usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = null,
                                       [CallerLineNumber] int line = 0,
                                       [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(LogLevel.Trace)) return;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Trace, TemplateStrings.meWithLine,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, line);
    }
#endif
#elif SERILOG
    /// <summary>Log the current member name at Verbose. Also logs line number.</summary>
    public static void MeVerbose(this ILogger log,
                                 object? usefulState = null,
                                 [CallerArgumentExpression("usefulState")]
                                 string? label = null,
                                 [CallerLineNumber] int line = 0,
                                 [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(LogLevel.Verbose)) return;
        log.WriteState(LogLevel.Verbose, TemplateStrings.meWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line);
    }

    /// <summary>Log the current member name at Verbose with typed state, avoiding boxing when Verbose is disabled.</summary>
    public static void MeVerbose<TState>(this ILogger log,
                                         TState usefulState,
                                         [CallerArgumentExpression("usefulState")]
                                         string? label = null,
                                         [CallerLineNumber] int line = 0,
                                         [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(LogLevel.Verbose)) return;
        object? boxed = usefulState;
        log.WriteState(LogLevel.Verbose, TemplateStrings.meWithLine,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, line);
    }

#if NET9_0_OR_GREATER
    /// <summary>Log the current member name at Verbose with lazily evaluated state, only invoked when Verbose is enabled.</summary>
    [OverloadResolutionPriority(1)]
    public static void MeVerbose<TState>(this ILogger log,
                                         Func<TState> usefulState,
                                         [CallerArgumentExpression("usefulState")]
                                         string? label = null,
                                         [CallerLineNumber] int line = 0,
                                         [CallerMemberName] string action = "")
    {
        if (!log.IsEnabled(LogLevel.Verbose)) return;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Verbose, TemplateStrings.meWithLine,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, line);
    }
#endif
#endif

    /// <summary>Log the current member name at Warning.</summary>
    public static void MeWarn(this ILogger log,
                              object? usefulState = null,
                              [CallerArgumentExpression("usefulState")]
                              string? label = null,
                              [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Warning, action);

    /// <summary>Log the current member name at Warning with typed state, avoiding boxing when Warning is disabled.</summary>
    public static void MeWarn<TState>(this ILogger log,
                                      TState usefulState,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = null,
                                      [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Warning, action);

#if NET9_0_OR_GREATER
    /// <summary>Log the current member name at Warning with lazily evaluated state, only invoked when Warning is enabled.</summary>
    [OverloadResolutionPriority(1)]
    public static void MeWarn<TState>(this ILogger log,
                                      Func<TState> usefulState,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = null,
                                      [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Warning, action);
#endif

    /// <summary>Log the current member name at Error.</summary>
    public static void MeError(this ILogger log,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = null,
                               [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Error, action);

    /// <summary>Log the current member name at Error with typed state, avoiding boxing when Error is disabled.</summary>
    public static void MeError<TState>(this ILogger log,
                                       TState usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = null,
                                       [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Error, action);

#if NET9_0_OR_GREATER
    /// <summary>Log the current member name at Error with lazily evaluated state, only invoked when Error is enabled.</summary>
    [OverloadResolutionPriority(1)]
    public static void MeError<TState>(this ILogger log,
                                       Func<TState> usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = null,
                                       [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Error, action);
#endif

#if EXTENSIONS_LOGGING
    /// <summary>Log the current member name at Critical.</summary>
    public static void MeCritical(this ILogger log,
                                  object? usefulState = null,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = null,
                                  [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Critical, action);

    /// <summary>Log the current member name at Critical with typed state, avoiding boxing when Critical is disabled.</summary>
    public static void MeCritical<TState>(this ILogger log,
                                          TState usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = null,
                                          [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Critical, action);

#if NET9_0_OR_GREATER
    /// <summary>Log the current member name at Critical with lazily evaluated state, only invoked when Critical is enabled.</summary>
    [OverloadResolutionPriority(1)]
    public static void MeCritical<TState>(this ILogger log,
                                          Func<TState> usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = null,
                                          [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Critical, action);
#endif
#elif SERILOG
    /// <summary>Log the current member name at Fatal.</summary>
    public static void MeFatal(this ILogger log,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = null,
                               [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Fatal, action);

    /// <summary>Log the current member name at Fatal with typed state, avoiding boxing when Fatal is disabled.</summary>
    public static void MeFatal<TState>(this ILogger log,
                                       TState usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = null,
                                       [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Fatal, action);

#if NET9_0_OR_GREATER
    /// <summary>Log the current member name at Fatal with lazily evaluated state, only invoked when Fatal is enabled.</summary>
    [OverloadResolutionPriority(1)]
    public static void MeFatal<TState>(this ILogger log,
                                       Func<TState> usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = null,
                                       [CallerMemberName] string action = "")
        => Me(log, usefulState, label, LogLevel.Fatal, action);
#endif
#endif
}

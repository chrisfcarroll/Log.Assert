#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// ILogger extension methods for conditional logging.
/// </summary>
public static class LogIf
{
    /// <summary>If <paramref name="condition"/> is true, log at <paramref name="logLevel"/>. Either way, return <paramref name="condition"/>.</summary>
    public static bool If(this ILogger log,
                          bool condition,
                          object? usefulState = null,
                          [CallerArgumentExpression("usefulState")]
                          string? label = "",
                          LogLevel logLevel = LogLevel.Information,
                          [CallerArgumentExpression("condition")]
                          string? conditionExpression = "",
                          [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(logLevel)) return true;
        log.WriteState(logLevel, TemplateStrings.conditional,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, conditionExpression);
        return true;
    }

    /// <summary>If <paramref name="condition"/> is true, log typed state at <paramref name="logLevel"/>. Avoids boxing when false or disabled.</summary>
    public static bool If<TState>(this ILogger log,
                                  bool condition,
                                  TState usefulState,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  LogLevel logLevel = LogLevel.Information,
                                  [CallerArgumentExpression("condition")]
                                  string? conditionExpression = "",
                                  [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(logLevel)) return true;
        object? boxed = usefulState;
        log.WriteState(logLevel, TemplateStrings.conditional,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, conditionExpression);
        return true;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log at <paramref name="logLevel"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool If<TState>(this ILogger log,
                                  bool condition,
                                  Func<TState> usefulState,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  LogLevel logLevel = LogLevel.Information,
                                  [CallerArgumentExpression("condition")]
                                  string? conditionExpression = "",
                                  [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(logLevel)) return true;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(logLevel, TemplateStrings.conditional,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, conditionExpression);
        return true;
    }
#endif

    /// <summary>If <paramref name="condition"/> is true, log at <see cref="LogLevel.Information"/>. Either way, return <paramref name="condition"/>.</summary>
    public static bool InformationIf(this ILogger log,
                                     bool condition,
                                     object? usefulState = null,
                                     [CallerArgumentExpression("usefulState")]
                                     string? label = "",
                                     [CallerArgumentExpression("condition")]
                                     string? conditionExpression = "",
                                     [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Information, conditionExpression, action);

    /// <summary>If <paramref name="condition"/> is true, log typed state at <see cref="LogLevel.Information"/>. Avoids boxing when false or disabled.</summary>
    public static bool InformationIf<TState>(this ILogger log,
                                             bool condition,
                                             TState usefulState,
                                             [CallerArgumentExpression("usefulState")]
                                             string? label = "",
                                             [CallerArgumentExpression("condition")]
                                             string? conditionExpression = "",
                                             [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Information, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log at <see cref="LogLevel.Information"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool InformationIf<TState>(this ILogger log,
                                             bool condition,
                                             Func<TState> usefulState,
                                             [CallerArgumentExpression("usefulState")]
                                             string? label = "",
                                             [CallerArgumentExpression("condition")]
                                             string? conditionExpression = "",
                                             [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Information, conditionExpression, action);
#endif

    /// <summary>If <paramref name="condition"/> is true, log at <see cref="LogLevel.Warning"/>. Either way, return <paramref name="condition"/>.</summary>
    public static bool WarnIf(this ILogger log,
                              bool condition,
                              object? usefulState = null,
                              [CallerArgumentExpression("usefulState")]
                              string? label = "",
                              [CallerArgumentExpression("condition")]
                              string? conditionExpression = "",
                              [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Warning, conditionExpression, action);

    /// <summary>If <paramref name="condition"/> is true, log typed state at <see cref="LogLevel.Warning"/>. Avoids boxing when false or disabled.</summary>
    public static bool WarnIf<TState>(this ILogger log,
                                      bool condition,
                                      TState usefulState,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = "",
                                      [CallerArgumentExpression("condition")]
                                      string? conditionExpression = "",
                                      [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Warning, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log at <see cref="LogLevel.Warning"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool WarnIf<TState>(this ILogger log,
                                      bool condition,
                                      Func<TState> usefulState,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = "",
                                      [CallerArgumentExpression("condition")]
                                      string? conditionExpression = "",
                                      [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Warning, conditionExpression, action);
#endif

    /// <summary>If <paramref name="condition"/> is true, log at <see cref="LogLevel.Error"/>. Either way, return <paramref name="condition"/>.</summary>
    public static bool ErrorIf(this ILogger log,
                               bool condition,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = "",
                               [CallerArgumentExpression("condition")]
                               string? conditionExpression = "",
                               [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Error, conditionExpression, action);

    /// <summary>If <paramref name="condition"/> is true, log typed state at <see cref="LogLevel.Error"/>. Avoids boxing when false or disabled.</summary>
    public static bool ErrorIf<TState>(this ILogger log,
                                       bool condition,
                                       TState usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = "",
                                       [CallerArgumentExpression("condition")]
                                       string? conditionExpression = "",
                                       [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Error, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log at <see cref="LogLevel.Error"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool ErrorIf<TState>(this ILogger log,
                                       bool condition,
                                       Func<TState> usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = "",
                                       [CallerArgumentExpression("condition")]
                                       string? conditionExpression = "",
                                       [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Error, conditionExpression, action);
#endif

    /// <summary>If <paramref name="condition"/> is true, log at Debug. Also logs line number.</summary>
    public static bool DebugIf(this ILogger log,
                               bool condition,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = "",
                               [CallerArgumentExpression("condition")]
                               string? conditionExpression = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Debug)) return true;
        log.WriteState(LogLevel.Debug, TemplateStrings.conditionalWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line, conditionExpression);
        return true;
    }

    /// <summary>If <paramref name="condition"/> is true, log typed state at Debug with line number. Avoids boxing when false or disabled.</summary>
    public static bool DebugIf<TState>(this ILogger log,
                                       bool condition,
                                       TState usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = "",
                                       [CallerArgumentExpression("condition")]
                                       string? conditionExpression = "",
                                       [CallerLineNumber] int line = 0,
                                       [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Debug)) return true;
        object? boxed = usefulState;
        log.WriteState(LogLevel.Debug, TemplateStrings.conditionalWithLine,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, line, conditionExpression);
        return true;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log at Debug with line number.</summary>
    [OverloadResolutionPriority(1)]
    public static bool DebugIf<TState>(this ILogger log,
                                       bool condition,
                                       Func<TState> usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = "",
                                       [CallerArgumentExpression("condition")]
                                       string? conditionExpression = "",
                                       [CallerLineNumber] int line = 0,
                                       [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Debug)) return true;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Debug, TemplateStrings.conditionalWithLine,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, line, conditionExpression);
        return true;
    }
#endif

#if EXTENSIONS_LOGGING
    /// <summary>If <paramref name="condition"/> is true, log at Trace. Also logs line number.</summary>
    public static bool TraceIf(this ILogger log,
                               bool condition,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = "",
                               [CallerArgumentExpression("condition")]
                               string? conditionExpression = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Trace)) return true;
        log.WriteState(LogLevel.Trace, TemplateStrings.conditionalWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line, conditionExpression);
        return true;
    }

    /// <summary>If <paramref name="condition"/> is true, log typed state at Trace with line number. Avoids boxing when false or disabled.</summary>
    public static bool TraceIf<TState>(this ILogger log,
                                       bool condition,
                                       TState usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = "",
                                       [CallerArgumentExpression("condition")]
                                       string? conditionExpression = "",
                                       [CallerLineNumber] int line = 0,
                                       [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Trace)) return true;
        object? boxed = usefulState;
        log.WriteState(LogLevel.Trace, TemplateStrings.conditionalWithLine,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, line, conditionExpression);
        return true;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log at Trace with line number.</summary>
    [OverloadResolutionPriority(1)]
    public static bool TraceIf<TState>(this ILogger log,
                                       bool condition,
                                       Func<TState> usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = "",
                                       [CallerArgumentExpression("condition")]
                                       string? conditionExpression = "",
                                       [CallerLineNumber] int line = 0,
                                       [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Trace)) return true;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Trace, TemplateStrings.conditionalWithLine,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, line, conditionExpression);
        return true;
    }
#endif

    /// <summary>If <paramref name="condition"/> is true, log at <see cref="LogLevel.Critical"/>. Either way, return <paramref name="condition"/>.</summary>
    public static bool CriticalIf(this ILogger log,
                                  bool condition,
                                  object? usefulState = null,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  [CallerArgumentExpression("condition")]
                                  string? conditionExpression = "",
                                  [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Critical, conditionExpression, action);

    /// <summary>If <paramref name="condition"/> is true, log typed state at <see cref="LogLevel.Critical"/>. Avoids boxing when false or disabled.</summary>
    public static bool CriticalIf<TState>(this ILogger log,
                                          bool condition,
                                          TState usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Critical, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log at <see cref="LogLevel.Critical"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool CriticalIf<TState>(this ILogger log,
                                          bool condition,
                                          Func<TState> usefulState,
                                          [CallerArgumentExpression("usefulState")]
                                          string? label = "",
                                          [CallerArgumentExpression("condition")]
                                          string? conditionExpression = "",
                                          [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Critical, conditionExpression, action);
#endif
#elif SERILOG
    /// <summary>If <paramref name="condition"/> is true, log at Verbose. Also logs line number.</summary>
    public static bool VerboseIf(this ILogger log,
                                 bool condition,
                                 object? usefulState = null,
                                 [CallerArgumentExpression("usefulState")]
                                 string? label = "",
                                 [CallerArgumentExpression("condition")]
                                 string? conditionExpression = "",
                                 [CallerLineNumber] int line = 0,
                                 [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Verbose)) return true;
        log.WriteState(LogLevel.Verbose, TemplateStrings.conditionalWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line, conditionExpression);
        return true;
    }

    /// <summary>If <paramref name="condition"/> is true, log typed state at Verbose with line number. Avoids boxing when false or disabled.</summary>
    public static bool VerboseIf<TState>(this ILogger log,
                                         bool condition,
                                         TState usefulState,
                                         [CallerArgumentExpression("usefulState")]
                                         string? label = "",
                                         [CallerArgumentExpression("condition")]
                                         string? conditionExpression = "",
                                         [CallerLineNumber] int line = 0,
                                         [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Verbose)) return true;
        object? boxed = usefulState;
        log.WriteState(LogLevel.Verbose, TemplateStrings.conditionalWithLine,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, line, conditionExpression);
        return true;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log at Verbose with line number.</summary>
    [OverloadResolutionPriority(1)]
    public static bool VerboseIf<TState>(this ILogger log,
                                         bool condition,
                                         Func<TState> usefulState,
                                         [CallerArgumentExpression("usefulState")]
                                         string? label = "",
                                         [CallerArgumentExpression("condition")]
                                         string? conditionExpression = "",
                                         [CallerLineNumber] int line = 0,
                                         [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Verbose)) return true;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Verbose, TemplateStrings.conditionalWithLine,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, line, conditionExpression);
        return true;
    }
#endif

    /// <summary>If <paramref name="condition"/> is true, log at <see cref="LogLevel.Fatal"/>. Either way, return <paramref name="condition"/>.</summary>
    public static bool FatalIf(this ILogger log,
                               bool condition,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = "",
                               [CallerArgumentExpression("condition")]
                               string? conditionExpression = "",
                               [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Fatal, conditionExpression, action);

    /// <summary>If <paramref name="condition"/> is true, log typed state at <see cref="LogLevel.Fatal"/>. Avoids boxing when false or disabled.</summary>
    public static bool FatalIf<TState>(this ILogger log,
                                       bool condition,
                                       TState usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = "",
                                       [CallerArgumentExpression("condition")]
                                       string? conditionExpression = "",
                                       [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Fatal, conditionExpression, action);

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log at <see cref="LogLevel.Fatal"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool FatalIf<TState>(this ILogger log,
                                       bool condition,
                                       Func<TState> usefulState,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = "",
                                       [CallerArgumentExpression("condition")]
                                       string? conditionExpression = "",
                                       [CallerMemberName] string action = "")
        => If(log, condition, usefulState, label, LogLevel.Fatal, conditionExpression, action);
#endif
#endif
}

using System.Diagnostics.CodeAnalysis;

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
        if(!log.IsEnabled(logLevel)) return;
        log.WriteState(logLevel, TemplateStrings.me,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action);
    }

    /// <summary>Log the current member name at Debug. Also logs line number.</summary>
    public static void MeDebug(this ILogger log,
                                   object? usefulState = null,
                                   [CallerArgumentExpression("usefulState")]
                                   string? label = null,
                                   [CallerLineNumber] int line = 0,
                                   [CallerMemberName] string action = "")
    {
        if(!log.IsEnabled(LogLevel.Debug)) return;
        log.WriteState(LogLevel.Debug, TemplateStrings.meWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line);
    }

#if EXTENSIONS_LOGGING
    /// <summary>Log the current member name at Trace. Also logs line number.</summary>
    public static void MeTrace(this ILogger log,
                                   object? usefulState = null,
                                   [CallerArgumentExpression("usefulState")]
                                   string? label = null,
                                   [CallerLineNumber] int line = 0,
                                   [CallerMemberName] string action = "")
    {
        if(!log.IsEnabled(LogLevel.Trace)) return;
        log.WriteState(LogLevel.Trace, TemplateStrings.meWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line);
    }
#elif SERILOG
    /// <summary>Log the current member name at Verbose. Also logs line number.</summary>
    public static void MeVerbose(this ILogger log,
                                     object? usefulState = null,
                                     [CallerArgumentExpression("usefulState")]
                                     string? label = null,
                                     [CallerLineNumber] int line = 0,
                                     [CallerMemberName] string action = "")
    {
        if(!log.IsEnabled(LogLevel.Verbose)) return;
        log.WriteState(LogLevel.Verbose, TemplateStrings.meWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line);
    }
#endif

    /// <summary>Log the current member name at Warning.</summary>
    public static void MeWarning(this ILogger log,
                                     object? usefulState = null,
                                     [CallerArgumentExpression("usefulState")]
                                     string? label = null,
                                     [CallerMemberName] string action = "")
        => Me(log,
               usefulState,
               label,
               LogLevel.Warning,
               action);

    /// <summary>Log the current member name at Error.</summary>
    public static void MeError(this ILogger log,
                                   object? usefulState = null,
                                   [CallerArgumentExpression("usefulState")]
                                   string? label = null,
                                   [CallerMemberName] string action = "")
        => Me(log,
               usefulState,
               label,
               LogLevel.Error,
               action);

#if EXTENSIONS_LOGGING
    /// <summary>Log the current member name at Critical.</summary>
    public static void MeCritical(this ILogger log,
                                      object? usefulState = null,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = null,
                                      [CallerMemberName] string action = "")
        => Me(log,
               usefulState,
               label,
               LogLevel.Critical,
               action);
#elif SERILOG
    /// <summary>Log the current member name at Fatal.</summary>
    public static void MeFatal(this ILogger log,
                                   object? usefulState = null,
                                   [CallerArgumentExpression("usefulState")]
                                   string? label = null,
                                   [CallerMemberName] string action = "")
        => Me(log,
               usefulState,
               label,
               LogLevel.Fatal,
               action);
#endif
}

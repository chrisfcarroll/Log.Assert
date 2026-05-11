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
                              object? helpfulInformation = null,
                              [CallerArgumentExpression("helpfulInformation")]
                              string? label = "",
                              LogLevel logLevel = LogLevel.Information,
                              [CallerMemberName] string action = "")
    {
        if(!log.IsEnabled(logLevel)) return;
        log.Write(logLevel,
                TemplateStrings.me,
                action,
                LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                (helpfulInformation ?? "").ForLogging());
    }

    /// <summary>Log the current member name at Debug. Also logs line number.</summary>
    public static void MeDebug(this ILogger log,
                                   object? helpfulInformation = null,
                                   [CallerArgumentExpression("helpfulInformation")]
                                   string? label = null,
                                   [CallerMemberName] string action = "",
                                   [CallerLineNumber] int line = 0)
    {
        if(!log.IsEnabled(LogLevel.Debug)) return;
        log.Write(LogLevel.Debug,
                TemplateStrings.meWithLine,
                action,
                line,
                LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                (helpfulInformation ?? "").ForLogging());
    }

#if EXTENSIONS_LOGGING
    /// <summary>Log the current member name at Trace. Also logs line number.</summary>
    public static void MeTrace(this ILogger log,
                                   object? helpfulInformation = null,
                                   [CallerArgumentExpression("helpfulInformation")]
                                   string? label = null,
                                   [CallerMemberName] string action = "",
                                   [CallerLineNumber] int line = 0)
    {
        if(!log.IsEnabled(LogLevel.Trace)) return;
        log.Write(LogLevel.Trace,
                TemplateStrings.meWithLine,
                action,
                line,
                LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                (helpfulInformation ?? "").ForLogging());
    }
#elif SERILOG
    /// <summary>Log the current member name at Verbose. Also logs line number.</summary>
    public static void MeVerbose(this ILogger log,
                                     object? helpfulInformation = null,
                                     [CallerArgumentExpression("helpfulInformation")]
                                     string? label = null,
                                     [CallerMemberName] string action = "",
                                     [CallerLineNumber] int line = 0)
    {
        if(!log.IsEnabled(LogLevel.Verbose)) return;
        log.Write(LogLevel.Verbose,
                TemplateStrings.meWithLine,
                action,
                line,
                LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                (helpfulInformation ?? "").ForLogging());
    }
#endif

    /// <summary>Log the current member name at Warning.</summary>
    public static void MeWarning(this ILogger log,
                                     object? helpfulInformation = null,
                                     [CallerArgumentExpression("helpfulInformation")]
                                     string? label = null,
                                     [CallerMemberName] string action = "")
        => Me(log,
               helpfulInformation,
               label,
               LogLevel.Warning,
               action);

    /// <summary>Log the current member name at Error.</summary>
    public static void MeError(this ILogger log,
                                   object? helpfulInformation = null,
                                   [CallerArgumentExpression("helpfulInformation")]
                                   string? label = null,
                                   [CallerMemberName] string action = "")
        => Me(log,
               helpfulInformation,
               label,
               LogLevel.Error,
               action);
}

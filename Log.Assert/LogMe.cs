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
                LogLine.Me,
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
                LogLine.MeWithLine,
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
                LogLine.MeWithLine,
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
                LogLine.MeWithLine,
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

    /// <summary>Log <paramref name="ex"/> at Error in the current member.</summary>
    public static void MeException(this ILogger log,
                                       Exception? ex,
                                       object? helpfulInformation = null,
                                       [CallerArgumentExpression("helpfulInformation")]
                                       string? label = null,
                                       [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if(!log.IsEnabled(LogLevel.Error)) return;
        log.Error(ex,
                     LogLine.MeException,
                     action,
                     LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                     (helpfulInformation ?? "").ForLogging());
    }

    /// <summary>Log <paramref name="ex"/> at Error in the current member, then throw.</summary>
    [DoesNotReturn]
    public static void MeExceptionThenThrow(this ILogger log,
                                                Exception? ex,
                                                object? helpfulInformation = null,
                                                [CallerArgumentExpression("helpfulInformation")]
                                                string? label = null,
                                                [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        log.Error(ex,
                     LogLine.MeException,
                     action,
                     LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                     (helpfulInformation ?? "").ForLogging());
        throw ex;
    }

#if EXTENSIONS_LOGGING
    /// <summary>Log <paramref name="ex"/> at Critical, then <see cref="Environment.Exit"/>.</summary>
    [DoesNotReturn]
    public static void MeCriticalExceptionThenExitProcessWithCode(
                        this ILogger log,
                        Exception? ex,
                        int exitCode,
                        object? helpfulInformation = null,
                        [CallerArgumentExpression("helpfulInformation")]
                        string? label = null,
                        [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Terminating process with exit code {exitCode} " +
                                                 $"because Exception in {action}");
        log.Fatal(ex,
                     LogLine.MeException,
                     action,
                     LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                     (helpfulInformation ?? "").ForLogging());
        Environment.Exit(exitCode);
    }
#elif SERILOG
    /// <summary>Log <paramref name="ex"/> at Fatal, then <see cref="Environment.Exit"/>.</summary>
    [DoesNotReturn]
    public static void MeFatalExceptionThenExitProcessWithCode(
                        this ILogger log,
                        Exception? ex,
                        int exitCode,
                        object? helpfulInformation = null,
                        [CallerArgumentExpression("helpfulInformation")]
                        string? label = null,
                        [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Terminating process with exit code {exitCode} " +
                                                 $"because Exception in {action}");
        log.Fatal(ex,
                     LogLine.MeException,
                     action,
                     LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                     (helpfulInformation ?? "").ForLogging());
        Environment.Exit(exitCode);
    }
#endif
}

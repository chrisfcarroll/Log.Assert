using System.Diagnostics.CodeAnalysis;

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// ILogger extension methods for logging Exceptions.
/// </summary>
public static class LogException
{

    /// <summary>Log <paramref name="ex"/> at Error in the current member.</summary>
    public static Exception Exception(this ILogger log,
                                      Exception? ex,
                                      object? helpfulInformation = null,
                                      [CallerArgumentExpression("helpfulInformation")]
                                      string? label = null,
                                      [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if(!log.IsEnabled(LogLevel.Error)) return ex;
        log.Error(ex,
                     TemplateStrings.exception,
                     action,
                     LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                     (helpfulInformation ?? "").ForLogging());
        return ex;
    }

    /// <summary>Log <paramref name="ex"/> at Error in the current member, then throw.</summary>
    [DoesNotReturn]
    public static void ExceptionThenThrow(this ILogger log,
                                                Exception? ex,
                                                object? helpfulInformation = null,
                                                [CallerArgumentExpression("helpfulInformation")]
                                                string? label = null,
                                                [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        log.Error(ex,
                     TemplateStrings.exception,
                     action,
                     LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                     (helpfulInformation ?? "").ForLogging());
        throw ex;
    }

    #if EXTENSIONS_LOGGING

    /// <summary>Log <paramref name="ex"/> at Critical in the current member, then throw it.</summary>
    [DoesNotReturn]
    public static void CriticalThenThrow(this ILogger log,
                                         Exception? ex,
                                         object? helpfulInformation = null,
                                         [CallerArgumentExpression("helpfulInformation")]
                                         string? label = null,
                                         [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        log.Log(LogLevel.Critical,
                ex,
                TemplateStrings.exception,
                action,
                LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                (helpfulInformation ?? "").ForLogging());
        throw ex;
    }
    
    /// <summary>Log <paramref name="ex"/> at Critical, then <see cref="Environment.Exit"/>.</summary>
    [DoesNotReturn]
    public static void CriticalExceptionThenExitProcessWithCode(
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
                     TemplateStrings.exception,
                     action,
                     LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                     (helpfulInformation ?? "").ForLogging());
        Environment.Exit(exitCode);
    }
    #elif SERILOG

    /// <summary>Log <paramref name="ex"/> at Fatal, then throw it.</summary>
    public static void FatalThenThrow(this ILogger log,
                                      Exception? ex,
                                      object? helpfulInformation = null,
                                      [CallerArgumentExpression("helpfulInformation")]
                                      string? label = null,
                                      [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        log.Write(LogLevel.Fatal,
                  ex,
                  TemplateStrings.exception,
                  action,
                  LogAssert.StateLabelIfHelpful(action,label,helpfulInformation),
                  (helpfulInformation ?? "").ForLogging());
        throw ex;
    }

    /// <summary>Log <paramref name="ex"/> at Fatal, then <see cref="Environment.Exit"/>.</summary>
    [DoesNotReturn]
    public static void FatalExceptionThenExitProcessWithCode(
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
                     TemplateStrings.exception,
                     action,
                     LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                     (helpfulInformation ?? "").ForLogging());
        Environment.Exit(exitCode);
    }
    #endif
    
    /// <summary>
    /// If <paramref name="condition"/> is true, log <paramref name="ex"/>
    /// at <see cref="LogLevel.Error"/>.
    /// Either way, return <paramref name="condition"/>.
    /// <p>Optionally also log <paramref name="helpfulInformation"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="condition">the value being asserted as true</param>
    /// <param name="ex">
    /// The exception to log. If null, an <see cref="ApplicationException"/> will be created
    /// with message "Exception in {action}."
    /// </param>
    /// <param name="helpfulInformation">
    /// anything you think would be helpful to see when scanning the logs. Will be logged
    /// under the property name "State".
    /// </param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="helpfulInformation"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="conditionExpression">
    /// Compiler generated: the expression being tested.
    /// </param>
    public static bool ExceptionIf(this ILogger log,
                                   bool condition,
                                   Exception? ex,
                                   object? helpfulInformation = null,
                                   [CallerArgumentExpression("helpfulInformation")]
                                   string? label = "",
                                   [CallerMemberName] string action = "",
                                   [CallerArgumentExpression("condition")]
                                   string? conditionExpression = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Error)) return true;
        ex ??= new ApplicationException(message: $"Exception in {action}");
        log.Write(LogLevel.Error,
                ex,
                TemplateStrings.exceptionConditional,
                action,
                conditionExpression,
                LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                helpfulInformation.ForLogging() ?? string.Empty);
        return true;
    }

    /// <summary>
    /// If <paramref name="condition"/> is true, log <paramref name="ex"/>
    /// at <see cref="LogLevel.Error"/> then throw it.
    /// Otherwise, return <paramref name="condition"/>.
    /// <p>Optionally also log <paramref name="helpfulInformation"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="condition">the value being asserted as true</param>
    /// <param name="ex">
    /// The exception to log. If null, an <see cref="ApplicationException"/> will be created
    /// with message "Exception in {action}."
    /// </param>
    /// <param name="helpfulInformation">
    /// anything you think would be helpful to see when scanning the logs. Will be logged
    /// under the property name "State".
    /// </param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="helpfulInformation"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="conditionExpression">
    /// Compiler generated: the expression being tested.
    /// </param>
    public static bool ExceptionThenThrowIf(this ILogger log,
                                           bool condition,
                                           Exception? ex,
                                           object? helpfulInformation = null,
                                           [CallerArgumentExpression("helpfulInformation")]
                                           string? label = "",
                                           [CallerMemberName] string action = "",
                                           [CallerArgumentExpression("condition")]
                                           string? conditionExpression = "")
    {
        if (!condition) return false;
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Error))
            log.Write(LogLevel.Error,
                    ex,
                    TemplateStrings.exceptionConditional,
                    action,
                    conditionExpression,
                    LogAssert.StateLabelIfHelpful(action, label, helpfulInformation),
                    helpfulInformation.ForLogging() ?? string.Empty);
        throw ex;
    }
}

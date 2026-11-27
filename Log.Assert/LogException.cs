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
                                      object? usefulState = null,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = null,
                                      [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if(!log.IsEnabled(LogLevel.Error)) return ex;
        log.ErrorState(ex, TemplateStrings.exception,
                     usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                     action);
        return ex;
    }

    /// <summary>Log <paramref name="ex"/> at Error in the current member, then throw.</summary>
    [DoesNotReturn]
    public static void ExceptionAndThrow(this ILogger log,
                                                Exception? ex,
                                                object? usefulState = null,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = null,
                                                [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(ex, TemplateStrings.exception,
                         usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                         action);
        throw ex;
    }

    #if EXTENSIONS_LOGGING

    /// <summary>Log <paramref name="ex"/> at Critical in the current member, then throw it.</summary>
    [DoesNotReturn]
    public static void CriticalThenThrow(this ILogger log,
                                         Exception? ex,
                                         object? usefulState = null,
                                         [CallerArgumentExpression("usefulState")]
                                         string? label = null,
                                         [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Critical))
            log.FatalState(ex, TemplateStrings.exception,
                         usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                         action);
        throw ex;
    }
    
    /// <summary>Log <paramref name="ex"/> at Critical, then <see cref="Environment.Exit"/>.</summary>
    [DoesNotReturn]
    public static void CriticalExceptionThenExitProcessWithCode(
                        this ILogger log,
                        Exception? ex,
                        int exitCode,
                        object? usefulState = null,
                        [CallerArgumentExpression("usefulState")]
                        string? label = null,
                        [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Terminating process with exit code {exitCode} " +
                                                 $"because Exception in {action}");
        if (log.IsEnabled(LogLevel.Critical))
            log.FatalState(ex, TemplateStrings.exception,
                         usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                         action);
        Environment.Exit(exitCode);
    }
    #elif SERILOG

    /// <summary>Log <paramref name="ex"/> at Fatal, then throw it.</summary>
    [DoesNotReturn]
    public static void FatalThenThrow(this ILogger log,
                                      Exception? ex,
                                      object? usefulState = null,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = null,
                                      [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Fatal))
            log.FatalState(ex, TemplateStrings.exception,
                      usefulState, LogAssert.StateLabelIfHelpful(action,label,usefulState),
                      action);
        throw ex;
    }

    /// <summary>Log <paramref name="ex"/> at Fatal, then <see cref="Environment.Exit"/>.</summary>
    [DoesNotReturn]
    public static void FatalExceptionThenExitProcessWithCode(
                        this ILogger log,
                        Exception? ex,
                        int exitCode,
                        object? usefulState = null,
                        [CallerArgumentExpression("usefulState")]
                        string? label = null,
                        [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Terminating process with exit code {exitCode} " +
                                                 $"because Exception in {action}");
        if (log.IsEnabled(LogLevel.Fatal))
            log.FatalState(ex, TemplateStrings.exception,
                         usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                         action);
        Environment.Exit(exitCode);
    }
    #endif
    
    /// <summary>
    /// If <paramref name="condition"/> is true, log <paramref name="ex"/>
    /// at <see cref="LogLevel.Error"/>.
    /// Either way, return <paramref name="condition"/>.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="condition">the value being asserted as true</param>
    /// <param name="ex">
    /// The exception to log. If null, an <see cref="ApplicationException"/> will be created
    /// with message "Exception in {action}."
    /// </param>
    /// <param name="usefulState">
    /// Anything helpful to see when scanning logs. Logged under property name "State".
    /// If an anonymous object (e.g. <c>new { UserId, OrderId }</c>), each property is
    /// logged as a separate structured property instead.
    /// </param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="usefulState"/>. Will be logged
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
                                   object? usefulState = null,
                                   [CallerArgumentExpression("usefulState")]
                                   string? label = "",
                                   [CallerArgumentExpression("condition")]
                                   string? conditionExpression = "",
                                   [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Error)) return true;
        ex ??= new ApplicationException(message: $"Exception in {action}");
        log.WriteState(LogLevel.Error, ex, TemplateStrings.exceptionConditional,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, conditionExpression);
        return true;
    }

    /// <summary>
    /// If <paramref name="condition"/> is true, log <paramref name="ex"/>
    /// at <see cref="LogLevel.Error"/> then throw it.
    /// Otherwise, return <paramref name="condition"/>.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="condition">the value being asserted as true</param>
    /// <param name="ex">
    /// The exception to log. If null, an <see cref="ApplicationException"/> will be created
    /// with message "Exception in {action}."
    /// </param>
    /// <param name="usefulState">
    /// Anything helpful to see when scanning logs. Logged under property name "State".
    /// If an anonymous object (e.g. <c>new { UserId, OrderId }</c>), each property is
    /// logged as a separate structured property instead.
    /// </param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="usefulState"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="conditionExpression">
    /// Compiler generated: the expression being tested.
    /// </param>
    public static bool ExceptionAndThrowIf(this ILogger log,
                                           [DoesNotReturnIf(true)] bool condition,
                                           Exception? ex,
                                           object? usefulState = null,
                                           [CallerArgumentExpression("usefulState")]
                                           string? label = "",
                                           [CallerArgumentExpression("condition")]
                                           string? conditionExpression = "",
                                           [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Error))
            log.WriteState(LogLevel.Error, ex, TemplateStrings.exceptionConditional,
                    usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                    action, conditionExpression);
        throw ex;
    }
}

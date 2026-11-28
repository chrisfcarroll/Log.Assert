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
        if (!log.IsEnabled(LogLevel.Error)) return ex;
        log.ErrorState(ex, TemplateStrings.exception,
                     usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                     action);
        return ex;
    }

    /// <summary>Log <paramref name="ex"/> at Error with typed state, avoiding boxing when Error is disabled.</summary>
    public static Exception Exception<TState>(this ILogger log,
                                              Exception? ex,
                                              TState usefulState,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = null,
                                              [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (!log.IsEnabled(LogLevel.Error)) return ex;
        object? boxed = usefulState;
        log.ErrorState(ex, TemplateStrings.exception,
                     boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                     action);
        return ex;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log <paramref name="ex"/> at Error with lazily evaluated state, only invoked when Error is enabled.</summary>
    [OverloadResolutionPriority(1)]
    public static Exception Exception<TState>(this ILogger log,
                                              Exception? ex,
                                              Func<TState> usefulState,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = null,
                                              [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (!log.IsEnabled(LogLevel.Error)) return ex;
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.ErrorState(ex, TemplateStrings.exception,
                     evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                     action);
        return ex;
    }
#endif

    /// <summary>Log <paramref name="ex"/> at Error in the current member, then throw.</summary>
    [DoesNotReturn]
    public static void ExceptionThenThrow(this ILogger log,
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

    /// <summary>Log <paramref name="ex"/> at Error with typed state, then throw.</summary>
    [DoesNotReturn]
    public static void ExceptionThenThrow<TState>(this ILogger log,
                                                 Exception? ex,
                                                 TState usefulState,
                                                 [CallerArgumentExpression("usefulState")]
                                                 string? label = null,
                                                 [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(ex, TemplateStrings.exception,
                         boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                         action);
        }
        throw ex;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log <paramref name="ex"/> at Error with lazily evaluated state, then throw.</summary>
    [OverloadResolutionPriority(1)]
    [DoesNotReturn]
    public static void ExceptionThenThrow<TState>(this ILogger log,
                                                 Exception? ex,
                                                 Func<TState> usefulState,
                                                 [CallerArgumentExpression("usefulState")]
                                                 string? label = null,
                                                 [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(ex, TemplateStrings.exception,
                         evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                         action);
        }
        throw ex;
    }
#endif

#if EXTENSIONS_LOGGING
    /// <summary>Log <paramref name="ex"/> at Critical in the current member, then throw it.</summary>
    [DoesNotReturn]
    public static void CriticalExceptionThenThrow(this ILogger log,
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

    /// <summary>Log <paramref name="ex"/> at Critical with typed state, then throw it.</summary>
    [DoesNotReturn]
    public static void CriticalExceptionThenThrow<TState>(this ILogger log,
                                                 Exception? ex,
                                                 TState usefulState,
                                                 [CallerArgumentExpression("usefulState")]
                                                 string? label = null,
                                                 [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Critical))
        {
            object? boxed = usefulState;
            log.FatalState(ex, TemplateStrings.exception,
                         boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                         action);
        }
        throw ex;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log <paramref name="ex"/> at Critical with lazily evaluated state, then throw it.</summary>
    [OverloadResolutionPriority(1)]
    [DoesNotReturn]
    public static void CriticalExceptionThenThrow<TState>(this ILogger log,
                                                 Exception? ex,
                                                 Func<TState> usefulState,
                                                 [CallerArgumentExpression("usefulState")]
                                                 string? label = null,
                                                 [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Critical))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.FatalState(ex, TemplateStrings.exception,
                         evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                         action);
        }
        throw ex;
    }
#endif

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

    /// <summary>Log <paramref name="ex"/> at Critical with typed state, then <see cref="Environment.Exit"/>.</summary>
    [DoesNotReturn]
    public static void CriticalExceptionThenExitProcessWithCode<TState>(
                        this ILogger log,
                        Exception? ex,
                        int exitCode,
                        TState usefulState,
                        [CallerArgumentExpression("usefulState")]
                        string? label = null,
                        [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Terminating process with exit code {exitCode} " +
                                                 $"because Exception in {action}");
        if (log.IsEnabled(LogLevel.Critical))
        {
            object? boxed = usefulState;
            log.FatalState(ex, TemplateStrings.exception,
                         boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                         action);
        }
        Environment.Exit(exitCode);
    }

#if NET9_0_OR_GREATER
    /// <summary>Log <paramref name="ex"/> at Critical with lazily evaluated state, then <see cref="Environment.Exit"/>.</summary>
    [OverloadResolutionPriority(1)]
    [DoesNotReturn]
    public static void CriticalExceptionThenExitProcessWithCode<TState>(
                        this ILogger log,
                        Exception? ex,
                        int exitCode,
                        Func<TState> usefulState,
                        [CallerArgumentExpression("usefulState")]
                        string? label = null,
                        [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Terminating process with exit code {exitCode} " +
                                                 $"because Exception in {action}");
        if (log.IsEnabled(LogLevel.Critical))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.FatalState(ex, TemplateStrings.exception,
                         evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                         action);
        }
        Environment.Exit(exitCode);
    }
#endif
#elif SERILOG
    /// <summary>Log <paramref name="ex"/> at Fatal, then throw it.</summary>
    [DoesNotReturn]
    public static void FatalExceptionThenThrow(this ILogger log,
                                      Exception? ex,
                                      object? usefulState = null,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = null,
                                      [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Fatal))
            log.FatalState(ex, TemplateStrings.exception,
                      usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                      action);
        throw ex;
    }

    /// <summary>Log <paramref name="ex"/> at Fatal with typed state, then throw it.</summary>
    [DoesNotReturn]
    public static void FatalExceptionThenThrow<TState>(this ILogger log,
                                              Exception? ex,
                                              TState usefulState,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = null,
                                              [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Fatal))
        {
            object? boxed = usefulState;
            log.FatalState(ex, TemplateStrings.exception,
                      boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                      action);
        }
        throw ex;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log <paramref name="ex"/> at Fatal with lazily evaluated state, then throw it.</summary>
    [OverloadResolutionPriority(1)]
    [DoesNotReturn]
    public static void FatalExceptionThenThrow<TState>(this ILogger log,
                                              Exception? ex,
                                              Func<TState> usefulState,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = null,
                                              [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Fatal))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.FatalState(ex, TemplateStrings.exception,
                      evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                      action);
        }
        throw ex;
    }
#endif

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

    /// <summary>Log <paramref name="ex"/> at Fatal with typed state, then <see cref="Environment.Exit"/>.</summary>
    [DoesNotReturn]
    public static void FatalExceptionThenExitProcessWithCode<TState>(
                        this ILogger log,
                        Exception? ex,
                        int exitCode,
                        TState usefulState,
                        [CallerArgumentExpression("usefulState")]
                        string? label = null,
                        [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Terminating process with exit code {exitCode} " +
                                                 $"because Exception in {action}");
        if (log.IsEnabled(LogLevel.Fatal))
        {
            object? boxed = usefulState;
            log.FatalState(ex, TemplateStrings.exception,
                         boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                         action);
        }
        Environment.Exit(exitCode);
    }

#if NET9_0_OR_GREATER
    /// <summary>Log <paramref name="ex"/> at Fatal with lazily evaluated state, then <see cref="Environment.Exit"/>.</summary>
    [OverloadResolutionPriority(1)]
    [DoesNotReturn]
    public static void FatalExceptionThenExitProcessWithCode<TState>(
                        this ILogger log,
                        Exception? ex,
                        int exitCode,
                        Func<TState> usefulState,
                        [CallerArgumentExpression("usefulState")]
                        string? label = null,
                        [CallerMemberName] string action = "")
    {
        ex ??= new ApplicationException(message: $"Terminating process with exit code {exitCode} " +
                                                 $"because Exception in {action}");
        if (log.IsEnabled(LogLevel.Fatal))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.FatalState(ex, TemplateStrings.exception,
                         evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                         action);
        }
        Environment.Exit(exitCode);
    }
#endif
#endif

    /// <summary>If <paramref name="condition"/> is true, log <paramref name="ex"/> at <see cref="LogLevel.Error"/>. Either way, return <paramref name="condition"/>.</summary>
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

    /// <summary>If <paramref name="condition"/> is true, log <paramref name="ex"/> with typed state at <see cref="LogLevel.Error"/>. Avoids boxing when false or disabled.</summary>
    public static bool ExceptionIf<TState>(this ILogger log,
                                           bool condition,
                                           Exception? ex,
                                           TState usefulState,
                                           [CallerArgumentExpression("usefulState")]
                                           string? label = "",
                                           [CallerArgumentExpression("condition")]
                                           string? conditionExpression = "",
                                           [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Error)) return true;
        ex ??= new ApplicationException(message: $"Exception in {action}");
        object? boxed = usefulState;
        log.WriteState(LogLevel.Error, ex, TemplateStrings.exceptionConditional,
                boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                action, conditionExpression);
        return true;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state and log <paramref name="ex"/> at <see cref="LogLevel.Error"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool ExceptionIf<TState>(this ILogger log,
                                           bool condition,
                                           Exception? ex,
                                           Func<TState> usefulState,
                                           [CallerArgumentExpression("usefulState")]
                                           string? label = "",
                                           [CallerArgumentExpression("condition")]
                                           string? conditionExpression = "",
                                           [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Error)) return true;
        ex ??= new ApplicationException(message: $"Exception in {action}");
        var evaluated = StructuredState.EvaluateState(usefulState);
        log.WriteState(LogLevel.Error, ex, TemplateStrings.exceptionConditional,
                evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                action, conditionExpression);
        return true;
    }
#endif

    /// <summary>If <paramref name="condition"/> is true, log <paramref name="ex"/> at <see cref="LogLevel.Error"/> then throw it.</summary>
    public static bool ExceptionThenThrowIf(this ILogger log,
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

    /// <summary>If <paramref name="condition"/> is true, log <paramref name="ex"/> with typed state then throw it. Avoids boxing when false.</summary>
    public static bool ExceptionThenThrowIf<TState>(this ILogger log,
                                                   [DoesNotReturnIf(true)] bool condition,
                                                   Exception? ex,
                                                   TState usefulState,
                                                   [CallerArgumentExpression("usefulState")]
                                                   string? label = "",
                                                   [CallerArgumentExpression("condition")]
                                                   string? conditionExpression = "",
                                                   [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.WriteState(LogLevel.Error, ex, TemplateStrings.exceptionConditional,
                    boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                    action, conditionExpression);
        }
        throw ex;
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="condition"/> is true, lazily evaluate state, log <paramref name="ex"/>, then throw it.</summary>
    [OverloadResolutionPriority(1)]
    public static bool ExceptionThenThrowIf<TState>(this ILogger log,
                                                   [DoesNotReturnIf(true)] bool condition,
                                                   Exception? ex,
                                                   Func<TState> usefulState,
                                                   [CallerArgumentExpression("usefulState")]
                                                   string? label = "",
                                                   [CallerArgumentExpression("condition")]
                                                   string? conditionExpression = "",
                                                   [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        ex ??= new ApplicationException(message: $"Exception in {action}");
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.WriteState(LogLevel.Error, ex, TemplateStrings.exceptionConditional,
                    evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                    action, conditionExpression);
        }
        throw ex;
    }
#endif
}

using System.Diagnostics.CodeAnalysis;

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// ILogger extension methods to log Assertion, Precondition, and Postcondition failures and throw.
/// </summary>
public static class LogAssertElseThrow
{
    /// <summary>
    /// If <paramref name="assertion"/> is false, log at <see cref="LogLevel.Error"/>
    /// and throw an <see cref="AssertionFailedException"/>. Otherwise, do nothing.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    public static void AssertElseThrow(this ILogger log,
                                       [DoesNotReturnIf(false)] bool assertion,
                                       object? usefulState = null,
                                       [CallerArgumentExpression("usefulState")]
                                       string? label = "",
                                       [CallerArgumentExpression("assertion")]
                                       string? assertionExpression = "",
                                       [CallerMemberName] string action = "")
    {
        if (assertion) return;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionFailed,
                      usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                      action, assertionExpression);
        throw new AssertionFailedException(assertion, assertionExpression);
    }

    /// <summary>If <paramref name="assertion"/> is false, log with typed state and throw <see cref="AssertionFailedException"/>. Avoids boxing on pass.</summary>
    public static void AssertElseThrow<TState>(this ILogger log,
                                               [DoesNotReturnIf(false)] bool assertion,
                                               TState usefulState,
                                               [CallerArgumentExpression("usefulState")]
                                               string? label = "",
                                               [CallerArgumentExpression("assertion")]
                                               string? assertionExpression = "",
                                               [CallerMemberName] string action = "")
    {
        if (assertion) return;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionFailed,
                      boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                      action, assertionExpression);
        }
        throw new AssertionFailedException(assertion, assertionExpression);
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="assertion"/> is false, lazily evaluate state, log, and throw <see cref="AssertionFailedException"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static void AssertElseThrow<TState>(this ILogger log,
                                               [DoesNotReturnIf(false)] bool assertion,
                                               Func<TState> usefulState,
                                               [CallerArgumentExpression("usefulState")]
                                               string? label = "",
                                               [CallerArgumentExpression("assertion")]
                                               string? assertionExpression = "",
                                               [CallerMemberName] string action = "")
    {
        if (assertion) return;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionFailed,
                      evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                      action, assertionExpression);
        }
        throw new AssertionFailedException(assertion, assertionExpression);
    }
#endif

    /// <summary>If <paramref name="it"/> is null, log an error and throw <see cref="AssertionNotNullFailedException"/>. Otherwise, return <c>it</c>.</summary>
    [return: NotNull]
    public static T AssertNotNullElseThrow<T>(this ILogger log,
                                              [NotNull] T? it,
                                              object? usefulState = null,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = "",
                                              [CallerArgumentExpression("it")] string? subject = null,
                                              [CallerMemberName] string action = "")
    {
        if (it is null)
        {
            if (log.IsEnabled(LogLevel.Error))
                log.ErrorState(TemplateStrings.assertionNotNullFailed,
                          usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                          action, subject);
            throw new AssertionNotNullFailedException(it, subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>If <paramref name="it"/> is null, log with typed state and throw <see cref="AssertionNotNullFailedException"/>. Avoids boxing on pass.</summary>
    [return: NotNull]
    public static T AssertNotNullElseThrow<T, TState>(this ILogger log,
                                                      [NotNull] T? it,
                                                      TState usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")] string? subject = null,
                                                      [CallerMemberName] string action = "")
    {
        if (it is null)
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                object? boxed = usefulState;
                log.ErrorState(TemplateStrings.assertionNotNullFailed,
                          boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                          action, subject);
            }
            throw new AssertionNotNullFailedException(it, subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="it"/> is null, lazily evaluate state, log, and throw <see cref="AssertionNotNullFailedException"/>.</summary>
    [OverloadResolutionPriority(1)]
    [return: NotNull]
    public static T AssertNotNullElseThrow<T, TState>(this ILogger log,
                                                      [NotNull] T? it,
                                                      Func<TState> usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")] string? subject = null,
                                                      [CallerMemberName] string action = "")
    {
        if (it is null)
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                var evaluated = StructuredState.EvaluateState(usefulState);
                log.ErrorState(TemplateStrings.assertionNotNullFailed,
                          evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                          action, subject);
            }
            throw new AssertionNotNullFailedException(it, subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }
#endif

    /// <summary>
    /// If <paramref name="it"/> is null or empty, log an error and throw
    /// <see cref="AssertionNotNullFailedException"/> (when null) or
    /// <see cref="AssertionFailedException"/> (when empty). Otherwise, return <c>it</c>.
    /// </summary>
    [return: NotNull]
    public static string AssertNotNullOrEmptyElseThrow(this ILogger log,
                                                       [NotNull] string? it,
                                                       object? usefulState = null,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")] string? subject = null,
                                                       [CallerMemberName] string action = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            if (log.IsEnabled(LogLevel.Error))
                log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                          usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                          action, subject);
            if (it is null)
                throw new AssertionNotNullFailedException(it, subject);
            throw new AssertionFailedException(it, subject,
                $"Assertion failed: {subject} is null or empty (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>If <paramref name="it"/> is null or empty, log with typed state and throw. Avoids boxing on pass.</summary>
    [return: NotNull]
    public static string AssertNotNullOrEmptyElseThrow<TState>(this ILogger log,
                                                               [NotNull] string? it,
                                                               TState usefulState,
                                                               [CallerArgumentExpression("usefulState")]
                                                               string? label = "",
                                                               [CallerArgumentExpression("it")] string? subject = null,
                                                               [CallerMemberName] string action = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                object? boxed = usefulState;
                log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                          boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                          action, subject);
            }
            if (it is null)
                throw new AssertionNotNullFailedException(it, subject);
            throw new AssertionFailedException(it, subject,
                $"Assertion failed: {subject} is null or empty (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="it"/> is null or empty, lazily evaluate state, log, and throw.</summary>
    [OverloadResolutionPriority(1)]
    [return: NotNull]
    public static string AssertNotNullOrEmptyElseThrow<TState>(this ILogger log,
                                                               [NotNull] string? it,
                                                               Func<TState> usefulState,
                                                               [CallerArgumentExpression("usefulState")]
                                                               string? label = "",
                                                               [CallerArgumentExpression("it")] string? subject = null,
                                                               [CallerMemberName] string action = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                var evaluated = StructuredState.EvaluateState(usefulState);
                log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                          evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                          action, subject);
            }
            if (it is null)
                throw new AssertionNotNullFailedException(it, subject);
            throw new AssertionFailedException(it, subject,
                $"Assertion failed: {subject} is null or empty (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }
#endif

    /// <summary>
    /// If <paramref name="it"/> is null, empty, or whitespace, log an error and throw
    /// <see cref="AssertionNotNullFailedException"/> (when null) or
    /// <see cref="AssertionFailedException"/> (when empty or whitespace). Otherwise, return <c>it</c>.
    /// </summary>
    [return: NotNull]
    public static string AssertNotNullOrWhitespaceElseThrow(this ILogger log,
                                                            [NotNull] string? it,
                                                            object? usefulState = null,
                                                            [CallerArgumentExpression("usefulState")]
                                                            string? label = "",
                                                            [CallerArgumentExpression("it")] string? subject = null,
                                                            [CallerMemberName] string action = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            if (log.IsEnabled(LogLevel.Error))
                log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                          usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                          action, subject);
            if (it is null)
                throw new AssertionNotNullFailedException(it, subject);
            throw new AssertionFailedException(it, subject,
                $"Assertion failed: {subject} is null or whitespace (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>If <paramref name="it"/> is null, empty, or whitespace, log with typed state and throw. Avoids boxing on pass.</summary>
    [return: NotNull]
    public static string AssertNotNullOrWhitespaceElseThrow<TState>(this ILogger log,
                                                                    [NotNull] string? it,
                                                                    TState usefulState,
                                                                    [CallerArgumentExpression("usefulState")]
                                                                    string? label = "",
                                                                    [CallerArgumentExpression("it")] string? subject = null,
                                                                    [CallerMemberName] string action = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                object? boxed = usefulState;
                log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                          boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                          action, subject);
            }
            if (it is null)
                throw new AssertionNotNullFailedException(it, subject);
            throw new AssertionFailedException(it, subject,
                $"Assertion failed: {subject} is null or whitespace (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="it"/> is null, empty, or whitespace, lazily evaluate state, log, and throw.</summary>
    [OverloadResolutionPriority(1)]
    [return: NotNull]
    public static string AssertNotNullOrWhitespaceElseThrow<TState>(this ILogger log,
                                                                    [NotNull] string? it,
                                                                    Func<TState> usefulState,
                                                                    [CallerArgumentExpression("usefulState")]
                                                                    string? label = "",
                                                                    [CallerArgumentExpression("it")] string? subject = null,
                                                                    [CallerMemberName] string action = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                var evaluated = StructuredState.EvaluateState(usefulState);
                log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                          evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                          action, subject);
            }
            if (it is null)
                throw new AssertionNotNullFailedException(it, subject);
            throw new AssertionFailedException(it, subject,
                $"Assertion failed: {subject} is null or whitespace (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }
#endif

    /// <summary>If <paramref name="preCondition"/> is false, log at <see cref="LogLevel.Error"/> and throw <see cref="PreconditionFailedException"/>.</summary>
    public static void PreconditionElseThrow(this ILogger log,
                                             [DoesNotReturnIf(false)] bool preCondition,
                                             object? usefulState = null,
                                             [CallerArgumentExpression("usefulState")]
                                             string? label = "",
                                             [CallerArgumentExpression("preCondition")]
                                             string? assertionExpression = "",
                                             [CallerMemberName] string action = "")
    {
        if (preCondition) return;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionFailed,
                      usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                      action, assertionExpression);
        throw new PreconditionFailedException(preCondition, assertionExpression);
    }

    /// <summary>If <paramref name="preCondition"/> is false, log with typed state and throw <see cref="PreconditionFailedException"/>. Avoids boxing on pass.</summary>
    public static void PreconditionElseThrow<TState>(this ILogger log,
                                                     [DoesNotReturnIf(false)] bool preCondition,
                                                     TState usefulState,
                                                     [CallerArgumentExpression("usefulState")]
                                                     string? label = "",
                                                     [CallerArgumentExpression("preCondition")]
                                                     string? assertionExpression = "",
                                                     [CallerMemberName] string action = "")
    {
        if (preCondition) return;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionFailed,
                      boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                      action, assertionExpression);
        }
        throw new PreconditionFailedException(preCondition, assertionExpression);
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="preCondition"/> is false, lazily evaluate state, log, and throw <see cref="PreconditionFailedException"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static void PreconditionElseThrow<TState>(this ILogger log,
                                                     [DoesNotReturnIf(false)] bool preCondition,
                                                     Func<TState> usefulState,
                                                     [CallerArgumentExpression("usefulState")]
                                                     string? label = "",
                                                     [CallerArgumentExpression("preCondition")]
                                                     string? assertionExpression = "",
                                                     [CallerMemberName] string action = "")
    {
        if (preCondition) return;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionFailed,
                      evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                      action, assertionExpression);
        }
        throw new PreconditionFailedException(preCondition, assertionExpression);
    }
#endif

    /// <summary>If <paramref name="it"/> is null, log an error and throw <see cref="ArgumentNullException"/>. Otherwise, return <c>it</c>.</summary>
    [return: NotNull]
    public static T PreconditionNotNullElseThrow<T>(this ILogger log,
                                                    [NotNull] T? it,
                                                    object? usefulState = null,
                                                    [CallerArgumentExpression("usefulState")]
                                                    string? label = "",
                                                    [CallerArgumentExpression("it")] string? subject = null,
                                                    [CallerMemberName] string action = "")
    {
        if (it is null)
        {
            if (log.IsEnabled(LogLevel.Error))
                log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                          usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                          action, subject);
            throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>If <paramref name="it"/> is null, log with typed state and throw <see cref="ArgumentNullException"/>. Avoids boxing on pass.</summary>
    [return: NotNull]
    public static T PreconditionNotNullElseThrow<T, TState>(this ILogger log,
                                                            [NotNull] T? it,
                                                            TState usefulState,
                                                            [CallerArgumentExpression("usefulState")]
                                                            string? label = "",
                                                            [CallerArgumentExpression("it")] string? subject = null,
                                                            [CallerMemberName] string action = "")
    {
        if (it is null)
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                object? boxed = usefulState;
                log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                          boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                          action, subject);
            }
            throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="it"/> is null, lazily evaluate state, log, and throw <see cref="ArgumentNullException"/>.</summary>
    [OverloadResolutionPriority(1)]
    [return: NotNull]
    public static T PreconditionNotNullElseThrow<T, TState>(this ILogger log,
                                                            [NotNull] T? it,
                                                            Func<TState> usefulState,
                                                            [CallerArgumentExpression("usefulState")]
                                                            string? label = "",
                                                            [CallerArgumentExpression("it")] string? subject = null,
                                                            [CallerMemberName] string action = "")
    {
        if (it is null)
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                var evaluated = StructuredState.EvaluateState(usefulState);
                log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                          evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                          action, subject);
            }
            throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }
#endif

    /// <summary>
    /// If <paramref name="it"/> is null or empty, log an error and throw
    /// <see cref="ArgumentNullException"/> (when null) or
    /// <see cref="ArgumentException"/> (when empty). Otherwise, return <c>it</c>.
    /// </summary>
    [return: NotNull]
    public static string PreconditionNotNullOrEmptyElseThrow(this ILogger log,
                                                             [NotNull] string? it,
                                                             object? usefulState = null,
                                                             [CallerArgumentExpression("usefulState")]
                                                             string? label = "",
                                                             [CallerArgumentExpression("it")] string? subject = null,
                                                             [CallerMemberName] string action = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            if (log.IsEnabled(LogLevel.Error))
                log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                          usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                          action, subject);
            if (it is null)
                throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
            throw new ArgumentException(
                $"Precondition failed: {subject} is null or empty (value: {AssertionFailedException.FormatValue(it)}).",
                subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>If <paramref name="it"/> is null or empty, log with typed state and throw. Avoids boxing on pass.</summary>
    [return: NotNull]
    public static string PreconditionNotNullOrEmptyElseThrow<TState>(this ILogger log,
                                                                     [NotNull] string? it,
                                                                     TState usefulState,
                                                                     [CallerArgumentExpression("usefulState")]
                                                                     string? label = "",
                                                                     [CallerArgumentExpression("it")] string? subject = null,
                                                                     [CallerMemberName] string action = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                object? boxed = usefulState;
                log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                          boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                          action, subject);
            }
            if (it is null)
                throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
            throw new ArgumentException(
                $"Precondition failed: {subject} is null or empty (value: {AssertionFailedException.FormatValue(it)}).",
                subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="it"/> is null or empty, lazily evaluate state, log, and throw.</summary>
    [OverloadResolutionPriority(1)]
    [return: NotNull]
    public static string PreconditionNotNullOrEmptyElseThrow<TState>(this ILogger log,
                                                                     [NotNull] string? it,
                                                                     Func<TState> usefulState,
                                                                     [CallerArgumentExpression("usefulState")]
                                                                     string? label = "",
                                                                     [CallerArgumentExpression("it")] string? subject = null,
                                                                     [CallerMemberName] string action = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                var evaluated = StructuredState.EvaluateState(usefulState);
                log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                          evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                          action, subject);
            }
            if (it is null)
                throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
            throw new ArgumentException(
                $"Precondition failed: {subject} is null or empty (value: {AssertionFailedException.FormatValue(it)}).",
                subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }
#endif

    /// <summary>
    /// If <paramref name="it"/> is null, empty, or whitespace, log an error and throw
    /// <see cref="ArgumentNullException"/> (when null) or
    /// <see cref="ArgumentException"/> (when empty or whitespace). Otherwise, return <c>it</c>.
    /// </summary>
    [return: NotNull]
    public static string PreconditionNotNullOrWhitespaceElseThrow(this ILogger log,
                                                                  [NotNull] string? it,
                                                                  object? usefulState = null,
                                                                  [CallerArgumentExpression("usefulState")]
                                                                  string? label = "",
                                                                  [CallerArgumentExpression("it")] string? subject = null,
                                                                  [CallerMemberName] string action = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            if (log.IsEnabled(LogLevel.Error))
                log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                          usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                          action, subject);
            if (it is null)
                throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
            throw new ArgumentException(
                $"Precondition failed: {subject} is null or whitespace (value: {AssertionFailedException.FormatValue(it)}).",
                subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>If <paramref name="it"/> is null, empty, or whitespace, log with typed state and throw. Avoids boxing on pass.</summary>
    [return: NotNull]
    public static string PreconditionNotNullOrWhitespaceElseThrow<TState>(this ILogger log,
                                                                          [NotNull] string? it,
                                                                          TState usefulState,
                                                                          [CallerArgumentExpression("usefulState")]
                                                                          string? label = "",
                                                                          [CallerArgumentExpression("it")] string? subject = null,
                                                                          [CallerMemberName] string action = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                object? boxed = usefulState;
                log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                          boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                          action, subject);
            }
            if (it is null)
                throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
            throw new ArgumentException(
                $"Precondition failed: {subject} is null or whitespace (value: {AssertionFailedException.FormatValue(it)}).",
                subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="it"/> is null, empty, or whitespace, lazily evaluate state, log, and throw.</summary>
    [OverloadResolutionPriority(1)]
    [return: NotNull]
    public static string PreconditionNotNullOrWhitespaceElseThrow<TState>(this ILogger log,
                                                                          [NotNull] string? it,
                                                                          Func<TState> usefulState,
                                                                          [CallerArgumentExpression("usefulState")]
                                                                          string? label = "",
                                                                          [CallerArgumentExpression("it")] string? subject = null,
                                                                          [CallerMemberName] string action = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                var evaluated = StructuredState.EvaluateState(usefulState);
                log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                          evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                          action, subject);
            }
            if (it is null)
                throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
            throw new ArgumentException(
                $"Precondition failed: {subject} is null or whitespace (value: {AssertionFailedException.FormatValue(it)}).",
                subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }
#endif

    /// <summary>If <paramref name="postCondition"/> is false, log at <see cref="LogLevel.Error"/> and throw <see cref="PostconditionFailedException"/>.</summary>
    public static void PostconditionElseThrow(this ILogger log,
                                              [DoesNotReturnIf(false)] bool postCondition,
                                              object? usefulState = null,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = "",
                                              [CallerArgumentExpression("postCondition")]
                                              string? assertionExpression = "",
                                              [CallerMemberName] string action = "")
    {
        if (postCondition) return;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionFailed,
                      usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                      action, assertionExpression);
        throw new PostconditionFailedException(postCondition, assertionExpression);
    }

    /// <summary>If <paramref name="postCondition"/> is false, log with typed state and throw <see cref="PostconditionFailedException"/>. Avoids boxing on pass.</summary>
    public static void PostconditionElseThrow<TState>(this ILogger log,
                                                      [DoesNotReturnIf(false)] bool postCondition,
                                                      TState usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("postCondition")]
                                                      string? assertionExpression = "",
                                                      [CallerMemberName] string action = "")
    {
        if (postCondition) return;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionFailed,
                      boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                      action, assertionExpression);
        }
        throw new PostconditionFailedException(postCondition, assertionExpression);
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="postCondition"/> is false, lazily evaluate state, log, and throw <see cref="PostconditionFailedException"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static void PostconditionElseThrow<TState>(this ILogger log,
                                                      [DoesNotReturnIf(false)] bool postCondition,
                                                      Func<TState> usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("postCondition")]
                                                      string? assertionExpression = "",
                                                      [CallerMemberName] string action = "")
    {
        if (postCondition) return;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionFailed,
                      evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                      action, assertionExpression);
        }
        throw new PostconditionFailedException(postCondition, assertionExpression);
    }
#endif

    /// <summary>If <paramref name="it"/> is null, log an error and throw <see cref="PostconditionNotNullFailedException"/>. Otherwise, return <c>it</c>.</summary>
    [return: NotNull]
    public static T PostconditionNotNullElseThrow<T>(this ILogger log,
                                                     [NotNull] T? it,
                                                     object? usefulState = null,
                                                     [CallerArgumentExpression("usefulState")]
                                                     string? label = "",
                                                     [CallerArgumentExpression("it")] string? subject = null,
                                                     [CallerMemberName] string action = "")
    {
        if (it is null)
        {
            if (log.IsEnabled(LogLevel.Error))
                log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                          usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                          action, subject);
            throw new PostconditionNotNullFailedException(it, subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>If <paramref name="it"/> is null, log with typed state and throw <see cref="PostconditionNotNullFailedException"/>. Avoids boxing on pass.</summary>
    [return: NotNull]
    public static T PostconditionNotNullElseThrow<T, TState>(this ILogger log,
                                                             [NotNull] T? it,
                                                             TState usefulState,
                                                             [CallerArgumentExpression("usefulState")]
                                                             string? label = "",
                                                             [CallerArgumentExpression("it")] string? subject = null,
                                                             [CallerMemberName] string action = "")
    {
        if (it is null)
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                object? boxed = usefulState;
                log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                          boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                          action, subject);
            }
            throw new PostconditionNotNullFailedException(it, subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="it"/> is null, lazily evaluate state, log, and throw <see cref="PostconditionNotNullFailedException"/>.</summary>
    [OverloadResolutionPriority(1)]
    [return: NotNull]
    public static T PostconditionNotNullElseThrow<T, TState>(this ILogger log,
                                                             [NotNull] T? it,
                                                             Func<TState> usefulState,
                                                             [CallerArgumentExpression("usefulState")]
                                                             string? label = "",
                                                             [CallerArgumentExpression("it")] string? subject = null,
                                                             [CallerMemberName] string action = "")
    {
        if (it is null)
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                var evaluated = StructuredState.EvaluateState(usefulState);
                log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                          evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                          action, subject);
            }
            throw new PostconditionNotNullFailedException(it, subject);
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }
#endif

    /// <summary>
    /// If <paramref name="it"/> is null or empty, log an error and throw
    /// <see cref="PostconditionNotNullFailedException"/> (when null) or
    /// <see cref="PostconditionFailedException"/> (when empty). Otherwise, return <c>it</c>.
    /// </summary>
    [return: NotNull]
    public static string PostconditionNotNullOrEmptyElseThrow(this ILogger log,
                                                              [NotNull] string? it,
                                                              object? usefulState = null,
                                                              [CallerArgumentExpression("usefulState")]
                                                              string? label = "",
                                                              [CallerArgumentExpression("it")] string? subject = null,
                                                              [CallerMemberName] string action = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            if (log.IsEnabled(LogLevel.Error))
                log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                          usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                          action, subject);
            if (it is null)
                throw new PostconditionNotNullFailedException(it, subject);
            throw new PostconditionFailedException(it, subject,
                $"Postcondition failed: {subject} is null or empty (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>If <paramref name="it"/> is null or empty, log with typed state and throw. Avoids boxing on pass.</summary>
    [return: NotNull]
    public static string PostconditionNotNullOrEmptyElseThrow<TState>(this ILogger log,
                                                                      [NotNull] string? it,
                                                                      TState usefulState,
                                                                      [CallerArgumentExpression("usefulState")]
                                                                      string? label = "",
                                                                      [CallerArgumentExpression("it")] string? subject = null,
                                                                      [CallerMemberName] string action = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                object? boxed = usefulState;
                log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                          boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                          action, subject);
            }
            if (it is null)
                throw new PostconditionNotNullFailedException(it, subject);
            throw new PostconditionFailedException(it, subject,
                $"Postcondition failed: {subject} is null or empty (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="it"/> is null or empty, lazily evaluate state, log, and throw.</summary>
    [OverloadResolutionPriority(1)]
    [return: NotNull]
    public static string PostconditionNotNullOrEmptyElseThrow<TState>(this ILogger log,
                                                                      [NotNull] string? it,
                                                                      Func<TState> usefulState,
                                                                      [CallerArgumentExpression("usefulState")]
                                                                      string? label = "",
                                                                      [CallerArgumentExpression("it")] string? subject = null,
                                                                      [CallerMemberName] string action = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                var evaluated = StructuredState.EvaluateState(usefulState);
                log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                          evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                          action, subject);
            }
            if (it is null)
                throw new PostconditionNotNullFailedException(it, subject);
            throw new PostconditionFailedException(it, subject,
                $"Postcondition failed: {subject} is null or empty (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }
#endif

    /// <summary>
    /// If <paramref name="it"/> is null, empty, or whitespace, log an error and throw
    /// <see cref="PostconditionNotNullFailedException"/> (when null) or
    /// <see cref="PostconditionFailedException"/> (when empty or whitespace). Otherwise, return <c>it</c>.
    /// </summary>
    [return: NotNull]
    public static string PostconditionNotNullOrWhitespaceElseThrow(this ILogger log,
                                                                   [NotNull] string? it,
                                                                   object? usefulState = null,
                                                                   [CallerArgumentExpression("usefulState")]
                                                                   string? label = "",
                                                                   [CallerArgumentExpression("it")] string? subject = null,
                                                                   [CallerMemberName] string action = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            if (log.IsEnabled(LogLevel.Error))
                log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                          usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                          action, subject);
            if (it is null)
                throw new PostconditionNotNullFailedException(it, subject);
            throw new PostconditionFailedException(it, subject,
                $"Postcondition failed: {subject} is null or whitespace (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>If <paramref name="it"/> is null, empty, or whitespace, log with typed state and throw. Avoids boxing on pass.</summary>
    [return: NotNull]
    public static string PostconditionNotNullOrWhitespaceElseThrow<TState>(this ILogger log,
                                                                           [NotNull] string? it,
                                                                           TState usefulState,
                                                                           [CallerArgumentExpression("usefulState")]
                                                                           string? label = "",
                                                                           [CallerArgumentExpression("it")] string? subject = null,
                                                                           [CallerMemberName] string action = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                object? boxed = usefulState;
                log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                          boxed, LogAssert.StateLabelIfHelpful(action, label, boxed),
                          action, subject);
            }
            if (it is null)
                throw new PostconditionNotNullFailedException(it, subject);
            throw new PostconditionFailedException(it, subject,
                $"Postcondition failed: {subject} is null or whitespace (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

#if NET9_0_OR_GREATER
    /// <summary>If <paramref name="it"/> is null, empty, or whitespace, lazily evaluate state, log, and throw.</summary>
    [OverloadResolutionPriority(1)]
    [return: NotNull]
    public static string PostconditionNotNullOrWhitespaceElseThrow<TState>(this ILogger log,
                                                                           [NotNull] string? it,
                                                                           Func<TState> usefulState,
                                                                           [CallerArgumentExpression("usefulState")]
                                                                           string? label = "",
                                                                           [CallerArgumentExpression("it")] string? subject = null,
                                                                           [CallerMemberName] string action = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            if (log.IsEnabled(LogLevel.Error))
            {
                var evaluated = StructuredState.EvaluateState(usefulState);
                log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                          evaluated, LogAssert.StateLabelIfHelpful(action, label, evaluated),
                          action, subject);
            }
            if (it is null)
                throw new PostconditionNotNullFailedException(it, subject);
            throw new PostconditionFailedException(it, subject,
                $"Postcondition failed: {subject} is null or whitespace (value: {AssertionFailedException.FormatValue(it)}).");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }
#endif
}

using System.Diagnostics.CodeAnalysis;

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

public static partial class LogAssert
{
    // ── AssertNotNullOrEmpty ─────────────────────────────────────────────

    /// <summary>Log error if <paramref name="it"/> is null or empty. Returns <c>true</c> if valid.</summary>
    public static bool AssertNotNullOrEmpty(this ILogger log,
                                            [NotNullWhen(true)] string? it,
                                            object? usefulState = null,
                                            [CallerArgumentExpression("usefulState")]
                                            string? label = "",
                                            [CallerArgumentExpression("it")]
                                            string? subject = null,
                                            [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty, avoiding boxing <paramref name="usefulState"/> when valid.</summary>
    public static bool AssertNotNullOrEmpty<TState>(this ILogger log,
                                                    [NotNullWhen(true)] string? it,
                                                    TState usefulState,
                                                    [CallerArgumentExpression("usefulState")]
                                                    string? label = "",
                                                    [CallerArgumentExpression("it")]
                                                    string? subject = null,
                                                    [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or empty, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool AssertNotNullOrEmpty<TState>(this ILogger log,
                                                    [NotNullWhen(true)] string? it,
                                                    Func<TState> usefulState,
                                                    [CallerArgumentExpression("usefulState")]
                                                    string? label = "",
                                                    [CallerArgumentExpression("it")]
                                                    string? subject = null,
                                                    [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log error if <paramref name="it"/> is null or empty, binding <paramref name="value"/> when valid.</summary>
    public static bool AssertNotNullOrEmpty(this ILogger log,
                                            [NotNullWhen(true)] string? it,
                                            [NotNullWhen(true)] out string? value,
                                            object? usefulState = null,
                                            [CallerArgumentExpression("usefulState")]
                                            string? label = "",
                                            [CallerArgumentExpression("it")]
                                            string? subject = null,
                                            [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty, binding <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/>.</summary>
    public static bool AssertNotNullOrEmpty<TState>(this ILogger log,
                                                    [NotNullWhen(true)] string? it,
                                                    [NotNullWhen(true)] out string? value,
                                                    TState usefulState,
                                                    [CallerArgumentExpression("usefulState")]
                                                    string? label = "",
                                                    [CallerArgumentExpression("it")]
                                                    string? subject = null,
                                                    [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or empty, binding <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool AssertNotNullOrEmpty<TState>(this ILogger log,
                                                    [NotNullWhen(true)] string? it,
                                                    [NotNullWhen(true)] out string? value,
                                                    Func<TState> usefulState,
                                                    [CallerArgumentExpression("usefulState")]
                                                    string? label = "",
                                                    [CallerArgumentExpression("it")]
                                                    string? subject = null,
                                                    [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    // ── AssertNotNullOrWhitespace ────────────────────────────────────────

    /// <summary>Log error if <paramref name="it"/> is null or whitespace. Returns <c>true</c> if valid.</summary>
    public static bool AssertNotNullOrWhitespace(this ILogger log,
                                                 [NotNullWhen(true)] string? it,
                                                 object? usefulState = null,
                                                 [CallerArgumentExpression("usefulState")]
                                                 string? label = "",
                                                 [CallerArgumentExpression("it")]
                                                 string? subject = null,
                                                 [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace, avoiding boxing <paramref name="usefulState"/> when valid.</summary>
    public static bool AssertNotNullOrWhitespace<TState>(this ILogger log,
                                                         [NotNullWhen(true)] string? it,
                                                         TState usefulState,
                                                         [CallerArgumentExpression("usefulState")]
                                                         string? label = "",
                                                         [CallerArgumentExpression("it")]
                                                         string? subject = null,
                                                         [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or whitespace, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool AssertNotNullOrWhitespace<TState>(this ILogger log,
                                                         [NotNullWhen(true)] string? it,
                                                         Func<TState> usefulState,
                                                         [CallerArgumentExpression("usefulState")]
                                                         string? label = "",
                                                         [CallerArgumentExpression("it")]
                                                         string? subject = null,
                                                         [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log error if <paramref name="it"/> is null or whitespace, binding <paramref name="value"/> when valid.</summary>
    public static bool AssertNotNullOrWhitespace(this ILogger log,
                                                 [NotNullWhen(true)] string? it,
                                                 [NotNullWhen(true)] out string? value,
                                                 object? usefulState = null,
                                                 [CallerArgumentExpression("usefulState")]
                                                 string? label = "",
                                                 [CallerArgumentExpression("it")]
                                                 string? subject = null,
                                                 [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace, binding <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/>.</summary>
    public static bool AssertNotNullOrWhitespace<TState>(this ILogger log,
                                                         [NotNullWhen(true)] string? it,
                                                         [NotNullWhen(true)] out string? value,
                                                         TState usefulState,
                                                         [CallerArgumentExpression("usefulState")]
                                                         string? label = "",
                                                         [CallerArgumentExpression("it")]
                                                         string? subject = null,
                                                         [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or whitespace, binding <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool AssertNotNullOrWhitespace<TState>(this ILogger log,
                                                         [NotNullWhen(true)] string? it,
                                                         [NotNullWhen(true)] out string? value,
                                                         Func<TState> usefulState,
                                                         [CallerArgumentExpression("usefulState")]
                                                         string? label = "",
                                                         [CallerArgumentExpression("it")]
                                                         string? subject = null,
                                                         [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    // ── PreconditionNotNullOrEmpty ───────────────────────────────────────

    /// <summary>Log error if <paramref name="it"/> is null or empty. Returns <c>true</c> if valid.</summary>
    public static bool PreconditionNotNullOrEmpty(this ILogger log,
                                                  [NotNullWhen(true)] string? it,
                                                  object? usefulState = null,
                                                  [CallerArgumentExpression("usefulState")]
                                                  string? label = "",
                                                  [CallerArgumentExpression("it")]
                                                  string? subject = null,
                                                  [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty, avoiding boxing <paramref name="usefulState"/> when valid.</summary>
    public static bool PreconditionNotNullOrEmpty<TState>(this ILogger log,
                                                          [NotNullWhen(true)] string? it,
                                                          TState usefulState,
                                                          [CallerArgumentExpression("usefulState")]
                                                          string? label = "",
                                                          [CallerArgumentExpression("it")]
                                                          string? subject = null,
                                                          [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or empty, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PreconditionNotNullOrEmpty<TState>(this ILogger log,
                                                          [NotNullWhen(true)] string? it,
                                                          Func<TState> usefulState,
                                                          [CallerArgumentExpression("usefulState")]
                                                          string? label = "",
                                                          [CallerArgumentExpression("it")]
                                                          string? subject = null,
                                                          [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log error if <paramref name="it"/> is null or empty, binding <paramref name="value"/> when valid.</summary>
    public static bool PreconditionNotNullOrEmpty(this ILogger log,
                                                  [NotNullWhen(true)] string? it,
                                                  [NotNullWhen(true)] out string? value,
                                                  object? usefulState = null,
                                                  [CallerArgumentExpression("usefulState")]
                                                  string? label = "",
                                                  [CallerArgumentExpression("it")]
                                                  string? subject = null,
                                                  [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty, binding <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/>.</summary>
    public static bool PreconditionNotNullOrEmpty<TState>(this ILogger log,
                                                          [NotNullWhen(true)] string? it,
                                                          [NotNullWhen(true)] out string? value,
                                                          TState usefulState,
                                                          [CallerArgumentExpression("usefulState")]
                                                          string? label = "",
                                                          [CallerArgumentExpression("it")]
                                                          string? subject = null,
                                                          [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or empty, binding <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PreconditionNotNullOrEmpty<TState>(this ILogger log,
                                                          [NotNullWhen(true)] string? it,
                                                          [NotNullWhen(true)] out string? value,
                                                          Func<TState> usefulState,
                                                          [CallerArgumentExpression("usefulState")]
                                                          string? label = "",
                                                          [CallerArgumentExpression("it")]
                                                          string? subject = null,
                                                          [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    // ── PreconditionNotNullOrWhitespace ──────────────────────────────────

    /// <summary>Log error if <paramref name="it"/> is null or whitespace. Returns <c>true</c> if valid.</summary>
    public static bool PreconditionNotNullOrWhitespace(this ILogger log,
                                                       [NotNullWhen(true)] string? it,
                                                       object? usefulState = null,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace, avoiding boxing <paramref name="usefulState"/> when valid.</summary>
    public static bool PreconditionNotNullOrWhitespace<TState>(this ILogger log,
                                                               [NotNullWhen(true)] string? it,
                                                               TState usefulState,
                                                               [CallerArgumentExpression("usefulState")]
                                                               string? label = "",
                                                               [CallerArgumentExpression("it")]
                                                               string? subject = null,
                                                               [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or whitespace, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PreconditionNotNullOrWhitespace<TState>(this ILogger log,
                                                               [NotNullWhen(true)] string? it,
                                                               Func<TState> usefulState,
                                                               [CallerArgumentExpression("usefulState")]
                                                               string? label = "",
                                                               [CallerArgumentExpression("it")]
                                                               string? subject = null,
                                                               [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log error if <paramref name="it"/> is null or whitespace, binding <paramref name="value"/> when valid.</summary>
    public static bool PreconditionNotNullOrWhitespace(this ILogger log,
                                                       [NotNullWhen(true)] string? it,
                                                       [NotNullWhen(true)] out string? value,
                                                       object? usefulState = null,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace, binding <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/>.</summary>
    public static bool PreconditionNotNullOrWhitespace<TState>(this ILogger log,
                                                               [NotNullWhen(true)] string? it,
                                                               [NotNullWhen(true)] out string? value,
                                                               TState usefulState,
                                                               [CallerArgumentExpression("usefulState")]
                                                               string? label = "",
                                                               [CallerArgumentExpression("it")]
                                                               string? subject = null,
                                                               [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or whitespace, binding <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PreconditionNotNullOrWhitespace<TState>(this ILogger log,
                                                               [NotNullWhen(true)] string? it,
                                                               [NotNullWhen(true)] out string? value,
                                                               Func<TState> usefulState,
                                                               [CallerArgumentExpression("usefulState")]
                                                               string? label = "",
                                                               [CallerArgumentExpression("it")]
                                                               string? subject = null,
                                                               [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    // ── PostconditionNotNullOrEmpty ──────────────────────────────────────

    /// <summary>Log error if <paramref name="it"/> is null or empty. Returns <c>true</c> if valid.</summary>
    public static bool PostconditionNotNullOrEmpty(this ILogger log,
                                                   [NotNullWhen(true)] string? it,
                                                   object? usefulState = null,
                                                   [CallerArgumentExpression("usefulState")]
                                                   string? label = "",
                                                   [CallerArgumentExpression("it")]
                                                   string? subject = null,
                                                   [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty, avoiding boxing <paramref name="usefulState"/> when valid.</summary>
    public static bool PostconditionNotNullOrEmpty<TState>(this ILogger log,
                                                           [NotNullWhen(true)] string? it,
                                                           TState usefulState,
                                                           [CallerArgumentExpression("usefulState")]
                                                           string? label = "",
                                                           [CallerArgumentExpression("it")]
                                                           string? subject = null,
                                                           [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or empty, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PostconditionNotNullOrEmpty<TState>(this ILogger log,
                                                           [NotNullWhen(true)] string? it,
                                                           Func<TState> usefulState,
                                                           [CallerArgumentExpression("usefulState")]
                                                           string? label = "",
                                                           [CallerArgumentExpression("it")]
                                                           string? subject = null,
                                                           [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log error if <paramref name="it"/> is null or empty, binding <paramref name="value"/> when valid.</summary>
    public static bool PostconditionNotNullOrEmpty(this ILogger log,
                                                   [NotNullWhen(true)] string? it,
                                                   [NotNullWhen(true)] out string? value,
                                                   object? usefulState = null,
                                                   [CallerArgumentExpression("usefulState")]
                                                   string? label = "",
                                                   [CallerArgumentExpression("it")]
                                                   string? subject = null,
                                                   [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty, binding <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/>.</summary>
    public static bool PostconditionNotNullOrEmpty<TState>(this ILogger log,
                                                           [NotNullWhen(true)] string? it,
                                                           [NotNullWhen(true)] out string? value,
                                                           TState usefulState,
                                                           [CallerArgumentExpression("usefulState")]
                                                           string? label = "",
                                                           [CallerArgumentExpression("it")]
                                                           string? subject = null,
                                                           [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or empty, binding <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PostconditionNotNullOrEmpty<TState>(this ILogger log,
                                                           [NotNullWhen(true)] string? it,
                                                           [NotNullWhen(true)] out string? value,
                                                           Func<TState> usefulState,
                                                           [CallerArgumentExpression("usefulState")]
                                                           string? label = "",
                                                           [CallerArgumentExpression("it")]
                                                           string? subject = null,
                                                           [CallerMemberName] string action = "")
    {
        if (it is not null && it.Length > 0) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    // ── PostconditionNotNullOrWhitespace ─────────────────────────────────

    /// <summary>Log error if <paramref name="it"/> is null or whitespace. Returns <c>true</c> if valid.</summary>
    public static bool PostconditionNotNullOrWhitespace(this ILogger log,
                                                        [NotNullWhen(true)] string? it,
                                                        object? usefulState = null,
                                                        [CallerArgumentExpression("usefulState")]
                                                        string? label = "",
                                                        [CallerArgumentExpression("it")]
                                                        string? subject = null,
                                                        [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace, avoiding boxing <paramref name="usefulState"/> when valid.</summary>
    public static bool PostconditionNotNullOrWhitespace<TState>(this ILogger log,
                                                                [NotNullWhen(true)] string? it,
                                                                TState usefulState,
                                                                [CallerArgumentExpression("usefulState")]
                                                                string? label = "",
                                                                [CallerArgumentExpression("it")]
                                                                string? subject = null,
                                                                [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or whitespace, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PostconditionNotNullOrWhitespace<TState>(this ILogger log,
                                                                [NotNullWhen(true)] string? it,
                                                                Func<TState> usefulState,
                                                                [CallerArgumentExpression("usefulState")]
                                                                string? label = "",
                                                                [CallerArgumentExpression("it")]
                                                                string? subject = null,
                                                                [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log error if <paramref name="it"/> is null or whitespace, binding <paramref name="value"/> when valid.</summary>
    public static bool PostconditionNotNullOrWhitespace(this ILogger log,
                                                        [NotNullWhen(true)] string? it,
                                                        [NotNullWhen(true)] out string? value,
                                                        object? usefulState = null,
                                                        [CallerArgumentExpression("usefulState")]
                                                        string? label = "",
                                                        [CallerArgumentExpression("it")]
                                                        string? subject = null,
                                                        [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace, binding <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/>.</summary>
    public static bool PostconditionNotNullOrWhitespace<TState>(this ILogger log,
                                                                [NotNullWhen(true)] string? it,
                                                                [NotNullWhen(true)] out string? value,
                                                                TState usefulState,
                                                                [CallerArgumentExpression("usefulState")]
                                                                string? label = "",
                                                                [CallerArgumentExpression("it")]
                                                                string? subject = null,
                                                                [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log error if <paramref name="it"/> is null or whitespace, binding <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PostconditionNotNullOrWhitespace<TState>(this ILogger log,
                                                                [NotNullWhen(true)] string? it,
                                                                [NotNullWhen(true)] out string? value,
                                                                Func<TState> usefulState,
                                                                [CallerArgumentExpression("usefulState")]
                                                                string? label = "",
                                                                [CallerArgumentExpression("it")]
                                                                string? subject = null,
                                                                [CallerMemberName] string action = "")
    {
        if (it is not null && !string.IsNullOrWhiteSpace(it)) { value = it; return true; }
        value = it;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif
}

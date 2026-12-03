using System.Diagnostics.CodeAnalysis;

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// ILogger extension methods to log Assertion, Precondition, and Postcondition failures.
/// </summary>
public static partial class LogAssert
{
    /// <summary>
    /// If <paramref name="assertion"/> is false, log at <see cref="LogLevel.Error"/>.
    /// Otherwise, do nothing.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="assertion">the value being asserted as true</param>
    /// <param name="assertionExpression">
    /// Compiler generated: the expression being asserted as true.
    /// </param>
    /// <param name="usefulState">
    /// Anything helpful to see when scanning logs. Logged under property name "State".
    /// If an anonymous object (e.g. <c>new { UserId, OrderId }</c>), each property is
    /// logged as a separate structured property instead.
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="usefulState"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    /// <returns>The value of the <paramref name="assertion"/></returns>
    public static bool Assert(this ILogger log,
                              bool assertion,
                              object? usefulState = null,
                              [CallerArgumentExpression("usefulState")]
                              string? label = "",
                              [CallerArgumentExpression("assertion")]
                              string? assertionExpression = "",
                              [CallerMemberName] string action = "")
    {
        if (assertion) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, assertionExpression);
        return false;
    }

    /// <summary>
    /// If <paramref name="assertion"/> is false, log at <see cref="LogLevel.Error"/> with typed state.
    /// Avoids boxing value types when the assertion passes.
    /// </summary>
    public static bool Assert<TState>(this ILogger log,
                                      bool assertion,
                                      TState usefulState,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = "",
                                      [CallerArgumentExpression("assertion")]
                                      string? assertionExpression = "",
                                      [CallerMemberName] string action = "")
    {
        if (assertion) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, assertionExpression);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>
    /// If <paramref name="assertion"/> is false, evaluate <paramref name="usefulState"/> and log at <see cref="LogLevel.Error"/>.
    /// The factory is not invoked when the assertion passes or Error logging is disabled.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public static bool Assert<TState>(this ILogger log,
                                      bool assertion,
                                      Func<TState> usefulState,
                                      [CallerArgumentExpression("usefulState")]
                                      string? label = "",
                                      [CallerArgumentExpression("assertion")]
                                      string? assertionExpression = "",
                                      [CallerMemberName] string action = "")
    {
        if (assertion) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, assertionExpression);
        }
        return false;
    }
#endif

    // ── AssertNotNull ────────────────────────────────────────────────────

    /// <summary>Log an error if <paramref name="it"/> is null. Returns <c>true</c> if non-null, <c>false</c> if null.</summary>
    public static bool AssertNotNull<T>(this ILogger log,
                                        [NotNullWhen(true)] T? it,
                                        object? usefulState = null,
                                        [CallerArgumentExpression("usefulState")]
                                        string? label = "",
                                        [CallerArgumentExpression("it")]
                                        string? subject = null,
                                        [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if <paramref name="it"/> is null, avoiding boxing <paramref name="usefulState"/> when non-null.</summary>
    public static bool AssertNotNull<T, TState>(this ILogger log,
                                                [NotNullWhen(true)] T? it,
                                                TState usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("it")]
                                                string? subject = null,
                                                [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if <paramref name="it"/> is null, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool AssertNotNull<T, TState>(this ILogger log,
                                                [NotNullWhen(true)] T? it,
                                                Func<TState> usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("it")]
                                                string? subject = null,
                                                [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log an error if <paramref name="it"/> is null, binding <paramref name="value"/> for use in the non-null branch.</summary>
    public static bool AssertNotNull<T>(this ILogger log,
                                        [NotNullWhen(true)] T? it,
                                        [NotNullWhen(true)] out T? value,
                                        object? usefulState = null,
                                        [CallerArgumentExpression("usefulState")]
                                        string? label = "",
                                        [CallerArgumentExpression("it")]
                                        string? subject = null,
                                        [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) { value = it; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if <paramref name="it"/> is null, binding <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/> when non-null.</summary>
    public static bool AssertNotNull<T, TState>(this ILogger log,
                                                [NotNullWhen(true)] T? it,
                                                [NotNullWhen(true)] out T? value,
                                                TState usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("it")]
                                                string? subject = null,
                                                [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) { value = it; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if <paramref name="it"/> is null, binding <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool AssertNotNull<T, TState>(this ILogger log,
                                                [NotNullWhen(true)] T? it,
                                                [NotNullWhen(true)] out T? value,
                                                Func<TState> usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("it")]
                                                string? subject = null,
                                                [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) { value = it; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value. Returns <c>true</c> if non-null.</summary>
    public static bool AssertNotNull<T>(this ILogger log,
                                        [NotNullWhen(true)] T? it,
                                        object? usefulState = null,
                                        [CallerArgumentExpression("usefulState")]
                                        string? label = "",
                                        [CallerArgumentExpression("it")]
                                        string? subject = null,
                                        [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, avoiding boxing <paramref name="usefulState"/> when non-null.</summary>
    public static bool AssertNotNull<T, TState>(this ILogger log,
                                                [NotNullWhen(true)] T? it,
                                                TState usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("it")]
                                                string? subject = null,
                                                [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool AssertNotNull<T, TState>(this ILogger log,
                                                [NotNullWhen(true)] T? it,
                                                Func<TState> usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("it")]
                                                string? subject = null,
                                                [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, unwrapping it into <paramref name="value"/>.</summary>
    public static bool AssertNotNull<T>(this ILogger log,
                                        [NotNullWhen(true)] T? it,
                                        out T value,
                                        object? usefulState = null,
                                        [CallerArgumentExpression("usefulState")]
                                        string? label = "",
                                        [CallerArgumentExpression("it")]
                                        string? subject = null,
                                        [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) { value = it.Value; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, unwrapping into <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/>.</summary>
    public static bool AssertNotNull<T, TState>(this ILogger log,
                                                [NotNullWhen(true)] T? it,
                                                out T value,
                                                TState usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("it")]
                                                string? subject = null,
                                                [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) { value = it.Value; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, unwrapping into <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool AssertNotNull<T, TState>(this ILogger log,
                                                [NotNullWhen(true)] T? it,
                                                out T value,
                                                Func<TState> usefulState,
                                                [CallerArgumentExpression("usefulState")]
                                                string? label = "",
                                                [CallerArgumentExpression("it")]
                                                string? subject = null,
                                                [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) { value = it.Value; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    // ── Precondition ─────────────────────────────────────────────────────

    /// <summary>
    /// If <paramref name="preCondition"/> is false, log at <see cref="LogLevel.Error"/>.
    /// Otherwise, do nothing.
    /// </summary>
    public static bool Precondition(this ILogger log,
                                    bool preCondition,
                                    object? usefulState = null,
                                    [CallerArgumentExpression("usefulState")]
                                    string? label = "",
                                    [CallerArgumentExpression("preCondition")]
                                    string? assertionExpression = "",
                                    [CallerMemberName] string action = "")
    {
        if (preCondition) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, assertionExpression);
        return false;
    }

    /// <summary>
    /// If <paramref name="preCondition"/> is false, log at <see cref="LogLevel.Error"/> with typed state.
    /// Avoids boxing value types when the precondition passes.
    /// </summary>
    public static bool Precondition<TState>(this ILogger log,
                                            bool preCondition,
                                            TState usefulState,
                                            [CallerArgumentExpression("usefulState")]
                                            string? label = "",
                                            [CallerArgumentExpression("preCondition")]
                                            string? assertionExpression = "",
                                            [CallerMemberName] string action = "")
    {
        if (preCondition) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, assertionExpression);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>
    /// If <paramref name="preCondition"/> is false, evaluate <paramref name="usefulState"/> and log at <see cref="LogLevel.Error"/>.
    /// The factory is not invoked when the precondition passes or Error logging is disabled.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public static bool Precondition<TState>(this ILogger log,
                                            bool preCondition,
                                            Func<TState> usefulState,
                                            [CallerArgumentExpression("usefulState")]
                                            string? label = "",
                                            [CallerArgumentExpression("preCondition")]
                                            string? assertionExpression = "",
                                            [CallerMemberName] string action = "")
    {
        if (preCondition) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, assertionExpression);
        }
        return false;
    }
#endif

    // ── PreconditionNotNull ──────────────────────────────────────────────

    /// <summary>Log an error if <paramref name="it"/> is null. Returns <c>true</c> if non-null, <c>false</c> if null.</summary>
    public static bool PreconditionNotNull<T>(this ILogger log,
                                              [NotNullWhen(true)] T? it,
                                              object? usefulState = null,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = "",
                                              [CallerArgumentExpression("it")]
                                              string? subject = null,
                                              [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if <paramref name="it"/> is null, avoiding boxing <paramref name="usefulState"/> when non-null.</summary>
    public static bool PreconditionNotNull<T, TState>(this ILogger log,
                                                      [NotNullWhen(true)] T? it,
                                                      TState usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")]
                                                      string? subject = null,
                                                      [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if <paramref name="it"/> is null, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PreconditionNotNull<T, TState>(this ILogger log,
                                                      [NotNullWhen(true)] T? it,
                                                      Func<TState> usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")]
                                                      string? subject = null,
                                                      [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log an error if <paramref name="it"/> is null, binding <paramref name="value"/> for use in the non-null branch.</summary>
    public static bool PreconditionNotNull<T>(this ILogger log,
                                              [NotNullWhen(true)] T? it,
                                              [NotNullWhen(true)] out T? value,
                                              object? usefulState = null,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = "",
                                              [CallerArgumentExpression("it")]
                                              string? subject = null,
                                              [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) { value = it; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if <paramref name="it"/> is null, binding <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/> when non-null.</summary>
    public static bool PreconditionNotNull<T, TState>(this ILogger log,
                                                      [NotNullWhen(true)] T? it,
                                                      [NotNullWhen(true)] out T? value,
                                                      TState usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")]
                                                      string? subject = null,
                                                      [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) { value = it; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if <paramref name="it"/> is null, binding <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PreconditionNotNull<T, TState>(this ILogger log,
                                                      [NotNullWhen(true)] T? it,
                                                      [NotNullWhen(true)] out T? value,
                                                      Func<TState> usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")]
                                                      string? subject = null,
                                                      [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) { value = it; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value. Returns <c>true</c> if non-null.</summary>
    public static bool PreconditionNotNull<T>(this ILogger log,
                                              [NotNullWhen(true)] T? it,
                                              object? usefulState = null,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = "",
                                              [CallerArgumentExpression("it")]
                                              string? subject = null,
                                              [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, avoiding boxing <paramref name="usefulState"/> when non-null.</summary>
    public static bool PreconditionNotNull<T, TState>(this ILogger log,
                                                      [NotNullWhen(true)] T? it,
                                                      TState usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")]
                                                      string? subject = null,
                                                      [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PreconditionNotNull<T, TState>(this ILogger log,
                                                      [NotNullWhen(true)] T? it,
                                                      Func<TState> usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")]
                                                      string? subject = null,
                                                      [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, unwrapping it into <paramref name="value"/>.</summary>
    public static bool PreconditionNotNull<T>(this ILogger log,
                                              [NotNullWhen(true)] T? it,
                                              out T value,
                                              object? usefulState = null,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = "",
                                              [CallerArgumentExpression("it")]
                                              string? subject = null,
                                              [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) { value = it.Value; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, unwrapping into <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/>.</summary>
    public static bool PreconditionNotNull<T, TState>(this ILogger log,
                                                      [NotNullWhen(true)] T? it,
                                                      out T value,
                                                      TState usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")]
                                                      string? subject = null,
                                                      [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) { value = it.Value; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, unwrapping into <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PreconditionNotNull<T, TState>(this ILogger log,
                                                      [NotNullWhen(true)] T? it,
                                                      out T value,
                                                      Func<TState> usefulState,
                                                      [CallerArgumentExpression("usefulState")]
                                                      string? label = "",
                                                      [CallerArgumentExpression("it")]
                                                      string? subject = null,
                                                      [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) { value = it.Value; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    // ── Postcondition ────────────────────────────────────────────────────

    /// <summary>
    /// If <paramref name="postCondition"/> is false, log at <see cref="LogLevel.Error"/>.
    /// Otherwise, do nothing.
    /// </summary>
    public static bool Postcondition(this ILogger log,
                                     bool postCondition,
                                     object? usefulState = null,
                                     [CallerArgumentExpression("usefulState")]
                                     string? label = "",
                                     [CallerArgumentExpression("postCondition")]
                                     string? assertionExpression = "",
                                     [CallerMemberName] string action = "")
    {
        if (postCondition) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, assertionExpression);
        return false;
    }

    /// <summary>
    /// If <paramref name="postCondition"/> is false, log at <see cref="LogLevel.Error"/> with typed state.
    /// Avoids boxing value types when the postcondition passes.
    /// </summary>
    public static bool Postcondition<TState>(this ILogger log,
                                             bool postCondition,
                                             TState usefulState,
                                             [CallerArgumentExpression("usefulState")]
                                             string? label = "",
                                             [CallerArgumentExpression("postCondition")]
                                             string? assertionExpression = "",
                                             [CallerMemberName] string action = "")
    {
        if (postCondition) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, assertionExpression);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>
    /// If <paramref name="postCondition"/> is false, evaluate <paramref name="usefulState"/> and log at <see cref="LogLevel.Error"/>.
    /// The factory is not invoked when the postcondition passes or Error logging is disabled.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public static bool Postcondition<TState>(this ILogger log,
                                             bool postCondition,
                                             Func<TState> usefulState,
                                             [CallerArgumentExpression("usefulState")]
                                             string? label = "",
                                             [CallerArgumentExpression("postCondition")]
                                             string? assertionExpression = "",
                                             [CallerMemberName] string action = "")
    {
        if (postCondition) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, assertionExpression);
        }
        return false;
    }
#endif

    // ── PostconditionNotNull ─────────────────────────────────────────────

    /// <summary>Log an error if <paramref name="it"/> is null. Returns <c>true</c> if non-null, <c>false</c> if null.</summary>
    public static bool PostconditionNotNull<T>(this ILogger log,
                                               [NotNullWhen(true)] T? it,
                                               object? usefulState = null,
                                               [CallerArgumentExpression("usefulState")]
                                               string? label = "",
                                               [CallerArgumentExpression("it")]
                                               string? subject = null,
                                               [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if <paramref name="it"/> is null, avoiding boxing <paramref name="usefulState"/> when non-null.</summary>
    public static bool PostconditionNotNull<T, TState>(this ILogger log,
                                                       [NotNullWhen(true)] T? it,
                                                       TState usefulState,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if <paramref name="it"/> is null, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PostconditionNotNull<T, TState>(this ILogger log,
                                                       [NotNullWhen(true)] T? it,
                                                       Func<TState> usefulState,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log an error if <paramref name="it"/> is null, binding <paramref name="value"/> for use in the non-null branch.</summary>
    public static bool PostconditionNotNull<T>(this ILogger log,
                                               [NotNullWhen(true)] T? it,
                                               [NotNullWhen(true)] out T? value,
                                               object? usefulState = null,
                                               [CallerArgumentExpression("usefulState")]
                                               string? label = "",
                                               [CallerArgumentExpression("it")]
                                               string? subject = null,
                                               [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) { value = it; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if <paramref name="it"/> is null, binding <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/> when non-null.</summary>
    public static bool PostconditionNotNull<T, TState>(this ILogger log,
                                                       [NotNullWhen(true)] T? it,
                                                       [NotNullWhen(true)] out T? value,
                                                       TState usefulState,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) { value = it; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if <paramref name="it"/> is null, binding <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PostconditionNotNull<T, TState>(this ILogger log,
                                                       [NotNullWhen(true)] T? it,
                                                       [NotNullWhen(true)] out T? value,
                                                       Func<TState> usefulState,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
        where T : class
    {
        if (it is not null) { value = it; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value. Returns <c>true</c> if non-null.</summary>
    public static bool PostconditionNotNull<T>(this ILogger log,
                                               [NotNullWhen(true)] T? it,
                                               object? usefulState = null,
                                               [CallerArgumentExpression("usefulState")]
                                               string? label = "",
                                               [CallerArgumentExpression("it")]
                                               string? subject = null,
                                               [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) return true;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, avoiding boxing <paramref name="usefulState"/> when non-null.</summary>
    public static bool PostconditionNotNull<T, TState>(this ILogger log,
                                                       [NotNullWhen(true)] T? it,
                                                       TState usefulState,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, lazily evaluating <paramref name="usefulState"/> only on failure.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PostconditionNotNull<T, TState>(this ILogger log,
                                                       [NotNullWhen(true)] T? it,
                                                       Func<TState> usefulState,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) return true;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, unwrapping it into <paramref name="value"/>.</summary>
    public static bool PostconditionNotNull<T>(this ILogger log,
                                               [NotNullWhen(true)] T? it,
                                               out T value,
                                               object? usefulState = null,
                                               [CallerArgumentExpression("usefulState")]
                                               string? label = "",
                                               [CallerArgumentExpression("it")]
                                               string? subject = null,
                                               [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) { value = it.Value; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        return false;
    }

    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, unwrapping into <paramref name="value"/> and avoiding boxing <paramref name="usefulState"/>.</summary>
    public static bool PostconditionNotNull<T, TState>(this ILogger log,
                                                       [NotNullWhen(true)] T? it,
                                                       out T value,
                                                       TState usefulState,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) { value = it.Value; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            object? boxed = usefulState;
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         boxed, StateLabelIfHelpful(action, label, boxed),
                         action, subject);
        }
        return false;
    }

#if NET9_0_OR_GREATER
    /// <summary>Log an error if nullable value <paramref name="it"/> has no value, unwrapping into <paramref name="value"/> and lazily evaluating <paramref name="usefulState"/>.</summary>
    [OverloadResolutionPriority(1)]
    public static bool PostconditionNotNull<T, TState>(this ILogger log,
                                                       [NotNullWhen(true)] T? it,
                                                       out T value,
                                                       Func<TState> usefulState,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
        where T : struct
    {
        if (it.HasValue) { value = it.Value; return true; }
        value = default;
        if (log.IsEnabled(LogLevel.Error))
        {
            var evaluated = StructuredState.EvaluateState(usefulState);
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         evaluated, StateLabelIfHelpful(action, label, evaluated),
                         action, subject);
        }
        return false;
    }
#endif
}

using System.Diagnostics.CodeAnalysis;

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

public static partial class LogAssert
{
    /// <summary>Log error if <paramref name="it"/> is null.</summary>
    /// <returns>
    /// A <see cref="BoolString"/> containing <paramref name="it"/>
    /// and the result of the assertion.
    /// </returns>
    public static BoolString AssertNotNull(this ILogger log,
                                           [NotNull] string? it,
                                           object? usefulState = null,
                                           [CallerArgumentExpression("usefulState")]
                                           string? label = "",
                                           [CallerArgumentExpression("it")]
                                           string? subject = null,
                                           [CallerMemberName] string action = "")
    {
        var fail = it is null;
        if (fail && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty.</summary>
    /// <returns>
    /// A <see cref="BoolString"/> containing <paramref name="it"/>
    /// and the result of the assertion.
    /// </returns>
    public static BoolString AssertNotNullOrEmpty(this ILogger log,
                                              [NotNull] string? it,
                                              object? usefulState = null,
                                              [CallerArgumentExpression("usefulState")]
                                              string? label = "",
                                              [CallerArgumentExpression("it")]
                                              string? subject = null,
                                              [CallerMemberName] string action = "")
    {
        var fail = string.IsNullOrEmpty(it);
        if (fail && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.assertionNotNullOrEmptyFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace.</summary>
    /// <returns>
    /// A <see cref="BoolString"/> containing <paramref name="it"/>
    /// and the result of the assertion. 
    /// </returns>
    public static BoolString AssertNotNullOrWhitespace(this ILogger log,
                                                       [NotNull] string? it,
                                                       object? usefulState = null,
                                                       [CallerArgumentExpression("usefulState")]
                                                       string? label = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerMemberName] string action = "")
    {
        var fail = string.IsNullOrWhiteSpace(it);
        if (fail && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null.</summary>
    /// <returns>
    /// A <see cref="BoolString"/> containing <paramref name="it"/>
    /// and the result of the assertion.
    /// </returns>
    public static BoolString PreconditionNotNull(this ILogger log,
                                                  [NotNull] string? it,
                                                  object? usefulState = null,
                                                  [CallerArgumentExpression("usefulState")]
                                                  string? label = "",
                                                  [CallerArgumentExpression("it")]
                                                  string? subject = null,
                                                  [CallerMemberName] string action = "")
    {
        var fail = it is null;
        if (fail && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty.</summary>
    /// <returns>
    /// A <see cref="BoolString"/> containing <paramref name="it"/>
    /// and the result of the assertion.
    /// </returns>
    public static BoolString PreconditionNotNullOrEmpty(this ILogger log,
                                                        [NotNull] string? it,
                                                        object? usefulState = null,
                                                        [CallerArgumentExpression("usefulState")]
                                                        string? label = "",
                                                        [CallerArgumentExpression("it")]
                                                        string? subject = null,
                                                        [CallerMemberName] string action = "")
    {
        var fail = string.IsNullOrEmpty(it);
        if (fail && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.preconditionNotNullOrEmptyFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace.</summary>
    /// <returns>
    /// A <see cref="BoolString"/> containing <paramref name="it"/>
    /// and the result of the assertion. 
    /// </returns>
    public static BoolString PreconditionNotNullOrWhitespace(this ILogger log,
                                                             [NotNull] string? it,
                                                             object? usefulState = null,
                                                             [CallerArgumentExpression("usefulState")]
                                                             string? label = "",
                                                             [CallerArgumentExpression("it")]
                                                             string? subject = null,
                                                             [CallerMemberName] string action = "")
    {
        var fail = string.IsNullOrWhiteSpace(it);
        if (fail && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null.</summary>
    /// <returns>
    /// A <see cref="BoolString"/> containing <paramref name="it"/>
    /// and the result of the assertion.
    /// </returns>
    public static BoolString PostconditionNotNull(this ILogger log,
                                                   [NotNull] string? it,
                                                   object? usefulState = null,
                                                   [CallerArgumentExpression("usefulState")]
                                                   string? label = "",
                                                   [CallerArgumentExpression("it")]
                                                   string? subject = null,
                                                   [CallerMemberName] string action = "")
    {
        var fail = it is null;
        if (fail && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty.</summary>
    /// <returns>
    /// A <see cref="BoolString"/> containing <paramref name="it"/>
    /// and the result of the assertion.
    /// </returns>
    public static BoolString PostconditionNotNullOrEmpty(this ILogger log,
                                                         [NotNull] string? it,
                                                         object? usefulState = null,
                                                         [CallerArgumentExpression("usefulState")]
                                                         string? label = "",
                                                         [CallerArgumentExpression("it")]
                                                         string? subject = null,
                                                         [CallerMemberName] string action = "")
    {
        var fail = string.IsNullOrEmpty(it);
        if (fail && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.postconditionNotNullOrEmptyFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace.</summary>
    /// <returns>
    /// A <see cref="BoolString"/> containing <paramref name="it"/>
    /// and the result of the assertion. 
    /// </returns>
    public static BoolString PostconditionNotNullOrWhitespace(this ILogger log,
                                                              [NotNull] string? it,
                                                              object? usefulState = null,
                                                              [CallerArgumentExpression("usefulState")]
                                                              string? label = "",
                                                              [CallerArgumentExpression("it")]
                                                              string? subject = null,
                                                              [CallerMemberName] string action = "")
    {
        var fail = string.IsNullOrWhiteSpace(it);
        if (fail && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }
}

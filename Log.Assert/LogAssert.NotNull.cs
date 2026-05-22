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
                                           object? helpfulInformation = null,
                                           [CallerMemberName] string action = "",
                                           [CallerArgumentExpression("it")]
                                           string? subject = null,
                                           [CallerArgumentExpression("helpfulInformation")]
                                           string? label = "")
    {
        var fail = it is null;
        if (fail)
        {
            log.Error(TemplateStrings.assertionNotNullFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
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
                                              object? helpfulInformation = null,
                                              [CallerMemberName] string action = "",
                                              [CallerArgumentExpression("it")]
                                              string? subject = null,
                                              [CallerArgumentExpression("helpfulInformation")]
                                              string? label = "")
    {
        var fail = string.IsNullOrEmpty(it);
        if (fail)
        {
            log.Error(TemplateStrings.assertionNotNullOrEmptyFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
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
                                                       object? helpfulInformation = null,
                                                       [CallerMemberName] string action = "",
                                                       [CallerArgumentExpression("it")]
                                                       string? subject = null,
                                                       [CallerArgumentExpression("helpfulInformation")]
                                                       string? label = "")
    {
        var fail = string.IsNullOrWhiteSpace(it);
        if (fail)
        {
            log.Error(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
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
                                                  object? helpfulInformation = null,
                                                  [CallerMemberName] string action = "",
                                                  [CallerArgumentExpression("it")]
                                                  string? subject = null,
                                                  [CallerArgumentExpression("helpfulInformation")]
                                                  string? label = "")
    {
        var fail = it is null;
        if (fail)
        {
            log.Error(TemplateStrings.preconditionNotNullFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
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
                                                        object? helpfulInformation = null,
                                                        [CallerMemberName] string action = "",
                                                        [CallerArgumentExpression("it")]
                                                        string? subject = null,
                                                        [CallerArgumentExpression("helpfulInformation")]
                                                        string? label = "")
    {
        var fail = string.IsNullOrEmpty(it);
        if (fail)
        {
            log.Error(TemplateStrings.preconditionNotNullOrEmptyFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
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
                                                             object? helpfulInformation = null,
                                                             [CallerMemberName] string action = "",
                                                             [CallerArgumentExpression("it")]
                                                             string? subject = null,
                                                             [CallerArgumentExpression("helpfulInformation")]
                                                             string? label = "")
    {
        var fail = string.IsNullOrWhiteSpace(it);
        if (fail)
        {
            log.Error(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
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
                                                   object? helpfulInformation = null,
                                                   [CallerMemberName] string action = "",
                                                   [CallerArgumentExpression("it")]
                                                   string? subject = null,
                                                   [CallerArgumentExpression("helpfulInformation")]
                                                   string? label = "")
    {
        var fail = it is null;
        if (fail)
        {
            log.Error(TemplateStrings.postconditionNotNullFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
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
                                                         object? helpfulInformation = null,
                                                         [CallerMemberName] string action = "",
                                                         [CallerArgumentExpression("it")]
                                                         string? subject = null,
                                                         [CallerArgumentExpression("helpfulInformation")]
                                                         string? label = "")
    {
        var fail = string.IsNullOrEmpty(it);
        if (fail)
        {
            log.Error(TemplateStrings.postconditionNotNullOrEmptyFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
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
                                                              object? helpfulInformation = null,
                                                              [CallerMemberName] string action = "",
                                                              [CallerArgumentExpression("it")]
                                                              string? subject = null,
                                                              [CallerArgumentExpression("helpfulInformation")]
                                                              string? label = "")
    {
        var fail = string.IsNullOrWhiteSpace(it);
        if (fail)
        {
            log.Error(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
        }
        #pragma warning disable CS8777
        return new(!fail, it!);
        #pragma warning restore CS8777
    }
}

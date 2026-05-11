using System.Diagnostics.CodeAnalysis;

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

public static partial class LogAssert
{
    /// <summary>Log error if <paramref name="it"/> is null or empty. Returns <c>it!</c>.</summary>
    [return:NotNull]
    public static string AssertNotNullOrEmpty(this ILogger log,
                                              [NotNull] string? it,
                                              object? helpfulInformation = null,
                                              [CallerMemberName] string action = "",
                                              [CallerArgumentExpression("it")]
                                              string? subject = null,
                                              [CallerArgumentExpression("helpfulInformation")]
                                              string? label = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            log.Error(TemplateStrings.assertionNotNullOrEmptyFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace. Returns <c>it!</c>.</summary>
    [return:NotNull]
    public static string AssertNotNullOrWhitespace(this ILogger log,
                                                    [NotNull] string? it,
                                                    object? helpfulInformation = null,
                                                    [CallerMemberName] string action = "",
                                                    [CallerArgumentExpression("it")]
                                                    string? subject = null,
                                                    [CallerArgumentExpression("helpfulInformation")]
                                                    string? label = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            log.Error(TemplateStrings.assertionNotNullOrWhitespaceFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty. Returns <c>it!</c>.</summary>
    [return:NotNull]
    public static string PreconditionNotNullOrEmpty(this ILogger log,
                                                     [NotNull] string? it,
                                                     object? helpfulInformation = null,
                                                     [CallerMemberName] string action = "",
                                                     [CallerArgumentExpression("it")]
                                                     string? subject = null,
                                                     [CallerArgumentExpression("helpfulInformation")]
                                                     string? label = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            log.Error(TemplateStrings.preconditionNotNullOrEmptyFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace. Returns <c>it!</c>.</summary>
    [return:NotNull]
    public static string PreconditionNotNullOrWhitespace(this ILogger log,
                                                          [NotNull] string? it,
                                                          object? helpfulInformation = null,
                                                          [CallerMemberName] string action = "",
                                                          [CallerArgumentExpression("it")]
                                                          string? subject = null,
                                                          [CallerArgumentExpression("helpfulInformation")]
                                                          string? label = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            log.Error(TemplateStrings.preconditionNotNullOrWhitespaceFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or empty. Returns <c>it!</c>.</summary>
    [return:NotNull]
    public static string PostconditionNotNullOrEmpty(this ILogger log,
                                                      [NotNull] string? it,
                                                      object? helpfulInformation = null,
                                                      [CallerMemberName] string action = "",
                                                      [CallerArgumentExpression("it")]
                                                      string? subject = null,
                                                      [CallerArgumentExpression("helpfulInformation")]
                                                      string? label = "")
    {
        if (string.IsNullOrEmpty(it))
        {
            log.Error(TemplateStrings.postconditionNotNullOrEmptyFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }

    /// <summary>Log error if <paramref name="it"/> is null or whitespace. Returns <c>it!</c>.</summary>
    [return:NotNull]
    public static string PostconditionNotNullOrWhitespace(this ILogger log,
                                                           [NotNull] string? it,
                                                           object? helpfulInformation = null,
                                                           [CallerMemberName] string action = "",
                                                           [CallerArgumentExpression("it")]
                                                           string? subject = null,
                                                           [CallerArgumentExpression("helpfulInformation")]
                                                           string? label = "")
    {
        if (string.IsNullOrWhiteSpace(it))
        {
            log.Error(TemplateStrings.postconditionNotNullOrWhitespaceFailed,
                         action,
                         subject,
                         StateLabelIfHelpful(action, label, helpfulInformation),
                         helpfulInformation.ForLogging() ?? string.Empty);
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }
}

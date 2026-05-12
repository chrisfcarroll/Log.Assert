using System.Diagnostics.CodeAnalysis;

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// ILogger extension methods to log Assertion, Precondition, and Postcondition failures.
/// </summary>
public static class LogAssertElseThrow
{
    /// <summary>
    /// If <paramref name="assertion"/> is false, log at <see cref="LogLevel.Error"/>.
    /// Otherwise, do nothing.
    /// <p>Optionally also log <paramref name="helpfulInformation"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="assertion">the value being asserted as true</param>
    /// <param name="assertionExpression">
    /// Compiler generated: the expression being asserted as true.
    /// </param>
    /// <param name="helpfulInformation">
    /// anything you think would be helpful to see when scanning the logs. Will be logged
    /// under the property name "State".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="helpfulInformation"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    public static void AssertElseThrow(this ILogger log,
                                       bool assertion,
                                       object? helpfulInformation = null,
                                       [CallerMemberName] string action = "",
                                       [CallerArgumentExpression("assertion")]
                                       string? assertionExpression = "",
                                       [CallerArgumentExpression("helpfulInformation")]
                                       string? label = "")
    {
        if (assertion) return;
        log.Write(LogLevel.Error,
                  TemplateStrings.assertionFailed,
                  action,
                  assertionExpression,
                  LogAssert.StateLabelIfHelpful(action,label,helpfulInformation),
                  helpfulInformation.ForLogging() ?? string.Empty);
    }


    /// <summary>
    /// Log an error if <paramref name="it"/> is null.
    /// Either way, return <c>it!</c>.
    /// </summary>
    /// <remarks>
    /// For static nullability analysis, this method is equivalent to using the <c>!</c>
    /// operator.
    /// </remarks>
    /// <returns>
    /// <c>it!</c>, causing static analysis to assume that it is not null.
    /// </returns>
    [return: NotNull]
    public static T AssertNotNullElseThrow<T>(this ILogger log,
                                              [NotNull] T? it,
                                              object? helpfulInformation = null,
                                              [CallerMemberName] string action = "",
                                              [CallerArgumentExpression("it")] string? subject = null,
                                              [CallerArgumentExpression("helpfulInformation")]
                                              string? label = "")
    {
        if (it is null)
            log.Write(LogLevel.Error,
                      TemplateStrings.assertionNotNullFailed,
                      action,
                      subject,
                      LogAssert.StateLabelIfHelpful(action,label,helpfulInformation),
                      helpfulInformation.ForLogging() ?? string.Empty);
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }


    /// <summary>
    /// If <paramref name="preCondition"/> is false, log at <see cref="LogLevel.Error"/>.
    /// Otherwise, do nothing.
    /// <p>Optionally also log <paramref name="helpfulInformation"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="preCondition">the value being asserted as true</param>
    /// <param name="assertionExpression">
    /// Compiler generated: the expression being asserted as true.
    /// </param>
    /// <param name="helpfulInformation">
    /// anything you think would be helpful to see when scanning the logs. Will be logged
    /// under the property name "State".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="helpfulInformation"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    public static void PreconditionElseThrow(this ILogger log,
                                             bool preCondition,
                                             object? helpfulInformation = null,
                                             [CallerMemberName] string action = "",
                                             [CallerArgumentExpression("preCondition")]
                                             string? assertionExpression = "",
                                             [CallerArgumentExpression("helpfulInformation")]
                                             string? label = "")
    {
        if (preCondition) return;
        log.Write(LogLevel.Error,
                  TemplateStrings.preconditionFailed,
                  action,
                  assertionExpression,
                  LogAssert.StateLabelIfHelpful(action,label,helpfulInformation),
                  helpfulInformation.ForLogging() ?? string.Empty);
    }

    /// <summary>
    /// Log an error if <paramref name="it"/> is null.
    /// Either way, return <c>it!</c>.
    /// </summary>
    /// <remarks>
    /// For static nullability analysis, this method is equivalent to using the <c>!</c>
    /// operator.
    /// </remarks>
    /// <returns>
    /// <c>it!</c>, causing static analysis to assume that it is not null.
    /// </returns>
    [return: NotNull]
    public static T PreconditionNotNullElseThrow<T>(this ILogger log,
                                                    [NotNull] T? it,
                                                    object? helpfulInformation = null,
                                                    [CallerMemberName] string action = "",
                                                    [CallerArgumentExpression("it")] string? subject = null,
                                                    [CallerArgumentExpression("helpfulInformation")]
                                                    string? label = "")
    {
        if (it is null)
            log.Write(LogLevel.Error,
                      TemplateStrings.preconditionNotNullFailed,
                      action,
                      subject,
                      LogAssert.StateLabelIfHelpful(action,label,helpfulInformation),
                      helpfulInformation.ForLogging() ?? string.Empty);
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>
    /// If <paramref name="postCondition"/> is false, log at <see cref="LogLevel.Error"/>.
    /// Otherwise, do nothing.
    /// <p>Optionally also log <paramref name="helpfulInformation"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="postCondition">the value being asserted as true</param>
    /// <param name="assertionExpression">
    /// Compiler generated: the expression being asserted as true.
    /// </param>
    /// <param name="helpfulInformation">
    /// anything you think would be helpful to see when scanning the logs. Will be logged
    /// under the property name "State".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="helpfulInformation"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    public static void PostconditionElseThrow(this ILogger log,
                                              bool postCondition,
                                              object? helpfulInformation = null,
                                              [CallerMemberName] string action = "",
                                              [CallerArgumentExpression("postCondition")]
                                              string? assertionExpression = "",
                                              [CallerArgumentExpression("helpfulInformation")]
                                              string? label = "")
    {
        if (postCondition) return;
        log.Write(LogLevel.Error,
                  TemplateStrings.postconditionFailed,
                  action,
                  assertionExpression,
                  LogAssert.StateLabelIfHelpful(action,label,helpfulInformation),
                  helpfulInformation.ForLogging() ?? string.Empty);
    }

    /// <summary>
    /// Log an error if <paramref name="it"/> is null.
    /// Either way, return <c>it!</c>.
    /// </summary>
    /// <remarks>
    /// For static nullability analysis, this method is equivalent to using the <c>!</c>
    /// operator.
    /// </remarks>
    /// <returns>
    /// <c>it!</c>, causing static analysis to assume that it is not null.
    /// </returns>
    [return: NotNull]
    public static T PostconditionNotNullElseThrow<T>(this ILogger log,
                                                     [NotNull] T? it,
                                                     object? helpfulInformation = null,
                                                     [CallerMemberName] string action = "",
                                                     [CallerArgumentExpression("it")] string? subject = null,
                                                     [CallerArgumentExpression("helpfulInformation")]
                                                     string? label = "")
    {
        if (it is null)
            log.Write(LogLevel.Error,
                      TemplateStrings.postconditionNotNullFailed,
                      action,
                      subject,
                      LogAssert.StateLabelIfHelpful(action,label,helpfulInformation),
                      helpfulInformation.ForLogging() ?? string.Empty);
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }
}

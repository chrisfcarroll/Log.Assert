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
    /// If <paramref name="assertion"/> is false, log at <see cref="LogLevel.Error"/>
    /// and throw an <see cref="AssertionFailedException"/>. Otherwise, do nothing.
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
                      usefulState, LogAssert.StateLabelIfHelpful(action,label,usefulState),
                      action, assertionExpression);
        throw new AssertionFailedException($"Assertion failed: {assertionExpression}");
    }


    /// <summary>
    /// If <paramref name="it"/> is null, log an error and throw an
    /// <see cref="ArgumentNullException"/>. Otherwise, return <c>it</c>.
    /// </summary>
    /// <remarks>
    /// For static nullability analysis, this method is equivalent to using the <c>!</c>
    /// operator when the value is not null.
    /// </remarks>
    /// <returns>
    /// <paramref name="it"/>, causing static analysis to assume that it is not null.
    /// </returns>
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
                          usefulState, LogAssert.StateLabelIfHelpful(action,label,usefulState),
                          action, subject);
            throw new ArgumentNullException(subject, $"Assertion failed: {subject} is null.");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }


    /// <summary>
    /// If <paramref name="preCondition"/> is false, log at <see cref="LogLevel.Error"/>
    /// and throw a <see cref="PreconditionFailedException"/>. Otherwise, do nothing.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="preCondition">the value being asserted as true</param>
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
                      usefulState, LogAssert.StateLabelIfHelpful(action,label,usefulState),
                      action, assertionExpression);
        throw new PreconditionFailedException($"Precondition failed: {assertionExpression}");
    }

    /// <summary>
    /// If <paramref name="it"/> is null, log an error and throw an
    /// <see cref="ArgumentNullException"/>. Otherwise, return <c>it</c>.
    /// </summary>
    /// <remarks>
    /// For static nullability analysis, this method is equivalent to using the <c>!</c>
    /// operator when the value is not null.
    /// </remarks>
    /// <returns>
    /// <paramref name="it"/>, causing static analysis to assume that it is not null.
    /// </returns>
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
                          usefulState, LogAssert.StateLabelIfHelpful(action,label,usefulState),
                          action, subject);
            throw new ArgumentNullException(subject, $"Precondition failed: {subject} is null.");
        }
#pragma warning disable CS8777
        return it!;
#pragma warning restore CS8777
    }

    /// <summary>
    /// If <paramref name="postCondition"/> is false, log at <see cref="LogLevel.Error"/>
    /// and throw a <see cref="PostconditionFailedException"/>. Otherwise, do nothing.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="postCondition">the value being asserted as true</param>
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
                      usefulState, LogAssert.StateLabelIfHelpful(action,label,usefulState),
                      action, assertionExpression);
        throw new PostconditionFailedException($"Postcondition failed: {assertionExpression}");
    }

    /// <summary>
    /// If <paramref name="it"/> is null, log an error and throw an
    /// <see cref="ArgumentNullException"/>. Otherwise, return <c>it</c>.
    /// </summary>
    /// <remarks>
    /// For static nullability analysis, this method is equivalent to using the <c>!</c>
    /// operator when the value is not null.
    /// </remarks>
    /// <returns>
    /// <paramref name="it"/>, causing static analysis to assume that it is not null.
    /// </returns>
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
                          usefulState, LogAssert.StateLabelIfHelpful(action,label,usefulState),
                          action, subject);
            throw new ArgumentNullException(subject, $"Postcondition failed: {subject} is null.");
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }
}

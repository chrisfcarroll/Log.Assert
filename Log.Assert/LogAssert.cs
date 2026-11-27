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
    /// Log an error if <paramref name="it"/> is null.
    /// Either way, return <c>it!</c>.
    /// </summary>
    /// <remarks>
    /// For static nullability analysis, this method is equivalent to using the <c>!</c>
    /// operator.
    /// </remarks>
    /// <returns>
    /// <c>it!</c>, causing static analysis in your IDE to assume that it is not null.
    /// </returns>
    [return:NotNull]
    public static T AssertNotNull<T>(this ILogger log,
                                     [NotNull] T? it,
                                     object? usefulState = null,
                                     [CallerArgumentExpression("usefulState")]
                                     string? label = "",
                                     [CallerArgumentExpression("it")]
                                     string? subject = null,
                                     [CallerMemberName] string action = "")
    {
        if (it is null && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.assertionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }


    /// <summary>
    /// If <paramref name="preCondition"/> is false, log at <see cref="LogLevel.Error"/>.
    /// Otherwise, do nothing.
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
    /// <returns>The value of the <paramref name="preCondition"/></returns>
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
    /// Log an error if <paramref name="it"/> is null.
    /// Either way, return <c>it!</c>.
    /// </summary>
    /// <remarks>
    /// For static nullability analysis, this method is equivalent to using the <c>!</c>
    /// operator.
    /// </remarks>
    /// <returns>
    /// <c>it!</c>, causing static analysis in your IDE to assume that it is not null.
    /// </returns>
    [return:NotNull]
    public static T PreconditionNotNull<T>(this ILogger log,
                                            [NotNull] T? it,
                                            object? usefulState = null,
                                            [CallerArgumentExpression("usefulState")]
                                            string? label = "",
                                            [CallerArgumentExpression("it")]
                                            string? subject = null,
                                            [CallerMemberName] string action = "")
    {
        if (it is null && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.preconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }

    /// <summary>
    /// If <paramref name="postCondition"/> is false, log at <see cref="LogLevel.Error"/>.
    /// Otherwise, do nothing.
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
    /// <returns>The value of the <paramref name="postCondition"/></returns>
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
    /// Log an error if <paramref name="it"/> is null.
    /// Either way, return <c>it!</c>.
    /// </summary>
    /// <remarks>
    /// For static nullability analysis, this method is equivalent to using the <c>!</c>
    /// operator.
    /// </remarks>
    /// <returns>
    /// <c>it!</c>, causing static analysis in your IDE to assume that it is not null.
    /// </returns>
    [return:NotNull]
    public static T PostconditionNotNull<T>(this ILogger log,
                                        [NotNull] T? it,
                                        object? usefulState = null,
                                        [CallerArgumentExpression("usefulState")]
                                        string? label = "",
                                        [CallerArgumentExpression("it")]
                                        string? subject = null,
                                        [CallerMemberName] string action = "")
    {
        if (it is null && log.IsEnabled(LogLevel.Error))
        {
            log.ErrorState(TemplateStrings.postconditionNotNullFailed,
                         usefulState, StateLabelIfHelpful(action, label, usefulState),
                         action, subject);
        }
        #pragma warning disable CS8777
        return it!;
        #pragma warning restore CS8777
    }
}

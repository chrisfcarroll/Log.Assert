#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// ILogger extension methods for conditional logging.
/// </summary>
public static class LogIf
{
    /// <summary>
    /// If <paramref name="condition"/> is true, log at <paramref name="logLevel"/>.
    /// Either way, return <paramref name="condition"/>.
    /// </summary>
    public static bool If(this ILogger log,
                          bool condition,
                          object? usefulState = null,
                          [CallerArgumentExpression("usefulState")]
                          string? label = "",
                          LogLevel logLevel = LogLevel.Information,
                          [CallerArgumentExpression("condition")]
                          string? conditionExpression = "",
                          [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(logLevel)) return true;
        log.WriteState(logLevel, TemplateStrings.conditional,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, conditionExpression);
        return true;
    }

    /// <summary>
    /// If <paramref name="condition"/> is true, log at <see cref="LogLevel.Information"/>.
    /// Either way, return <paramref name="condition"/>.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="condition">the value being asserted as true</param>
    /// <param name="usefulState">
    /// Anything helpful to see when scanning logs. Logged under property name "State".
    /// If an anonymous object (e.g. <c>new { UserId, OrderId }</c>), each property is
    /// logged as a separate structured property instead.
    /// </param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="usefulState"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="conditionExpression">
    /// Compiler generated: the expression being tested.
    /// </param>
    public static bool InformationIf(this ILogger log,
                                     bool condition,
                                     object? usefulState = null,
                                     [CallerArgumentExpression("usefulState")]
                                     string? label = "",
                                     [CallerArgumentExpression("condition")]
                                     string? conditionExpression = "",
                                     [CallerMemberName] string action = "")
        => If(log,
              condition,
              usefulState,
              label,
              LogLevel.Information,
              conditionExpression,
              action);

    /// <summary>
    /// If <paramref name="condition"/> is true, log at <see cref="LogLevel.Warning"/>.
    /// Either way, return <paramref name="condition"/>.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="condition">the value being asserted as true</param>
    /// <param name="usefulState">
    /// Anything helpful to see when scanning logs. Logged under property name "State".
    /// If an anonymous object (e.g. <c>new { UserId, OrderId }</c>), each property is
    /// logged as a separate structured property instead.
    /// </param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="usefulState"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="conditionExpression">
    /// Compiler generated: the expression being tested.
    /// </param>
    public static bool WarnIf(this ILogger log,
                              bool condition,
                              object? usefulState = null,
                              [CallerArgumentExpression("usefulState")]
                              string? label = "",
                              [CallerArgumentExpression("condition")]
                              string? conditionExpression = "",
                              [CallerMemberName] string action = "")
        => If(log,
              condition,
              usefulState,
              label,
              LogLevel.Warning,
              conditionExpression,
              action);

    /// <summary>
    /// If <paramref name="condition"/> is true, log at <see cref="LogLevel.Error"/>.
    /// Either way, return <paramref name="condition"/>.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="condition">the value being asserted as true</param>
    /// <param name="usefulState">
    /// Anything helpful to see when scanning logs. Logged under property name "State".
    /// If an anonymous object (e.g. <c>new { UserId, OrderId }</c>), each property is
    /// logged as a separate structured property instead.
    /// </param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="usefulState"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="conditionExpression">
    /// Compiler generated: the expression being tested.
    /// </param>
    public static bool ErrorIf(this ILogger log,
                               bool condition,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = "",
                               [CallerArgumentExpression("condition")]
                               string? conditionExpression = "",
                               [CallerMemberName] string action = "")
        => If(log,
              condition,
              usefulState,
              label,
              LogLevel.Error,
              conditionExpression,
              action);

    /// <summary>If <paramref name="condition"/> is true, log at Debug. Also logs line number.</summary>
    public static bool DebugIf(this ILogger log,
                               bool condition,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = "",
                               [CallerArgumentExpression("condition")]
                               string? conditionExpression = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Debug)) return true;
        log.WriteState(LogLevel.Debug, TemplateStrings.conditionalWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line, conditionExpression);
        return true;
    }

#if EXTENSIONS_LOGGING
    /// <summary>If <paramref name="condition"/> is true, log at Trace. Also logs line number.</summary>
    public static bool TraceIf(this ILogger log,
                               bool condition,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = "",
                               [CallerArgumentExpression("condition")]
                               string? conditionExpression = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Trace)) return true;
        log.WriteState(LogLevel.Trace, TemplateStrings.conditionalWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line, conditionExpression);
        return true;
    }
#elif SERILOG
    /// <summary>If <paramref name="condition"/> is true, log at Verbose. Also logs line number.</summary>
    public static bool VerboseIf(this ILogger log,
                                 bool condition,
                                 object? usefulState = null,
                                 [CallerArgumentExpression("usefulState")]
                                 string? label = "",
                                 [CallerArgumentExpression("condition")]
                                 string? conditionExpression = "",
                                 [CallerLineNumber] int line = 0,
                                 [CallerMemberName] string action = "")
    {
        if (!condition) return false;
        if (!log.IsEnabled(LogLevel.Verbose)) return true;
        log.WriteState(LogLevel.Verbose, TemplateStrings.conditionalWithLine,
                usefulState, LogAssert.StateLabelIfHelpful(action, label, usefulState),
                action, line, conditionExpression);
        return true;
    }
#endif


#if EXTENSIONS_LOGGING
    /// <summary>
    /// If <paramref name="condition"/> is true, log at <see cref="LogLevel.Critical"/>.
    /// Either way, return <paramref name="condition"/>.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="condition">the value being asserted as true</param>
    /// <param name="usefulState">
    /// Anything helpful to see when scanning logs. Logged under property name "State".
    /// If an anonymous object (e.g. <c>new { UserId, OrderId }</c>), each property is
    /// logged as a separate structured property instead.
    /// </param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="usefulState"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="conditionExpression">
    /// Compiler generated: the expression being tested.
    /// </param>
    public static bool CriticalIf(this ILogger log,
                                  bool condition,
                                  object? usefulState = null,
                                  [CallerArgumentExpression("usefulState")]
                                  string? label = "",
                                  [CallerArgumentExpression("condition")]
                                  string? conditionExpression = "",
                                  [CallerMemberName] string action = "")
        => If(log,
              condition,
              usefulState,
              label,
              LogLevel.Critical,
              conditionExpression,
              action);
#elif SERILOG
    /// <summary>
    /// If <paramref name="condition"/> is true, log at <see cref="LogLevel.Fatal"/>.
    /// Either way, return <paramref name="condition"/>.
    /// <p>Optionally also log <paramref name="usefulState"/> under the property
    /// name "State", and log <paramref name="label"/> under the property name "Label".</p>
    /// </summary>
    /// <param name="log">your <see cref="ILogger"/></param>
    /// <param name="condition">the value being asserted as true</param>
    /// <param name="usefulState">
    /// Anything helpful to see when scanning logs. Logged under property name "State".
    /// If an anonymous object (e.g. <c>new { UserId, OrderId }</c>), each property is
    /// logged as a separate structured property instead.
    /// </param>
    /// <param name="label">
    /// Optional: a label to describe <paramref name="usefulState"/>. Will be logged
    /// under the property name "Label".
    /// </param>
    /// <param name="action">Compiler populated: the name of the member (for instance,
    /// the method) being logged. Will be logged under the property name "Action"</param>
    /// <param name="conditionExpression">
    /// Compiler generated: the expression being tested.
    /// </param>
    public static bool FatalIf(this ILogger log,
                               bool condition,
                               object? usefulState = null,
                               [CallerArgumentExpression("usefulState")]
                               string? label = "",
                               [CallerArgumentExpression("condition")]
                               string? conditionExpression = "",
                               [CallerMemberName] string action = "")
        => If(log,
              condition,
              usefulState,
              label,
              LogLevel.Fatal,
              conditionExpression,
              action);
#endif
}

using System.Reflection;

#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>
/// Handles expansion of anonymous-type usefulState into individual structured logging properties.
/// </summary>
static class StructuredState
{
    internal static bool IsAnonymousType(Type type)
        => type.Name.StartsWith("<>") && type.Name.Contains("AnonymousType");

    internal static void WriteState(this ILogger log, LogLevel level, string template,
        object? usefulState, string computedLabel, params object?[] leadingArgs)
    {
        object?[] args;
        var tmpl = ExpandTemplate(template, usefulState, computedLabel, leadingArgs, out args);
        log.Write(level, tmpl, args);
    }

    internal static void WriteState(this ILogger log, LogLevel level, Exception? ex, string template,
        object? usefulState, string computedLabel, params object?[] leadingArgs)
    {
        object?[] args;
        var tmpl = ExpandTemplate(template, usefulState, computedLabel, leadingArgs, out args);
        log.Write(level, ex, tmpl, args);
    }

    internal static void ErrorState(this ILogger log, string template,
        object? usefulState, string computedLabel, params object?[] leadingArgs)
    {
        object?[] args;
        var tmpl = ExpandTemplate(template, usefulState, computedLabel, leadingArgs, out args);
        log.Error(tmpl, args);
    }

    internal static void ErrorState(this ILogger log, Exception? ex, string template,
        object? usefulState, string computedLabel, params object?[] leadingArgs)
    {
        object?[] args;
        var tmpl = ExpandTemplate(template, usefulState, computedLabel, leadingArgs, out args);
        log.Error(ex, tmpl, args);
    }

    internal static void FatalState(this ILogger log, Exception? ex, string template,
        object? usefulState, string computedLabel, params object?[] leadingArgs)
    {
        object?[] args;
        var tmpl = ExpandTemplate(template, usefulState, computedLabel, leadingArgs, out args);
        log.Fatal(ex, tmpl, args);
    }

    static string ExpandTemplate(
        string template, object? usefulState, string computedLabel, object?[] leadingArgs,
        out object?[] args)
    {
        if (usefulState != null && IsAnonymousType(usefulState.GetType()))
        {
            var props = usefulState.GetType().GetProperties();
            if (props.Length > 0)
            {
                var parts = new string[props.Length];
                for (var i = 0; i < props.Length; i++)
                    parts[i] = props[i].Name + "={" + props[i].Name + "}";
                var stateTemplate = string.Join(", ", parts);
                var expandedTemplate = template.Replace("{Label}{State}", stateTemplate);

                args = new object?[leadingArgs.Length + props.Length];
                leadingArgs.CopyTo(args, 0);
                for (var i = 0; i < props.Length; i++)
                    args[leadingArgs.Length + i] = props[i].GetValue(usefulState);

                return expandedTemplate;
            }
        }

        args = new object?[leadingArgs.Length + 2];
        leadingArgs.CopyTo(args, 0);
        args[leadingArgs.Length] = computedLabel;
        args[leadingArgs.Length + 1] = usefulState.ForLogging() ?? (object)string.Empty;
        return template;
    }
}

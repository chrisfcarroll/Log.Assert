using System.Collections.Concurrent;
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

    static readonly ConcurrentDictionary<Type, AnonTypeInfo?> AnonTypeCache = new();

    sealed class AnonTypeInfo
    {
        public readonly PropertyInfo[] Properties;
        public readonly string TemplateFragment; // "PropA={PropA}, PropB={PropB}"
        public readonly string DestructuringTemplateFragment; // "PropA={@PropA}, PropB={@PropB}"

        public AnonTypeInfo(PropertyInfo[] properties, string templateFragment, string destructuringTemplateFragment)
        {
            Properties = properties;
            TemplateFragment = templateFragment;
            DestructuringTemplateFragment = destructuringTemplateFragment;
        }
    }

    static AnonTypeInfo? GetAnonTypeInfo(Type type)
    {
        return AnonTypeCache.GetOrAdd(type, static t =>
        {
            if (!IsAnonymousType(t)) return null;
            var props = t.GetProperties();
            if (props.Length == 0) return null;
            var parts = new string[props.Length];
            var destructuringParts = new string[props.Length];
            for (var i = 0; i < props.Length; i++)
            {
                parts[i] = props[i].Name + "={" + props[i].Name + "}";
                destructuringParts[i] = props[i].Name + "={@" + props[i].Name + "}";
            }
            return new AnonTypeInfo(props, string.Join(", ", parts), string.Join(", ", destructuringParts));
        });
    }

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

#if NET9_0_OR_GREATER
    internal static object? EvaluateState<TState>(Func<TState>? stateFactory)
    {
        if (stateFactory is null) return null;
        try { return stateFactory(); } catch { return null; }
    }
#endif

    static string ExpandTemplate(
        string template, object? usefulState, string computedLabel, object?[] leadingArgs,
        out object?[] args)
    {
        if (usefulState != null)
        {
            var info = GetAnonTypeInfo(usefulState.GetType());
            if (info != null)
            {
                // A template hinted to destructure {@State} also hints each anonymous property.
                // Custom templates without {Label}{State}/{Label}{@State} fall back to single-state logging.
                string? expandedTemplate = null;
                if (template.Contains("{Label}{@State}"))
                    expandedTemplate = template.Replace("{Label}{@State}", info.DestructuringTemplateFragment);
                else if (template.Contains("{Label}{State}"))
                    expandedTemplate = template.Replace("{Label}{State}", info.TemplateFragment);

                if (expandedTemplate != null)
                {
                    args = new object?[leadingArgs.Length + info.Properties.Length];
                    leadingArgs.CopyTo(args, 0);
                    for (var i = 0; i < info.Properties.Length; i++)
                        args[leadingArgs.Length + i] = ForLoggingState(info.Properties[i].GetValue(usefulState));

                    return expandedTemplate;
                }
            }
        }

        args = new object?[leadingArgs.Length + 2];
        leadingArgs.CopyTo(args, 0);
        args[leadingArgs.Length] = computedLabel;
        args[leadingArgs.Length + 1] = ForLoggingState(usefulState) ?? string.Empty;
        return template;
    }

    /// Pass the object itself so that {@State} destructures it, not a ToString().
    /// A declared ForLogging() method is still honoured.
    static object? ForLoggingState(object? usefulState)
    {
        if (usefulState is null) return null;
        if (Formatting.LoggableState.TryInvokeInstanceForLogging(usefulState, out var loggable)) return loggable;
#if EXTENSIONS_LOGGING
        // MEL throws from Log() if ToString() throws, Serilog doesn't.
        if (usefulState is not string)
            try { usefulState.ToString(); } catch { return string.Empty; }
#endif
        return usefulState;
    }
}

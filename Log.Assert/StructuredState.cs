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

        public AnonTypeInfo(PropertyInfo[] properties, string templateFragment)
        {
            Properties = properties;
            TemplateFragment = templateFragment;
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
            for (var i = 0; i < props.Length; i++)
                parts[i] = props[i].Name + "={" + props[i].Name + "}";
            return new AnonTypeInfo(props, string.Join(", ", parts));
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

    static string ExpandTemplate(
        string template, object? usefulState, string computedLabel, object?[] leadingArgs,
        out object?[] args)
    {
        if (usefulState != null)
        {
            var info = GetAnonTypeInfo(usefulState.GetType());
            if (info != null)
            {
                var expandedTemplate = template.Replace("{Label}{State}", info.TemplateFragment);

                args = new object?[leadingArgs.Length + info.Properties.Length];
                leadingArgs.CopyTo(args, 0);
                for (var i = 0; i < info.Properties.Length; i++)
                    args[leadingArgs.Length + i] = info.Properties[i].GetValue(usefulState);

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

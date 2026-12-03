using System.Collections;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

#if EXTENSIONS_LOGGING
namespace Log.Assert
#elif SERILOG
namespace Serilog.Assert
#endif
{
    /// <summary>
    /// An optional interface to remind you to add a ForLogging() method to your
    /// class, to mask or omit sensitive information and to record only as much
    /// state as is worthwhile.
    /// </summary>
    public interface ILoggable
    {
        /// <summary>
        /// Return worthwhile information about your object that masks or omits
        /// any sensitive information
        /// </summary>
        public object? ForLogging();
    }

    /// <summary>
    /// <c>ForLogging()</c> implementations for <see cref="IList{T}"/> and <see cref="IDictionary{TKey, TValue}"/>.
    /// </summary>
    public static class ForLoggingExtensions
    {
        internal const int DefaultMaxItemsToShow = 9;
        internal const int DefaultMaxProjectedItemsToShow = 999;

        /// <summary>
        /// Invokes <see cref="ILoggable.ForLogging"/>. Also ensures that calling
        /// <c>ForLogging()</c> on a non-collection type without a <c>ForLogging()</c>
        /// method emits CS1929 rather than CS0411.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static object? ForLogging(this ILoggable? value) => value?.ForLogging();

        /// <summary>
        /// Log an <see cref="IList{T}"/> by enumerating up to <paramref name="maxItemsToShow"/> items.
        /// </summary>
        [return: NotNullIfNotNull("list")]
        public static object? ForLogging<T>(this IList<T>? list, int maxItemsToShow = DefaultMaxItemsToShow) => list switch
        {
            null => null,
            _ when Formatting.LoggableState.TryInvokeInstanceForLogging(list, out var loggable) => loggable,
            _ => FormatList(list, maxItemsToShow)
        };

        /// <summary>
        /// Log an <see cref="IList{T}"/> by projecting and enumerating up to <paramref name="maxItemsToShow"/> items.
        /// </summary>
        [return: NotNullIfNotNull("list")]
        public static object? ForLogging<T, TP>(this IList<T>? list, Func<T, TP> projection, int maxItemsToShow = DefaultMaxProjectedItemsToShow) => list switch
        {
            null => null,
            _ => $"{{Count={list.Count}, Items={string.Join("\n", list.Take(Math.Max(0, maxItemsToShow)).Select(item => Formatting.LoggableState.FormatItem(projection(item))))}}}"
        };

        /// <summary>
        /// Log an <see cref="IDictionary{TKey, TValue}"/> by enumerating up to <paramref name="maxItemsToShow"/> entries.
        /// </summary>
        [return: NotNullIfNotNull("dict")]
        public static object? ForLogging<K, V>(this IDictionary<K, V>? dict, int maxItemsToShow = DefaultMaxItemsToShow) => dict switch
        {
            null => null,
            _ when Formatting.LoggableState.TryInvokeInstanceForLogging(dict, out var loggable) => loggable,
            _ => FormatDictionary(dict, maxItemsToShow)
        };

        /// <summary>
        /// Log an <see cref="IDictionary{TKey, TValue}"/> by projecting each key-value pair and enumerating up to <paramref name="maxItemsToShow"/> entries.
        /// </summary>
        [return: NotNullIfNotNull("dict")]
        public static object? ForLogging<K, V, TP>(this IDictionary<K, V>? dict, Func<KeyValuePair<K, V>, TP> projection, int maxItemsToShow = DefaultMaxProjectedItemsToShow) => dict switch
        {
            null => null,
            _ => $"{{Count={dict.Count}, Items={string.Join("\n", dict.Take(Math.Max(0, maxItemsToShow)).Select(kv => Formatting.LoggableState.FormatItem(projection(kv))))}}}"
        };

        /// <summary>
        /// Log an <see cref="IDictionary{TKey, TValue}"/> by projecting each key and value and enumerating up to <paramref name="maxItemsToShow"/> entries.
        /// </summary>
        [return: NotNullIfNotNull("dict")]
        public static object? ForLogging<K, V, TP>(this IDictionary<K, V>? dict, Func<K, V, TP> projection, int maxItemsToShow = DefaultMaxProjectedItemsToShow) => dict switch
        {
            null => null,
            _ => $"{{Count={dict.Count}, Items={string.Join("\n", dict.Take(Math.Max(0, maxItemsToShow)).Select(kv => Formatting.LoggableState.FormatItem(projection(kv.Key, kv.Value))))}}}"
        };

        internal static string FormatList<T>(IList<T> list, int maxItemsToShow)
            => $"{{Count={list.Count}, Items={string.Join("\n", list.Take(Math.Max(0, maxItemsToShow)).Select(item => Formatting.LoggableState.FormatItem(item)))}}}";

        internal static string FormatList(IList list, int maxItemsToShow)
        {
            var max = Math.Max(0, maxItemsToShow);
            var items = new List<string>(Math.Min(list.Count, max));
            var count = 0;
            foreach (var item in list)
            {
                if (count++ >= max) break;
                items.Add(Formatting.LoggableState.FormatItem(item));
            }
            return $"{{Count={list.Count}, Items={string.Join("\n", items)}}}";
        }

        internal static string FormatDictionary<K, V>(IDictionary<K, V> dict, int maxItemsToShow)
            => $"{{Count={dict.Count}, Items={string.Join("\n", dict.Take(Math.Max(0, maxItemsToShow)).Select(kv => $"{Formatting.LoggableState.FormatItem(kv.Key)}={Formatting.LoggableState.FormatItem(kv.Value)}"))}}}";

        internal static string FormatDictionary(IDictionary dict, int maxItemsToShow)
        {
            var max = Math.Max(0, maxItemsToShow);
            var items = new List<string>(Math.Min(dict.Count, max));
            var count = 0;
            foreach (DictionaryEntry entry in dict)
            {
                if (count++ >= max) break;
                items.Add($"{Formatting.LoggableState.FormatItem(entry.Key)}={Formatting.LoggableState.FormatItem(entry.Value)}");
            }
            return $"{{Count={dict.Count}, Items={string.Join("\n", items)}}}";
        }
    }
}

#if EXTENSIONS_LOGGING
namespace Log.Assert.Formatting
#elif SERILOG
namespace Serilog.Assert.Formatting
#endif
{
    /// <summary>
    /// Opt-in default implementation of <see cref="ILoggable.ForLogging"/>
    /// which works for any object. Import this namespace only when you want
    /// <c>ForLogging()</c> available on arbitrary types.
    /// </summary>
    public static class LoggableState
    {
        /// <summary>
        /// Returns something that is loggable for an object that has no declared
        /// ForLogging() method. For ValueTypes, returns the value
        /// itself. For dictionaries and lists, enumerates the first few items.
        /// Otherwise, returns ToString().
        ///
        /// <p>Override this default extension method by defining a
        /// <c>public object ForLogging()</c> on your class, to mask or omit
        /// sensitive information, and to control the logging of only as much state as is
        /// worthwhile.</p>
        ///
        /// <p>Optionally declaring your classes as <see cref="ILoggable"/> to
        /// enforce the override.</p>
        /// </summary>
        [return: NotNullIfNotNull("state")]
        public static object? ForLogging(this object? state)
        {
            return state switch
            {
                null => null,
                _ when TryInvokeInstanceForLogging(state, out var loggable) => loggable,
                ValueType => state,
                IDictionary dict => ForLoggingExtensions.FormatDictionary(dict, ForLoggingExtensions.DefaultMaxItemsToShow),
                IList list => ForLoggingExtensions.FormatList(list, ForLoggingExtensions.DefaultMaxItemsToShow),
                _ => ToStringNoThrowElseEmpty(state)
            };
        }

        internal static string ToStringNoThrowElseEmpty(object? value)
        {
            try { return value?.ToString() ?? ""; } catch { return ""; }
        }

        internal static string FormatItem(object? value)
        {
            if (value is null) return "";
            if (TryInvokeInstanceForLogging(value, out var loggable)) return ToStringNoThrowElseEmpty(loggable);
            return ToStringNoThrowElseEmpty(value);
        }

        static readonly ConcurrentDictionary<Type, MethodInfo?> ForLoggingMethodCache = new();

        internal static bool TryInvokeInstanceForLogging(object obj, out object? loggable)
        {
            try
            {
                if (obj is ILoggable loggableObj)
                {
                    loggable = loggableObj.ForLogging();
                    return true;
                }

                var type = obj.GetType();

                var method = ForLoggingMethodCache.GetOrAdd(type,
                                                            static t =>
                                                            {
#if NETSTANDARD2_0_OR_GREATER || NET5_0_OR_GREATER || NETFRAMEWORK
                                                                var mi = t.GetMethod(
                                                                    "ForLogging",
                                                                    BindingFlags.Instance | BindingFlags.Public,
                                                                    binder: null,
                                                                    types: Type.EmptyTypes,
                                                                    modifiers: null);
#else
                                                                var mi = t.GetMethod("ForLogging", BindingFlags.Instance | BindingFlags.Public);
                                                                if (mi is not null && mi.GetParameters().Length != 0) mi = null;
#endif
                                                                return mi is not null && mi.ReturnType != typeof(void) ? mi : null;
                                                            });

                if (method is null)
                {
                    loggable = null;
                    return false;
                }

                loggable = method.Invoke(obj, parameters: null);
                return true;
            }
            catch
            {
                loggable = null;
                return false;
            }
        }
    }
}

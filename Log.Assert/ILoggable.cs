using System.Collections.Concurrent;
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
    /// <c>ForLogging()</c> implementations for IList&lt;T> and List&lt;T>.
    /// </summary>
    public static class ForLoggingExtensions
    {
        /// <summary>
        /// Log an IList&lt;T> by enumerating the first few items.
        /// </summary>
        public static object? ForLogging<T>(this IList<T> list, int maxItemsToShow = 9) => list switch
        {
            null => null,
            _ => $"{{Count={list.Count}, Items={string.Join("\n", list.Take(Math.Max(0, maxItemsToShow)))}}}"
        };

        /// <summary>
        /// Log an IList&lt;T> by enumerating the first few items.
        /// </summary>
        public static object? ForLogging<T, TP>(this IList<T> list, Func<T, TP> projection, int maxItemsToShow = 999) => list switch
        {
            null => null,
            _ => $"{{Count={list.Count}, Items={string.Join("\n", list.Select(projection).Take(Math.Max(0, maxItemsToShow)))}}}"
        };

        /// <summary>
        /// Log a List&lt;T> by enumerating the first few items.
        /// </summary>
        public static object? ForLogging<T>(this List<T> list, int maxItemsToShow = 9) => list switch
        {
            null => null,
            _ => $"{{Count={list.Count}, Items={string.Join("\n", list.Take(Math.Max(0, maxItemsToShow)))}}}"
        };

        /// <summary>
        /// Log a List&lt;T> by enumerating the first few items.
        /// </summary>
        public static object? ForLogging<T, TP>(this List<T> list, Func<T, TP> projection, int maxItemsToShow = 999) => list switch
        {
            null => null,
            _ => $"{{Count={list.Count}, Items={string.Join("\n", list.Select(projection).Take(Math.Max(0, maxItemsToShow)))}}}"
        };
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
        /// itself. Otherwise, returns ToString().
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
        public static object? ForLogging<T>(this T state)
        {
            return state switch
            {
                null => null,
                _ when TryInvokeInstanceForLogging(state, out var loggable) => loggable,
                ValueType => state,
                _ => ToStringNoThrowElseEmpty(state)
            };
        }

        static string ToStringNoThrowElseEmpty<T>(T? value)
        {
            try { return value?.ToString() ?? ""; } catch { return ""; }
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

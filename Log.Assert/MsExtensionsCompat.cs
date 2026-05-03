#if EXTENSIONS_LOGGING
// Provides Serilog-compatible extension method names so the shared code can call
// log.Error / log.Write / log.Fatal regardless of which library is active.

namespace Log.Assert;

internal static class MsExtensionsCompat
{
    internal static void Error(this ILogger log, string message, params object?[] args)
        => log.LogError(message, args);

    internal static void Error(this ILogger log, Exception? ex, string message, params object?[] args)
        => log.LogError(ex, message, args);

    internal static void Fatal(this ILogger log, Exception? ex, string message, params object?[] args)
        => log.LogCritical(ex, message, args);

    internal static void Write(this ILogger log, LogLevel level, string message, params object?[] args)
        => log.Log(level, message, args);

    internal static void Write(this ILogger log, LogLevel level, Exception? ex, string message, params object?[] args)
        => log.Log(level, ex, message, args);
}
#endif

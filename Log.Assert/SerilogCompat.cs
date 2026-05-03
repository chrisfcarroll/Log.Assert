#if SERILOG
// Provides M.E.L-compatible extension method names so the shared code can call
// log.LogError / log.Log / log.LogCritical regardless of which library is active.

namespace Serilog.Assert;

internal static class SerilogCompat
{
    internal static void LogError(this ILogger log, string message, params object?[] args)
        => log.Error(message, args);

    internal static void LogError(this ILogger log, Exception? ex, string message, params object?[] args)
        => log.Error(ex, message, args);

    internal static void LogCritical(this ILogger log, Exception? ex, string message, params object?[] args)
        => log.Fatal(ex, message, args);

    internal static void Log(this ILogger log, LogLevel level, string message, params object?[] args)
        => log.Write(level, message, args);

    internal static void Log(this ILogger log, LogLevel level, Exception? ex, string message, params object?[] args)
        => log.Write(level, ex, message, args);
}
#endif

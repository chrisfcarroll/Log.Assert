#if EXTENSIONS_LOGGING
// Provides Serilog-compatible extension method names so the shared code can call
// log.Error / log.Write / log.Fatal regardless of which library is active.

namespace Log.Assert;

static class MsExtensionsCompat
{
    internal static void Error(this ILogger log, string message, params object?[] args)
        => log.LogError(message, args);

#if NETSTANDARD2_0_OR_GREATER || NET5_0_OR_GREATER
    internal static void Error(this ILogger log, Exception? ex, string message, params object?[] args)
        => log.LogError(ex, message, args);

    internal static void Fatal(this ILogger log, Exception? ex, string message, params object?[] args)
        => log.LogCritical(ex, message, args);

    internal static void Write(this ILogger log, LogLevel level, string message, params object?[] args)
        => log.Log(level, message, args);

    internal static void Write(this ILogger log, LogLevel level, Exception? ex, string message, params object?[] args)
        => log.Log(level, ex, message, args);
#else
    internal static void Error(this ILogger log, Exception? ex, string message, params object?[] args)
        => log.LogError(0, ex, message, args);

    internal static void Fatal(this ILogger log, Exception? ex, string message, params object?[] args)
        => log.LogCritical(0, ex, message, args);

    internal static void Write(this ILogger log, LogLevel level, string message, params object?[] args)
    {
        switch (level)
        {
            case LogLevel.Trace:       log.LogTrace(message, args);       break;
            case LogLevel.Debug:       log.LogDebug(message, args);       break;
            case LogLevel.Information: log.LogInformation(message, args); break;
            case LogLevel.Warning:     log.LogWarning(message, args);     break;
            case LogLevel.Error:       log.LogError(message, args);       break;
            case LogLevel.Critical:    log.LogCritical(message, args);    break;
        }
    }

    internal static void Write(this ILogger log, LogLevel level, Exception? ex, string message, params object?[] args)
    {
        switch (level)
        {
            case LogLevel.Trace:       log.LogTrace(0, ex, message, args);       break;
            case LogLevel.Debug:       log.LogDebug(0, ex, message, args);       break;
            case LogLevel.Information: log.LogInformation(0, ex, message, args); break;
            case LogLevel.Warning:     log.LogWarning(0, ex, message, args);     break;
            case LogLevel.Error:       log.LogError(0, ex, message, args);       break;
            case LogLevel.Critical:    log.LogCritical(0, ex, message, args);    break;
        }
    }
#endif
}
#endif

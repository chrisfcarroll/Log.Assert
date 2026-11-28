using Log.Assert.Formatting;
using Microsoft.Extensions.Logging;

namespace Log.Assert.Tests;

public class TestLogger : ILogger
{
    public ILogger Log => this;

    public List<LogEntry> Entries { get; } = new();

    public LogEntry Last => Entries[Entries.Count - 1];

#if NET8_0_OR_GREATER
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
#else
    public IDisposable? BeginScope<TState>(TState state) => null;
#endif

    public bool IsEnabled(LogLevel logLevel) => true;

    void ILogger.Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
                             Func<TState, Exception?, string> formatter)
        => DoLog(logLevel, formatter(state, exception), exception, ExtractProperties(state));

    protected virtual void DoLog(LogLevel logLevel, string message, Exception? exception,
                                 Dictionary<string, object?>? properties)
    {
        Entries.Add(new LogEntry(logLevel, message, exception, properties));
    }

    static Dictionary<string, object?>? ExtractProperties<TState>(TState state)
    {
        if (state is IEnumerable<KeyValuePair<string, object?>> kvps)
        {
            var dict = new Dictionary<string, object?>();
            foreach (var kvp in kvps)
                if (kvp.Key != "{OriginalFormat}")
                    dict[kvp.Key] = kvp.Value;
            return dict.Count > 0 ? dict : null;
        }
        return null;
    }

    public record LogEntry(LogLevel Level,
                           string Message,
                           Exception? Exception,
                           Dictionary<string,object?>? Properties = null)
    {
        public override string ToString() =>
            $"{Level} {Message} {Exception?.Message ?? ""} " +
            $"{string.Join("|",Properties?.Select(kv=> $"{kv.Key}={kv.Value.ForLogging()}") ?? [])}";
    }
}

public class TestLogger<T> : TestLogger, ILogger<T>
{
    protected override void DoLog(LogLevel logLevel, string message, Exception? exception,
                                  Dictionary<string, object?>? properties)
    {
        Entries.Add(new LogEntry(logLevel, typeof(T).Name + ":" + message, exception, properties));
    }
}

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
        => DoLog(logLevel, formatter(state, exception), exception);

    protected virtual void DoLog(LogLevel logLevel, string message, Exception? exception)
    {
        Entries.Add(new LogEntry(logLevel, message, exception));
    }

    public record LogEntry(LogLevel Level, string Message, Exception? Exception);
}

public class TestLogger<T> : TestLogger, ILogger<T>
{
    protected override void DoLog(LogLevel logLevel, string message, Exception? exception)
    {
        Entries.Add(new LogEntry(logLevel, typeof(T).Name + ":" + message, exception));
    }
}

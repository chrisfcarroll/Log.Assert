using Serilog.Assert.Formatting;
using Serilog.Core;
using Serilog.Events;

namespace Serilog.Assert.Tests;

public class TestLogger
{
    readonly TestSink _sink = new();
    public ILogger Log { get; }

    public TestLogger()
    {
        Log = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.Sink(_sink)
            .CreateLogger();
    }

    public List<LogEntry> Entries => _sink.Entries;
    public LogEntry Last => Entries[Entries.Count - 1];

    public record LogEntry(LogEventLevel Level,
                           string Message,
                           Exception? Exception,
                           Dictionary<string,object?>? Properties = null)
    {
        public override string ToString() =>
            $"{Level} {Message} {Exception?.Message ?? ""} " +
            $"{string.Join("|",Properties?.Select(kv=> $"{kv.Key}={kv.Value.ForLogging()}") ?? [])}";
    }

    class TestSink : ILogEventSink
    {
        public List<LogEntry> Entries { get; } = new();

        public void Emit(LogEvent logEvent)
        {
            Dictionary<string, object?>? properties = null;
            if (logEvent.Properties.Count > 0)
            {
                properties = new Dictionary<string, object?>();
                foreach (var kvp in logEvent.Properties)
                    properties[kvp.Key] = (kvp.Value is ScalarValue sv) ? sv.Value : kvp.Value;
            }
            Entries.Add(new LogEntry(
                logEvent.Level,
                logEvent.RenderMessage(),
                logEvent.Exception,
                properties));
        }
    }
}

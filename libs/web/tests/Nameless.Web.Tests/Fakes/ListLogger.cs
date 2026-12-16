using Microsoft.Extensions.Logging;

namespace Nameless.Web.Fakes;

/// <summary>
///     An <see cref="ILogger{TCategoryName}"/> that keeps every entry in memory.
/// </summary>
internal sealed class ListLogger<T> : ILogger<T> {
    private readonly List<(LogLevel Level, string Message)> _entries = [];

    public IReadOnlyList<(LogLevel Level, string Message)> Entries {
        get { lock (_entries) { return [.. _entries]; } }
    }

    public int Count(LogLevel level) {
        return Entries.Count(entry => entry.Level == level);
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull {
        return null;
    }

    public bool IsEnabled(LogLevel logLevel) {
        return true;
    }

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) {
        lock (_entries) { _entries.Add((logLevel, formatter(state, exception))); }
    }
}

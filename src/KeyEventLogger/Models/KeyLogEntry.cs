using System;
using Avalonia.Input;

namespace KeyEventLogger.Models;

/// <summary>
/// Uygulama penceresi odaktayken yakalanan tekil bir tuş olayını temsil eden model sınıfı.
/// </summary>
public class KeyLogEntry
{
    public DateTimeOffset Timestamp { get; }
    public Key Key { get; }
    public KeyModifiers Modifiers { get; }
    public string EventType { get; }

    public string FormattedTimestamp => Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff");
    public string KeyName => Key.ToString();
    public string ModifiersText => Modifiers == KeyModifiers.None ? "-" : Modifiers.ToString();
    public bool IsKeyDown => string.Equals(EventType, "KeyDown", StringComparison.Ordinal);

    public KeyLogEntry(DateTimeOffset timestamp, Key key, KeyModifiers modifiers, string eventType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);

        Timestamp = timestamp;
        Key = key;
        Modifiers = modifiers;
        EventType = eventType;
    }

    public string ToFormattedLine()
    {
        return $"[{FormattedTimestamp}] [{EventType}] Tuş: {KeyName,-16} | Niteleyiciler: {ModifiersText}";
    }

    public override string ToString() => ToFormattedLine();
}

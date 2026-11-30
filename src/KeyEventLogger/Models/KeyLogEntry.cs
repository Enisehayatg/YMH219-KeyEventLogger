using System;
using Avalonia.Input;

namespace KeyEventLogger.Models;

/// <summary>
/// Uygulama penceresi odaktayken yakalanan tekil bir tuş olayını temsil eden model sınıfı.
/// </summary>
public class KeyLogEntry
{
    public DateTimeOffset Timestamp { get; init; }
    public Key Key { get; init; }
    public KeyModifiers Modifiers { get; init; }
    public string EventType { get; init; } = string.Empty;

    // TODO: Sonraki aşamada kurucu metod, biçimlendirme ve doğrulama mantığı eklenecek.
}

using System.Collections.Generic;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Yalnızca uygulama penceresi aktif (odakta) iken Avalonia arayüzü üzerinden
/// gelen tuş olaylarını yöneten servis sınıfı. Global sistem hook'u kullanmaz.
/// </summary>
public class KeyLoggerService
{
    private readonly List<KeyLogEntry> _entries = new();

    public bool IsLogging { get; private set; }

    public IReadOnlyList<KeyLogEntry> Entries => _entries.AsReadOnly();

    // TODO: Sonraki aşamada Start, Stop, Clear ve RecordKeyEvent metotları uygulanacak.
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Input;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Yalnızca uygulama penceresi aktif (odakta) iken Avalonia arayüzü üzerinden
/// gelen tuş olaylarını yöneten ve temel istatistikleri hesaplayan servis sınıfı.
/// Global sistem hook'u kullanmaz.
/// </summary>
public class KeyLoggerService
{
    private readonly ObservableCollection<KeyLogEntry> _entries = new();
    private readonly Dictionary<Key, int> _keyPressCounts = new();

    public ReadOnlyObservableCollection<KeyLogEntry> Entries { get; }

    public bool IsLogging { get; private set; }
    public bool CaptureKeyUp { get; set; } = true;

    public int TotalKeyPressCount { get; private set; }
    public int TotalEventCount => _entries.Count;
    public string MostFrequentKey { get; private set; } = "-";
    public int MostFrequentKeyCount { get; private set; }

    public event EventHandler? StateChanged;
    public event EventHandler<KeyLogEntry>? EntryRecorded;

    public KeyLoggerService()
    {
        Entries = new ReadOnlyObservableCollection<KeyLogEntry>(_entries);
    }

    public void Start()
    {
        if (IsLogging)
        {
            return;
        }

        IsLogging = true;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Stop()
    {
        if (!IsLogging)
        {
            return;
        }

        IsLogging = false;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        _entries.Clear();
        _keyPressCounts.Clear();
        TotalKeyPressCount = 0;
        MostFrequentKey = "-";
        MostFrequentKeyCount = 0;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Yalnızca kayıt aktifken ve uygulama penceresi odaktayken tuş olayını kaydeder.
    /// </summary>
    public KeyLogEntry? RecordKeyEvent(
        Key key,
        KeyModifiers modifiers,
        string eventType,
        bool isWindowActive)
    {
        if (!IsLogging || !isWindowActive || key == Key.None)
        {
            return null;
        }

        if (string.Equals(eventType, "KeyUp", StringComparison.Ordinal) && !CaptureKeyUp)
        {
            return null;
        }

        var entry = new KeyLogEntry(DateTimeOffset.Now, key, modifiers, eventType);
        _entries.Add(entry);

        if (entry.IsKeyDown)
        {
            UpdateStatistics(key);
        }

        EntryRecorded?.Invoke(this, entry);
        StateChanged?.Invoke(this, EventArgs.Empty);
        return entry;
    }

    private void UpdateStatistics(Key key)
    {
        TotalKeyPressCount++;

        int updatedCount = _keyPressCounts.TryGetValue(key, out int existing)
            ? existing + 1
            : 1;
        _keyPressCounts[key] = updatedCount;

        if (updatedCount > MostFrequentKeyCount)
        {
            MostFrequentKeyCount = updatedCount;
            MostFrequentKey = key.ToString();
        }
    }
}

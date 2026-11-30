using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KeyEventLogger.Interfaces;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Tuş günlüğü kayıtlarını StreamWriter kullanarak .txt dosyasına aktaran servis sınıfı.
/// </summary>
public class FileExportService : IFileExportService
{
    public async Task ExportAsync(
        IEnumerable<KeyLogEntry> entries,
        string filePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        List<KeyLogEntry> snapshot = new(entries);

        await using var writer = new StreamWriter(
            filePath,
            append: false,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        await writer.WriteLineAsync("====================================================================".AsMemory(), cancellationToken);
        await writer.WriteLineAsync("Key Event Logger (Eğitsel) - Tuş Olayı Günlüğü".AsMemory(), cancellationToken);
        await writer.WriteLineAsync($"Dışa Aktarım Zamanı : {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss.fff}".AsMemory(), cancellationToken);
        await writer.WriteLineAsync($"Toplam Kayıt Sayısı : {snapshot.Count}".AsMemory(), cancellationToken);
        await writer.WriteLineAsync("Not: Kayıtlar yalnızca uygulama penceresi odaktayken yakalanmıştır.".AsMemory(), cancellationToken);
        await writer.WriteLineAsync("====================================================================".AsMemory(), cancellationToken);
        await writer.WriteLineAsync(string.Empty.AsMemory(), cancellationToken);

        foreach (KeyLogEntry entry in snapshot)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await writer.WriteLineAsync(entry.ToFormattedLine().AsMemory(), cancellationToken);
        }

        await writer.FlushAsync(cancellationToken);
    }
}

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KeyEventLogger.Models;

namespace KeyEventLogger.Interfaces;

/// <summary>
/// Yakalanan tuş günlüklerini dışa aktarma işlemlerini soyutlayan arayüz.
/// </summary>
public interface IFileExportService
{
    /// <summary>
    /// Tuş günlüğü kayıtlarını belirtilen dosya yoluna asenkron olarak aktarır.
    /// </summary>
    Task ExportAsync(
        IEnumerable<KeyLogEntry> entries,
        string filePath,
        CancellationToken cancellationToken = default);
}

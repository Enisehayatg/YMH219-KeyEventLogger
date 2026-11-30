using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KeyEventLogger.Interfaces;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Tuş günlüğü kayıtlarını dosya sistemine aktaran servis sınıfı.
/// </summary>
public class FileExportService : IFileExportService
{
    public Task ExportAsync(
        IEnumerable<KeyLogEntry> entries,
        string filePath,
        CancellationToken cancellationToken = default)
    {
        // TODO: Sonraki aşamada dosya dışa aktarma mantığı (TXT/CSV/JSON) uygulanacak.
        throw new NotImplementedException();
    }
}

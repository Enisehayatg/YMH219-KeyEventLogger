using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using KeyEventLogger.Interfaces;
using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger.Views;

/// <summary>
/// Ana uygulama penceresi. Güvenlik gereği global hook kullanmaz;
/// tuş olaylarını yalnızca bu pencere aktif (odakta) iken yakalar.
/// </summary>
public partial class MainWindow : Window
{
    private static readonly IBrush ActiveBackgroundBrush = new SolidColorBrush(Color.Parse("#2212B76A"));
    private static readonly IBrush ActiveBorderBrush = new SolidColorBrush(Color.Parse("#8812B76A"));
    private static readonly IBrush ActiveForegroundBrush = new SolidColorBrush(Color.Parse("#12B76A"));

    private static readonly IBrush StoppedBackgroundBrush = new SolidColorBrush(Color.Parse("#22D92D20"));
    private static readonly IBrush StoppedBorderBrush = new SolidColorBrush(Color.Parse("#88D92D20"));
    private static readonly IBrush StoppedForegroundBrush = new SolidColorBrush(Color.Parse("#D92D20"));

    private readonly KeyLoggerService _keyLoggerService;
    private readonly IFileExportService _fileExportService;

    public MainWindow()
        : this(new KeyLoggerService(), new FileExportService())
    {
    }

    public MainWindow(KeyLoggerService keyLoggerService, IFileExportService fileExportService)
    {
        _keyLoggerService = keyLoggerService ?? throw new ArgumentNullException(nameof(keyLoggerService));
        _fileExportService = fileExportService ?? throw new ArgumentNullException(nameof(fileExportService));

        InitializeComponent();

        LogListBox.ItemsSource = _keyLoggerService.Entries;
        _keyLoggerService.StateChanged += OnLoggerStateChanged;
        _keyLoggerService.EntryRecorded += OnEntryRecorded;

        // Tunnel stratejisi ve handledEventsToo: true ile pencere içindeki kontroller
        // tuş olayını tüketse bile aktif pencereye gelen tüm tuşlar yakalanır.
        AddHandler(InputElement.KeyDownEvent, OnWindowKeyDown, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(InputElement.KeyUpEvent, OnWindowKeyUp, RoutingStrategies.Tunnel, handledEventsToo: true);

        Activated += (_, _) => UpdateFocusIndicator();
        Deactivated += (_, _) => UpdateFocusIndicator();

        UpdateUiState();
        UpdateFocusIndicator();
    }

    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (!IsActive)
        {
            return;
        }

        _keyLoggerService.RecordKeyEvent(e.Key, e.KeyModifiers, "KeyDown", IsActive);
    }

    private void OnWindowKeyUp(object? sender, KeyEventArgs e)
    {
        if (!IsActive)
        {
            return;
        }

        _keyLoggerService.RecordKeyEvent(e.Key, e.KeyModifiers, "KeyUp", IsActive);
    }

    private void OnStartClick(object? sender, RoutedEventArgs e)
    {
        _keyLoggerService.Start();
        FooterMessageText.Text = "Kayıt başlatıldı. Pencere odaktayken bastığınız tuşlar canlı olarak kaydedilecek.";
        // Buton üzerinde odak kalıp Space/Enter ile tekrar tetiklenmemesi için odağı pencereye al.
        Focus(NavigationMethod.Pointer);
    }

    private void OnStopClick(object? sender, RoutedEventArgs e)
    {
        _keyLoggerService.Stop();
        FooterMessageText.Text = "Kayıt durduruldu.";
        Focus(NavigationMethod.Pointer);
    }

    private void OnClearClick(object? sender, RoutedEventArgs e)
    {
        _keyLoggerService.Clear();
        FooterMessageText.Text = "Tüm log kayıtları ve istatistikler temizlendi.";
        Focus(NavigationMethod.Pointer);
    }

    private void OnIncludeKeyUpChanged(object? sender, RoutedEventArgs e)
    {
        _keyLoggerService.CaptureKeyUp = IncludeKeyUpCheckBox.IsChecked ?? true;
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (_keyLoggerService.Entries.Count == 0)
        {
            FooterMessageText.Text = "Kaydedilecek tuş kaydı bulunamadı.";
            return;
        }

        try
        {
            string? targetPath = await ResolveSavePathAsync();
            if (string.IsNullOrWhiteSpace(targetPath))
            {
                FooterMessageText.Text = "Dosya kaydetme işlemi iptal edildi.";
                return;
            }

            await _fileExportService.ExportAsync(_keyLoggerService.Entries, targetPath);
            FooterMessageText.Text = $"Loglar başarıyla kaydedildi: {targetPath}";
        }
        catch (Exception ex)
        {
            FooterMessageText.Text = $"Dosya kaydedilirken hata oluştu: {ex.Message}";
        }
        finally
        {
            Focus(NavigationMethod.Pointer);
        }
    }

    private async System.Threading.Tasks.Task<string?> ResolveSavePathAsync()
    {
        string defaultFileName = $"keylog_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
        IStorageProvider? storageProvider = TopLevel.GetTopLevel(this)?.StorageProvider;

        if (storageProvider is { CanSave: true })
        {
            IStorageFile? file = await storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Tuş Günlüğünü Kaydet (.txt)",
                SuggestedFileName = defaultFileName,
                DefaultExtension = "txt",
                FileTypeChoices = new List<FilePickerFileType>
                {
                    new("Metin Dosyası (*.txt)")
                    {
                        Patterns = new[] { "*.txt" }
                    }
                }
            });

            return file?.TryGetLocalPath()
                   ?? (file?.Path.IsAbsoluteUri == true ? file.Path.LocalPath : null);
        }

        string baseFolder = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        if (string.IsNullOrWhiteSpace(baseFolder) || !Directory.Exists(baseFolder))
        {
            baseFolder = AppContext.BaseDirectory;
        }

        return Path.Combine(baseFolder, defaultFileName);
    }

    private void OnLoggerStateChanged(object? sender, EventArgs e)
    {
        UpdateUiState();
    }

    private void OnEntryRecorded(object? sender, KeyLogEntry entry)
    {
        LogListBox.ScrollIntoView(entry);
    }

    private void UpdateUiState()
    {
        bool isLogging = _keyLoggerService.IsLogging;

        StartButton.IsEnabled = !isLogging;
        StopButton.IsEnabled = isLogging;

        if (isLogging)
        {
            StatusBadge.Background = ActiveBackgroundBrush;
            StatusBadge.BorderBrush = ActiveBorderBrush;
            StatusDot.Fill = ActiveForegroundBrush;
            StatusText.Foreground = ActiveForegroundBrush;
            StatusText.Text = "Kayıt Aktif";
        }
        else
        {
            StatusBadge.Background = StoppedBackgroundBrush;
            StatusBadge.BorderBrush = StoppedBorderBrush;
            StatusDot.Fill = StoppedForegroundBrush;
            StatusText.Foreground = StoppedForegroundBrush;
            StatusText.Text = "Durduruldu";
        }

        TotalKeyPressText.Text = _keyLoggerService.TotalKeyPressCount.ToString();
        TotalEventCountText.Text = _keyLoggerService.TotalEventCount.ToString();
        MostFrequentKeyText.Text = _keyLoggerService.MostFrequentKeyCount > 0
            ? $"{_keyLoggerService.MostFrequentKey} ({_keyLoggerService.MostFrequentKeyCount} kez)"
            : "-";
    }

    private void UpdateFocusIndicator()
    {
        FocusStateText.Text = IsActive
            ? "Durum: Pencere Odakta"
            : "Durum: Pencere Odak Dışı (Kayıt Beklemede)";
    }
}

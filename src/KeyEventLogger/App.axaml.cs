using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using KeyEventLogger.Interfaces;
using KeyEventLogger.Services;
using KeyEventLogger.Views;

namespace KeyEventLogger;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var keyLoggerService = new KeyLoggerService();
            IFileExportService fileExportService = new FileExportService();
            desktop.MainWindow = new MainWindow(keyLoggerService, fileExportService);
        }

        base.OnFrameworkInitializationCompleted();
    }
}

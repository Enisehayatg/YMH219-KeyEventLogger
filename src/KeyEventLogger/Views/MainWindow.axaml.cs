using Avalonia.Controls;

namespace KeyEventLogger.Views;

/// <summary>
/// Ana uygulama penceresi. Tuş olayları yalnızca bu pencere odaktayken yakalanacaktır.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // TODO: Sonraki aşamada KeyLoggerService ve IFileExportService bağlantıları kurulacak.
    }
}

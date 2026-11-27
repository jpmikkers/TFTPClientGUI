using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using UIClient.ViewModels;
using UIClient.Views;
namespace UIClient;

public partial class App : Application
{
    private readonly SuspensionDriver suspensionDriver = new("AvaloniaTFTPClient");

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if(ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = suspensionDriver.LoadState(),
            };

            desktop.ShutdownRequested += Desktop_ShutdownRequested;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void Desktop_ShutdownRequested(object? sender, ShutdownRequestedEventArgs e)
    {
        if(sender is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if(desktop.MainWindow?.DataContext is MainWindowViewModel vm)
            {
                suspensionDriver.SaveState(vm);
            }
        }
    }
}

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Polytoria.Launcher.Core;

namespace PolytoriaLauncher;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
			LaunchRequest.TryParse(desktop.Args?.FirstOrDefault(), out var request);
            desktop.MainWindow = new MainWindow(request);
        }

        base.OnFrameworkInitializationCompleted();
    }
}

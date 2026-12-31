using Avalonia;
using Velopack;
using Velopack.Locators;

namespace PolytoriaLauncher;

internal static class Program
{
	[STAThread]
	public static void Main(string[] args)
	{
		VelopackApp velopack = VelopackApp.Build();

		if (OperatingSystem.IsWindows())
		{
			velopack.OnBeforeUninstallFastCallback(_ => ProtocolRegistration.Unregister());
		}

		velopack.Run();

		if (VelopackLocator.Current.CurrentlyInstalledVersion != null)
		{
			ProtocolRegistration.Register();
		}

		BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
	}

	public static AppBuilder BuildAvaloniaApp() =>
		AppBuilder.Configure<App>()
			.UsePlatformDetect()
			.WithInterFont()
			.LogToTrace();
}

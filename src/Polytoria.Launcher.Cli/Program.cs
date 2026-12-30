using Polytoria.Launcher.Core;

using var ct = new CancellationTokenSource();
Console.CancelKeyPress += (s, e) =>
{
	e.Cancel = true;
	ct.Cancel();
};


using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("PolytoriaLauncher/5.0.0");

var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PolytoriaTmp");

var store = new InstallStore(root);
var releases = new ReleaseClient(httpClient, Platform.Current);
var installer = new Installer(httpClient, store, Platform.Current);
var target = new InstallTarget(TargetType.Client, "stable");

try
{
	switch (args.FirstOrDefault()?.ToLowerInvariant())
	{
		case "check":
			var latest = await releases.GetLatestAsync(target, ct.Token);
			if (latest is null)
			{
				Console.WriteLine("No updates found.");
				return 0;
			}

			Console.WriteLine($"Latest version: {latest.Version}");
			break;
		case "status":
			Console.WriteLine(store.GetInstalled(target)?.Version ?? "none");
			break;
		case "install":
			var progress = new ConsoleProgress();
			var release = await releases.GetLatestAsync(target, ct.Token);
			if (release is null)
			{
				Console.WriteLine("No updates found.");
				return 0;
			}
			await installer.InstallAsync(target, release, progress, ct.Token);
			Console.WriteLine($"Installed {release.Version}");
			break;
		default:
			Console.WriteLine("Usage: Polytoria.Launcher.Cli [check|status|install]");
			return 1;
	}
}
catch (OperationCanceledException)
{
	Console.WriteLine("\nInstallation canceled.");
	return 2;
}
catch (Exception ex)
{
	Console.WriteLine($"\nError: {ex.Message}");
	return 1;
}

return 0;
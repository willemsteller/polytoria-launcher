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
var game = new GameLauncher();
var launcher = new LaunchService(releases, installer, store, game);

string branch = "stable";
LaunchToken? launchToken = null;
TargetType type = TargetType.Client;

for (int i = 0; i < args.Length; i++)
{
	switch (args[i])
	{
		case "--branch":
			branch = args[i + 1].ToLowerInvariant();
			break;
		case "--token":
			// launchToken = new(args[i + 1]);
			LaunchToken.TryParse(args[i+1], out launchToken);
			break;
		case "client":
			type = TargetType.Client;
			break;
		case "creator":
			type = TargetType.Creator;
			break;
		case var a when a.StartsWith("polytoria:", StringComparison.OrdinalIgnoreCase):
			if (!LaunchRequest.TryParse(a, out var uri))
			{
				Console.WriteLine("Invalid polytoria URI protocol");
				return 1;
			}

			(type, branch) = uri!.Target;
			launchToken = uri!.Token;
			break;
	}
}


var target = new InstallTarget(type, branch);

try
{
	switch (args.FirstOrDefault()?.ToLowerInvariant())
	{
		case "check":
			var latest = await releases.GetLatestAsync(target, launchToken, ct.Token);
			if (latest == null)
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
			var release = await releases.GetLatestAsync(target, launchToken, ct.Token);
			if (release == null)
			{
				Console.WriteLine("No updates found.");
				return 0;
			}
			await installer.InstallAsync(target, release, progress, ct.Token);
			Console.WriteLine($"\nInstalled {release.Version}");
			break;
		case "launch":
			if (launchToken == null)
			{
				Console.WriteLine("Missing or invalid token");
				return 1;
			}

			await launcher.RunAsync(new LaunchRequest(target, launchToken), new ConsoleProgress(), ct.Token);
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
namespace Polytoria.Launcher.Core;

public class LaunchService
{
    private ReleaseClient _releases;
    private Installer _installer;
    private InstallStore _store;
	private GameLauncher _game;
    
	public LaunchService(ReleaseClient releases, Installer installer, InstallStore store, GameLauncher game)
	{
		_releases = releases;
		_installer = installer;
		_store = store;
		_game = game;
	}

	public async Task RunAsync(LaunchRequest request, IProgress<LaunchProgress>? progress, CancellationToken ct = default)
	{
		var (target, token) = request;

		progress?.Report(new LaunchProgress(LaunchStage.Checking, 0, null));

		ReleaseInfo? release = await _releases.GetLatestAsync(target, token, ct);

		if (release == null)
		{
			throw new LauncherException("No release available!");
		}

		await _installer.InstallAsync(target, release, progress, ct);

		InstalledVersion? installed = _store.GetInstalled(target);
		if (installed == null)
		{
			throw new LauncherException("Installation is missing!");
		}

		progress?.Report(new LaunchProgress(LaunchStage.Lanuching, 0, null));
		_game.Start(_store.GetExecutablePath(target, installed), target.Type, token);
	}
}
using Velopack;

namespace PolytoriaLauncher;

public class Updater
{
	private const string UpdatesUrl = "https://cdn.polytoria.com/launcher";
	private readonly UpdateManager _manager = new(UpdatesUrl);

	public async Task DownloadAsync()
	{
		if (!_manager.IsInstalled)
		{
			return;
		}

		try
		{
			using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));

			if (await _manager.CheckForUpdatesAsync() is { } update)
			{
				await _manager.DownloadUpdatesAsync(update, null, timeout.Token);
			}
		}
		catch (Exception ex)
		{
			// idk
		}
	}

	public void ApplyOnExit()
	{
		if (_manager.IsInstalled && _manager.UpdatePendingRestart is { } update)
		{
			_manager.WaitExitThenApplyUpdates(update, silent: true, restart: false);
		}
	}
}
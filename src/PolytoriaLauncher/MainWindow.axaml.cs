using Avalonia.Controls;
using Polytoria.Launcher.Core;

namespace PolytoriaLauncher;

public partial class MainWindow : Window
{
	private CancellationTokenSource _cts = new();
	private Updater _updater = new();
    public MainWindow() => InitializeComponent();

	public MainWindow(LaunchRequest? request) : this()
	{
		Opened += async (_,_) => await LaunchAsync(request);
		Closing += (_,_) => _cts.Cancel();
	}

	private async Task LaunchAsync(LaunchRequest? request)
	{
		if (request == null)
		{
			StatusText.Text = "Missing launch request";
			return;
			// TODO: redirect to polytoria
		}

		using HttpClient httpClient = new HttpClient();
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("PolytoriaLauncher/5.0.0");

		LaunchService launcher = LaunchService.Create(
			httpClient,
			new InstallStore(LaunchService.InstallDir)
		);

		Progress<LaunchProgress> progress = new Progress<LaunchProgress>(Show);

		try
		{
			// move off ui thread
			await Task.Run(() => launcher.RunAsync(request, progress, _cts.Token));
			
			Hide();
			await _updater.DownloadAsync();
			_updater.ApplyOnExit();
			Close();
		}
		catch (OperationCanceledException) {}
		catch (Exception ex)
		{
			StatusText.Text = ex.Message;
			await _updater.DownloadAsync();
		}
	}

	private void Show(LaunchProgress p)
	{
		StatusText.Text = $"{p.Stage}...";
		Bar.IsIndeterminate = p.Total is null or 0;
		Bar.Value = p.Total > 0 ? (p.Done * 100.0 / p.Total.Value) : 0;
	}
}

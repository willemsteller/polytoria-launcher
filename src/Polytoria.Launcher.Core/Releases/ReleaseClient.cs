namespace Polytoria.Launcher.Core;

public class ReleaseClient
{
	private HttpClient _httpClient;
	private Platform _platform;

	public ReleaseClient(HttpClient httpClient, Platform platform)
	{
		_httpClient = httpClient;
		_platform = platform;
	}

	public async Task<ReleaseInfo?> GetLatestAsync(InstallTarget target, CancellationToken ct = default)
	{
		var updates = await _httpClient.GetFromJsonAsync(
			$"https://api.polytoria.com/v1/launcher/updates?os={_platform.Name}&release={Uri.EscapeDataString(target.Branch)}",
			LauncherJsonContext.Default.UpdatesResponse,
			ct
		);

		return target.Type switch
		{
			TargetType.Creator => updates?.Creator,
			TargetType.Client => updates?.Client,
			_ => throw new NotSupportedException($"Unsupported type: {target.Type}")
		};
	}
}
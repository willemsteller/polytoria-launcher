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

	public async Task<ReleaseInfo?> GetLatestAsync(InstallTarget target, LaunchToken? token = null, CancellationToken ct = default)
	{
		// var updates = await _httpClient.GetFromJsonAsync(
		// 	$"https://api.polytoria.com/v1/launcher/updates?os={_platform.Name}&release={Uri.EscapeDataString(target.Branch)}",
		// 	LauncherJsonContext.Default.UpdatesResponse,
		// 	ct
		// );

		using var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.polytoria.com/v1/launcher/updates?os={_platform.Name}&release={Uri.EscapeDataString(target.Branch)}");
		if (token != null)
		{
			request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(token.Value);
		}

		using var response = await _httpClient.SendAsync(request, ct);
		if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
		{
			throw new LauncherException("Unauthorized access");
		}

		response.EnsureSuccessStatusCode();

		var updates = await response.Content.ReadFromJsonAsync(LauncherJsonContext.Default.UpdatesResponse, ct);

		return target.Type switch
		{
			TargetType.Creator => updates?.Creator,
			TargetType.Client => updates?.Client,
			_ => throw new NotSupportedException($"Unsupported type: {target.Type}")
		};
	}
}
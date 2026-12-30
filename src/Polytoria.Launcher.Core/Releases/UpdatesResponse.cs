using System.Text.Json.Serialization;

namespace Polytoria.Launcher.Core;

public sealed record ReleaseInfo(
	string Release,
	string Version,
	string Download
);

public sealed record UpdatesResponse(
	bool Success,
	bool Maintenance,
	ReleaseInfo? Creator,
	ReleaseInfo? Client
);

[JsonSerializable(typeof(UpdatesResponse))]
[JsonSerializable(typeof(InstalledVersion))]
public partial class LauncherJsonContext : JsonSerializerContext {}
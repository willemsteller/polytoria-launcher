namespace Polytoria.Launcher.Core;

public sealed record LaunchRequest(InstallTarget Target, LaunchToken Token)
{
	public static bool TryParse(string? input, out LaunchRequest? request)
	{
		request = null;

		if (!Uri.TryCreate(input, UriKind.Absolute, out var uri) || uri.Scheme != "polytoria")
		{
			return false;
		}

		// LaunchToken token = new();

		if (!LaunchToken.TryParse(uri.AbsolutePath.Trim('/'), out LaunchToken? token) || token == null)
		{
			return false;
		}

		foreach (var type in Enum.GetValues<TargetType>())
		{
			var name = type.ToString().ToLowerInvariant();
			if (!uri.Host.StartsWith(name, StringComparison.Ordinal))
			{
				continue;
			}

			var branch = uri.Host[name.Length..];
			request = new(new InstallTarget(type, branch.Length == 0 ? "stable" : branch), token);
			
			return true;
		}

		return false;
	}
}
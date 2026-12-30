using System.Text.Json;
using System.Text.RegularExpressions;

namespace Polytoria.Launcher.Core;

public class InstallStore
{
	private string _root;
	private string DownloadDir => Path.Combine(_root, "downloads");
	private string StagingDir => Path.Combine(_root, "staging");

	public InstallStore(string root)
	{
		_root = root;
	}

	public InstalledVersion? GetInstalled(InstallTarget target)
	{
		var statePath = GetStatePath(target);
		if (!File.Exists(statePath))
		{
			return null;
		}

		var json = File.ReadAllText(statePath);
		var state = JsonSerializer.Deserialize<InstalledVersion>(json, LauncherJsonContext.Default.InstalledVersion);

		return state;
	}

	public void SetInstalled(InstallTarget target, InstalledVersion installed)
	{
		var statePath = GetStatePath(target);
		installed = installed with { InstalledAt = DateTimeOffset.UtcNow };
		var json = JsonSerializer.Serialize(installed, LauncherJsonContext.Default.InstalledVersion);
		File.WriteAllText(statePath, json);
	}

	public string GetTargetPath(InstallTarget t)
	{
		return Path.Combine(_root, "versions", Safe(t.Branch), t.Type.ToString().ToLower());
	}

	public string GetVersionPath(InstallTarget t, string version)
	{
		return Path.Combine(GetTargetPath(t), Safe(version));
	}

	public string GetStatePath(InstallTarget target)
	{
		return Path.Combine(GetTargetPath(target), "current.json");
	}

	public static string Safe(string input)
	{
		if (!Regex.IsMatch(input, @"^[A-Za-z0-9][A-Za-z0-9.-]*\z"))
		{
			throw new ArgumentException($"Input '{input}' contains illegal characters");
		}

		return input;
	}
}

public enum TargetType
{
	Creator,
	Client,
}

public sealed record InstallTarget(TargetType Type, string Branch);
public sealed record InstalledVersion(string Version, string Executable, DateTimeOffset InstalledAt);
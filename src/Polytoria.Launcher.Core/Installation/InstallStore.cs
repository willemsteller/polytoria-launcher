using System.Text.Json;
using System.Text.RegularExpressions;

namespace Polytoria.Launcher.Core;

public class InstallStore
{
	private readonly string _root;
	public string DownloadDir => Path.Combine(_root, "downloads");
	public string StagingDir => Path.Combine(_root, "staging");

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
		
		InstalledVersion? state;

		try
		{
			state = JsonSerializer.Deserialize<InstalledVersion>(json, LauncherJsonContext.Default.InstalledVersion);
		}
		catch (JsonException)
		{
			return null;
		}

		if (string.IsNullOrEmpty(state?.Version) || string.IsNullOrEmpty(state?.Executable))
		{
			return null;
		}

		return File.Exists(Path.Combine(GetVersionPath(target, state.Version), state.Executable)) ? state : null;
	}

	public void SetInstalled(InstallTarget target, InstalledVersion installed)
	{
		var statePath = GetStatePath(target);
		installed = installed with { InstalledAt = DateTimeOffset.UtcNow };
		var json = JsonSerializer.Serialize(installed, LauncherJsonContext.Default.InstalledVersion);
		
		Directory.CreateDirectory(GetTargetPath(target));
		var tmp = statePath + ".tmp";
		File.WriteAllText(tmp, json);
		File.Move(tmp, statePath, true);
	}

	public string GetTargetPath(InstallTarget t)
	{
		return Path.Combine(_root, "versions", Safe(t.Branch), t.Type.ToString().ToLower());
	}

	public string GetVersionPath(InstallTarget target, string version)
	{
		return Path.Combine(GetTargetPath(target), Safe(version));
	}

	public string GetStatePath(InstallTarget target)
	{
		return Path.Combine(GetTargetPath(target), "current.json");
	}

	public string GetExecutablePath(InstallTarget target, InstalledVersion version)
	{
		return Path.Combine(GetVersionPath(target, version.Version), version.Executable);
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
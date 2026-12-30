namespace Polytoria.Launcher.Core;

public sealed class Platform
{
	public static readonly Platform Windows = new("windows", t => [$"Polytoria {t}.exe"]);
	public static readonly Platform Linux = new("linux", t => [$"Polytoria {t}.x86_64"]);
	public static readonly Platform macOS = new("macos", t => [
		$"Polytoria {t}.app/Contents/MacOS/Polytoria",		// 2.x
		$"Polytoria {t}.app/Contents/MacOS/Polytoria {t}",	// 1.x
	]);

	public string Name { get; init; }
	public Func<TargetType, string[]> Executables { get; init; }

	public Platform(string name, Func<TargetType, string[]> executables)
	{
		Name = name;
		Executables = executables;
	}

	public static Platform Current =>
		OperatingSystem.IsWindows() ? Windows :
		OperatingSystem.IsLinux() ? Linux :
		OperatingSystem.IsMacOS() ? macOS :
		throw new PlatformNotSupportedException();
}
namespace Polytoria.Launcher.Core;

public enum LaunchStage
{
	Checking,
	Downloading,
	Extracting,
	Launching
}

public readonly record struct LaunchProgress(
	LaunchStage Stage,
	long Done,
	long? Total
);

public sealed class LauncherException : Exception 
{
	public LauncherException(string message) : base(message) {}
	public LauncherException(string message, Exception ex) : base(message, ex) {}
}
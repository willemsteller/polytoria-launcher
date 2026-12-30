namespace Polytoria.Launcher.Core;

public enum InstallStage
{
	Downloading,
	Extracting
}

public readonly record struct InstallProgress(
	InstallStage Stage,
	long Done,
	long? Total
);

public sealed class InstallException : Exception 
{
	public InstallException(string message) : base(message) {}
	public InstallException(string message, Exception ex) : base(message, ex) {}
}
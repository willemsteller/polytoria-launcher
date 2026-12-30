using System.Diagnostics;

namespace Polytoria.Launcher.Core;

public class GameLauncher
{
	internal void Start(string executablePath, TargetType type, LaunchToken token)
	{
		ProcessStartInfo info = new ProcessStartInfo(executablePath)
		{
			UseShellExecute = false,
			WorkingDirectory = Path.GetDirectoryName(executablePath)
		};

		string[] args = type == TargetType.Client ?
			["-network", "client", "-token", token.Value] :
			["-token", token.Value];
		
		foreach (string arg in args)
		{
			info.ArgumentList.Add(arg);
		}

		Process.Start(info);
	}
}
using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.Win32;

namespace PolytoriaLauncher;

public static class ProtocolRegistration
{
	private const string RegKey = @"Software\Classes\polytoria";
	private const string DesktopFile = "polytoria-launcher.desktop";

	public static void Register()
	{
		try
		{
			if (OperatingSystem.IsWindows())
			{
				RegisterWindows();
			}
			else if (OperatingSystem.IsLinux())
			{
				RegisterLinux();
			}
		}
		catch (Exception)
		{
			// do smth with it
		}
	}

	public static void Unregister()
	{
		if (OperatingSystem.IsWindows())
		{
			Registry.CurrentUser.DeleteSubKeyTree(RegKey, false);
		}
	}

	[SupportedOSPlatform("windows")]
	private static void RegisterWindows()
	{
		using var key = Registry.CurrentUser.CreateSubKey(RegKey);
		key.SetValue("", "URL:Polytoria");
		key.SetValue("URL Protocol", "");

		using RegistryKey cmd = key.CreateSubKey(@"shell\open\command");
		cmd.SetValue("", $"\"{Environment.ProcessPath}\" \"%1\"");
	}

	private static void RegisterLinux()
	{
		string? appImage = Environment.GetEnvironmentVariable("APPIMAGE");

		if (string.IsNullOrEmpty(appImage))
		{
			return;
		}

		string apps = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "applications");
		Directory.CreateDirectory(apps);

		string exec = appImage.IndexOfAny(" \t\"'\\<>~|&;$*?#()`".ToCharArray()) < 0 ? appImage : $"\"{appImage}\"";

		File.WriteAllText(Path.Combine(apps, DesktopFile), $"""
			[Desktop Entry]
			Type=Application
			Name=Polytoria Launcher
			Exec={exec} %u
			MimeType=x-scheme-handler/polytoria;
			NoDisplay=true
			Terminal=false
		""");

		using Process process = Process.Start("xdg-mime", ["default", DesktopFile, "x-scheme-handler/polytoria"]);
		process.WaitForExit();
	}
}
using System.Runtime.Versioning;
using Microsoft.Win32;

namespace PolytoriaLauncher;

public static class ProtocolRegistration
{
	private const string RegKey = @"Software\Classes\polytoria";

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
		//
	}
}
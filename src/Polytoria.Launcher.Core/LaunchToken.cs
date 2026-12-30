using System.Text.RegularExpressions;

namespace Polytoria.Launcher.Core;

public class LaunchToken
{
	public string Value { get; }

	public LaunchToken(string value)
	{
		Value = value;
	}

	public override string ToString()
	{
		return "[token]";
	}

	public static bool TryParse(string? input, out LaunchToken? token)
	{
		token = null;
		if (input == null)
		{
			return false;
		}
		
		if (!Regex.IsMatch(input, @"^[0-9a-f]{32}\z"))
		{
			return false;
		}

		token = new(input);
		return true;
	}
}
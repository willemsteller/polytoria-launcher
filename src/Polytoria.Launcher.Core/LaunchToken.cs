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
}
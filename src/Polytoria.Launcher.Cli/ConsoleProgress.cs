using Polytoria.Launcher.Core;

public class ConsoleProgress : IProgress<LaunchProgress>
{

	private (LaunchStage, long) _previous = (default, -1);

	public void Report(LaunchProgress p)
	{
		var total = p.Total ?? 0;
		var percent = total > 0 ? p.Done * 100 / total : 0;

		if (_previous == (p.Stage, percent)) return;

		_previous = (p.Stage, percent);

		Console.Write($"\r{p.Stage}: {percent}%    ");
	}
}
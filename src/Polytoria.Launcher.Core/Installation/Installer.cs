using SharpCompress.Archives;

namespace Polytoria.Launcher.Core;

public class Installer
{
	private HttpClient _httpClient;
	private InstallStore _store;
	private Platform _platform;

	public Installer(HttpClient httpClient, InstallStore store, Platform platform)
	{
		_httpClient = httpClient;
		_store = store;
		_platform = platform;
	}

	public async Task InstallAsync(InstallTarget target, ReleaseInfo release, IProgress<InstallProgress>? progress, CancellationToken ct = default)
	{
		if (_store.GetInstalled(target)?.Version == release.Version)
		{
			return;
		}

		var versionPath = _store.GetVersionPath(target, release.Version);
		var id = Guid.NewGuid().ToString("N");
		var archive = Path.Combine(_store.DownloadDir, $"{id}.7z");
		var staging = Path.Combine(_store.StagingDir, id);

		try
		{
			await DownloadAsync(new Uri(release.Download), archive, progress, ct);
			await Task.Run(() => Extract(archive, staging, progress, ct), ct);

			var exec = _platform.Executables(target.Type).FirstOrDefault(e => File.Exists(Path.Combine(staging, e))) ?? throw new FileNotFoundException("Could not find executable in extracted archive.");

			if (!OperatingSystem.IsWindows())
			{
				File.SetUnixFileMode(Path.Combine(staging, exec), (UnixFileMode)Convert.ToInt32("755", 8));
			}

			if (Directory.Exists(versionPath))
			{
				Directory.Delete(versionPath, true);
			}

			Directory.CreateDirectory(_store.GetTargetPath(target));
			Directory.Move(staging, versionPath);
			_store.SetInstalled(target, new InstalledVersion(release.Version, exec, default));
		}
		finally
		{
			try
			{	
				if (File.Exists(archive))
				{
					File.Delete(archive);
				}

				if (Directory.Exists(staging))
				{
					Directory.Delete(staging, true);
				}
			} catch (Exception e) when (e is IOException or UnauthorizedAccessException) {}
		}
	}

	private async Task DownloadAsync(Uri url, string path, IProgress<InstallProgress>? progress, CancellationToken ct = default)
	{
		Directory.CreateDirectory(_store.DownloadDir);

		using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
		response.EnsureSuccessStatusCode();

		var total = response.Content.Headers.ContentLength;

		await using var input = await response.Content.ReadAsStreamAsync(ct);
		await using var output = File.Create(path);

		var buffer = new byte[81920];
		long done = 0;
		int read;

		while ((read = await input.ReadAsync(buffer, ct)) > 0)
		{
			await output.WriteAsync(buffer.AsMemory(0, read), ct);
			done += read;
			progress?.Report(new InstallProgress(InstallStage.Downloading, done, total));
		}

		if (total is not null && done != total)
		{
			throw new InstallException($"Download incomplete: expected {total} bytes, got {done} bytes.");
		}
	}

	private static void Extract(string archivePath, string destination, IProgress<InstallProgress>? progress, CancellationToken ct = default)
	{
		var root = Path.GetFullPath(destination) + Path.DirectorySeparatorChar;

		try
		{
			using var archive = ArchiveFactory.OpenArchive(archivePath);
			using var reader = archive.ExtractAllEntries();

			var total = archive.TotalUncompressedSize;
			var buffer = new byte[81920];
			long done = 0;

			while (reader.MoveToNextEntry())
			{
				if (reader.Entry.IsDirectory)
				{
					continue;
				}

				var path = Path.GetFullPath(Path.Combine(root, reader.Entry.Key!));
				if (!path.StartsWith(root, StringComparison.Ordinal))
				{
					throw new InstallException($"Entry '{reader.Entry.Key}' is outside of the destination directory.");
				}

				Directory.CreateDirectory(Path.GetDirectoryName(path)!);

				using var input = reader.OpenEntryStream();
				using var output = File.Create(path);
				int read;

				while ((read = input.Read(buffer)) > 0)
				{
					ct.ThrowIfCancellationRequested();
					output.Write(buffer, 0, read);
					done += read;
					progress?.Report(new InstallProgress(InstallStage.Extracting, done, total));
				}
			}
		} catch (Exception ex) when (ex is not OperationCanceledException)
		{
			throw new InstallException("Could not extract the download", ex);
		}
	}
}
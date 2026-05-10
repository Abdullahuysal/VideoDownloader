using System.Diagnostics;
using System.Runtime.InteropServices;
using VideoDownloader.Models;

namespace VideoDownloader.Services;

public class YtDlpService
{
    private string _ytDlpPath = "yt-dlp";
    private string _ffmpegDir = string.Empty;
    private readonly Lang _l;

    public YtDlpService(Lang l) => _l = l;

    public void SetFfmpegDir(string dir) => _ffmpegDir = dir;

    public async Task EnsureInstalledAsync()
    {
        if (await IsInstalledAsync())
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[OK] {_l.Ready}");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[..] {_l.NotFound}");
        Console.ResetColor();

        await InstallYtDlpAsync();
    }

    private async Task<bool> IsInstalledAsync()
    {
        try
        {
            var r = await RunProcessAsync(_ytDlpPath, "--version", silent: true);
            return r.ExitCode == 0;
        }
        catch { return false; }
    }

    private async Task InstallYtDlpAsync()
    {
        var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        var isMac = RuntimeInformation.IsOSPlatform(OSPlatform.OSX);
        var fileName = isWindows ? "yt-dlp.exe" : "yt-dlp";
        var localPath = Path.Combine(AppContext.BaseDirectory, fileName);

        var url = isWindows
            ? "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe"
            : isMac
                ? "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp_macos"
                : "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp";

        Console.WriteLine($"[..] yt-dlp {_l.AutoDownloading}");

        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
            http.DefaultRequestHeaders.Add("User-Agent", "VideoDownloader/1.0");
            var bytes = await http.GetByteArrayAsync(url);
            await File.WriteAllBytesAsync(localPath, bytes);

            if (!isWindows)
                await RunProcessAsync("chmod", $"+x \"{localPath}\"", silent: true);

            _ytDlpPath = localPath;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[OK] yt-dlp {_l.AutoDownloaded}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[!!] {_l.AutoDownloadFailed}: {ex.Message}");
            Console.WriteLine($"     {_l.ManualInstall}: https://github.com/yt-dlp/yt-dlp/releases");
            Console.ResetColor();
        }
    }

    public async Task DownloadAsync(string url, DownloadFormat format, string outputDir)
    {
        var args = BuildArgs(url, format, outputDir);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(_l.Downloading);
        Console.ResetColor();

        var start = DateTime.Now;
        var result = await RunProcessAsync(_ytDlpPath, args, silent: false);

        if (result.ExitCode == 0)
        {
            var elapsed = DateTime.Now - start;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[OK] {_l.Downloaded} ({elapsed.TotalSeconds:F1}s)");
            Console.WriteLine($"     {_l.Location}: {outputDir}");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[!!] {_l.DownloadFailed}");
            Console.ResetColor();
        }
    }

    private string BuildArgs(string url, DownloadFormat format, string outputDir)
    {
        var output = Path.Combine(outputDir, "%(title)s.%(ext)s");
        var ffmpegArg = string.IsNullOrEmpty(_ffmpegDir)
            ? ""
            : $"--ffmpeg-location \"{_ffmpegDir}\"";

        var formatArgs = format switch
        {
            DownloadFormat.BestQuality => "-f \"bestvideo[ext=mp4]+bestaudio[ext=m4a]/best[ext=mp4]/best\"",
            DownloadFormat.Video1080p => "-f \"bestvideo[height<=1080][ext=mp4]+bestaudio[ext=m4a]/best[height<=1080][ext=mp4]/best\"",
            DownloadFormat.Video720p => "-f \"bestvideo[height<=720][ext=mp4]+bestaudio[ext=m4a]/best[height<=720][ext=mp4]/best\"",
            DownloadFormat.Video480p => "-f \"bestvideo[height<=480][ext=mp4]+bestaudio[ext=m4a]/best[height<=480][ext=mp4]/best\"",
            DownloadFormat.AudioOnly => "-f \"bestaudio[ext=m4a]/bestaudio\" -x --audio-format mp3 --audio-quality 0",
            _ => ""
        };

        return $"{formatArgs} {ffmpegArg} --merge-output-format mp4 -o \"{output}\" --progress \"{url}\"";
    }

    public async Task UpdateAsync()
    {
        Console.WriteLine("[..] yt-dlp updating...");
        var result = await RunProcessAsync(_ytDlpPath, "-U", silent: false);
        if (result.ExitCode == 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[OK] {_l.UpdateDone}");
            Console.ResetColor();
        }
    }

    public async Task ShowVersionAsync()
    {
        var result = await RunProcessAsync(_ytDlpPath, "--version", silent: true);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"{_l.Version}: {result.Output.Trim()}");
        Console.ResetColor();
    }

    private static async Task<(int ExitCode, string Output)> RunProcessAsync(
        string fileName, string arguments, bool silent = false)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = psi };
        var sb = new System.Text.StringBuilder();

        if (!silent)
        {
            process.OutputDataReceived += (_, e) =>
            {
                if (e.Data == null) return;
                Console.WriteLine(e.Data);
                sb.AppendLine(e.Data);
            };
            process.ErrorDataReceived += (_, e) =>
            {
                if (e.Data == null) return;
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine(e.Data);
                Console.ResetColor();
                sb.AppendLine(e.Data);
            };
        }

        process.Start();

        if (!silent)
        {
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
        }
        else
        {
            sb.Append(await process.StandardOutput.ReadToEndAsync());
        }

        await process.WaitForExitAsync();
        return (process.ExitCode, sb.ToString());
    }
}
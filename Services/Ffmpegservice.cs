using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using VideoDownloader.Models;

namespace VideoDownloader.Services;

public class FfmpegService
{
    public string FfmpegDir { get; private set; } = string.Empty;
    private readonly Lang _l;

    public FfmpegService(Lang l) => _l = l;

    public async Task<bool> EnsureInstalledAsync()
    {
        // Sistem PATH'inde var mi?
        if (await IsAvailableAsync("ffmpeg"))
        {
            FfmpegDir = string.Empty; // PATH'teki kullanilacak, extra arg gerekmez
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[OK] {_l.FfmpegReady}");
            Console.ResetColor();
            return true;
        }

        // Yerel klasorde var mi?
        var localPath = GetLocalFfmpegPath();
        if (File.Exists(localPath) && await IsAvailableAsync(localPath))
        {
            FfmpegDir = Path.GetDirectoryName(localPath)!;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[OK] {_l.FfmpegReady}");
            Console.ResetColor();
            return true;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[..] {_l.FfmpegNotFound}");
        Console.ResetColor();

        return await DownloadFfmpegAsync();
    }

    private static async Task<bool> IsAvailableAsync(string path)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = path,
                Arguments = "-version",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            using var p = Process.Start(psi)!;
            await p.WaitForExitAsync();
            return p.ExitCode == 0;
        }
        catch { return false; }
    }

    private static string GetLocalFfmpegPath()
    {
        var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        return Path.Combine(AppContext.BaseDirectory, "ffmpeg",
            isWindows ? "ffmpeg.exe" : "ffmpeg");
    }

    private async Task<bool> DownloadFfmpegAsync()
    {
        var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        var isMac = RuntimeInformation.IsOSPlatform(OSPlatform.OSX);

        if (!isWindows)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(_l.FfmpegManualInstall);
            Console.ResetColor();
            return false;
        }

        try
        {
            var ffmpegDir = Path.Combine(AppContext.BaseDirectory, "ffmpeg");
            Directory.CreateDirectory(ffmpegDir);

            var url = "https://github.com/yt-dlp/FFmpeg-Builds/releases/download/latest/ffmpeg-master-latest-win64-gpl.zip";
            var zipPath = Path.Combine(ffmpegDir, "ffmpeg.zip");

            Console.WriteLine($"[..] {_l.FfmpegDownloading}");

            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
            var bytes = await http.GetByteArrayAsync(url);
            await File.WriteAllBytesAsync(zipPath, bytes);

            Console.WriteLine("[..] Extracting...");

            using (var zip = ZipFile.OpenRead(zipPath))
            {
                // zip icinde ffmpeg-xxx/bin/ffmpeg.exe seklinde
                var entry = zip.Entries.FirstOrDefault(e =>
                    e.Name.Equals("ffmpeg.exe", StringComparison.OrdinalIgnoreCase));

                if (entry != null)
                    entry.ExtractToFile(Path.Combine(ffmpegDir, "ffmpeg.exe"), overwrite: true);
            }

            File.Delete(zipPath);

            var localPath = GetLocalFfmpegPath();
            if (File.Exists(localPath))
            {
                FfmpegDir = ffmpegDir;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[OK] {_l.FfmpegReady}");
                Console.ResetColor();
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[!!] {ex.Message}");
            Console.ResetColor();
            return false;
        }
    }
}
using VideoDownloader.Services;
using VideoDownloader.Models;

// Encoding duzeltme - Windows console Turkce/emoji icin
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// Windows'ta kod sayfasini UTF-8 yap (emoji/ozel karakter icin)
if (OperatingSystem.IsWindows())
{
    try { Console.OutputEncoding = System.Text.Encoding.UTF8; } catch { }
}

var banner = """
+-------------------------------------------+
|        Video Downloader                   |
|  YouTube  Instagram  Twitter  +1000       |
+-------------------------------------------+
""";

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(banner);
Console.ResetColor();

// 1) Config yukle
var configService = new ConfigService();
configService.Load();

// 2) Dil sec (ilk calistirmada sorar, sonra hatirlar)
configService.EnsureLanguage();
var L = configService.L;

// 3) yt-dlp kur/kontrol - once bu bitmeli
var ytDlpService = new YtDlpService(L);
await ytDlpService.EnsureInstalledAsync();

// 4) ffmpeg kur/kontrol - yt-dlp'den sonra, ama download'dan once
var ffmpegService = new FfmpegService(L);
var ffmpegReady = await ffmpegService.EnsureInstalledAsync();
if (ffmpegReady && !string.IsNullOrEmpty(ffmpegService.FfmpegDir))
    ytDlpService.SetFfmpegDir(ffmpegService.FfmpegDir);

// 5) Kayit path'ini al (ilk calistirmada sorar)
configService.EnsureDownloadPath();

Console.WriteLine();

// Ana dongu
while (true)
{
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine($"{L.SavePath}: {configService.Config.DownloadPath}");
    Console.ResetColor();

    Console.WriteLine(L.CmdUrl);
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"  {L.CmdList}");
    Console.WriteLine($"  {L.CmdConfig}");
    Console.WriteLine($"  {L.CmdExit}");
    Console.ResetColor();
    Console.Write("\n> ");

    var input = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(input)) continue;

    switch (input.ToLower())
    {
        case "exit":
        case "q":
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(L.Goodbye);
            Console.ResetColor();
            return;

        case "list":
            ListDownloads(configService, L);
            break;

        case "config":
            await ConfigureAsync(ytDlpService, configService, L);
            // Dil degistiyse L'yi guncelle
            L = configService.L;
            ytDlpService = new YtDlpService(L);
            if (ffmpegReady && !string.IsNullOrEmpty(ffmpegService.FfmpegDir))
                ytDlpService.SetFfmpegDir(ffmpegService.FfmpegDir);
            break;

        default:
            if (Uri.TryCreate(input, UriKind.Absolute, out var uri) &&
                (uri.Scheme == "http" || uri.Scheme == "https"))
            {
                await DownloadVideoAsync(ytDlpService, configService, L, input);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[!!] {L.InvalidInput}");
                Console.ResetColor();
            }
            break;
    }

    Console.WriteLine();
}

static async Task DownloadVideoAsync(
    YtDlpService service, ConfigService configService, Lang L, string url)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"{L.Platform}: {DetectPlatform(url)}");
    Console.ResetColor();

    Console.WriteLine(L.FormatPrompt);
    Console.WriteLine($"  1) {L.FormatBest}  [default]");
    Console.WriteLine($"  2) {L.Format1080}");
    Console.WriteLine($"  3) {L.Format720}");
    Console.WriteLine($"  4) {L.Format480}");
    Console.WriteLine($"  5) {L.FormatAudio}");
    Console.Write("> ");

    var choice = Console.ReadLine()?.Trim() ?? "1";

    var format = choice switch
    {
        "2" => DownloadFormat.Video1080p,
        "3" => DownloadFormat.Video720p,
        "4" => DownloadFormat.Video480p,
        "5" => DownloadFormat.AudioOnly,
        _ => DownloadFormat.BestQuality
    };

    Console.WriteLine();
    await service.DownloadAsync(url, format, configService.Config.DownloadPath);
}

static void ListDownloads(ConfigService configService, Lang L)
{
    var dir = configService.Config.DownloadPath;

    if (!Directory.Exists(dir) || !Directory.GetFiles(dir).Any())
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(L.NoDownloads);
        Console.ResetColor();
        return;
    }

    var files = Directory.GetFiles(dir)
        .Select(f => new FileInfo(f))
        .OrderByDescending(f => f.CreationTime)
        .ToList();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n{L.DownloadedFiles} ({dir}):\n");
    Console.ResetColor();

    foreach (var (file, i) in files.Select((f, i) => (f, i + 1)))
    {
        var size = file.Length > 1_048_576
            ? $"{file.Length / 1_048_576.0:F1} MB"
            : $"{file.Length / 1024.0:F1} KB";
        Console.WriteLine($"  {i,2}. {file.Name}  ({size})  [{file.CreationTime:dd.MM.yyyy HH:mm}]");
    }
}

static async Task ConfigureAsync(YtDlpService service, ConfigService configService, Lang L)
{
    Console.WriteLine($"\n{L.ConfigMenu}");
    Console.WriteLine($"  1) {L.ConfigChangePath}");
    Console.WriteLine($"  2) {L.ConfigUpdate}");
    Console.WriteLine($"  3) {L.ConfigVersion}");
    Console.WriteLine($"  4) {L.ConfigLanguage}");
    Console.Write("> ");

    var choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1": configService.ChangeDownloadPath(); break;
        case "2": await service.UpdateAsync(); break;
        case "3": await service.ShowVersionAsync(); break;
        case "4": configService.ChangeLanguage(); break;
        default: Console.WriteLine(L.Cancelled); break;
    }
}

static string DetectPlatform(string url) => url switch
{
    _ when url.Contains("youtube.com") || url.Contains("youtu.be") => "YouTube",
    _ when url.Contains("instagram.com") => "Instagram",
    _ when url.Contains("twitter.com") || url.Contains("x.com") => "Twitter/X",
    _ when url.Contains("tiktok.com") => "TikTok",
    _ when url.Contains("facebook.com") => "Facebook",
    _ when url.Contains("vimeo.com") => "Vimeo",
    _ when url.Contains("twitch.tv") => "Twitch",
    _ => "Unknown"
};
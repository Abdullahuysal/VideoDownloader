using System.Text.Json;
using VideoDownloader.Models;

namespace VideoDownloader.Services;

public class AppConfig
{
    public string DownloadPath { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty; // TR / EN / DE
}

public class ConfigService
{
    private static readonly string ConfigPath =
        Path.Combine(AppContext.BaseDirectory, "config.json");

    public AppConfig Config { get; private set; } = new();
    public Lang L { get; private set; } = Languages.EN;

    public void Load()
    {
        if (!File.Exists(ConfigPath)) return;
        try
        {
            var json = File.ReadAllText(ConfigPath);
            Config = JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
            if (!string.IsNullOrEmpty(Config.Language))
                L = Languages.Get(Config.Language);
        }
        catch { Config = new AppConfig(); }
    }

    public void Save()
    {
        var json = JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConfigPath, json);
    }

    // Dil secilmediyse sor
    public void EnsureLanguage()
    {
        if (!string.IsNullOrEmpty(Config.Language)) return;

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Dil secin / Select language / Sprache wahlen:");
        Console.ResetColor();
        Console.WriteLine("  1) Turkce");
        Console.WriteLine("  2) English  [default]");
        Console.WriteLine("  3) Deutsch");
        Console.Write("> ");

        var choice = Console.ReadLine()?.Trim();
        Config.Language = choice switch
        {
            "1" => "TR",
            "3" => "DE",
            _ => "EN"
        };

        L = Languages.Get(Config.Language);
        Save();
        Console.WriteLine();
    }

    public void ChangeLanguage()
    {
        Config.Language = string.Empty;
        EnsureLanguage();
    }

    public string EnsureDownloadPath()
    {
        if (!string.IsNullOrWhiteSpace(Config.DownloadPath) &&
            Directory.Exists(Config.DownloadPath))
            return Config.DownloadPath;

        var defaultPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads", "VideoDownloader");

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(L.AskDownloadPath);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"   ({L.AskDownloadPathDefault}: {defaultPath})");
        Console.ResetColor();
        Console.Write("> ");

        var input = Console.ReadLine()?.Trim();
        var path = string.IsNullOrWhiteSpace(input) ? defaultPath : input;

        try
        {
            Directory.CreateDirectory(path);
            Config.DownloadPath = path;
            Save();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{L.PathSaved}: {path}");
            Console.ResetColor();
        }
        catch
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{L.PathInvalid}: {defaultPath}");
            Console.ResetColor();
            Directory.CreateDirectory(defaultPath);
            Config.DownloadPath = defaultPath;
            Save();
        }

        return Config.DownloadPath;
    }

    public void ChangeDownloadPath()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n{L.CurrentPath}: {Config.DownloadPath}");
        Console.ResetColor();
        Console.WriteLine(L.NewPath);
        Console.Write("> ");

        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(input)) return;

        try
        {
            Directory.CreateDirectory(input);
            Config.DownloadPath = input;
            Save();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{L.PathSaved}: {input}");
            Console.ResetColor();
        }
        catch
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(L.PathInvalid);
            Console.ResetColor();
        }
    }
}
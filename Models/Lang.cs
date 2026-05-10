namespace VideoDownloader.Models;

public class Lang
{
    public string Ready { get; init; } = "";
    public string NotFound { get; init; } = "";
    public string Downloading { get; init; } = "";
    public string Downloaded { get; init; } = "";
    public string DownloadFailed { get; init; } = "";
    public string FfmpegReady { get; init; } = "";
    public string FfmpegNotFound { get; init; } = "";
    public string FfmpegDownloading { get; init; } = "";
    public string FfmpegManualInstall { get; init; } = "";
    public string AskDownloadPath { get; init; } = "";
    public string AskDownloadPathDefault { get; init; } = "";
    public string PathSaved { get; init; } = "";
    public string PathInvalid { get; init; } = "";
    public string CurrentPath { get; init; } = "";
    public string NewPath { get; init; } = "";
    public string NoDownloads { get; init; } = "";
    public string DownloadedFiles { get; init; } = "";
    public string CmdUrl { get; init; } = "";
    public string CmdList { get; init; } = "";
    public string CmdConfig { get; init; } = "";
    public string CmdExit { get; init; } = "";
    public string SavePath { get; init; } = "";
    public string FormatPrompt { get; init; } = "";
    public string FormatBest { get; init; } = "";
    public string Format1080 { get; init; } = "";
    public string Format720 { get; init; } = "";
    public string Format480 { get; init; } = "";
    public string FormatAudio { get; init; } = "";
    public string ConfigMenu { get; init; } = "";
    public string ConfigChangePath { get; init; } = "";
    public string ConfigUpdate { get; init; } = "";
    public string ConfigVersion { get; init; } = "";
    public string ConfigLanguage { get; init; } = "";
    public string UpdateDone { get; init; } = "";
    public string Version { get; init; } = "";
    public string Cancelled { get; init; } = "";
    public string Goodbye { get; init; } = "";
    public string InvalidInput { get; init; } = "";
    public string Platform { get; init; } = "";
    public string Location { get; init; } = "";
    public string SelectLang { get; init; } = "";
    public string AutoDownloading { get; init; } = "";
    public string AutoDownloaded { get; init; } = "";
    public string AutoDownloadFailed { get; init; } = "";
    public string ManualInstall { get; init; } = "";
}

public static class Languages
{
    public static Lang TR => new()
    {
        SelectLang = "Dil secin / Select language / Sprache wahlen:",
        Ready = "yt-dlp hazir.",
        NotFound = "yt-dlp bulunamadi, indiriliyor...",
        AutoDownloading = "indiriliyor...",
        AutoDownloaded = "indirildi.",
        AutoDownloadFailed = "Otomatik indirme basarisiz",
        ManualInstall = "Lutfen manuel indirin",
        Downloading = "Indiriliyor...",
        Downloaded = "Indirme tamamlandi!",
        DownloadFailed = "Indirme basarisiz. URL'i kontrol edin veya video ozel olabilir.",
        FfmpegReady = "ffmpeg hazir.",
        FfmpegNotFound = "ffmpeg bulunamadi, indiriliyor...",
        FfmpegDownloading = "ffmpeg indiriliyor (~50MB)...",
        FfmpegManualInstall = "Linux: sudo apt install ffmpeg | macOS: brew install ffmpeg",
        AskDownloadPath = "Videolarin kaydedilecegi klasoru girin.",
        AskDownloadPathDefault = "Bos birakirsaniz varsayilan kullanilir",
        PathSaved = "Kayit klasoru",
        PathInvalid = "Klasor olusturulamadi, varsayilan kullaniliyor",
        CurrentPath = "Mevcut kayit klasoru",
        NewPath = "Yeni klasor yolu (bos birakirsaniz degismez)",
        NoDownloads = "Henuz indirilmis video yok.",
        DownloadedFiles = "Indirilen videolar",
        CmdUrl = "[URL]     -> Video indir",
        CmdList = "list      -> Indirilen videolar",
        CmdConfig = "config    -> Ayarlar",
        CmdExit = "exit      -> Cikis",
        SavePath = "Kayit",
        FormatPrompt = "Format secin:",
        FormatBest = "En iyi kalite (video+ses)",
        Format1080 = "1080p",
        Format720 = "720p",
        Format480 = "480p",
        FormatAudio = "Sadece ses (MP3)",
        ConfigMenu = "Ayarlar:",
        ConfigChangePath = "Kayit klasorunu degistir",
        ConfigUpdate = "yt-dlp guncelle",
        ConfigVersion = "yt-dlp surum goster",
        ConfigLanguage = "Dil degistir",
        UpdateDone = "Guncelleme tamamlandi.",
        Version = "yt-dlp surumu",
        Cancelled = "Iptal edildi.",
        Goodbye = "Gorusuruz!",
        InvalidInput = "Gecersiz URL veya komut.",
        Platform = "Platform",
        Location = "Konum",
    };

    public static Lang EN => new()
    {
        SelectLang = "Dil secin / Select language / Sprache wahlen:",
        Ready = "yt-dlp is ready.",
        NotFound = "yt-dlp not found, downloading...",
        AutoDownloading = "downloading...",
        AutoDownloaded = "downloaded.",
        AutoDownloadFailed = "Auto download failed",
        ManualInstall = "Please install manually",
        Downloading = "Downloading...",
        Downloaded = "Download complete!",
        DownloadFailed = "Download failed. Check the URL or the video may be private.",
        FfmpegReady = "ffmpeg is ready.",
        FfmpegNotFound = "ffmpeg not found, downloading...",
        FfmpegDownloading = "Downloading ffmpeg (~50MB)...",
        FfmpegManualInstall = "Linux: sudo apt install ffmpeg | macOS: brew install ffmpeg",
        AskDownloadPath = "Enter the folder where videos will be saved.",
        AskDownloadPathDefault = "Leave blank to use the default",
        PathSaved = "Save folder",
        PathInvalid = "Could not create folder, using default",
        CurrentPath = "Current save folder",
        NewPath = "New folder path (leave blank to keep current)",
        NoDownloads = "No downloaded videos yet.",
        DownloadedFiles = "Downloaded videos",
        CmdUrl = "[URL]     -> Download video",
        CmdList = "list      -> Downloaded videos",
        CmdConfig = "config    -> Settings",
        CmdExit = "exit      -> Quit",
        SavePath = "Save",
        FormatPrompt = "Select format:",
        FormatBest = "Best quality (video+audio)",
        Format1080 = "1080p",
        Format720 = "720p",
        Format480 = "480p",
        FormatAudio = "Audio only (MP3)",
        ConfigMenu = "Settings:",
        ConfigChangePath = "Change save folder",
        ConfigUpdate = "Update yt-dlp",
        ConfigVersion = "Show yt-dlp version",
        ConfigLanguage = "Change language",
        UpdateDone = "Update complete.",
        Version = "yt-dlp version",
        Cancelled = "Cancelled.",
        Goodbye = "Goodbye!",
        InvalidInput = "Invalid URL or command.",
        Platform = "Platform",
        Location = "Location",
    };

    public static Lang DE => new()
    {
        SelectLang = "Dil secin / Select language / Sprache wahlen:",
        Ready = "yt-dlp ist bereit.",
        NotFound = "yt-dlp nicht gefunden, wird heruntergeladen...",
        AutoDownloading = "wird heruntergeladen...",
        AutoDownloaded = "heruntergeladen.",
        AutoDownloadFailed = "Automatischer Download fehlgeschlagen",
        ManualInstall = "Bitte manuell installieren",
        Downloading = "Herunterladen...",
        Downloaded = "Download abgeschlossen!",
        DownloadFailed = "Download fehlgeschlagen. URL pruefen oder Video ist privat.",
        FfmpegReady = "ffmpeg ist bereit.",
        FfmpegNotFound = "ffmpeg nicht gefunden, wird heruntergeladen...",
        FfmpegDownloading = "ffmpeg wird heruntergeladen (~50MB)...",
        FfmpegManualInstall = "Linux: sudo apt install ffmpeg | macOS: brew install ffmpeg",
        AskDownloadPath = "Ordner fuer gespeicherte Videos eingeben.",
        AskDownloadPathDefault = "Leer lassen fuer Standardpfad",
        PathSaved = "Speicherordner",
        PathInvalid = "Ordner konnte nicht erstellt werden, Standard wird verwendet",
        CurrentPath = "Aktueller Speicherordner",
        NewPath = "Neuer Ordnerpfad (leer lassen fuer keine Aenderung)",
        NoDownloads = "Noch keine heruntergeladenen Videos.",
        DownloadedFiles = "Heruntergeladene Videos",
        CmdUrl = "[URL]     -> Video herunterladen",
        CmdList = "list      -> Heruntergeladene Videos",
        CmdConfig = "config    -> Einstellungen",
        CmdExit = "exit      -> Beenden",
        SavePath = "Speichern",
        FormatPrompt = "Format waehlen:",
        FormatBest = "Beste Qualitaet (Video+Audio)",
        Format1080 = "1080p",
        Format720 = "720p",
        Format480 = "480p",
        FormatAudio = "Nur Audio (MP3)",
        ConfigMenu = "Einstellungen:",
        ConfigChangePath = "Speicherordner aendern",
        ConfigUpdate = "yt-dlp aktualisieren",
        ConfigVersion = "yt-dlp Version anzeigen",
        ConfigLanguage = "Sprache aendern",
        UpdateDone = "Aktualisierung abgeschlossen.",
        Version = "yt-dlp Version",
        Cancelled = "Abgebrochen.",
        Goodbye = "Auf Wiedersehen!",
        InvalidInput = "Ungueltige URL oder Befehl.",
        Platform = "Plattform",
        Location = "Speicherort",
    };

    public static Lang Get(string code) => code switch
    {
        "TR" => TR,
        "DE" => DE,
        _ => EN
    };
}
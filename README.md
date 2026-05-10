# 🎬 Video Downloader

> .NET 8 console app to download videos from YouTube, Instagram, Twitter/X, TikTok and 1000+ platforms using yt-dlp.

---

## 🇬🇧 English

### Features
- Download videos from YouTube, Instagram, Twitter/X, TikTok, Facebook, Vimeo, Twitch and 1000+ sites
- Quality selection: Best / 1080p / 720p / 480p / Audio only (MP3)
- Automatically downloads yt-dlp and ffmpeg on first run — no manual setup needed
- Saves your download folder preference
- Available in Turkish, English and German

### Usage
1. Download `VideoDownloader.exe` from the [Releases](../../releases) page
2. Run it — no installation required
3. On first launch: select your language and download folder
4. Paste a video URL and select quality

### Requirements
- Windows x64
- Internet connection (for first-time yt-dlp and ffmpeg download)

### Build from source
```bash
git clone https://github.com/yourusername/VideoDownloader
cd VideoDownloader
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

---

## 🇹🇷 Türkçe

### Özellikler
- YouTube, Instagram, Twitter/X, TikTok, Facebook, Vimeo, Twitch ve 1000+ siteden video indir
- Kalite seçimi: En iyi / 1080p / 720p / 480p / Sadece ses (MP3)
- yt-dlp ve ffmpeg ilk çalıştırmada otomatik indirilir, kurulum gerekmez
- Kayıt klasörünü hatırlar
- Türkçe, İngilizce ve Almanca arayüz

### Kullanım
1. [Releases](../../releases) sayfasından `VideoDownloader.exe` indir
2. Çalıştır — kurulum gerekmez
3. İlk açılışta: dil ve kayıt klasörünü seç
4. Video URL'ini yapıştır, kalite seç

### Gereksinimler
- Windows x64
- İnternet bağlantısı (ilk çalıştırmada yt-dlp ve ffmpeg indirilir)

### Kaynaktan derle
```bash
git clone https://github.com/yourusername/VideoDownloader
cd VideoDownloader
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

---

## 🇩🇪 Deutsch

### Funktionen
- Videos von YouTube, Instagram, Twitter/X, TikTok, Facebook, Vimeo, Twitch und 1000+ Seiten herunterladen
- Qualitätsauswahl: Beste / 1080p / 720p / 480p / Nur Audio (MP3)
- yt-dlp und ffmpeg werden beim ersten Start automatisch heruntergeladen
- Speichert den bevorzugten Download-Ordner
- Verfügbar auf Türkisch, Englisch und Deutsch

### Verwendung
1. `VideoDownloader.exe` von der [Releases](../../releases) Seite herunterladen
2. Ausführen — keine Installation erforderlich
3. Beim ersten Start: Sprache und Download-Ordner auswählen
4. Video-URL einfügen und Qualität auswählen

### Anforderungen
- Windows x64
- Internetverbindung (für den ersten yt-dlp und ffmpeg Download)

### Aus dem Quellcode erstellen
```bash
git clone https://github.com/yourusername/VideoDownloader
cd VideoDownloader
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

---

## 📁 Project Structure

```
VideoDownloader/
├── Program.cs                  # Entry point, main loop
├── Models/
│   ├── DownloadFormat.cs       # Format enum
│   └── Lang.cs                 # Multilingual strings (TR/EN/DE)
├── Services/
│   ├── YtDlpService.cs         # yt-dlp wrapper
│   ├── FfmpegService.cs        # ffmpeg auto-install
│   └── ConfigService.cs        # Settings & language persistence
└── VideoDownloader.csproj
```

## 📄 License

MIT
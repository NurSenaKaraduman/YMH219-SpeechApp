# Speech-to-Text / Text-to-Speech

Yazılan metni Windows sesiyle okur; mikrofondan gelen konuşmayı Vosk ile yerel olarak metne çevirir.

## Öğrenci

**Nursena Karaduman — 250541046**
Nesne Tabanlı Programlama (YMH219)

## Teknolojiler

C# / .NET 10 / Windows Forms. NuGet: `System.Speech` 10.0.0, `Vosk` 0.3.38, `NAudio.WinMM` 2.2.1.

## Kurulum ve çalıştırma

- Windows 10/11 x64, .NET 10 SDK ve Visual Studio 2026 (.NET masaüstü geliştirme) gerekir.
- Depoyu klonla, `SpeechApp.slnx` dosyasını Visual Studio ile aç ve F5 ile çalıştır. İlk açılışta NuGet paketlerini indirmek için internet gerekir.
- Alternatif: `Calistir.cmd` dosyasına çift tıkla ya da terminalde:

```powershell
dotnet run --project src/SpeechApp/SpeechApp.csproj
```

## Temel özellikler

- TTS: Başlat, Duraklat/Devam, Durdur, Temizle; ses ve hız seçimi.
- STT: mikrofon seçimi, başlat/durdur, geçici ve tamamlanan metin.
- Türkçe veya İngilizce Vosk modelini indirme/seçme.
- İşlem durumu ve mikrofon/model hatalarının gösterimi.
- Tanıma sonucunu .txt dosyasına kaydetme.

## Sınıf düzeni (`src/SpeechApp/`)

| Dosya | Görevi |
|---|---|
| `SpeechService.cs` | SpeechSynthesizer, VoskRecognizer ve mikrofon (WaveInEvent) yaşam döngüsü |
| `ModelInstaller.cs` | Resmî Vosk modelini indirip `local-data` altında açar |
| `MainForm.cs` | Düğmeler, tanınan metin ve işlem durumu |
| `Ui.cs` | Ortak form görünümü ve F12 ile ekran görüntüsü |

## Ekran görüntüleri

**TTS ve STT ekranı**

![TTS ve STT ekranı](docs/screenshots/01-ses-ve-metin.png)

**Eksik model için kullanıcı bildirimi**

![Eksik model bildirimi](docs/screenshots/02-model-bildirimi.png)

## Nasıl test ettim

Metin okutmayı (TTS) denedim; İngilizce Windows sesi (Microsoft Zira) iyi duyuluyor, Türkçe Windows sesi ise çok robotik geldi. Bu uygulamadan değil, Windows'taki Türkçe sesten kaynaklanıyor. Türkçe Vosk modeli indirildiğinde uygulama bunu başta bildirmiyordu; bu düzeltildi.

Konuşmayı metne çevirmeyi (STT) 28 Kasım gecesi ilk denediğimde mikrofon çalışmadı. Aynı gün akşam mikrofon bağlantısını yeniden kontrol edip denediğimde çalıştı: dizüstü bilgisayarın mikrofon dizisi (Realtek) açılıyor, söylediklerim zaman damgasıyla listeleniyor. Küçük Türkçe model bazı kelimeleri yanlış tanıyor; örneğin cümlenin ilk veya son kelimesi sık sık hatalı çıkıyor. Model dosyası yokken verilen hata mesajını da denedim (ikinci ekran görüntüsü).

## Bilinen sınırlamalar ve geliştirme notları

TTS dilleri bilgisayarda kurulu Windows seslerine bağlıdır. Türkçe STT ayrı bir Vosk modelidir ve TTS sesinden bağımsızdır. Model indirildikten sonra STT çevrimdışı çalışır, ses buluta gönderilmez. Küçük Türkçe model (`vosk-model-small-tr-0.3`) hızlı ve çevrimdışı çalışır ama doğruluğu sınırlıdır; sessiz ortam ve mikrofona yakın konuşma sonucu iyileştirir. Daha büyük bir Vosk modeli indirip "Model Seç" ile seçmek mümkündür, ancak bunu denemedim.

Üçüncü taraf bileşenler için [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) dosyasına bak (Vosk: Apache-2.0, NAudio: MIT).

## Geliştirme süreci ve yapay zeka kullanımı

Bu projede ChatGPT'den yardım aldım: proje iskeleti, dosya yapısı ve kodun büyük kısmı onunla, yaptıklarını açıklatarak hazırlandı. Uygulamayı kendi bilgisayarımda çalıştırıp denedim; denerken fark ettiğim sorunlar düzeltildi (ayrıntılar yukarıda). İlk sürüm 27 Kasım 2026'da yüklendi; sonraki commitler test sonrası düzeltmeleri, ekran görüntülerini ve belgeleri içerir.

## Kontrol

Derleme: `dotnet build`. Otomatik kontroller: `dotnet run --project tests`. Elle test maddeleri için [TEST_PLANI.md](docs/TEST_PLANI.md) dosyasına bak.

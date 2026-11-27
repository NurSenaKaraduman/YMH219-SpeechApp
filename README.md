# Speech-to-Text / Text-to-Speech

Yazılan metni Windows sesiyle okur; mikrofondan gelen konuşmayı Vosk ile yerel olarak metne dönüştürür.

## Öğrenci

**Nursena Karaduman — 250541046**
Nesne Tabanlı Programlama (YMH219)

## Teknolojiler

C# / .NET 10 / Windows Forms. NuGet: System.Speech 10.0.0, Vosk 0.3.38, NAudio.WinMM 2.2.1 (NAudio.Core bağımlılığı dahil).

## Kurulum ve çalıştırma

- Windows 10/11 x64, .NET 10 SDK ve Visual Studio 2026 (.NET masaüstü geliştirme) gerekir. Visual Studio 2022 yerine .NET 10 destekleyen Visual Studio kullanın.
- Depoyu klonlayın veya ZIP içeriğini bir klasöre çıkarın.
- `SpeechApp.slnx` dosyasını Visual Studio ile açın; NuGet geri yüklemesi tamamlanınca F5 ile çalıştırın.
- Alternatif olarak `Calistir.cmd` dosyasına çift tıklayın. İlk NuGet geri yüklemesi internet gerektirir.

```powershell
dotnet run --project src/SpeechApp/SpeechApp.csproj
```

## Temel özellikler

- TTS: Başlat, Duraklat/Devam, Durdur, Temizle; ses ve hız seçimi.
- STT: mikrofon seçimi, başlat/durdur, geçici ve tamamlanan tanıma metni.
- Türkçe veya İngilizce Vosk modeli indirme/seçme.
- İşlem durumu ve mikrofon/model hatalarının gösterimi.
- Tanıma sonucunu yerel TXT dosyasına kaydetme.

## Kullanım

1. Sol alana metin yaz, yüklü Windows sesini seç ve Başlat. Duraklat/Devam ve Durdur düğmelerini dene.
2. Sağda Türkçe veya English seç ve ilk kullanımda Model İndir. Yaklaşık 35–40 MB indirme için internet gerekir.
3. Mikrofonu seçip Dinlemeyi Başlat. Konuş; kısa bir susmadan sonra tamamlanan metin görünür.
4. Durdur ile mikrofonu bırak.
5. Önceden indirilmiş model varsa Model Seç ile içinde final.mdl dosyası veya am/final.mdl yolu bulunan model klasörünü seç. Türkçe 0.3 modeli düz klasör düzeni kullanır.
6. TTS sesi İngilizce ise İngilizce metinle dene; Türkçe seslendirme için Windows içinde uygun Türkçe SAPI sesi gerekir.

## Sınıf düzeni

| Dosya | Görevi |
|---|---|
| `src/SpeechApp/SpeechService.cs` | SpeechSynthesizer, VoskRecognizer ve WaveInEvent yaşam döngüsü; ses 16 kHz / 16 bit / mono alınır. |
| `src/SpeechApp/ModelInstaller.cs` | Resmî Vosk modelini indirip local-data altında açar. |
| `src/SpeechApp/MainForm.cs` | Düğmeler, tanınan metin ve işlem durumu. |
| `src/SpeechApp/Ui.cs` | Ortak görünüm, UI iş parçacığına dönüş ve F12 yerel PNG kaydı. |

## Ekran görüntüleri

Aşağıdaki görüntüler çalışan WinForms arayüzünden alınmıştır. Test verileri kullanılmıştır; kişisel yüz fotoğrafı içermez.

**TTS ve STT ekranı**
![TTS ve STT ekranı](docs/screenshots/01-ses-ve-metin.png)

**Eksik model için kullanıcı bildirimi**
![Eksik model için kullanıcı bildirimi](docs/screenshots/02-model-bildirimi.png)

## Bilinen sınırlamalar ve geliştirme notları

TTS dilleri bilgisayarda kurulu Windows seslerine bağlıdır. Türkçe STT ayrı Vosk modelidir; TTS sesinden bağımsızdır. Model indirdikten sonra STT çevrimdışı çalışır. 27 Kasım 2026 tarihinde Türkçe model indirildi ve gerçek mikrofonla söylenen “bugün hava güzel” cümlesinin metne dönüştüğü doğrulandı. Farklı cihaz ve ortamların doğruluğu ayrıca denenmelidir. Kayıt otomatik başlamaz; ses buluta gönderilmez.

## Kontrol

Derleme: `dotnet build` komutunu proje klasöründe çalıştırın.
Otomatik altyapı kontrolleri: dotnet run --project tests. Kamera ve mikrofon açılmaz.
Manuel kontroller için [TEST_PLANI.md](docs/TEST_PLANI.md) dosyasını inceleyin.

## Git ve teslim

`bin/`, `obj/`, `.vs/`, kişisel `local-data/` ve çalışma kayıtları `.gitignore` ile dışarıda tutulur. Commitler gerçek geliştirme adımlarını kaydeder. Son teslim: **30 Kasım 2026, 23.59 (Türkiye)**. Classroom’a yalnızca kendi GitHub profil bağlantısı teslim edilir.

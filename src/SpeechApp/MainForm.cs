using NAudio.Wave;
namespace SpeechApp;

public sealed class MainForm : AppForm
{
    private readonly SpeechService service = new();
    private readonly RichTextBox tts = new(), stt = new() { ReadOnly = true };
    private readonly ComboBox voices = new() { DropDownStyle = ComboBoxStyle.DropDownList }, languages = new() { DropDownStyle = ComboBoxStyle.DropDownList }, microphones = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown speed = new() { Minimum = -5, Maximum = 5 };
    private readonly Label partial;
    private readonly Button listen, stop, download, choose, pause;
    private readonly CancellationTokenSource closing = new();
    private string? selectedModel;
    private bool loading;
    public MainForm() : base("Ses ve Metin", "Metni seslendir • Konuşmayı yazıya dönüştür • Ses ve metin cihazdan gönderilmez")
    {
        LabelAt("METİN → SES", 25, 118, 450); LabelAt("SES → METİN", 520, 118, 450);
        tts.SetBounds(25, 158, 455, 260); tts.Text = "Hello! This is my object oriented programming project."; Controls.Add(tts);
        stt.SetBounds(520, 308, 455, 240); Controls.Add(stt);
        voices.SetBounds(25, 435, 340, 30); Controls.Add(voices);
        speed.SetBounds(395, 435, 85, 30); Controls.Add(speed); LabelAt("Hız", 395, 469, 80);
        ButtonAt("Başlat", 25, 508, 140, () => Try(() => { service.StopListening(); service.Speak(tts.Text, voices.SelectedItem as string, (int)speed.Value); }));
        pause = ButtonAt("Duraklat", 175, 508, 160, () => Try(service.PauseOrResume));
        ButtonAt("Durdur", 345, 508, 135, () => Try(service.StopSpeaking));
        ButtonAt("Metni Temizle", 25, 560, 200, () => { service.StopSpeaking(); tts.Clear(); });
        languages.Items.AddRange(["Türkçe (TR)", "English (US)"]); languages.SelectedIndex = 0;
        languages.SetBounds(520, 158, 210, 30); Controls.Add(languages);
        download = ButtonAt("Model İndir", 745, 153, 230, () => _ = DownloadModel());
        microphones.SetBounds(520, 202, 310, 30); Controls.Add(microphones);
        choose = ButtonAt("Model Seç", 845, 198, 130, SelectModel);
        listen = ButtonAt("Dinlemeyi Başlat", 520, 251, 220, () => _ = Listen());
        stop = ButtonAt("Durdur", 755, 251, 220, () => Try(service.StopListening)); stop.Enabled = false;
        partial = LabelAt("Mikrofon kapalı.", 520, 555, 455, 40);
        ButtonAt("Sonucu Temizle", 520, 600, 220, () => { stt.Clear(); partial.Text = ""; });
        ButtonAt("TXT Kaydet", 755, 600, 220, SaveText);
        service.Recognized += text => OnUi(() => { stt.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}"); partial.Text = ""; });
        service.Partial += text => OnUi(() => partial.Text = text);
        service.StateChanged += text => OnUi(() => { Report(text); UpdateButtons(); });
        service.Failed += text => Report(text, true);
        Shown += (_, _) =>
        {
            Try(() => { voices.Items.AddRange(service.LoadVoices()); if (voices.Items.Count > 0) voices.SelectedIndex = 0; else Report("Windows seslendirme sesi bulunamadı.", true); });
            Try(() => { for (int i = 0; i < WaveInEvent.DeviceCount; i++) microphones.Items.Add(WaveInEvent.GetCapabilities(i).ProductName); if (microphones.Items.Count > 0) microphones.SelectedIndex = 0; });
        };
        languages.SelectedIndexChanged += (_, _) => selectedModel = null;
        FormClosed += (_, _) => { closing.Cancel(); if (!loading) service.Dispose(); };
        Report("İlk STT kullanımı: dil seç → Model İndir → Dinlemeyi Başlat. TTS, yüklü Windows sesini kullanır.");
    }
    private void Try(Action action) { try { action(); } catch (Exception ex) { Report(ex.Message, true); } }
    private void UpdateButtons()
    {
        listen.Enabled = !loading && !service.Listening; stop.Enabled = service.Listening;
        pause.Text = service.Paused ? "Devam" : "Duraklat";
        download.Enabled = choose.Enabled = languages.Enabled = !loading && !service.Listening;
    }
    private async Task DownloadModel()
    {
        loading = true; UpdateButtons(); Report("Konuşma modeli indiriliyor (yaklaşık 35–40 MB)…");
        try { selectedModel = await ModelInstaller.DownloadAsync(languages.SelectedIndex == 0, closing.Token); Report("Model hazır. Dinlemeyi başlatabilirsin."); }
        catch (Exception ex) { Report("Model indirilemedi: " + ex.Message, true); }
        finally { loading = false; if (IsDisposed) service.Dispose(); else UpdateButtons(); }
    }
    private void SelectModel()
    {
        using var dialog = new FolderBrowserDialog { Description = "Vosk model klasörünü seç (final.mdl burada veya am klasöründe olmalı)." };
        if (dialog.ShowDialog(this) == DialogResult.OK) { selectedModel = dialog.SelectedPath; Report("Model klasörü seçildi."); }
    }
    private async Task Listen()
    {
        loading = true; UpdateButtons(); Report("Konuşma modeli yükleniyor…");
        try
        {
            service.StopSpeaking();
            await service.LoadModelAsync(selectedModel ?? ModelInstaller.ModelPath(languages.SelectedIndex == 0));
            if (!IsDisposed) service.StartListening(Math.Max(0, microphones.SelectedIndex));
        }
        catch (Exception ex) { Report("Dinleme başlatılamadı: " + ex.Message, true); }
        finally { loading = false; if (IsDisposed) service.Dispose(); else UpdateButtons(); }
    }
    private void SaveText()
    {
        using var dialog = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = "konusma.txt" };
        if (dialog.ShowDialog(this) == DialogResult.OK) Try(() => { File.WriteAllText(dialog.FileName, stt.Text); Report("Metin kaydedildi."); });
    }
}

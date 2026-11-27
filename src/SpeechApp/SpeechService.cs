using System.Speech.Synthesis;
using NAudio.Wave;
using Vosk;
using System.Text.Json;
namespace SpeechApp;

// TTS ve STT birbirinden ayrı kaynaklardır; bitince cihazlar serbest bırakılır.
public sealed class SpeechService : IDisposable
{
    private SpeechSynthesizer? synthesizer;
    private Model? model;
    private VoskRecognizer? recognizer;
    private WaveInEvent? microphone;
    private readonly object audioLock = new();
    public bool Listening { get; private set; }
    public bool Speaking => synthesizer?.State == SynthesizerState.Speaking;
    public bool Paused => synthesizer?.State == SynthesizerState.Paused;
    public event Action<string>? Recognized;
    public event Action<string>? Partial;
    public event Action<string>? StateChanged;
    public event Action<string>? Failed;
    public string[] LoadVoices()
    {
        synthesizer = new SpeechSynthesizer();
        synthesizer.SpeakCompleted += (_, e) => { if (e.Error != null) Failed?.Invoke(e.Error.Message); StateChanged?.Invoke("Seslendirme tamamlandı / durduruldu."); };
        return synthesizer.GetInstalledVoices().Where(v => v.Enabled).Select(v => v.VoiceInfo.Name).ToArray();
    }
    public void Speak(string text, string? voice, int rate)
    {
        if (synthesizer == null) throw new InvalidOperationException("Windows konuşma sesi bulunamadı.");
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Önce seslendirilecek metni yaz.");
        StopSpeaking();
        if (!string.IsNullOrWhiteSpace(voice)) synthesizer.SelectVoice(voice);
        synthesizer.Rate = rate; synthesizer.SetOutputToDefaultAudioDevice(); synthesizer.SpeakAsync(text);
        StateChanged?.Invoke("Metin seslendiriliyor.");
    }
    public void PauseOrResume()
    {
        if (synthesizer?.State == SynthesizerState.Speaking) { synthesizer.Pause(); StateChanged?.Invoke("Seslendirme duraklatıldı."); }
        else if (synthesizer?.State == SynthesizerState.Paused) { synthesizer.Resume(); StateChanged?.Invoke("Seslendirme devam ediyor."); }
    }
    public void StopSpeaking()
    {
        if (synthesizer?.State == SynthesizerState.Paused) synthesizer.Resume();
        synthesizer?.SpeakAsyncCancelAll();
    }
    public Task LoadModelAsync(string path) => Task.Run(() =>
    {
        if (!Directory.Exists(Path.Combine(path, "am"))) throw new DirectoryNotFoundException("Konuşma modeli bulunamadı. Önce Model İndir'e bas veya model klasörünü seç.");
        Vosk.Vosk.SetLogLevel(-1);
        var loaded = new Model(path);
        lock (audioLock) { model?.Dispose(); model = loaded; }
    });
    public void StartListening(int deviceNumber)
    {
        lock (audioLock)
        {
            if (Listening) return;
            if (model == null) throw new InvalidOperationException("Önce bir konuşma modeli yükle.");
            if (WaveInEvent.DeviceCount == 0) throw new InvalidOperationException("Mikrofon bulunamadı. Cihaz bağlantısını ve Windows mikrofon iznini kontrol et.");
            recognizer = new VoskRecognizer(model, 16000);
            microphone = new WaveInEvent { DeviceNumber = deviceNumber, WaveFormat = new WaveFormat(16000, 16, 1), BufferMilliseconds = 100 };
            microphone.DataAvailable += OnAudio;
            microphone.RecordingStopped += (_, e) =>
            {
                lock (audioLock) { FinishRecognition(); ReleaseAudio(); }
                if (e.Exception != null) Failed?.Invoke("Mikrofon durdu: " + e.Exception.Message);
                StateChanged?.Invoke("Mikrofon kapalı.");
            };
            try { Listening = true; microphone.StartRecording(); StateChanged?.Invoke("Mikrofon açık • Dinleniyor."); }
            catch { ReleaseAudio(); throw; }
        }
    }
    private void OnAudio(object? sender, WaveInEventArgs e)
    {
        lock (audioLock)
        {
            if (!Listening || recognizer == null) return;
            try
            {
                if (recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded)) Publish(recognizer.Result(), "text", Recognized);
                else Publish(recognizer.PartialResult(), "partial", Partial);
            }
            catch (Exception ex) { Failed?.Invoke("Ses işlenemedi: " + ex.Message); microphone?.StopRecording(); }
        }
    }
    private static void Publish(string json, string property, Action<string>? handler)
    {
        using var document = JsonDocument.Parse(json);
        var text = document.RootElement.GetProperty(property).GetString();
        if (!string.IsNullOrWhiteSpace(text)) handler?.Invoke(text);
    }
    private void FinishRecognition() { if (recognizer != null) Publish(recognizer.FinalResult(), "text", Recognized); }
    public void StopListening() { lock (audioLock) { microphone?.StopRecording(); } }
    private void ReleaseAudio()
    {
        Listening = false; var old = microphone; microphone = null; old?.Dispose(); recognizer?.Dispose(); recognizer = null;
    }
    public void Dispose()
    {
        lock (audioLock) { ReleaseAudio(); model?.Dispose(); model = null; }
        StopSpeaking(); synthesizer?.Dispose(); synthesizer = null;
    }
}

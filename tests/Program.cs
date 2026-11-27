using SpeechApp;
using System.Speech.Synthesis;
Vosk.Vosk.SetLogLevel(-1); Console.WriteLine("PASS Vosk native kutuphanesi yukleniyor");
using var service=new SpeechService(); var voices=service.LoadVoices();
if(voices.Length==0) throw new Exception("Windows TTS sesi yok.");
Console.WriteLine("PASS Windows TTS sesleri listeleniyor");
string wave=Path.Combine(Path.GetTempPath(),"ymh219-tts-"+Guid.NewGuid()+".wav");
try
{
    using(var synth=new SpeechSynthesizer()) { synth.SelectVoice(voices[0]); synth.SetOutputToWaveFile(wave); synth.Speak("Hello. This is a local speech test."); }
    if(new FileInfo(wave).Length<=44) throw new Exception("TTS ses uretmedi."); Console.WriteLine("PASS Metinden gercek WAV ses uretimi");
}
finally { File.Delete(wave); }
try { await service.LoadModelAsync(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())); throw new Exception("Eksik model kabul edildi"); }
catch(DirectoryNotFoundException) { Console.WriteLine("PASS Eksik STT modeli bildirimi"); }
if (args.Length > 0) { await service.LoadModelAsync(args[0]); Console.WriteLine("PASS Yerel gercek Vosk modeli yukleniyor"); }
Console.WriteLine("NOT: Mikrofon acilmadi. Gercek konusma tanima testi ayri yapilmali.");

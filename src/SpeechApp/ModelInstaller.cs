using System.IO.Compression;
namespace SpeechApp;

public static class ModelInstaller
{
    public static readonly string ModelRoot = Path.Combine(AppContext.BaseDirectory, "local-data", "models");
    public static string ModelName(bool turkish) => turkish ? "vosk-model-small-tr-0.3" : "vosk-model-small-en-us-0.15";
    public static string ModelPath(bool turkish) => Path.Combine(ModelRoot, ModelName(turkish));
    // Turkish 0.3 keeps final.mdl at the root; newer models use am/final.mdl.
    public static bool IsModelDirectory(string path) =>
        File.Exists(Path.Combine(path, "am", "final.mdl")) ||
        File.Exists(Path.Combine(path, "final.mdl"));
    public static async Task<string> DownloadAsync(bool turkish, CancellationToken token)
    {
        string name = ModelName(turkish), target = ModelPath(turkish);
        if (IsModelDirectory(target)) return target;
        Directory.CreateDirectory(ModelRoot);
        string archive = Path.Combine(ModelRoot, name + ".zip");
        using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        using (var response = await http.GetAsync("https://alphacephei.com/vosk/models/" + name + ".zip", HttpCompletionOption.ResponseHeadersRead, token))
        {
            response.EnsureSuccessStatusCode();
            await using var output = File.Create(archive);
            await response.Content.CopyToAsync(output, token);
        }
        await Task.Run(() => ZipFile.ExtractToDirectory(archive, ModelRoot, overwriteFiles: true), token);
        return target;
    }
}

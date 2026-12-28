using System.Text.Json;
using System.Text.Json.Serialization;

namespace KodiSeekPreviewGenerator;

internal static partial class AppSettings
{
    [JsonSerializable(typeof(SettingsDocument))]
    [JsonSourceGenerationOptions(WriteIndented = true)]
    private sealed partial class SettingsContext : JsonSerializerContext { }

    internal sealed record SettingsDocument(string? LastFolder = null, string? Theme = null);

    private static readonly string SettingsFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "KodiSeekPreviewGenerator");
    private static readonly string SettingsPath = Path.Combine(SettingsFolder, "settings.json");

    public static SettingsDocument Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new();
            SettingsDocument? settings = JsonSerializer.Deserialize(
                File.ReadAllText(SettingsPath), SettingsContext.Default.SettingsDocument);
            return settings ?? new();
        }
        catch
        {
            return new();
        }
    }

    public static void Save(SettingsDocument settings)
    {
        Directory.CreateDirectory(SettingsFolder);
        File.WriteAllText(
            SettingsPath,
            JsonSerializer.Serialize(settings, SettingsContext.Default.SettingsDocument));
    }
}

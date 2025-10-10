using System.Text.Json;

namespace TnmsPointServerCommandFilter;

public class ConfigParser
{
    public static Dictionary<string, FilterConfig> LoadAllMapConfigurations(string mapsDirectory)
    {
        var mapConfigs = new Dictionary<string, FilterConfig>();
        if (!Directory.Exists(mapsDirectory))
            return mapConfigs;

        var jsonFiles = Directory.GetFiles(mapsDirectory, "*.json");
        foreach (var jsonFile in jsonFiles)
        {
            try
            {
                var config = LoadMapConfig(jsonFile);
                var mapName = Path.GetFileNameWithoutExtension(jsonFile);
                mapConfigs[mapName] = config;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Failed to parse config file: {jsonFile}\n{e.Message}");
            }
        }
        return mapConfigs;
    }

    private class FilterConfigDto
    {
        public List<string>? Allowed { get; set; }
        public List<string>? Blocked { get; set; }
        public Dictionary<string, ClampConfig>? Clamped { get; set; }
    }

    public static FilterConfig LoadMapConfig(string configFilePath)
    {
        if (!File.Exists(configFilePath))
            throw new FileNotFoundException($"Configuration file not found: {configFilePath}");

        var jsonContent = File.ReadAllText(configFilePath);
        var dto = JsonSerializer.Deserialize<FilterConfigDto>(jsonContent) ?? throw new InvalidOperationException("Failed to parse configuration file");
        var allowed = (dto.Allowed ?? new List<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var blocked = (dto.Blocked ?? new List<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var clamped = dto.Clamped ?? new Dictionary<string, ClampConfig>(StringComparer.OrdinalIgnoreCase);
        return new FilterConfig(allowed, blocked, clamped);
    }
}
using System.Text.Json;

namespace TnmsPointServerCommandFilter;


public class ConfigParser(string configFilePath)
{
    public static Dictionary<string, FilterConfig> LoadAllMapConfigurations(string mapsDirectory)
    {
        var mapMessageMappings = new Dictionary<string, FilterConfig>();
        
        if (!Directory.Exists(mapsDirectory))
        {
            return mapMessageMappings;
        }

        var jsonFiles = Directory.GetFiles(mapsDirectory, "*.json");
        
        foreach (var jsonFile in jsonFiles)
        {
            try
            {
                var parser = new ConfigParser(jsonFile);
                var mapping = parser.Parse();
                mapMessageMappings[mapping.MapName] = mapping;
            }
            catch (Exception)
            {
                // Ignore invalid files
            }
        }
        
        return mapMessageMappings;
    }

    private FilterConfig Parse()
    {
        if (!File.Exists(configFilePath))
        {
            throw new FileNotFoundException($"Configuration file not found: {configFilePath}");
        }

        var jsonContent = File.ReadAllText(configFilePath);
        var configData = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(jsonContent);
        
        if (configData == null)
        {
            throw new InvalidOperationException("Failed to parse configuration file");
        }
        
        var allowedCommands = configData["allowed"].ToHashSet(StringComparer.OrdinalIgnoreCase);
        var blockedCommands = configData["blocked"].ToHashSet(StringComparer.OrdinalIgnoreCase);

        var mapName = Path.GetFileNameWithoutExtension(configFilePath);
        Console.WriteLine($"map: {mapName} allowed: {string.Join(", ", allowedCommands)} blocked: {string.Join(", ", blockedCommands)}");
        return new FilterConfig(mapName, allowedCommands, blockedCommands);
    }
}
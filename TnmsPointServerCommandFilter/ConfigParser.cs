using System.Text.Json;

namespace TnmsPointServerCommandFilter;

public static class ConfigParser
{
    private static FilterConfig? _globalFilter;
    public static Dictionary<string, FilterConfig> LoadAllMapConfigurations(string baseDirectoryPath)
    {
        var mapConfigs = new Dictionary<string, FilterConfig>();
        var mapConfigPath = Path.Combine(baseDirectoryPath, "maps");
        if (Directory.Exists(mapConfigPath) && !Directory.Exists(mapConfigPath))
            return mapConfigs;
        
        if (_globalFilter == null)
        {
            ParseGlobalConf(Path.Combine(baseDirectoryPath, "global.json"));
        }

        var jsonFiles = Directory.GetFiles(mapConfigPath, "*.json");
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

        var newAllow = new HashSet<string>();
        var newBlock = new HashSet<string>();
        var newClamp = new Dictionary<string, ClampConfig>(StringComparer.OrdinalIgnoreCase);
        
        if (_globalFilter != null)
        {
            foreach (var globalFilterAllowedCommand in _globalFilter.AllowedCommands)
            {
                newAllow.Add(globalFilterAllowedCommand);
            }
            
            foreach (var globalFilterBlockedCommand in _globalFilter.BlockedCommands)
            {
                newBlock.Add(globalFilterBlockedCommand);
            }
            
            foreach (var kv in _globalFilter.ClampedCommands)
            {
                newClamp[kv.Key] = kv.Value;
            }
        }
        
        var jsonContent = File.ReadAllText(configFilePath);
        var dto = JsonSerializer.Deserialize<FilterConfigDto>(jsonContent) ?? throw new InvalidOperationException("Failed to parse configuration file");
        
        var mapAllow = (dto.Allowed ?? new List<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var mapBlock = (dto.Blocked ?? new List<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var mapClamp = dto.Clamped ?? new Dictionary<string, ClampConfig>(StringComparer.OrdinalIgnoreCase);
        
        foreach (var se in mapAllow)
        {
            newAllow.Add(se);
        }
        
        foreach (var se in mapBlock)
        {
            newBlock.Add(se);
        }
        
        foreach (var kv in mapClamp)
        {
            newClamp[kv.Key] = kv.Value;
        }
        
        return new FilterConfig(newAllow, newBlock, newClamp);
    }


    private static void ParseGlobalConf(string globalFilterPath)
    {
        if (!File.Exists(globalFilterPath))
        {
            _globalFilter = new FilterConfig(new HashSet<string>(), new HashSet<string>(), new Dictionary<string, ClampConfig>());
            return;
        }
        
        
        var jsonContent = File.ReadAllText(globalFilterPath);
        var dto = JsonSerializer.Deserialize<FilterConfigDto>(jsonContent) ?? throw new InvalidOperationException("Failed to parse configuration file");
        
        var allowed = (dto.Allowed ?? new List<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var blocked = (dto.Blocked ?? new List<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var clamped = dto.Clamped ?? new Dictionary<string, ClampConfig>(StringComparer.OrdinalIgnoreCase);
        
        _globalFilter = new FilterConfig(allowed, blocked, clamped);
    }
}
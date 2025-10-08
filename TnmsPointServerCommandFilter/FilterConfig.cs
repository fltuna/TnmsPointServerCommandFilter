namespace TnmsPointServerCommandFilter;

public class FilterConfig(string mapName, HashSet<string> allowedCommands, HashSet<string> blockedCommands)
{
    public string MapName { get; } = mapName;
    public HashSet<string> AllowedCommands { get; } = allowedCommands;
    public HashSet<string> BlockedCommands { get; } = blockedCommands;
}
namespace TnmsPointServerCommandFilter;

public class FilterConfig(HashSet<string> allowedCommands, HashSet<string> blockedCommands, Dictionary<string, ClampConfig> clampedCommands)
{
    public HashSet<string> AllowedCommands { get; } = allowedCommands;
    public HashSet<string> BlockedCommands { get; } = blockedCommands;
    public Dictionary<string, ClampConfig> ClampedCommands { get; } = clampedCommands;
}
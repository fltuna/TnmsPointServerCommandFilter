using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Sharp.Shared;
using TnmsPluginFoundation;
using TnmsPointServerCommandFilter.Modules.PointServerCommandFilter;

namespace TnmsPointServerCommandFilter;

public sealed class TnmsPointServerCommandFilter(
    ISharedSystem sharedSystem,
    string dllPath,
    string sharpPath,
    Version? version,
    IConfiguration coreConfiguration,
    bool hotReload)
    : TnmsPlugin(sharedSystem, dllPath, sharpPath, version, coreConfiguration, hotReload)
{
    public override string DisplayName => "TnmsPointServerCommandFilter";
    public override string DisplayAuthor => "faketuna";
    public override string BaseCfgDirectoryPath => Path.Combine(ModuleDirectory, "maps");
    public override string ConVarConfigPath => "";
    public override string PluginPrefix => "Plugin.Prefix";
    public override bool UseTranslationKeyInPluginPrefix => true;

    protected override void TnmsOnPluginLoad(bool hotReload)
    {
        RegisterModule<PointServerCommandFilter>();
        Logger.LogInformation("TnmsPointServerCommandFilter initialized.");
    }
    
    protected override void TnmsOnPluginUnload(bool hotReload)
    {
        Logger.LogInformation("TnmsPointServerCommandFilter shutdown.");
    }
}
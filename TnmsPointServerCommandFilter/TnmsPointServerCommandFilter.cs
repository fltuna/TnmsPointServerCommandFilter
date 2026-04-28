using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Sharp.Modules.LocalizerManager.Shared;
using Sharp.Shared;
using Sharp.Shared.Objects;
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
    public override string BaseCfgDirectoryPath => Path.Combine(ModuleDirectory);
    public override string ConVarConfigPath => "";
    public override string PluginPrefix => "Plugin.Prefix";
    public override bool UseTranslationKeyInPluginPrefix => true;

    private ILocalizerManager? _localizerManager;

    protected override void TnmsOnPluginLoad(bool hotReload)
    {
        RegisterModule<PointServerCommandFilter>();
        Logger.LogInformation("TnmsPointServerCommandFilter initialized.");
    }

    protected override void TnmsAllPluginsLoaded(bool hotReload)
    {
        _localizerManager = SharedSystem.GetSharpModuleManager()
            .GetOptionalSharpModuleInterface<ILocalizerManager>(ILocalizerManager.Identity)?.Instance;

        if (_localizerManager is not null)
        {
            _localizerManager.LoadLocaleFile("tnmspointservercommandfilter");
        }
        else
        {
            Logger.LogWarning("LocalizerManager not found. Using default English messages.");
        }
    }

    protected override void TnmsOnPluginUnload(bool hotReload)
    {
        Logger.LogInformation("TnmsPointServerCommandFilter shutdown.");
    }

    public string LocalizeWithPluginPrefix(IGameClient? client, string localizationKey, params object?[] args)
    {
        if (_localizerManager is null)
        {
            var fallback = args.Length > 0 ? string.Format(localizationKey, args) : localizationKey;
            return $" {PluginPrefix} {fallback}";
        }

        if (client is null)
        {
            var serverPrefix = _localizerManager.Format(System.Globalization.CultureInfo.CurrentCulture, PluginPrefix);
            var serverMessage = _localizerManager.Format(System.Globalization.CultureInfo.CurrentCulture, localizationKey, args);
            return $" {serverPrefix} {serverMessage}";
        }

        var locale = _localizerManager.For(client);
        var prefix = locale.Text(PluginPrefix);
        var message = locale.Text(localizationKey, args);
        return $" {prefix} {message}";
    }

    public string LocalizeWithPluginPrefix(IGameClient? client, string localizationKey)
    {
        return LocalizeWithPluginPrefix(client, localizationKey, Array.Empty<object?>());
    }
}
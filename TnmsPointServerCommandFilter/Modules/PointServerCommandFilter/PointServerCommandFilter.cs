using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Sharp.Shared.Enums;
using Sharp.Shared.GameEntities;
using Sharp.Shared.Listeners;
using Sharp.Shared.Objects;
using Sharp.Shared.Types;
using TnmsPluginFoundation.Models.Plugin;

namespace TnmsPointServerCommandFilter.Modules.PointServerCommandFilter;

public sealed class PointServerCommandFilter(IServiceProvider serviceProvider, bool hotReload) : PluginModuleBase(serviceProvider,hotReload), IEntityListener, IGameListener, ICmdFilterService
{
    public override string PluginModuleName => "PointServerCommandFilter";
    public override string ModuleChatPrefix => "";
    protected override bool UseTranslationKeyInModuleChatPrefix => false;
    
    private Dictionary<string, FilterConfig> _mapConfigs = new(StringComparer.OrdinalIgnoreCase);
    private FilterConfig? _currentMapConfig;

    private IConVar? _svCheats;
    
    private bool _isMapLoaded;

    protected override void OnInitialize()
    {
        SharedSystem.GetEntityManager().HookEntityInput("point_servercommand", "Command");
        SharedSystem.GetEntityManager().InstallEntityListener(this);
        SharedSystem.GetModSharp().InstallGameListener(this);
        _mapConfigs.Clear();
        ReloadCfg();
    }

    public override void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<ICmdFilterService>(this);
    }
    
    protected override void OnAllModulesLoaded()
    {
        RegisterTnmsCommand<ReloadCommand>();
    }

    protected override void OnUnloadModule()
    {
        SharedSystem.GetEntityManager().RemoveEntityListener(this);
        SharedSystem.GetModSharp().RemoveGameListener(this);
    }

    public void ReloadCfg()
    {
        _mapConfigs = ConfigParser.LoadAllMapConfigurations(Plugin.BaseCfgDirectoryPath);
        
        if (!_isMapLoaded)
            return;
        
        var currentMap = SharedSystem.GetModSharp().GetMapName() ?? string.Empty;
        if (!string.IsNullOrEmpty(currentMap) && _mapConfigs.TryGetValue(currentMap, out var config))
        {
            _currentMapConfig = config;
        }
    }

    public int ListenerVersion => 1;
    public int ListenerPriority => 0;

    public EHookAction OnEntityAcceptInput(IBaseEntity entity, string input, in EntityVariant value, IBaseEntity? activator,
        IBaseEntity? caller)
    {
        if (_currentMapConfig == null)
            return EHookAction.Ignored;
        
        var raw = value.AsString;
        var mapCommand = raw.Replace("\"", "").Split(' ', 2);
            
        if (mapCommand.Length < 1)
            return EHookAction.Ignored;

        var cmdName = mapCommand[0];

        if (_currentMapConfig.BlockedCommands.Contains(cmdName))
            return EHookAction.SkipCallReturnOverride;
        
        if (!_currentMapConfig.AllowedCommands.Contains(cmdName))
            return EHookAction.Ignored;
        
        IConVar? conVar = SharedSystem.GetConVarManager().FindConVar(cmdName);

        if (conVar != null)
        {
            if (_currentMapConfig.ClampedCommands.TryGetValue(cmdName, out var clampConfig))
            {
                if (double.TryParse(mapCommand[1], out var conVal))
                {
                    if (conVal < clampConfig.Min)
                        conVal = clampConfig.Min;
                    else if (conVal > clampConfig.Max)
                        conVal = clampConfig.Max;
                    
                    Logger.LogInformation("Clamped command {CommandName} value to {Value} ({min} - {max})", cmdName, conVal, clampConfig.Min, clampConfig.Max);
                    SetConVarByCorrespondType(conVar, conVal.ToString(CultureInfo.InvariantCulture));
                    return EHookAction.SkipCallReturnOverride;
                }
                Logger.LogError("Failed to parse clamped value for command {CommandName}: {Value}", cmdName, mapCommand[1]);
                return EHookAction.Ignored;
            }
            
            SetConVarByCorrespondType(conVar, mapCommand[1]);
            return EHookAction.SkipCallReturnOverride;
        }
        
        // HACK: The actual good way is removing command's ConVarFlags.Cheat flag temporarily, but I'm not sure how to do that.
        _svCheats?.Set(1);
        SharedSystem.GetModSharp().ServerCommand(raw);
        _svCheats?.Set(0);
        return EHookAction.SkipCallReturnOverride;
    }
    
    private void SetConVarByCorrespondType(IConVar conVar, string value)
    {
        if (conVar.Flags.HasFlag(ConVarFlags.Cheat))
        {
            conVar.Flags &= ~ConVarFlags.Cheat;
            conVar.SetString(value);
            conVar.Flags |= ConVarFlags.Cheat;
        }
        else
        {
            conVar.SetString(value);
        }
    }
    
    // MapStart
    public void OnGameActivate()
    {
        if (!_isMapLoaded)
        {
            _isMapLoaded = true;
        }
        
        _svCheats = SharedSystem.GetConVarManager().FindConVar("sv_cheats");
        if (!_mapConfigs.TryGetValue(SharedSystem.GetModSharp().GetMapName()?? string.Empty, out var mapConfig))
            return;
            
        _currentMapConfig = mapConfig;
    }

    // MapEnd
    public void OnGameShutdown()
    {
        _svCheats = null;
        _currentMapConfig = null;
        _isMapLoaded = false;
    }
}
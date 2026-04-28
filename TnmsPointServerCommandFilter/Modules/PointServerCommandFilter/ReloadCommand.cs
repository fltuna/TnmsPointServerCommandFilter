using Microsoft.Extensions.DependencyInjection;
using Sharp.Shared.Objects;
using Sharp.Shared.Types;
using TnmsPluginFoundation.Models.Command;
using TnmsPluginFoundation.Models.Command.Validators;

namespace TnmsPointServerCommandFilter.Modules.PointServerCommandFilter;

public class ReloadCommand(IServiceProvider provider) : TnmsAbstractCommandBase(provider)
{
    public override string CommandName => "reload_cmdfilters";
    public override string CommandDescription => "Reloads the command filter configurations from disk.";

    public override TnmsCommandRegistrationType CommandRegistrationType =>
        TnmsCommandRegistrationType.Client | TnmsCommandRegistrationType.Server;

    protected override ICommandValidator? GetValidator() => new PermissionValidator("cmdfilters.reload");

    protected override void ExecuteCommand(IGameClient? client, StringCommand commandInfo, ValidatedArguments? validatedArguments)
    {
        PrintMessageToServerOrPlayerChat(client, ((TnmsPointServerCommandFilter)Plugin).LocalizeWithPluginPrefix(client, "Config.Reload.Start"));
        try
        {
            var reload = ServiceProvider.GetRequiredService<ICmdFilterService>();
            reload.ReloadCfg();
        }
        catch (Exception e)
        {
            PrintMessageToServerOrPlayerChat(client, ((TnmsPointServerCommandFilter)Plugin).LocalizeWithPluginPrefix(client, "Config.Reload.Failure", e.Message));
            return;
        }
        PrintMessageToServerOrPlayerChat(client, ((TnmsPointServerCommandFilter)Plugin).LocalizeWithPluginPrefix(client, "Config.Reload.Success"));
    }
}
using Content.Server.Administration;
using Content.Shared._Rewa.DayCycle;
using Content.Shared.Administration;
using Robust.Shared.Console;

namespace Content.Server._Rewa.DayCycle;

[AdminCommand(AdminFlags.VarEdit)]
public sealed class InitDayCycleCommand : LocalizedCommands
{
    private const string Name = "init_day_cycle";
    private const int ArgumentCount = 1;

    public override string Command => Name;
    public override string Description =>
        "Re-initializes the day and night system, but reset the current time entry stage";
    public override string Help => $"{Name} <mapUid>";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length != ArgumentCount)
        {
            shell.WriteError($"{Loc.GetString("shell-wrong-arguments-number")}\n{Help}");
            return;
        }

        if (!NetEntity.TryParse(args[0], out var netEntity))
        {
            shell.WriteError(Loc.GetString("shell-entity-uid-must-be-number"));
            return;
        }

        var entityManager = IoCManager.Resolve<EntityManager>();
        var dayCycleSystem = entityManager.System<DayCycleSystem>();
        var entity = entityManager.GetEntity(netEntity);

        if (!entityManager.TryGetComponent<DayCycleComponent>(entity, out var dayCycle))
        {
            shell.WriteError(Loc.GetString("shell-entity-with-uid-lacks-component", ("uid", entity), ("componentName", nameof(DayCycleComponent))));
            return;
        }

        if (dayCycle.TimeEntries.Count < DayCycleSystem.MinTimeEntryCount)
        {
            shell.WriteError($"Attempting to init a daily cycle with the number of time entries less than {DayCycleSystem.MinTimeEntryCount}");
            return;
        }

        dayCycleSystem.Init((entity, dayCycle));
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        return args.Length switch
        {
            1 => CompletionResult.FromOptions(CompletionHelper.Components<DayCycleComponent>(args[0])),
            _ => CompletionResult.Empty,
        };
    }
}

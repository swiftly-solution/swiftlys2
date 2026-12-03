using SwiftlyS2.Core.Players;
using SwiftlyS2.Shared;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Misc;

namespace SwiftlyS2.Core.Services;

internal class CorePlayerService : IDisposable
{
    private readonly ISwiftlyCore core;
    private readonly Guid firstSpawnHookGuid;

    public CorePlayerService( ISwiftlyCore core )
    {
        this.core = core;

        firstSpawnHookGuid = core.GameEvent.HookPost<EventPlayerSpawn>(@event =>
        {
            if (@event.UserIdPlayer is Player player) player.IsFirstSpawn = false;
            return HookResult.Continue;
        });
    }

    public void Dispose()
    {
        core.GameEvent.Unhook(firstSpawnHookGuid);
    }
}

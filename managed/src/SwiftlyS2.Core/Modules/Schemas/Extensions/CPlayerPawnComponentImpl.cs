using SwiftlyS2.Core.EntitySystem;
using SwiftlyS2.Core.Players;
using SwiftlyS2.Shared.Players;
using SwiftlyS2.Shared.SchemaDefinitions;

namespace SwiftlyS2.Core.SchemaDefinitions;

internal partial class CPlayerPawnComponentImpl : CPlayerPawnComponent
{
    public unsafe CBasePlayerPawn Pawn {
        get {
            var ptr = (nint)__m_pChainEntity.pEntity;
            return EntityManager.GetEntityByAddress(ptr) as CBasePlayerPawn ?? new CBasePlayerPawnImpl(ptr);
        }
    }

    public unsafe IPlayer? ToPlayer()
    {
        return _Handle != 0 ? PlayerManagerService.ResolvePlayerFromPawnPtr((nint)__m_pChainEntity.pEntity) : null;
    }
}
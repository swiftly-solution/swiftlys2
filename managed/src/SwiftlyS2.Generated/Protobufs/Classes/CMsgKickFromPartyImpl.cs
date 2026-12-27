using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgKickFromPartyImpl : TypedProtobuf<CMsgKickFromParty>, CMsgKickFromParty
{
    public CMsgKickFromPartyImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong SteamId
    { get => Accessor.GetUInt64(1 /* steam_id */); set => Accessor.SetUInt64(1 /* steam_id */, value); }
}
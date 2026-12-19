using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCToGCRequestPassportItemGrantImpl : TypedProtobuf<CMsgGCToGCRequestPassportItemGrant>, CMsgGCToGCRequestPassportItemGrant
{
    public CMsgGCToGCRequestPassportItemGrantImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong SteamId
    { get => Accessor.GetUInt64(1 /* steam_id */); set => Accessor.SetUInt64(1 /* steam_id */, value); }
    public uint LeagueId
    { get => Accessor.GetUInt32(2 /* league_id */); set => Accessor.SetUInt32(2 /* league_id */, value); }
    public int RewardFlag
    { get => Accessor.GetInt32(3 /* reward_flag */); set => Accessor.SetInt32(3 /* reward_flag */, value); }
}
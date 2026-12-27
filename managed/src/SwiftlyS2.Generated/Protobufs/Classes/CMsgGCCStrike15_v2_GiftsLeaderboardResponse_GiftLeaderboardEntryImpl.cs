using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_GiftsLeaderboardResponse_GiftLeaderboardEntryImpl : TypedProtobuf<CMsgGCCStrike15_v2_GiftsLeaderboardResponse_GiftLeaderboardEntry>, CMsgGCCStrike15_v2_GiftsLeaderboardResponse_GiftLeaderboardEntry
{
    public CMsgGCCStrike15_v2_GiftsLeaderboardResponse_GiftLeaderboardEntryImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Accountid
    { get => Accessor.GetUInt32(1 /* accountid */); set => Accessor.SetUInt32(1 /* accountid */, value); }
    public uint Gifts
    { get => Accessor.GetUInt32(2 /* gifts */); set => Accessor.SetUInt32(2 /* gifts */, value); }
}
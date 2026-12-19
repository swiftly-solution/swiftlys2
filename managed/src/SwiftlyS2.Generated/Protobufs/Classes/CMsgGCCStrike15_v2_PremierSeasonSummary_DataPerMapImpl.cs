using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_PremierSeasonSummary_DataPerMapImpl : TypedProtobuf<CMsgGCCStrike15_v2_PremierSeasonSummary_DataPerMap>, CMsgGCCStrike15_v2_PremierSeasonSummary_DataPerMap
{
    public CMsgGCCStrike15_v2_PremierSeasonSummary_DataPerMapImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint MapId
    { get => Accessor.GetUInt32(1 /* map_id */); set => Accessor.SetUInt32(1 /* map_id */, value); }
    public uint Wins
    { get => Accessor.GetUInt32(2 /* wins */); set => Accessor.SetUInt32(2 /* wins */, value); }
    public uint Ties
    { get => Accessor.GetUInt32(3 /* ties */); set => Accessor.SetUInt32(3 /* ties */, value); }
    public uint Losses
    { get => Accessor.GetUInt32(4 /* losses */); set => Accessor.SetUInt32(4 /* losses */, value); }
    public uint Rounds
    { get => Accessor.GetUInt32(5 /* rounds */); set => Accessor.SetUInt32(5 /* rounds */, value); }
    public uint Kills
    { get => Accessor.GetUInt32(6 /* kills */); set => Accessor.SetUInt32(6 /* kills */, value); }
    public uint Headshots
    { get => Accessor.GetUInt32(7 /* headshots */); set => Accessor.SetUInt32(7 /* headshots */, value); }
    public uint Assists
    { get => Accessor.GetUInt32(8 /* assists */); set => Accessor.SetUInt32(8 /* assists */, value); }
    public uint Deaths
    { get => Accessor.GetUInt32(9 /* deaths */); set => Accessor.SetUInt32(9 /* deaths */, value); }
    public uint Mvps
    { get => Accessor.GetUInt32(10 /* mvps */); set => Accessor.SetUInt32(10 /* mvps */, value); }
    public uint Rounds3k
    { get => Accessor.GetUInt32(11 /* rounds_3k */); set => Accessor.SetUInt32(11 /* rounds_3k */, value); }
    public uint Rounds4k
    { get => Accessor.GetUInt32(12 /* rounds_4k */); set => Accessor.SetUInt32(12 /* rounds_4k */, value); }
    public uint Rounds5k
    { get => Accessor.GetUInt32(13 /* rounds_5k */); set => Accessor.SetUInt32(13 /* rounds_5k */, value); }
}
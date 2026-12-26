using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_PlayerOverwatchCaseUpdateImpl : TypedProtobuf<CMsgGCCStrike15_v2_PlayerOverwatchCaseUpdate>, CMsgGCCStrike15_v2_PlayerOverwatchCaseUpdate
{
    public CMsgGCCStrike15_v2_PlayerOverwatchCaseUpdateImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Caseid
    { get => Accessor.GetUInt64(1 /* caseid */); set => Accessor.SetUInt64(1 /* caseid */, value); }
    public uint Suspectid
    { get => Accessor.GetUInt32(3 /* suspectid */); set => Accessor.SetUInt32(3 /* suspectid */, value); }
    public uint Fractionid
    { get => Accessor.GetUInt32(4 /* fractionid */); set => Accessor.SetUInt32(4 /* fractionid */, value); }
    public uint RptAimbot
    { get => Accessor.GetUInt32(5 /* rpt_aimbot */); set => Accessor.SetUInt32(5 /* rpt_aimbot */, value); }
    public uint RptWallhack
    { get => Accessor.GetUInt32(6 /* rpt_wallhack */); set => Accessor.SetUInt32(6 /* rpt_wallhack */, value); }
    public uint RptSpeedhack
    { get => Accessor.GetUInt32(7 /* rpt_speedhack */); set => Accessor.SetUInt32(7 /* rpt_speedhack */, value); }
    public uint RptTeamharm
    { get => Accessor.GetUInt32(8 /* rpt_teamharm */); set => Accessor.SetUInt32(8 /* rpt_teamharm */, value); }
    public uint Reason
    { get => Accessor.GetUInt32(9 /* reason */); set => Accessor.SetUInt32(9 /* reason */, value); }
}
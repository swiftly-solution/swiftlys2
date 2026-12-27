using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_PlayerOverwatchCaseAssignmentImpl : TypedProtobuf<CMsgGCCStrike15_v2_PlayerOverwatchCaseAssignment>, CMsgGCCStrike15_v2_PlayerOverwatchCaseAssignment
{
    public CMsgGCCStrike15_v2_PlayerOverwatchCaseAssignmentImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Caseid
    { get => Accessor.GetUInt64(1 /* caseid */); set => Accessor.SetUInt64(1 /* caseid */, value); }
    public string Caseurl
    { get => Accessor.GetString(2 /* caseurl */); set => Accessor.SetString(2 /* caseurl */, value); }
    public uint Verdict
    { get => Accessor.GetUInt32(3 /* verdict */); set => Accessor.SetUInt32(3 /* verdict */, value); }
    public uint Timestamp
    { get => Accessor.GetUInt32(4 /* timestamp */); set => Accessor.SetUInt32(4 /* timestamp */, value); }
    public uint Throttleseconds
    { get => Accessor.GetUInt32(5 /* throttleseconds */); set => Accessor.SetUInt32(5 /* throttleseconds */, value); }
    public uint Suspectid
    { get => Accessor.GetUInt32(6 /* suspectid */); set => Accessor.SetUInt32(6 /* suspectid */, value); }
    public uint Fractionid
    { get => Accessor.GetUInt32(7 /* fractionid */); set => Accessor.SetUInt32(7 /* fractionid */, value); }
    public uint Numrounds
    { get => Accessor.GetUInt32(8 /* numrounds */); set => Accessor.SetUInt32(8 /* numrounds */, value); }
    public uint Fractionrounds
    { get => Accessor.GetUInt32(9 /* fractionrounds */); set => Accessor.SetUInt32(9 /* fractionrounds */, value); }
    public int Streakconvictions
    { get => Accessor.GetInt32(10 /* streakconvictions */); set => Accessor.SetInt32(10 /* streakconvictions */, value); }
    public uint Reason
    { get => Accessor.GetUInt32(11 /* reason */); set => Accessor.SetUInt32(11 /* reason */, value); }
}
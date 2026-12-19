using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CClientHeaderOverwatchEvidenceImpl : TypedProtobuf<CClientHeaderOverwatchEvidence>, CClientHeaderOverwatchEvidence
{
    public CClientHeaderOverwatchEvidenceImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Accountid
    { get => Accessor.GetUInt32(1 /* accountid */); set => Accessor.SetUInt32(1 /* accountid */, value); }
    public ulong Caseid
    { get => Accessor.GetUInt64(2 /* caseid */); set => Accessor.SetUInt64(2 /* caseid */, value); }
}
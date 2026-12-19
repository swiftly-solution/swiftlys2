using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_ClientPerfReport_EntryImpl : TypedProtobuf<CMsgGCCStrike15_v2_ClientPerfReport_Entry>, CMsgGCCStrike15_v2_ClientPerfReport_Entry
{
    public CMsgGCCStrike15_v2_ClientPerfReport_EntryImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Perfcounter
    { get => Accessor.GetUInt32(1 /* perfcounter */); set => Accessor.SetUInt32(1 /* perfcounter */, value); }
    public uint Length
    { get => Accessor.GetUInt32(2 /* length */); set => Accessor.SetUInt32(2 /* length */, value); }
    public byte[] Reference
    { get => Accessor.GetBytes(3 /* reference */); set => Accessor.SetBytes(3 /* reference */, value); }
    public byte[] Actual
    { get => Accessor.GetBytes(4 /* actual */); set => Accessor.SetBytes(4 /* actual */, value); }
    public uint Sourceid
    { get => Accessor.GetUInt32(5 /* sourceid */); set => Accessor.SetUInt32(5 /* sourceid */, value); }
    public uint Status
    { get => Accessor.GetUInt32(6 /* status */); set => Accessor.SetUInt32(6 /* status */, value); }
}
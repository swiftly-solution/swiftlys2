using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_ClientPartyWarning_EntryImpl : TypedProtobuf<CMsgGCCStrike15_v2_ClientPartyWarning_Entry>, CMsgGCCStrike15_v2_ClientPartyWarning_Entry
{
    public CMsgGCCStrike15_v2_ClientPartyWarning_EntryImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Accountid
    { get => Accessor.GetUInt32(1 /* accountid */); set => Accessor.SetUInt32(1 /* accountid */, value); }
    public uint Warntype
    { get => Accessor.GetUInt32(2 /* warntype */); set => Accessor.SetUInt32(2 /* warntype */, value); }
}
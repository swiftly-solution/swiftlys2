using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_Account_RequestCoPlays_PlayerImpl : TypedProtobuf<CMsgGCCStrike15_v2_Account_RequestCoPlays_Player>, CMsgGCCStrike15_v2_Account_RequestCoPlays_Player
{
    public CMsgGCCStrike15_v2_Account_RequestCoPlays_PlayerImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Accountid
    { get => Accessor.GetUInt32(1 /* accountid */); set => Accessor.SetUInt32(1 /* accountid */, value); }
    public uint Rtcoplay
    { get => Accessor.GetUInt32(2 /* rtcoplay */); set => Accessor.SetUInt32(2 /* rtcoplay */, value); }
    public bool Online
    { get => Accessor.GetBool(3 /* online */); set => Accessor.SetBool(3 /* online */, value); }
}
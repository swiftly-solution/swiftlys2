using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_ClientPlayerDecalSignImpl : TypedProtobuf<CMsgGCCStrike15_v2_ClientPlayerDecalSign>, CMsgGCCStrike15_v2_ClientPlayerDecalSign
{
    public CMsgGCCStrike15_v2_ClientPlayerDecalSignImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private PlayerDecalDigitalSignatureImpl? _Data;
    public PlayerDecalDigitalSignature Data
    { get { var instance = _Data ??= new PlayerDecalDigitalSignatureImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* data */)); return instance; } }
    public ulong Itemid
    { get => Accessor.GetUInt64(2 /* itemid */); set => Accessor.SetUInt64(2 /* itemid */, value); }
}
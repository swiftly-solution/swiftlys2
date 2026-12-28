using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_GC2ClientNotifyXPShopImpl : TypedProtobuf<CMsgGCCStrike15_v2_GC2ClientNotifyXPShop>, CMsgGCCStrike15_v2_GC2ClientNotifyXPShop
{
    public CMsgGCCStrike15_v2_GC2ClientNotifyXPShopImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CSOAccountXpShopImpl? _Prematch;
    public CSOAccountXpShop Prematch
    { get { var instance = _Prematch ??= new CSOAccountXpShopImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* prematch */)); return instance; } }
    private CSOAccountXpShopImpl? _Postmatch;
    public CSOAccountXpShop Postmatch
    { get { var instance = _Postmatch ??= new CSOAccountXpShopImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* postmatch */)); return instance; } }
    public uint CurrentXp
    { get => Accessor.GetUInt32(3 /* current_xp */); set => Accessor.SetUInt32(3 /* current_xp */, value); }
    public uint CurrentLevel
    { get => Accessor.GetUInt32(4 /* current_level */); set => Accessor.SetUInt32(4 /* current_level */, value); }
}
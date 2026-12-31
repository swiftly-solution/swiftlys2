using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_XpUpdateImpl : NetMessage<CCSUsrMsg_XpUpdate>, CCSUsrMsg_XpUpdate
{
    public CCSUsrMsg_XpUpdateImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CMsgGCCstrike15_v2_GC2ServerNotifyXPRewardedImpl? _Data;
    public CMsgGCCstrike15_v2_GC2ServerNotifyXPRewarded Data
    { get { var instance = _Data ??= new CMsgGCCstrike15_v2_GC2ServerNotifyXPRewardedImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* data */)); return instance; } }
}
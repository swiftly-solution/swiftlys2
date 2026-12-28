using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSOCacheSubscriptionRefreshImpl : TypedProtobuf<CMsgSOCacheSubscriptionRefresh>, CMsgSOCacheSubscriptionRefresh
{
    public CMsgSOCacheSubscriptionRefreshImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CMsgSOIDOwnerImpl? _OwnerSoid;
    public CMsgSOIDOwner OwnerSoid
    { get { var instance = _OwnerSoid ??= new CMsgSOIDOwnerImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* owner_soid */)); return instance; } }
}
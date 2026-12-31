using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSOCacheSubscriptionCheckImpl : TypedProtobuf<CMsgSOCacheSubscriptionCheck>, CMsgSOCacheSubscriptionCheck
{
    public CMsgSOCacheSubscriptionCheckImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Version
    { get => Accessor.GetUInt64(2 /* version */); set => Accessor.SetUInt64(2 /* version */, value); }
    private CMsgSOIDOwnerImpl? _OwnerSoid;
    public CMsgSOIDOwner OwnerSoid
    { get { var instance = _OwnerSoid ??= new CMsgSOIDOwnerImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* owner_soid */)); return instance; } }
}
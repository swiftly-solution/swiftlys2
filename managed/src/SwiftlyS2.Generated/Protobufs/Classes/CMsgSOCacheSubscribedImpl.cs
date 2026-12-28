using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSOCacheSubscribedImpl : TypedProtobuf<CMsgSOCacheSubscribed>, CMsgSOCacheSubscribed
{
    public CMsgSOCacheSubscribedImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CMsgSOCacheSubscribed_SubscribedType>? _Objects;
    public IProtobufRepeatedFieldSubMessageType<CMsgSOCacheSubscribed_SubscribedType> Objects
    { get => _Objects ??= new ProtobufRepeatedFieldSubMessageType<CMsgSOCacheSubscribed_SubscribedType>(Accessor, 2 /* objects */); }
    public ulong Version
    { get => Accessor.GetUInt64(3 /* version */); set => Accessor.SetUInt64(3 /* version */, value); }
    private CMsgSOIDOwnerImpl? _OwnerSoid;
    public CMsgSOIDOwner OwnerSoid
    { get { var instance = _OwnerSoid ??= new CMsgSOIDOwnerImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* owner_soid */)); return instance; } }
}
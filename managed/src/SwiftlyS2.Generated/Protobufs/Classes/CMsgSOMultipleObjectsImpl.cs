using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSOMultipleObjectsImpl : TypedProtobuf<CMsgSOMultipleObjects>, CMsgSOMultipleObjects
{
    public CMsgSOMultipleObjectsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CMsgSOMultipleObjects_SingleObject>? _ObjectsModified;
    public IProtobufRepeatedFieldSubMessageType<CMsgSOMultipleObjects_SingleObject> ObjectsModified
    { get => _ObjectsModified ??= new ProtobufRepeatedFieldSubMessageType<CMsgSOMultipleObjects_SingleObject>(Accessor, 2 /* objects_modified */); }
    public ulong Version
    { get => Accessor.GetUInt64(3 /* version */); set => Accessor.SetUInt64(3 /* version */, value); }
    private CMsgSOIDOwnerImpl? _OwnerSoid;
    public CMsgSOIDOwner OwnerSoid
    { get { var instance = _OwnerSoid ??= new CMsgSOIDOwnerImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 6 /* owner_soid */)); return instance; } }
}
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSOSingleObjectImpl : TypedProtobuf<CMsgSOSingleObject>, CMsgSOSingleObject
{
    public CMsgSOSingleObjectImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int TypeId
    { get => Accessor.GetInt32(2 /* type_id */); set => Accessor.SetInt32(2 /* type_id */, value); }
    public byte[] ObjectData
    { get => Accessor.GetBytes(3 /* object_data */); set => Accessor.SetBytes(3 /* object_data */, value); }
    public ulong Version
    { get => Accessor.GetUInt64(4 /* version */); set => Accessor.SetUInt64(4 /* version */, value); }
    private CMsgSOIDOwnerImpl? _OwnerSoid;
    public CMsgSOIDOwner OwnerSoid
    { get { var instance = _OwnerSoid ??= new CMsgSOIDOwnerImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* owner_soid */)); return instance; } }
}
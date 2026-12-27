using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSerializedSOCache_CacheImpl : TypedProtobuf<CMsgSerializedSOCache_Cache>, CMsgSerializedSOCache_Cache
{
    public CMsgSerializedSOCache_CacheImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Type
    { get => Accessor.GetUInt32(1 /* type */); set => Accessor.SetUInt32(1 /* type */, value); }
    public ulong Id
    { get => Accessor.GetUInt64(2 /* id */); set => Accessor.SetUInt64(2 /* id */, value); }
    public IProtobufRepeatedFieldSubMessageType<CMsgSerializedSOCache_Cache_Version> Versions
    { get => new ProtobufRepeatedFieldSubMessageType<CMsgSerializedSOCache_Cache_Version>(Accessor, 3 /* versions */); }
    public IProtobufRepeatedFieldSubMessageType<CMsgSerializedSOCache_TypeCache> TypeCaches
    { get => new ProtobufRepeatedFieldSubMessageType<CMsgSerializedSOCache_TypeCache>(Accessor, 4 /* type_caches */); }
}
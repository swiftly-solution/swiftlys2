using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSerializedSOCacheImpl : TypedProtobuf<CMsgSerializedSOCache>, CMsgSerializedSOCache
{
    public CMsgSerializedSOCacheImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint FileVersion
    { get => Accessor.GetUInt32(1 /* file_version */); set => Accessor.SetUInt32(1 /* file_version */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgSerializedSOCache_Cache>? _Caches;
    public IProtobufRepeatedFieldSubMessageType<CMsgSerializedSOCache_Cache> Caches
    { get => _Caches ??= new ProtobufRepeatedFieldSubMessageType<CMsgSerializedSOCache_Cache>(Accessor, 2 /* caches */); }
    public uint GcSocacheFileVersion
    { get => Accessor.GetUInt32(3 /* gc_socache_file_version */); set => Accessor.SetUInt32(3 /* gc_socache_file_version */, value); }
}
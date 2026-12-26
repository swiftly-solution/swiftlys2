using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSOCacheHaveVersionImpl : TypedProtobuf<CMsgSOCacheHaveVersion>, CMsgSOCacheHaveVersion
{
    public CMsgSOCacheHaveVersionImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public CMsgSOIDOwner Soid
    { get => new CMsgSOIDOwnerImpl(NativeNetMessages.GetNestedMessage(Address, 1 /* soid */), false); }
    public ulong Version
    { get => Accessor.GetUInt64(2 /* version */); set => Accessor.SetUInt64(2 /* version */, value); }
}
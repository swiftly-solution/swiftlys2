using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCRequestSessionIPImpl : TypedProtobuf<CMsgGCRequestSessionIP>, CMsgGCRequestSessionIP
{
    public CMsgGCRequestSessionIPImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Steamid
    { get => Accessor.GetUInt64(1 /* steamid */); set => Accessor.SetUInt64(1 /* steamid */, value); }
}
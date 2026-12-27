using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgClearDecalsForEntityEventImpl : NetMessage<CMsgClearDecalsForEntityEvent>, CMsgClearDecalsForEntityEvent
{
    public CMsgClearDecalsForEntityEventImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Flagstoclear
    { get => Accessor.GetUInt32(1 /* flagstoclear */); set => Accessor.SetUInt32(1 /* flagstoclear */, value); }
    public uint Entityhandle
    { get => Accessor.GetUInt32(2 /* entityhandle */); set => Accessor.SetUInt32(2 /* entityhandle */, value); }
}
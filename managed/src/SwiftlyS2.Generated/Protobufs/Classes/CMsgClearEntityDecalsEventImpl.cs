using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgClearEntityDecalsEventImpl : NetMessage<CMsgClearEntityDecalsEvent>, CMsgClearEntityDecalsEvent
{
    public CMsgClearEntityDecalsEventImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Flagstoclear
    { get => Accessor.GetUInt32(1 /* flagstoclear */); set => Accessor.SetUInt32(1 /* flagstoclear */, value); }
}
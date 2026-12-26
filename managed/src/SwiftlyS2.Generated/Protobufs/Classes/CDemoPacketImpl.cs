using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoPacketImpl : TypedProtobuf<CDemoPacket>, CDemoPacket
{
    public CDemoPacketImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public byte[] Data
    { get => Accessor.GetBytes(3 /* data */); set => Accessor.SetBytes(3 /* data */, value); }
}
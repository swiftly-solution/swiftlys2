using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTESparksImpl : NetMessage<CMsgTESparks>, CMsgTESparks
{
    public CMsgTESparksImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public uint Magnitude
    { get => Accessor.GetUInt32(2 /* magnitude */); set => Accessor.SetUInt32(2 /* magnitude */, value); }
    public uint Length
    { get => Accessor.GetUInt32(3 /* length */); set => Accessor.SetUInt32(3 /* length */, value); }
    public Vector Direction
    { get => Accessor.GetVector(4 /* direction */); set => Accessor.SetVector(4 /* direction */, value); }
}
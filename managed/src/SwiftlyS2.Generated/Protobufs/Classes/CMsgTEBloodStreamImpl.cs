using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEBloodStreamImpl : NetMessage<CMsgTEBloodStream>, CMsgTEBloodStream
{
    public CMsgTEBloodStreamImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public Vector Direction
    { get => Accessor.GetVector(2 /* direction */); set => Accessor.SetVector(2 /* direction */, value); }
    public uint Color
    { get => Accessor.GetUInt32(3 /* color */); set => Accessor.SetUInt32(3 /* color */, value); }
    public uint Amount
    { get => Accessor.GetUInt32(4 /* amount */); set => Accessor.SetUInt32(4 /* amount */, value); }
}
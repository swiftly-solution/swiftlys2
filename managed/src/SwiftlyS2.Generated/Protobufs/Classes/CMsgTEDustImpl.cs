using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEDustImpl : NetMessage<CMsgTEDust>, CMsgTEDust
{
    public CMsgTEDustImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public float Size
    { get => Accessor.GetFloat(2 /* size */); set => Accessor.SetFloat(2 /* size */, value); }
    public float Speed
    { get => Accessor.GetFloat(3 /* speed */); set => Accessor.SetFloat(3 /* speed */, value); }
    public Vector Direction
    { get => Accessor.GetVector(4 /* direction */); set => Accessor.SetVector(4 /* direction */, value); }
}
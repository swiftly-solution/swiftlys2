using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEBubbleTrailImpl : NetMessage<CMsgTEBubbleTrail>, CMsgTEBubbleTrail
{
    public CMsgTEBubbleTrailImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Mins
    { get => Accessor.GetVector(1 /* mins */); set => Accessor.SetVector(1 /* mins */, value); }
    public Vector Maxs
    { get => Accessor.GetVector(2 /* maxs */); set => Accessor.SetVector(2 /* maxs */, value); }
    public float Waterz
    { get => Accessor.GetFloat(3 /* waterz */); set => Accessor.SetFloat(3 /* waterz */, value); }
    public uint Count
    { get => Accessor.GetUInt32(4 /* count */); set => Accessor.SetUInt32(4 /* count */, value); }
    public float Speed
    { get => Accessor.GetFloat(5 /* speed */); set => Accessor.SetFloat(5 /* speed */, value); }
}
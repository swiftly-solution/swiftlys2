using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEBubblesImpl : NetMessage<CMsgTEBubbles>, CMsgTEBubbles
{
    public CMsgTEBubblesImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Mins
    { get => Accessor.GetVector(1 /* mins */); set => Accessor.SetVector(1 /* mins */, value); }
    public Vector Maxs
    { get => Accessor.GetVector(2 /* maxs */); set => Accessor.SetVector(2 /* maxs */, value); }
    public float Height
    { get => Accessor.GetFloat(3 /* height */); set => Accessor.SetFloat(3 /* height */, value); }
    public uint Count
    { get => Accessor.GetUInt32(4 /* count */); set => Accessor.SetUInt32(4 /* count */, value); }
    public float Speed
    { get => Accessor.GetFloat(5 /* speed */); set => Accessor.SetFloat(5 /* speed */, value); }
}
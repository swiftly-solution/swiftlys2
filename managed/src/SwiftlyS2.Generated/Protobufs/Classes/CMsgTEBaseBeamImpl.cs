using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEBaseBeamImpl : TypedProtobuf<CMsgTEBaseBeam>, CMsgTEBaseBeam
{
    public CMsgTEBaseBeamImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Modelindex
    { get => Accessor.GetUInt64(1 /* modelindex */); set => Accessor.SetUInt64(1 /* modelindex */, value); }
    public ulong Haloindex
    { get => Accessor.GetUInt64(2 /* haloindex */); set => Accessor.SetUInt64(2 /* haloindex */, value); }
    public uint Startframe
    { get => Accessor.GetUInt32(3 /* startframe */); set => Accessor.SetUInt32(3 /* startframe */, value); }
    public uint Framerate
    { get => Accessor.GetUInt32(4 /* framerate */); set => Accessor.SetUInt32(4 /* framerate */, value); }
    public float Life
    { get => Accessor.GetFloat(5 /* life */); set => Accessor.SetFloat(5 /* life */, value); }
    public float Width
    { get => Accessor.GetFloat(6 /* width */); set => Accessor.SetFloat(6 /* width */, value); }
    public float Endwidth
    { get => Accessor.GetFloat(7 /* endwidth */); set => Accessor.SetFloat(7 /* endwidth */, value); }
    public uint Fadelength
    { get => Accessor.GetUInt32(8 /* fadelength */); set => Accessor.SetUInt32(8 /* fadelength */, value); }
    public float Amplitude
    { get => Accessor.GetFloat(9 /* amplitude */); set => Accessor.SetFloat(9 /* amplitude */, value); }
    public uint Color
    { get => Accessor.GetUInt32(10 /* color */); set => Accessor.SetUInt32(10 /* color */, value); }
    public uint Speed
    { get => Accessor.GetUInt32(11 /* speed */); set => Accessor.SetUInt32(11 /* speed */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(12 /* flags */); set => Accessor.SetUInt32(12 /* flags */, value); }
}
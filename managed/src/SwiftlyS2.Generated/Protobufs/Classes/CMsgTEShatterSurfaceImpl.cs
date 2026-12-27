using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEShatterSurfaceImpl : NetMessage<CMsgTEShatterSurface>, CMsgTEShatterSurface
{
    public CMsgTEShatterSurfaceImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public QAngle Angles
    { get => Accessor.GetQAngle(2 /* angles */); set => Accessor.SetQAngle(2 /* angles */, value); }
    public Vector Force
    { get => Accessor.GetVector(3 /* force */); set => Accessor.SetVector(3 /* force */, value); }
    public Vector Forcepos
    { get => Accessor.GetVector(4 /* forcepos */); set => Accessor.SetVector(4 /* forcepos */, value); }
    public float Width
    { get => Accessor.GetFloat(5 /* width */); set => Accessor.SetFloat(5 /* width */, value); }
    public float Height
    { get => Accessor.GetFloat(6 /* height */); set => Accessor.SetFloat(6 /* height */, value); }
    public float Shardsize
    { get => Accessor.GetFloat(7 /* shardsize */); set => Accessor.SetFloat(7 /* shardsize */, value); }
    public uint Surfacetype
    { get => Accessor.GetUInt32(8 /* surfacetype */); set => Accessor.SetUInt32(8 /* surfacetype */, value); }
    public uint Frontcolor
    { get => Accessor.GetUInt32(9 /* frontcolor */); set => Accessor.SetUInt32(9 /* frontcolor */, value); }
    public uint Backcolor
    { get => Accessor.GetUInt32(10 /* backcolor */); set => Accessor.SetUInt32(10 /* backcolor */, value); }
}
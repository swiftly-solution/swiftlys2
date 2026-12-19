using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManager_UpdateFanImpl : TypedProtobuf<CUserMsg_ParticleManager_UpdateFan>, CUserMsg_ParticleManager_UpdateFan
{
    public CUserMsg_ParticleManager_UpdateFanImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool Active
    { get => Accessor.GetBool(1 /* active */); set => Accessor.SetBool(1 /* active */, value); }
    public Vector FanOrigin
    { get => Accessor.GetVector(2 /* fan_origin */); set => Accessor.SetVector(2 /* fan_origin */, value); }
    public Vector FanOriginOffset
    { get => Accessor.GetVector(3 /* fan_origin_offset */); set => Accessor.SetVector(3 /* fan_origin_offset */, value); }
    public Vector FanDirection
    { get => Accessor.GetVector(4 /* fan_direction */); set => Accessor.SetVector(4 /* fan_direction */, value); }
    public float FanRampRatio
    { get => Accessor.GetFloat(7 /* fan_ramp_ratio */); set => Accessor.SetFloat(7 /* fan_ramp_ratio */, value); }
    public Vector BoundsMins
    { get => Accessor.GetVector(5 /* bounds_mins */); set => Accessor.SetVector(5 /* bounds_mins */, value); }
    public Vector BoundsMaxs
    { get => Accessor.GetVector(6 /* bounds_maxs */); set => Accessor.SetVector(6 /* bounds_maxs */, value); }
}
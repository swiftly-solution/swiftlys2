using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManager_AddFanImpl : TypedProtobuf<CUserMsg_ParticleManager_AddFan>, CUserMsg_ParticleManager_AddFan
{
    public CUserMsg_ParticleManager_AddFanImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool Active
    { get => Accessor.GetBool(1 /* active */); set => Accessor.SetBool(1 /* active */, value); }
    public Vector BoundsMins
    { get => Accessor.GetVector(2 /* bounds_mins */); set => Accessor.SetVector(2 /* bounds_mins */, value); }
    public Vector BoundsMaxs
    { get => Accessor.GetVector(3 /* bounds_maxs */); set => Accessor.SetVector(3 /* bounds_maxs */, value); }
    public Vector FanOrigin
    { get => Accessor.GetVector(4 /* fan_origin */); set => Accessor.SetVector(4 /* fan_origin */, value); }
    public Vector FanOriginOffset
    { get => Accessor.GetVector(5 /* fan_origin_offset */); set => Accessor.SetVector(5 /* fan_origin_offset */, value); }
    public Vector FanDirection
    { get => Accessor.GetVector(6 /* fan_direction */); set => Accessor.SetVector(6 /* fan_direction */, value); }
    public float Force
    { get => Accessor.GetFloat(7 /* force */); set => Accessor.SetFloat(7 /* force */, value); }
    public string FanForceCurve
    { get => Accessor.GetString(8 /* fan_force_curve */); set => Accessor.SetString(8 /* fan_force_curve */, value); }
    public bool Falloff
    { get => Accessor.GetBool(9 /* falloff */); set => Accessor.SetBool(9 /* falloff */, value); }
    public bool PullTowardsPoint
    { get => Accessor.GetBool(10 /* pull_towards_point */); set => Accessor.SetBool(10 /* pull_towards_point */, value); }
    public float CurveMinDist
    { get => Accessor.GetFloat(11 /* curve_min_dist */); set => Accessor.SetFloat(11 /* curve_min_dist */, value); }
    public float CurveMaxDist
    { get => Accessor.GetFloat(12 /* curve_max_dist */); set => Accessor.SetFloat(12 /* curve_max_dist */, value); }
    public uint FanType
    { get => Accessor.GetUInt32(13 /* fan_type */); set => Accessor.SetUInt32(13 /* fan_type */, value); }
    public float ConeStartRadius
    { get => Accessor.GetFloat(14 /* cone_start_radius */); set => Accessor.SetFloat(14 /* cone_start_radius */, value); }
    public float ConeEndRadius
    { get => Accessor.GetFloat(15 /* cone_end_radius */); set => Accessor.SetFloat(15 /* cone_end_radius */, value); }
    public float ConeLength
    { get => Accessor.GetFloat(16 /* cone_length */); set => Accessor.SetFloat(16 /* cone_length */, value); }
    public uint EntityHandle
    { get => Accessor.GetUInt32(17 /* entity_handle */); set => Accessor.SetUInt32(17 /* entity_handle */, value); }
    public string AttachmentName
    { get => Accessor.GetString(18 /* attachment_name */); set => Accessor.SetString(18 /* attachment_name */, value); }
}
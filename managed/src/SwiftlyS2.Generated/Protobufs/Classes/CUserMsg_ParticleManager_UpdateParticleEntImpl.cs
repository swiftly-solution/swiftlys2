using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManager_UpdateParticleEntImpl : TypedProtobuf<CUserMsg_ParticleManager_UpdateParticleEnt>, CUserMsg_ParticleManager_UpdateParticleEnt
{
    public CUserMsg_ParticleManager_UpdateParticleEntImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int ControlPoint
    { get => Accessor.GetInt32(1 /* control_point */); set => Accessor.SetInt32(1 /* control_point */, value); }
    public uint EntityHandle
    { get => Accessor.GetUInt32(2 /* entity_handle */); set => Accessor.SetUInt32(2 /* entity_handle */, value); }
    public int AttachType
    { get => Accessor.GetInt32(3 /* attach_type */); set => Accessor.SetInt32(3 /* attach_type */, value); }
    public int Attachment
    { get => Accessor.GetInt32(4 /* attachment */); set => Accessor.SetInt32(4 /* attachment */, value); }
    public Vector FallbackPosition
    { get => Accessor.GetVector(5 /* fallback_position */); set => Accessor.SetVector(5 /* fallback_position */, value); }
    public bool IncludeWearables
    { get => Accessor.GetBool(6 /* include_wearables */); set => Accessor.SetBool(6 /* include_wearables */, value); }
    public Vector OffsetPosition
    { get => Accessor.GetVector(7 /* offset_position */); set => Accessor.SetVector(7 /* offset_position */, value); }
    public QAngle OffsetAngles
    { get => Accessor.GetQAngle(8 /* offset_angles */); set => Accessor.SetQAngle(8 /* offset_angles */, value); }
}
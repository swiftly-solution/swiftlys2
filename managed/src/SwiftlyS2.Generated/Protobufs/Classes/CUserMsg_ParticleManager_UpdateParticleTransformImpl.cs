using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManager_UpdateParticleTransformImpl : TypedProtobuf<CUserMsg_ParticleManager_UpdateParticleTransform>, CUserMsg_ParticleManager_UpdateParticleTransform
{
    public CUserMsg_ParticleManager_UpdateParticleTransformImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int ControlPoint
    { get => Accessor.GetInt32(1 /* control_point */); set => Accessor.SetInt32(1 /* control_point */, value); }
    public Vector Position
    { get => Accessor.GetVector(2 /* position */); set => Accessor.SetVector(2 /* position */, value); }
    private CMsgQuaternionImpl? _Orientation;
    public CMsgQuaternion Orientation
    { get { var instance = _Orientation ??= new CMsgQuaternionImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* orientation */)); return instance; } }
    public float InterpolationInterval
    { get => Accessor.GetFloat(4 /* interpolation_interval */); set => Accessor.SetFloat(4 /* interpolation_interval */, value); }
}
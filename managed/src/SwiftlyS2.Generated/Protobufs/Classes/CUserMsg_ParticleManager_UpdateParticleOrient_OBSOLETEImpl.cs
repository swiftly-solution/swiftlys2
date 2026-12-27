using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManager_UpdateParticleOrient_OBSOLETEImpl : TypedProtobuf<CUserMsg_ParticleManager_UpdateParticleOrient_OBSOLETE>, CUserMsg_ParticleManager_UpdateParticleOrient_OBSOLETE
{
    public CUserMsg_ParticleManager_UpdateParticleOrient_OBSOLETEImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int ControlPoint
    { get => Accessor.GetInt32(1 /* control_point */); set => Accessor.SetInt32(1 /* control_point */, value); }
    public Vector Forward
    { get => Accessor.GetVector(2 /* forward */); set => Accessor.SetVector(2 /* forward */, value); }
    public Vector DeprecatedRight
    { get => Accessor.GetVector(3 /* deprecated_right */); set => Accessor.SetVector(3 /* deprecated_right */, value); }
    public Vector Up
    { get => Accessor.GetVector(4 /* up */); set => Accessor.SetVector(4 /* up */, value); }
    public Vector Left
    { get => Accessor.GetVector(5 /* left */); set => Accessor.SetVector(5 /* left */, value); }
}
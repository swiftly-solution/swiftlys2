using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManager_SetSceneObjectTintAndDesatImpl : TypedProtobuf<CUserMsg_ParticleManager_SetSceneObjectTintAndDesat>, CUserMsg_ParticleManager_SetSceneObjectTintAndDesat
{
    public CUserMsg_ParticleManager_SetSceneObjectTintAndDesatImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Tint
    { get => Accessor.GetUInt32(1 /* tint */); set => Accessor.SetUInt32(1 /* tint */, value); }
    public float Desat
    { get => Accessor.GetFloat(2 /* desat */); set => Accessor.SetFloat(2 /* desat */, value); }
}
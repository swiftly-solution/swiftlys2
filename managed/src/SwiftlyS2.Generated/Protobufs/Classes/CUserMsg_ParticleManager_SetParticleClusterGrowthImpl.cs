using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManager_SetParticleClusterGrowthImpl : TypedProtobuf<CUserMsg_ParticleManager_SetParticleClusterGrowth>, CUserMsg_ParticleManager_SetParticleClusterGrowth
{
    public CUserMsg_ParticleManager_SetParticleClusterGrowthImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public float Duration
    { get => Accessor.GetFloat(1 /* duration */); set => Accessor.SetFloat(1 /* duration */, value); }
    public Vector Origin
    { get => Accessor.GetVector(2 /* origin */); set => Accessor.SetVector(2 /* origin */, value); }
}
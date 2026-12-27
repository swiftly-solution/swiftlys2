using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManager_AddModellistOverrideElementImpl : TypedProtobuf<CUserMsg_ParticleManager_AddModellistOverrideElement>, CUserMsg_ParticleManager_AddModellistOverrideElement
{
    public CUserMsg_ParticleManager_AddModellistOverrideElementImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string ModelName
    { get => Accessor.GetString(1 /* model_name */); set => Accessor.SetString(1 /* model_name */, value); }
    public float SpawnProbability
    { get => Accessor.GetFloat(2 /* spawn_probability */); set => Accessor.SetFloat(2 /* spawn_probability */, value); }
    public uint Groupid
    { get => Accessor.GetUInt32(3 /* groupid */); set => Accessor.SetUInt32(3 /* groupid */, value); }
}
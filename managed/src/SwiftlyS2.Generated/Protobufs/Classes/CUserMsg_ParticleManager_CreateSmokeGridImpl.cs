using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManager_CreateSmokeGridImpl : TypedProtobuf<CUserMsg_ParticleManager_CreateSmokeGrid>, CUserMsg_ParticleManager_CreateSmokeGrid
{
    public CUserMsg_ParticleManager_CreateSmokeGridImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string VdataName
    { get => Accessor.GetString(1 /* vdata_name */); set => Accessor.SetString(1 /* vdata_name */, value); }
}
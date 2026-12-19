using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CNETMsg_SpawnGroup_SetCreationTickImpl : NetMessage<CNETMsg_SpawnGroup_SetCreationTick>, CNETMsg_SpawnGroup_SetCreationTick
{
    public CNETMsg_SpawnGroup_SetCreationTickImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Spawngrouphandle
    { get => Accessor.GetUInt32(1 /* spawngrouphandle */); set => Accessor.SetUInt32(1 /* spawngrouphandle */, value); }
    public int Tickcount
    { get => Accessor.GetInt32(2 /* tickcount */); set => Accessor.SetInt32(2 /* tickcount */, value); }
    public uint Creationsequence
    { get => Accessor.GetUInt32(3 /* creationsequence */); set => Accessor.SetUInt32(3 /* creationsequence */, value); }
}
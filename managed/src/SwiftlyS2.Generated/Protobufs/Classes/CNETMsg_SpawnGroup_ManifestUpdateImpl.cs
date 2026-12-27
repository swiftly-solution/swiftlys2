using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CNETMsg_SpawnGroup_ManifestUpdateImpl : NetMessage<CNETMsg_SpawnGroup_ManifestUpdate>, CNETMsg_SpawnGroup_ManifestUpdate
{
    public CNETMsg_SpawnGroup_ManifestUpdateImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Spawngrouphandle
    { get => Accessor.GetUInt32(1 /* spawngrouphandle */); set => Accessor.SetUInt32(1 /* spawngrouphandle */, value); }
    public byte[] Spawngroupmanifest
    { get => Accessor.GetBytes(2 /* spawngroupmanifest */); set => Accessor.SetBytes(2 /* spawngroupmanifest */, value); }
    public bool Manifestincomplete
    { get => Accessor.GetBool(3 /* manifestincomplete */); set => Accessor.SetBool(3 /* manifestincomplete */, value); }
}
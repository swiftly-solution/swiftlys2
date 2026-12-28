using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoRecoveryImpl : TypedProtobuf<CDemoRecovery>, CDemoRecovery
{
    public CDemoRecoveryImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CDemoRecovery_DemoInitialSpawnGroupEntryImpl? _InitialSpawnGroup;
    public CDemoRecovery_DemoInitialSpawnGroupEntry InitialSpawnGroup
    { get { var instance = _InitialSpawnGroup ??= new CDemoRecovery_DemoInitialSpawnGroupEntryImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* initial_spawn_group */)); return instance; } }
    public byte[] SpawnGroupMessage
    { get => Accessor.GetBytes(2 /* spawn_group_message */); set => Accessor.SetBytes(2 /* spawn_group_message */, value); }
}
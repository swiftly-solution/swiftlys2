using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_ProcessSpottedEntityUpdateImpl : NetMessage<CCSUsrMsg_ProcessSpottedEntityUpdate>, CCSUsrMsg_ProcessSpottedEntityUpdate
{
    public CCSUsrMsg_ProcessSpottedEntityUpdateImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public bool NewUpdate
    { get => Accessor.GetBool(1 /* new_update */); set => Accessor.SetBool(1 /* new_update */, value); }
    private IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_ProcessSpottedEntityUpdate_SpottedEntityUpdate>? _EntityUpdates;
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_ProcessSpottedEntityUpdate_SpottedEntityUpdate> EntityUpdates
    { get => _EntityUpdates ??= new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_ProcessSpottedEntityUpdate_SpottedEntityUpdate>(Accessor, 2 /* entity_updates */); }
}
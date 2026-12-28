using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_SendPlayerLoadoutImpl : NetMessage<CCSUsrMsg_SendPlayerLoadout>, CCSUsrMsg_SendPlayerLoadout
{
    public CCSUsrMsg_SendPlayerLoadoutImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_SendPlayerLoadout_LoadoutItem>? _Loadout;
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_SendPlayerLoadout_LoadoutItem> Loadout
    { get => _Loadout ??= new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_SendPlayerLoadout_LoadoutItem>(Accessor, 1 /* loadout */); }
    public int Playerslot
    { get => Accessor.GetInt32(2 /* playerslot */); set => Accessor.SetInt32(2 /* playerslot */, value); }
}
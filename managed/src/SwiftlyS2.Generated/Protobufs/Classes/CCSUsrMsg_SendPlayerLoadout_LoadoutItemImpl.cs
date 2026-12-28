using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_SendPlayerLoadout_LoadoutItemImpl : TypedProtobuf<CCSUsrMsg_SendPlayerLoadout_LoadoutItem>, CCSUsrMsg_SendPlayerLoadout_LoadoutItem
{
    public CCSUsrMsg_SendPlayerLoadout_LoadoutItemImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CEconItemPreviewDataBlockImpl? _EconItem;
    public CEconItemPreviewDataBlock EconItem
    { get { var instance = _EconItem ??= new CEconItemPreviewDataBlockImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* econ_item */)); return instance; } }
    public int Team
    { get => Accessor.GetInt32(2 /* team */); set => Accessor.SetInt32(2 /* team */, value); }
    public int Slot
    { get => Accessor.GetInt32(3 /* slot */); set => Accessor.SetInt32(3 /* slot */, value); }
}
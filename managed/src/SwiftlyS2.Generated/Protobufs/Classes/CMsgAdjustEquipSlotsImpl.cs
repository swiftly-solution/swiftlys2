using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgAdjustEquipSlotsImpl : TypedProtobuf<CMsgAdjustEquipSlots>, CMsgAdjustEquipSlots
{
    public CMsgAdjustEquipSlotsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CMsgAdjustEquipSlot>? _Slots;
    public IProtobufRepeatedFieldSubMessageType<CMsgAdjustEquipSlot> Slots
    { get => _Slots ??= new ProtobufRepeatedFieldSubMessageType<CMsgAdjustEquipSlot>(Accessor, 1 /* slots */); }
    public uint ChangeNum
    { get => Accessor.GetUInt32(2 /* change_num */); set => Accessor.SetUInt32(2 /* change_num */, value); }
}
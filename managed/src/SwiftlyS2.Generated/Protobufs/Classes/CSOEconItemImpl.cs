using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOEconItemImpl : TypedProtobuf<CSOEconItem>, CSOEconItem
{
    public CSOEconItemImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Id
    { get => Accessor.GetUInt64(1 /* id */); set => Accessor.SetUInt64(1 /* id */, value); }
    public uint AccountId
    { get => Accessor.GetUInt32(2 /* account_id */); set => Accessor.SetUInt32(2 /* account_id */, value); }
    public uint Inventory
    { get => Accessor.GetUInt32(3 /* inventory */); set => Accessor.SetUInt32(3 /* inventory */, value); }
    public uint DefIndex
    { get => Accessor.GetUInt32(4 /* def_index */); set => Accessor.SetUInt32(4 /* def_index */, value); }
    public uint Quantity
    { get => Accessor.GetUInt32(5 /* quantity */); set => Accessor.SetUInt32(5 /* quantity */, value); }
    public uint Level
    { get => Accessor.GetUInt32(6 /* level */); set => Accessor.SetUInt32(6 /* level */, value); }
    public uint Quality
    { get => Accessor.GetUInt32(7 /* quality */); set => Accessor.SetUInt32(7 /* quality */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(8 /* flags */); set => Accessor.SetUInt32(8 /* flags */, value); }
    public uint Origin
    { get => Accessor.GetUInt32(9 /* origin */); set => Accessor.SetUInt32(9 /* origin */, value); }
    public string CustomName
    { get => Accessor.GetString(10 /* custom_name */); set => Accessor.SetString(10 /* custom_name */, value); }
    public string CustomDesc
    { get => Accessor.GetString(11 /* custom_desc */); set => Accessor.SetString(11 /* custom_desc */, value); }
    private IProtobufRepeatedFieldSubMessageType<CSOEconItemAttribute>? _Attribute;
    public IProtobufRepeatedFieldSubMessageType<CSOEconItemAttribute> Attribute
    { get => _Attribute ??= new ProtobufRepeatedFieldSubMessageType<CSOEconItemAttribute>(Accessor, 12 /* attribute */); }
    private CSOEconItemImpl? _InteriorItem;
    public CSOEconItem InteriorItem
    { get { var instance = _InteriorItem ??= new CSOEconItemImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 13 /* interior_item */)); return instance; } }
    public bool InUse
    { get => Accessor.GetBool(14 /* in_use */); set => Accessor.SetBool(14 /* in_use */, value); }
    public uint Style
    { get => Accessor.GetUInt32(15 /* style */); set => Accessor.SetUInt32(15 /* style */, value); }
    public ulong OriginalId
    { get => Accessor.GetUInt64(16 /* original_id */); set => Accessor.SetUInt64(16 /* original_id */, value); }
    private IProtobufRepeatedFieldSubMessageType<CSOEconItemEquipped>? _EquippedState;
    public IProtobufRepeatedFieldSubMessageType<CSOEconItemEquipped> EquippedState
    { get => _EquippedState ??= new ProtobufRepeatedFieldSubMessageType<CSOEconItemEquipped>(Accessor, 18 /* equipped_state */); }
    public uint Rarity
    { get => Accessor.GetUInt32(19 /* rarity */); set => Accessor.SetUInt32(19 /* rarity */, value); }
}
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CEconItemPreviewDataBlockImpl : TypedProtobuf<CEconItemPreviewDataBlock>, CEconItemPreviewDataBlock
{
    public CEconItemPreviewDataBlockImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Accountid
    { get => Accessor.GetUInt32(1 /* accountid */); set => Accessor.SetUInt32(1 /* accountid */, value); }
    public ulong Itemid
    { get => Accessor.GetUInt64(2 /* itemid */); set => Accessor.SetUInt64(2 /* itemid */, value); }
    public uint Defindex
    { get => Accessor.GetUInt32(3 /* defindex */); set => Accessor.SetUInt32(3 /* defindex */, value); }
    public uint Paintindex
    { get => Accessor.GetUInt32(4 /* paintindex */); set => Accessor.SetUInt32(4 /* paintindex */, value); }
    public uint Rarity
    { get => Accessor.GetUInt32(5 /* rarity */); set => Accessor.SetUInt32(5 /* rarity */, value); }
    public uint Quality
    { get => Accessor.GetUInt32(6 /* quality */); set => Accessor.SetUInt32(6 /* quality */, value); }
    public uint Paintwear
    { get => Accessor.GetUInt32(7 /* paintwear */); set => Accessor.SetUInt32(7 /* paintwear */, value); }
    public uint Paintseed
    { get => Accessor.GetUInt32(8 /* paintseed */); set => Accessor.SetUInt32(8 /* paintseed */, value); }
    public uint Killeaterscoretype
    { get => Accessor.GetUInt32(9 /* killeaterscoretype */); set => Accessor.SetUInt32(9 /* killeaterscoretype */, value); }
    public uint Killeatervalue
    { get => Accessor.GetUInt32(10 /* killeatervalue */); set => Accessor.SetUInt32(10 /* killeatervalue */, value); }
    private IProtobufRepeatedFieldValueType<string>? _Customnames;
    public IProtobufRepeatedFieldValueType<string> Customnames
    { get => _Customnames ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 11 /* customnames */); }
    private IProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock_Sticker>? _Stickers;
    public IProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock_Sticker> Stickers
    { get => _Stickers ??= new ProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock_Sticker>(Accessor, 12 /* stickers */); }
    public uint Inventory
    { get => Accessor.GetUInt32(13 /* inventory */); set => Accessor.SetUInt32(13 /* inventory */, value); }
    public uint Origin
    { get => Accessor.GetUInt32(14 /* origin */); set => Accessor.SetUInt32(14 /* origin */, value); }
    public uint Questid
    { get => Accessor.GetUInt32(15 /* questid */); set => Accessor.SetUInt32(15 /* questid */, value); }
    public uint Dropreason
    { get => Accessor.GetUInt32(16 /* dropreason */); set => Accessor.SetUInt32(16 /* dropreason */, value); }
    public uint Musicindex
    { get => Accessor.GetUInt32(17 /* musicindex */); set => Accessor.SetUInt32(17 /* musicindex */, value); }
    public int Entindex
    { get => Accessor.GetInt32(18 /* entindex */); set => Accessor.SetInt32(18 /* entindex */, value); }
    public uint Petindex
    { get => Accessor.GetUInt32(19 /* petindex */); set => Accessor.SetUInt32(19 /* petindex */, value); }
    private IProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock_Sticker>? _Keychains;
    public IProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock_Sticker> Keychains
    { get => _Keychains ??= new ProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock_Sticker>(Accessor, 20 /* keychains */); }
    public uint Style
    { get => Accessor.GetUInt32(21 /* style */); set => Accessor.SetUInt32(21 /* style */, value); }
    private IProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock_Sticker>? _Variations;
    public IProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock_Sticker> Variations
    { get => _Variations ??= new ProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock_Sticker>(Accessor, 22 /* variations */); }
    public uint UpgradeLevel
    { get => Accessor.GetUInt32(23 /* upgrade_level */); set => Accessor.SetUInt32(23 /* upgrade_level */, value); }
    public uint PetFoodExpirationDate
    { get => Accessor.GetUInt32(24 /* pet_food_expiration_date */); set => Accessor.SetUInt32(24 /* pet_food_expiration_date */, value); }
    public byte[] Blobdata
    { get => Accessor.GetBytes(25 /* blobdata */); set => Accessor.SetBytes(25 /* blobdata */, value); }
}
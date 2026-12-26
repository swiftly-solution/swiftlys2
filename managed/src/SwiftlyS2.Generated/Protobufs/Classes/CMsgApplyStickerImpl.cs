using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgApplyStickerImpl : TypedProtobuf<CMsgApplySticker>, CMsgApplySticker
{
    public CMsgApplyStickerImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong StickerItemId
    { get => Accessor.GetUInt64(1 /* sticker_item_id */); set => Accessor.SetUInt64(1 /* sticker_item_id */, value); }
    public ulong ItemItemId
    { get => Accessor.GetUInt64(2 /* item_item_id */); set => Accessor.SetUInt64(2 /* item_item_id */, value); }
    public uint StickerSlot
    { get => Accessor.GetUInt32(3 /* sticker_slot */); set => Accessor.SetUInt32(3 /* sticker_slot */, value); }
    public uint BaseitemDefidx
    { get => Accessor.GetUInt32(4 /* baseitem_defidx */); set => Accessor.SetUInt32(4 /* baseitem_defidx */, value); }
    public float StickerWear
    { get => Accessor.GetFloat(5 /* sticker_wear */); set => Accessor.SetFloat(5 /* sticker_wear */, value); }
    public float StickerRotation
    { get => Accessor.GetFloat(6 /* sticker_rotation */); set => Accessor.SetFloat(6 /* sticker_rotation */, value); }
    public float StickerScale
    { get => Accessor.GetFloat(7 /* sticker_scale */); set => Accessor.SetFloat(7 /* sticker_scale */, value); }
    public float StickerOffsetX
    { get => Accessor.GetFloat(8 /* sticker_offset_x */); set => Accessor.SetFloat(8 /* sticker_offset_x */, value); }
    public float StickerOffsetY
    { get => Accessor.GetFloat(9 /* sticker_offset_y */); set => Accessor.SetFloat(9 /* sticker_offset_y */, value); }
    public float StickerOffsetZ
    { get => Accessor.GetFloat(10 /* sticker_offset_z */); set => Accessor.SetFloat(10 /* sticker_offset_z */, value); }
    public float StickerWearTarget
    { get => Accessor.GetFloat(11 /* sticker_wear_target */); set => Accessor.SetFloat(11 /* sticker_wear_target */, value); }
}
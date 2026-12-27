using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CEconItemPreviewDataBlock_StickerImpl : TypedProtobuf<CEconItemPreviewDataBlock_Sticker>, CEconItemPreviewDataBlock_Sticker
{
    public CEconItemPreviewDataBlock_StickerImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Slot
    { get => Accessor.GetUInt32(1 /* slot */); set => Accessor.SetUInt32(1 /* slot */, value); }
    public uint StickerId
    { get => Accessor.GetUInt32(2 /* sticker_id */); set => Accessor.SetUInt32(2 /* sticker_id */, value); }
    public float Wear
    { get => Accessor.GetFloat(3 /* wear */); set => Accessor.SetFloat(3 /* wear */, value); }
    public float Scale
    { get => Accessor.GetFloat(4 /* scale */); set => Accessor.SetFloat(4 /* scale */, value); }
    public float Rotation
    { get => Accessor.GetFloat(5 /* rotation */); set => Accessor.SetFloat(5 /* rotation */, value); }
    public uint TintId
    { get => Accessor.GetUInt32(6 /* tint_id */); set => Accessor.SetUInt32(6 /* tint_id */, value); }
    public float OffsetX
    { get => Accessor.GetFloat(7 /* offset_x */); set => Accessor.SetFloat(7 /* offset_x */, value); }
    public float OffsetY
    { get => Accessor.GetFloat(8 /* offset_y */); set => Accessor.SetFloat(8 /* offset_y */, value); }
    public float OffsetZ
    { get => Accessor.GetFloat(9 /* offset_z */); set => Accessor.SetFloat(9 /* offset_z */, value); }
    public uint Pattern
    { get => Accessor.GetUInt32(10 /* pattern */); set => Accessor.SetUInt32(10 /* pattern */, value); }
    public uint HighlightReel
    { get => Accessor.GetUInt32(11 /* highlight_reel */); set => Accessor.SetUInt32(11 /* highlight_reel */, value); }
    public uint WrappedSticker
    { get => Accessor.GetUInt32(12 /* wrapped_sticker */); set => Accessor.SetUInt32(12 /* wrapped_sticker */, value); }
}
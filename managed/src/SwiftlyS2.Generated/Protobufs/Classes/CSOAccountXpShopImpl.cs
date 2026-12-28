using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOAccountXpShopImpl : TypedProtobuf<CSOAccountXpShop>, CSOAccountXpShop
{
    public CSOAccountXpShopImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint GenerationTime
    { get => Accessor.GetUInt32(1 /* generation_time */); set => Accessor.SetUInt32(1 /* generation_time */, value); }
    public uint RedeemableBalance
    { get => Accessor.GetUInt32(2 /* redeemable_balance */); set => Accessor.SetUInt32(2 /* redeemable_balance */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _XpTracks;
    public IProtobufRepeatedFieldValueType<uint> XpTracks
    { get => _XpTracks ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 3 /* xp_tracks */); }
}
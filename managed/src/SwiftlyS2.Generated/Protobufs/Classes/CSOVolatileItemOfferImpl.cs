using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOVolatileItemOfferImpl : TypedProtobuf<CSOVolatileItemOffer>, CSOVolatileItemOffer
{
    public CSOVolatileItemOfferImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Defidx
    { get => Accessor.GetUInt32(1 /* defidx */); set => Accessor.SetUInt32(1 /* defidx */, value); }
    private IProtobufRepeatedFieldValueType<ulong>? _FauxItemid;
    public IProtobufRepeatedFieldValueType<ulong> FauxItemid
    { get => _FauxItemid ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 2 /* faux_itemid */); }
    private IProtobufRepeatedFieldValueType<uint>? _GenerationTime;
    public IProtobufRepeatedFieldValueType<uint> GenerationTime
    { get => _GenerationTime ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 3 /* generation_time */); }
}
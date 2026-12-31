using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOVolatileItemClaimedRewardsImpl : TypedProtobuf<CSOVolatileItemClaimedRewards>, CSOVolatileItemClaimedRewards
{
    public CSOVolatileItemClaimedRewardsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Defidx
    { get => Accessor.GetUInt32(1 /* defidx */); set => Accessor.SetUInt32(1 /* defidx */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _Reward;
    public IProtobufRepeatedFieldValueType<uint> Reward
    { get => _Reward ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 2 /* reward */); }
    private IProtobufRepeatedFieldValueType<uint>? _GenerationTime;
    public IProtobufRepeatedFieldValueType<uint> GenerationTime
    { get => _GenerationTime ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 3 /* generation_time */); }
}
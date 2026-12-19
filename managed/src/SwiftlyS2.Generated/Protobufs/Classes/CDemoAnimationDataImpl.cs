using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoAnimationDataImpl : TypedProtobuf<CDemoAnimationData>, CDemoAnimationData
{
    public CDemoAnimationDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int EntityId
    { get => Accessor.GetInt32(1 /* entity_id */); set => Accessor.SetInt32(1 /* entity_id */, value); }
    public int StartTick
    { get => Accessor.GetInt32(2 /* start_tick */); set => Accessor.SetInt32(2 /* start_tick */, value); }
    public int EndTick
    { get => Accessor.GetInt32(3 /* end_tick */); set => Accessor.SetInt32(3 /* end_tick */, value); }
    public byte[] Data
    { get => Accessor.GetBytes(4 /* data */); set => Accessor.SetBytes(4 /* data */, value); }
    public long DataChecksum
    { get => Accessor.GetInt64(5 /* data_checksum */); set => Accessor.SetInt64(5 /* data_checksum */, value); }
}
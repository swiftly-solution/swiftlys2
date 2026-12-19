using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSosStartSoundEventImpl : NetMessage<CMsgSosStartSoundEvent>, CMsgSosStartSoundEvent
{
    public CMsgSosStartSoundEventImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int SoundeventGuid
    { get => Accessor.GetInt32(1 /* soundevent_guid */); set => Accessor.SetInt32(1 /* soundevent_guid */, value); }
    public uint SoundeventHash
    { get => Accessor.GetUInt32(2 /* soundevent_hash */); set => Accessor.SetUInt32(2 /* soundevent_hash */, value); }
    public int SourceEntityIndex
    { get => Accessor.GetInt32(3 /* source_entity_index */); set => Accessor.SetInt32(3 /* source_entity_index */, value); }
    public int Seed
    { get => Accessor.GetInt32(4 /* seed */); set => Accessor.SetInt32(4 /* seed */, value); }
    public byte[] PackedParams
    { get => Accessor.GetBytes(5 /* packed_params */); set => Accessor.SetBytes(5 /* packed_params */, value); }
    public float StartTime
    { get => Accessor.GetFloat(6 /* start_time */); set => Accessor.SetFloat(6 /* start_time */, value); }
}
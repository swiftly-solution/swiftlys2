using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class TournamentEventImpl : TypedProtobuf<TournamentEvent>, TournamentEvent
{
    public TournamentEventImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int EventId
    { get => Accessor.GetInt32(1 /* event_id */); set => Accessor.SetInt32(1 /* event_id */, value); }
    public string EventTag
    { get => Accessor.GetString(2 /* event_tag */); set => Accessor.SetString(2 /* event_tag */, value); }
    public string EventName
    { get => Accessor.GetString(3 /* event_name */); set => Accessor.SetString(3 /* event_name */, value); }
    public uint EventTimeStart
    { get => Accessor.GetUInt32(4 /* event_time_start */); set => Accessor.SetUInt32(4 /* event_time_start */, value); }
    public uint EventTimeEnd
    { get => Accessor.GetUInt32(5 /* event_time_end */); set => Accessor.SetUInt32(5 /* event_time_end */, value); }
    public int EventPublic
    { get => Accessor.GetInt32(6 /* event_public */); set => Accessor.SetInt32(6 /* event_public */, value); }
    public int EventStageId
    { get => Accessor.GetInt32(7 /* event_stage_id */); set => Accessor.SetInt32(7 /* event_stage_id */, value); }
    public string EventStageName
    { get => Accessor.GetString(8 /* event_stage_name */); set => Accessor.SetString(8 /* event_stage_name */, value); }
    public uint ActiveSectionId
    { get => Accessor.GetUInt32(9 /* active_section_id */); set => Accessor.SetUInt32(9 /* active_section_id */, value); }
}
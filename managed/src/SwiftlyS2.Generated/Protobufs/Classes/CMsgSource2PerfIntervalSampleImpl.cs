using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSource2PerfIntervalSampleImpl : TypedProtobuf<CMsgSource2PerfIntervalSample>, CMsgSource2PerfIntervalSample
{
    public CMsgSource2PerfIntervalSampleImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public float FrameTimeMaxMs
    { get => Accessor.GetFloat(1 /* frame_time_max_ms */); set => Accessor.SetFloat(1 /* frame_time_max_ms */, value); }
    public float FrameTimeAvgMs
    { get => Accessor.GetFloat(2 /* frame_time_avg_ms */); set => Accessor.SetFloat(2 /* frame_time_avg_ms */, value); }
    public float FrameTimeMinMs
    { get => Accessor.GetFloat(3 /* frame_time_min_ms */); set => Accessor.SetFloat(3 /* frame_time_min_ms */, value); }
    public int FrameCount
    { get => Accessor.GetInt32(4 /* frame_count */); set => Accessor.SetInt32(4 /* frame_count */, value); }
    public float FrameTimeTotalMs
    { get => Accessor.GetFloat(5 /* frame_time_total_ms */); set => Accessor.SetFloat(5 /* frame_time_total_ms */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgSource2PerfIntervalSample_Tag>? _Tags;
    public IProtobufRepeatedFieldSubMessageType<CMsgSource2PerfIntervalSample_Tag> Tags
    { get => _Tags ??= new ProtobufRepeatedFieldSubMessageType<CMsgSource2PerfIntervalSample_Tag>(Accessor, 6 /* tags */); }
}
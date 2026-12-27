using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSource2NetworkFlowQualityImpl : TypedProtobuf<CMsgSource2NetworkFlowQuality>, CMsgSource2NetworkFlowQuality
{
    public CMsgSource2NetworkFlowQualityImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Duration
    { get => Accessor.GetUInt32(1 /* duration */); set => Accessor.SetUInt32(1 /* duration */, value); }
    public ulong BytesTotal
    { get => Accessor.GetUInt64(5 /* bytes_total */); set => Accessor.SetUInt64(5 /* bytes_total */, value); }
    public ulong BytesTotalReliable
    { get => Accessor.GetUInt64(6 /* bytes_total_reliable */); set => Accessor.SetUInt64(6 /* bytes_total_reliable */, value); }
    public ulong BytesTotalVoice
    { get => Accessor.GetUInt64(7 /* bytes_total_voice */); set => Accessor.SetUInt64(7 /* bytes_total_voice */, value); }
    public uint BytesSecP95
    { get => Accessor.GetUInt32(10 /* bytes_sec_p95 */); set => Accessor.SetUInt32(10 /* bytes_sec_p95 */, value); }
    public uint BytesSecP99
    { get => Accessor.GetUInt32(11 /* bytes_sec_p99 */); set => Accessor.SetUInt32(11 /* bytes_sec_p99 */, value); }
    public uint EnginemsgsTotal
    { get => Accessor.GetUInt32(20 /* enginemsgs_total */); set => Accessor.SetUInt32(20 /* enginemsgs_total */, value); }
    public uint EnginemsgsSecP95
    { get => Accessor.GetUInt32(21 /* enginemsgs_sec_p95 */); set => Accessor.SetUInt32(21 /* enginemsgs_sec_p95 */, value); }
    public uint EnginemsgsSecP99
    { get => Accessor.GetUInt32(22 /* enginemsgs_sec_p99 */); set => Accessor.SetUInt32(22 /* enginemsgs_sec_p99 */, value); }
    public uint NetframesTotal
    { get => Accessor.GetUInt32(30 /* netframes_total */); set => Accessor.SetUInt32(30 /* netframes_total */, value); }
    public uint NetframesDropped
    { get => Accessor.GetUInt32(31 /* netframes_dropped */); set => Accessor.SetUInt32(31 /* netframes_dropped */, value); }
    public uint NetframesOutoforder
    { get => Accessor.GetUInt32(32 /* netframes_outoforder */); set => Accessor.SetUInt32(32 /* netframes_outoforder */, value); }
    public uint NetframesSizeExceedsMtu
    { get => Accessor.GetUInt32(34 /* netframes_size_exceeds_mtu */); set => Accessor.SetUInt32(34 /* netframes_size_exceeds_mtu */, value); }
    public uint NetframesSizeP95
    { get => Accessor.GetUInt32(35 /* netframes_size_p95 */); set => Accessor.SetUInt32(35 /* netframes_size_p95 */, value); }
    public uint NetframesSizeP99
    { get => Accessor.GetUInt32(36 /* netframes_size_p99 */); set => Accessor.SetUInt32(36 /* netframes_size_p99 */, value); }
    public uint NetframesSizeUncompressedP50
    { get => Accessor.GetUInt32(12 /* netframes_size_uncompressed_p50 */); set => Accessor.SetUInt32(12 /* netframes_size_uncompressed_p50 */, value); }
    public uint NetframesSizeUncompressedP95
    { get => Accessor.GetUInt32(13 /* netframes_size_uncompressed_p95 */); set => Accessor.SetUInt32(13 /* netframes_size_uncompressed_p95 */, value); }
    public uint NetframesSizeUncompressedP99
    { get => Accessor.GetUInt32(14 /* netframes_size_uncompressed_p99 */); set => Accessor.SetUInt32(14 /* netframes_size_uncompressed_p99 */, value); }
    public uint NetframesSizeUncompressedMax
    { get => Accessor.GetUInt32(15 /* netframes_size_uncompressed_max */); set => Accessor.SetUInt32(15 /* netframes_size_uncompressed_max */, value); }
    public uint NetframesMsgsP50
    { get => Accessor.GetUInt32(16 /* netframes_msgs_p50 */); set => Accessor.SetUInt32(16 /* netframes_msgs_p50 */, value); }
    public uint NetframesMsgsP95
    { get => Accessor.GetUInt32(17 /* netframes_msgs_p95 */); set => Accessor.SetUInt32(17 /* netframes_msgs_p95 */, value); }
    public uint NetframesMsgsP99
    { get => Accessor.GetUInt32(18 /* netframes_msgs_p99 */); set => Accessor.SetUInt32(18 /* netframes_msgs_p99 */, value); }
    public uint NetframesMsgsMax
    { get => Accessor.GetUInt32(19 /* netframes_msgs_max */); set => Accessor.SetUInt32(19 /* netframes_msgs_max */, value); }
    public uint TicksTotal
    { get => Accessor.GetUInt32(40 /* ticks_total */); set => Accessor.SetUInt32(40 /* ticks_total */, value); }
    public uint TicksGood
    { get => Accessor.GetUInt32(41 /* ticks_good */); set => Accessor.SetUInt32(41 /* ticks_good */, value); }
    public uint TicksGoodAlmostLate
    { get => Accessor.GetUInt32(42 /* ticks_good_almost_late */); set => Accessor.SetUInt32(42 /* ticks_good_almost_late */, value); }
    public uint TicksFixedDropped
    { get => Accessor.GetUInt32(43 /* ticks_fixed_dropped */); set => Accessor.SetUInt32(43 /* ticks_fixed_dropped */, value); }
    public uint TicksFixedLate
    { get => Accessor.GetUInt32(44 /* ticks_fixed_late */); set => Accessor.SetUInt32(44 /* ticks_fixed_late */, value); }
    public uint TicksBadDropped
    { get => Accessor.GetUInt32(45 /* ticks_bad_dropped */); set => Accessor.SetUInt32(45 /* ticks_bad_dropped */, value); }
    public uint TicksBadLate
    { get => Accessor.GetUInt32(46 /* ticks_bad_late */); set => Accessor.SetUInt32(46 /* ticks_bad_late */, value); }
    public uint TicksBadOther
    { get => Accessor.GetUInt32(47 /* ticks_bad_other */); set => Accessor.SetUInt32(47 /* ticks_bad_other */, value); }
    public uint TickMissrateSamplesTotal
    { get => Accessor.GetUInt32(50 /* tick_missrate_samples_total */); set => Accessor.SetUInt32(50 /* tick_missrate_samples_total */, value); }
    public uint TickMissrateSamplesPerfect
    { get => Accessor.GetUInt32(51 /* tick_missrate_samples_perfect */); set => Accessor.SetUInt32(51 /* tick_missrate_samples_perfect */, value); }
    public uint TickMissrateSamplesPerfectnet
    { get => Accessor.GetUInt32(52 /* tick_missrate_samples_perfectnet */); set => Accessor.SetUInt32(52 /* tick_missrate_samples_perfectnet */, value); }
    public uint TickMissratenetP75X10
    { get => Accessor.GetUInt32(53 /* tick_missratenet_p75_x10 */); set => Accessor.SetUInt32(53 /* tick_missratenet_p75_x10 */, value); }
    public uint TickMissratenetP95X10
    { get => Accessor.GetUInt32(54 /* tick_missratenet_p95_x10 */); set => Accessor.SetUInt32(54 /* tick_missratenet_p95_x10 */, value); }
    public uint TickMissratenetP99X10
    { get => Accessor.GetUInt32(55 /* tick_missratenet_p99_x10 */); set => Accessor.SetUInt32(55 /* tick_missratenet_p99_x10 */, value); }
    public int RecvmarginP1
    { get => Accessor.GetInt32(61 /* recvmargin_p1 */); set => Accessor.SetInt32(61 /* recvmargin_p1 */, value); }
    public int RecvmarginP5
    { get => Accessor.GetInt32(62 /* recvmargin_p5 */); set => Accessor.SetInt32(62 /* recvmargin_p5 */, value); }
    public int RecvmarginP25
    { get => Accessor.GetInt32(63 /* recvmargin_p25 */); set => Accessor.SetInt32(63 /* recvmargin_p25 */, value); }
    public int RecvmarginP50
    { get => Accessor.GetInt32(64 /* recvmargin_p50 */); set => Accessor.SetInt32(64 /* recvmargin_p50 */, value); }
    public int RecvmarginP75
    { get => Accessor.GetInt32(65 /* recvmargin_p75 */); set => Accessor.SetInt32(65 /* recvmargin_p75 */, value); }
    public int RecvmarginP95
    { get => Accessor.GetInt32(66 /* recvmargin_p95 */); set => Accessor.SetInt32(66 /* recvmargin_p95 */, value); }
    public uint NetframeJitterP50
    { get => Accessor.GetUInt32(70 /* netframe_jitter_p50 */); set => Accessor.SetUInt32(70 /* netframe_jitter_p50 */, value); }
    public uint NetframeJitterP99
    { get => Accessor.GetUInt32(71 /* netframe_jitter_p99 */); set => Accessor.SetUInt32(71 /* netframe_jitter_p99 */, value); }
    public uint IntervalPeakjitterP50
    { get => Accessor.GetUInt32(72 /* interval_peakjitter_p50 */); set => Accessor.SetUInt32(72 /* interval_peakjitter_p50 */, value); }
    public uint IntervalPeakjitterP95
    { get => Accessor.GetUInt32(73 /* interval_peakjitter_p95 */); set => Accessor.SetUInt32(73 /* interval_peakjitter_p95 */, value); }
    public uint PacketMisdeliveryRateP50X4
    { get => Accessor.GetUInt32(74 /* packet_misdelivery_rate_p50_x4 */); set => Accessor.SetUInt32(74 /* packet_misdelivery_rate_p50_x4 */, value); }
    public uint PacketMisdeliveryRateP95X4
    { get => Accessor.GetUInt32(75 /* packet_misdelivery_rate_p95_x4 */); set => Accessor.SetUInt32(75 /* packet_misdelivery_rate_p95_x4 */, value); }
    public uint NetPingP5
    { get => Accessor.GetUInt32(80 /* net_ping_p5 */); set => Accessor.SetUInt32(80 /* net_ping_p5 */, value); }
    public uint NetPingP50
    { get => Accessor.GetUInt32(81 /* net_ping_p50 */); set => Accessor.SetUInt32(81 /* net_ping_p50 */, value); }
    public uint NetPingP95
    { get => Accessor.GetUInt32(82 /* net_ping_p95 */); set => Accessor.SetUInt32(82 /* net_ping_p95 */, value); }
    public uint MsgprocUsecP50
    { get => Accessor.GetUInt32(90 /* msgproc_usec_p50 */); set => Accessor.SetUInt32(90 /* msgproc_usec_p50 */, value); }
    public uint MsgprocUsecP95
    { get => Accessor.GetUInt32(91 /* msgproc_usec_p95 */); set => Accessor.SetUInt32(91 /* msgproc_usec_p95 */, value); }
    public uint MsgprocUsecP99
    { get => Accessor.GetUInt32(92 /* msgproc_usec_p99 */); set => Accessor.SetUInt32(92 /* msgproc_usec_p99 */, value); }
    public uint MsgprocUsecMax
    { get => Accessor.GetUInt32(93 /* msgproc_usec_max */); set => Accessor.SetUInt32(93 /* msgproc_usec_max */, value); }
    public uint MsgprocUsecAvgP50
    { get => Accessor.GetUInt32(94 /* msgproc_usec_avg_p50 */); set => Accessor.SetUInt32(94 /* msgproc_usec_avg_p50 */, value); }
    public uint MsgprocUsecAvgP95
    { get => Accessor.GetUInt32(95 /* msgproc_usec_avg_p95 */); set => Accessor.SetUInt32(95 /* msgproc_usec_avg_p95 */, value); }
    public uint MsgprocUsecAvgP99
    { get => Accessor.GetUInt32(96 /* msgproc_usec_avg_p99 */); set => Accessor.SetUInt32(96 /* msgproc_usec_avg_p99 */, value); }
    public uint MsgprocUsecAvgMax
    { get => Accessor.GetUInt32(97 /* msgproc_usec_avg_max */); set => Accessor.SetUInt32(97 /* msgproc_usec_avg_max */, value); }
    public uint QueuedmsgsP50
    { get => Accessor.GetUInt32(100 /* queuedmsgs_p50 */); set => Accessor.SetUInt32(100 /* queuedmsgs_p50 */, value); }
    public uint QueuedmsgsP95
    { get => Accessor.GetUInt32(101 /* queuedmsgs_p95 */); set => Accessor.SetUInt32(101 /* queuedmsgs_p95 */, value); }
    public uint QueuedmsgsP99
    { get => Accessor.GetUInt32(102 /* queuedmsgs_p99 */); set => Accessor.SetUInt32(102 /* queuedmsgs_p99 */, value); }
    public uint QueuedmsgsMax
    { get => Accessor.GetUInt32(103 /* queuedmsgs_max */); set => Accessor.SetUInt32(103 /* queuedmsgs_max */, value); }
}
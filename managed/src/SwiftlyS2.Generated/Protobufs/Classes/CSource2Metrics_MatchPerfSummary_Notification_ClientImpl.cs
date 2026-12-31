using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSource2Metrics_MatchPerfSummary_Notification_ClientImpl : TypedProtobuf<CSource2Metrics_MatchPerfSummary_Notification_Client>, CSource2Metrics_MatchPerfSummary_Notification_Client
{
    public CSource2Metrics_MatchPerfSummary_Notification_ClientImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CMsgSource2SystemSpecsImpl? _SystemSpecs;
    public CMsgSource2SystemSpecs SystemSpecs
    { get { var instance = _SystemSpecs ??= new CMsgSource2SystemSpecsImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* system_specs */)); return instance; } }
    private CMsgSource2VProfLiteReportImpl? _Profile;
    public CMsgSource2VProfLiteReport Profile
    { get { var instance = _Profile ??= new CMsgSource2VProfLiteReportImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* profile */)); return instance; } }
    public uint BuildId
    { get => Accessor.GetUInt32(3 /* build_id */); set => Accessor.SetUInt32(3 /* build_id */, value); }
    private CMsgSource2NetworkFlowQualityImpl? _DownstreamFlow;
    public CMsgSource2NetworkFlowQuality DownstreamFlow
    { get { var instance = _DownstreamFlow ??= new CMsgSource2NetworkFlowQualityImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* downstream_flow */)); return instance; } }
    private CMsgSource2NetworkFlowQualityImpl? _UpstreamFlow;
    public CMsgSource2NetworkFlowQuality UpstreamFlow
    { get { var instance = _UpstreamFlow ??= new CMsgSource2NetworkFlowQualityImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* upstream_flow */)); return instance; } }
    public ulong Steamid
    { get => Accessor.GetUInt64(10 /* steamid */); set => Accessor.SetUInt64(10 /* steamid */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgSource2PerfIntervalSample>? _PerfSamples;
    public IProtobufRepeatedFieldSubMessageType<CMsgSource2PerfIntervalSample> PerfSamples
    { get => _PerfSamples ??= new ProtobufRepeatedFieldSubMessageType<CMsgSource2PerfIntervalSample>(Accessor, 11 /* perf_samples */); }
}
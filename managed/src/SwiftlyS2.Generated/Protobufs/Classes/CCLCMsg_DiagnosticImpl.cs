using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCLCMsg_DiagnosticImpl : NetMessage<CCLCMsg_Diagnostic>, CCLCMsg_Diagnostic
{
    public CCLCMsg_DiagnosticImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CMsgSource2SystemSpecsImpl? _SystemSpecs;
    public CMsgSource2SystemSpecs SystemSpecs
    { get { var instance = _SystemSpecs ??= new CMsgSource2SystemSpecsImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* system_specs */)); return instance; } }
    private CMsgSource2VProfLiteReportImpl? _VprofReport;
    public CMsgSource2VProfLiteReport VprofReport
    { get { var instance = _VprofReport ??= new CMsgSource2VProfLiteReportImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* vprof_report */)); return instance; } }
    private CMsgSource2NetworkFlowQualityImpl? _DownstreamFlow;
    public CMsgSource2NetworkFlowQuality DownstreamFlow
    { get { var instance = _DownstreamFlow ??= new CMsgSource2NetworkFlowQualityImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* downstream_flow */)); return instance; } }
    private CMsgSource2NetworkFlowQualityImpl? _UpstreamFlow;
    public CMsgSource2NetworkFlowQuality UpstreamFlow
    { get { var instance = _UpstreamFlow ??= new CMsgSource2NetworkFlowQualityImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* upstream_flow */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CMsgSource2PerfIntervalSample>? _PerfSamples;
    public IProtobufRepeatedFieldSubMessageType<CMsgSource2PerfIntervalSample> PerfSamples
    { get => _PerfSamples ??= new ProtobufRepeatedFieldSubMessageType<CMsgSource2PerfIntervalSample>(Accessor, 5 /* perf_samples */); }
}
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSource2VProfLiteReportItemImpl : TypedProtobuf<CMsgSource2VProfLiteReportItem>, CMsgSource2VProfLiteReportItem
{
    public CMsgSource2VProfLiteReportItemImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Name
    { get => Accessor.GetString(1 /* name */); set => Accessor.SetString(1 /* name */, value); }
    public uint ActiveSamples
    { get => Accessor.GetUInt32(2 /* active_samples */); set => Accessor.SetUInt32(2 /* active_samples */, value); }
    public uint ActiveSamples1secmax
    { get => Accessor.GetUInt32(4 /* active_samples_1secmax */); set => Accessor.SetUInt32(4 /* active_samples_1secmax */, value); }
    public uint UsecMax
    { get => Accessor.GetUInt32(3 /* usec_max */); set => Accessor.SetUInt32(3 /* usec_max */, value); }
    public uint UsecAvgActive
    { get => Accessor.GetUInt32(11 /* usec_avg_active */); set => Accessor.SetUInt32(11 /* usec_avg_active */, value); }
    public uint UsecP50Active
    { get => Accessor.GetUInt32(12 /* usec_p50_active */); set => Accessor.SetUInt32(12 /* usec_p50_active */, value); }
    public uint UsecP99Active
    { get => Accessor.GetUInt32(13 /* usec_p99_active */); set => Accessor.SetUInt32(13 /* usec_p99_active */, value); }
    public uint UsecAvgAll
    { get => Accessor.GetUInt32(21 /* usec_avg_all */); set => Accessor.SetUInt32(21 /* usec_avg_all */, value); }
    public uint UsecP50All
    { get => Accessor.GetUInt32(22 /* usec_p50_all */); set => Accessor.SetUInt32(22 /* usec_p50_all */, value); }
    public uint UsecP99All
    { get => Accessor.GetUInt32(23 /* usec_p99_all */); set => Accessor.SetUInt32(23 /* usec_p99_all */, value); }
    public uint Usec1secmaxAvgActive
    { get => Accessor.GetUInt32(31 /* usec_1secmax_avg_active */); set => Accessor.SetUInt32(31 /* usec_1secmax_avg_active */, value); }
    public uint Usec1secmaxP50Active
    { get => Accessor.GetUInt32(32 /* usec_1secmax_p50_active */); set => Accessor.SetUInt32(32 /* usec_1secmax_p50_active */, value); }
    public uint Usec1secmaxP95Active
    { get => Accessor.GetUInt32(33 /* usec_1secmax_p95_active */); set => Accessor.SetUInt32(33 /* usec_1secmax_p95_active */, value); }
    public uint Usec1secmaxP99Active
    { get => Accessor.GetUInt32(34 /* usec_1secmax_p99_active */); set => Accessor.SetUInt32(34 /* usec_1secmax_p99_active */, value); }
    public uint Usec1secmaxAvgAll
    { get => Accessor.GetUInt32(41 /* usec_1secmax_avg_all */); set => Accessor.SetUInt32(41 /* usec_1secmax_avg_all */, value); }
    public uint Usec1secmaxP50All
    { get => Accessor.GetUInt32(42 /* usec_1secmax_p50_all */); set => Accessor.SetUInt32(42 /* usec_1secmax_p50_all */, value); }
    public uint Usec1secmaxP95All
    { get => Accessor.GetUInt32(43 /* usec_1secmax_p95_all */); set => Accessor.SetUInt32(43 /* usec_1secmax_p95_all */, value); }
    public uint Usec1secmaxP99All
    { get => Accessor.GetUInt32(44 /* usec_1secmax_p99_all */); set => Accessor.SetUInt32(44 /* usec_1secmax_p99_all */, value); }
}
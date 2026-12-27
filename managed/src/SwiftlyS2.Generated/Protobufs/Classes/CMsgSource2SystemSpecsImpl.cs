using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSource2SystemSpecsImpl : TypedProtobuf<CMsgSource2SystemSpecs>, CMsgSource2SystemSpecs
{
    public CMsgSource2SystemSpecsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string CpuId
    { get => Accessor.GetString(1 /* cpu_id */); set => Accessor.SetString(1 /* cpu_id */, value); }
    public string CpuBrand
    { get => Accessor.GetString(2 /* cpu_brand */); set => Accessor.SetString(2 /* cpu_brand */, value); }
    public uint CpuModel
    { get => Accessor.GetUInt32(3 /* cpu_model */); set => Accessor.SetUInt32(3 /* cpu_model */, value); }
    public uint CpuNumPhysical
    { get => Accessor.GetUInt32(4 /* cpu_num_physical */); set => Accessor.SetUInt32(4 /* cpu_num_physical */, value); }
    public uint CpuNumLogical
    { get => Accessor.GetUInt32(5 /* cpu_num_logical */); set => Accessor.SetUInt32(5 /* cpu_num_logical */, value); }
    public uint CpuNumPerformance
    { get => Accessor.GetUInt32(6 /* cpu_num_performance */); set => Accessor.SetUInt32(6 /* cpu_num_performance */, value); }
    public uint CpuNumEfficiency
    { get => Accessor.GetUInt32(7 /* cpu_num_efficiency */); set => Accessor.SetUInt32(7 /* cpu_num_efficiency */, value); }
    public uint RamPhysicalTotalMb
    { get => Accessor.GetUInt32(21 /* ram_physical_total_mb */); set => Accessor.SetUInt32(21 /* ram_physical_total_mb */, value); }
    public string GpuRendersystemDllName
    { get => Accessor.GetString(41 /* gpu_rendersystem_dll_name */); set => Accessor.SetString(41 /* gpu_rendersystem_dll_name */, value); }
    public uint GpuVendorId
    { get => Accessor.GetUInt32(42 /* gpu_vendor_id */); set => Accessor.SetUInt32(42 /* gpu_vendor_id */, value); }
    public string GpuDriverName
    { get => Accessor.GetString(43 /* gpu_driver_name */); set => Accessor.SetString(43 /* gpu_driver_name */, value); }
    public uint GpuDriverVersionHigh
    { get => Accessor.GetUInt32(44 /* gpu_driver_version_high */); set => Accessor.SetUInt32(44 /* gpu_driver_version_high */, value); }
    public uint GpuDriverVersionLow
    { get => Accessor.GetUInt32(45 /* gpu_driver_version_low */); set => Accessor.SetUInt32(45 /* gpu_driver_version_low */, value); }
    public uint GpuDxSupportLevel
    { get => Accessor.GetUInt32(46 /* gpu_dx_support_level */); set => Accessor.SetUInt32(46 /* gpu_dx_support_level */, value); }
    public uint GpuTextureMemorySizeMb
    { get => Accessor.GetUInt32(47 /* gpu_texture_memory_size_mb */); set => Accessor.SetUInt32(47 /* gpu_texture_memory_size_mb */, value); }
    public uint BackbufferWidth
    { get => Accessor.GetUInt32(51 /* backbuffer_width */); set => Accessor.SetUInt32(51 /* backbuffer_width */, value); }
    public uint BackbufferHeight
    { get => Accessor.GetUInt32(52 /* backbuffer_height */); set => Accessor.SetUInt32(52 /* backbuffer_height */, value); }
    public uint ThreadPoolWorkers
    { get => Accessor.GetUInt32(61 /* thread_pool_workers */); set => Accessor.SetUInt32(61 /* thread_pool_workers */, value); }
}
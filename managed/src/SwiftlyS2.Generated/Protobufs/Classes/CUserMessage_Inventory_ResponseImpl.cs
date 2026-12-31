using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_Inventory_ResponseImpl : TypedProtobuf<CUserMessage_Inventory_Response>, CUserMessage_Inventory_Response
{
    public CUserMessage_Inventory_ResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Crc
    { get => Accessor.GetUInt32(1 /* crc */); set => Accessor.SetUInt32(1 /* crc */, value); }
    public int ItemCount
    { get => Accessor.GetInt32(2 /* item_count */); set => Accessor.SetInt32(2 /* item_count */, value); }
    public int Osversion
    { get => Accessor.GetInt32(5 /* osversion */); set => Accessor.SetInt32(5 /* osversion */, value); }
    public int PerfTime
    { get => Accessor.GetInt32(6 /* perf_time */); set => Accessor.SetInt32(6 /* perf_time */, value); }
    public int ClientTimestamp
    { get => Accessor.GetInt32(7 /* client_timestamp */); set => Accessor.SetInt32(7 /* client_timestamp */, value); }
    public int Platform
    { get => Accessor.GetInt32(8 /* platform */); set => Accessor.SetInt32(8 /* platform */, value); }
    private IProtobufRepeatedFieldSubMessageType<CUserMessage_Inventory_Response_InventoryDetail>? _Inventories;
    public IProtobufRepeatedFieldSubMessageType<CUserMessage_Inventory_Response_InventoryDetail> Inventories
    { get => _Inventories ??= new ProtobufRepeatedFieldSubMessageType<CUserMessage_Inventory_Response_InventoryDetail>(Accessor, 9 /* inventories */); }
    private IProtobufRepeatedFieldSubMessageType<CUserMessage_Inventory_Response_InventoryDetail>? _Inventories2;
    public IProtobufRepeatedFieldSubMessageType<CUserMessage_Inventory_Response_InventoryDetail> Inventories2
    { get => _Inventories2 ??= new ProtobufRepeatedFieldSubMessageType<CUserMessage_Inventory_Response_InventoryDetail>(Accessor, 10 /* inventories2 */); }
    private IProtobufRepeatedFieldSubMessageType<CUserMessage_Inventory_Response_InventoryDetail>? _Inventories3;
    public IProtobufRepeatedFieldSubMessageType<CUserMessage_Inventory_Response_InventoryDetail> Inventories3
    { get => _Inventories3 ??= new ProtobufRepeatedFieldSubMessageType<CUserMessage_Inventory_Response_InventoryDetail>(Accessor, 14 /* inventories3 */); }
    public int InvType
    { get => Accessor.GetInt32(11 /* inv_type */); set => Accessor.SetInt32(11 /* inv_type */, value); }
    public int BuildVersion
    { get => Accessor.GetInt32(12 /* build_version */); set => Accessor.SetInt32(12 /* build_version */, value); }
    public int Instance
    { get => Accessor.GetInt32(13 /* instance */); set => Accessor.SetInt32(13 /* instance */, value); }
    public long StartTime
    { get => Accessor.GetInt64(15 /* start_time */); set => Accessor.SetInt64(15 /* start_time */, value); }
}
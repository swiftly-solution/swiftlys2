using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_Inventory_Response_InventoryDetailImpl : TypedProtobuf<CUserMessage_Inventory_Response_InventoryDetail>, CUserMessage_Inventory_Response_InventoryDetail
{
    public CUserMessage_Inventory_Response_InventoryDetailImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Index
    { get => Accessor.GetInt32(1 /* index */); set => Accessor.SetInt32(1 /* index */, value); }
    public long Primary
    { get => Accessor.GetInt64(2 /* primary */); set => Accessor.SetInt64(2 /* primary */, value); }
    public long Offset
    { get => Accessor.GetInt64(3 /* offset */); set => Accessor.SetInt64(3 /* offset */, value); }
    public long First
    { get => Accessor.GetInt64(4 /* first */); set => Accessor.SetInt64(4 /* first */, value); }
    public long Base
    { get => Accessor.GetInt64(5 /* base */); set => Accessor.SetInt64(5 /* base */, value); }
    public string Name
    { get => Accessor.GetString(6 /* name */); set => Accessor.SetString(6 /* name */, value); }
    public string BaseName
    { get => Accessor.GetString(7 /* base_name */); set => Accessor.SetString(7 /* base_name */, value); }
    public int BaseDetail
    { get => Accessor.GetInt32(8 /* base_detail */); set => Accessor.SetInt32(8 /* base_detail */, value); }
    public int BaseTime
    { get => Accessor.GetInt32(9 /* base_time */); set => Accessor.SetInt32(9 /* base_time */, value); }
    public int BaseHash
    { get => Accessor.GetInt32(10 /* base_hash */); set => Accessor.SetInt32(10 /* base_hash */, value); }
}
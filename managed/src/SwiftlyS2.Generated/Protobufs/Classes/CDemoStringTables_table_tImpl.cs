using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoStringTables_table_tImpl : TypedProtobuf<CDemoStringTables_table_t>, CDemoStringTables_table_t
{
    public CDemoStringTables_table_tImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string TableName
    { get => Accessor.GetString(1 /* table_name */); set => Accessor.SetString(1 /* table_name */, value); }
    private IProtobufRepeatedFieldSubMessageType<CDemoStringTables_items_t>? _Items;
    public IProtobufRepeatedFieldSubMessageType<CDemoStringTables_items_t> Items
    { get => _Items ??= new ProtobufRepeatedFieldSubMessageType<CDemoStringTables_items_t>(Accessor, 2 /* items */); }
    private IProtobufRepeatedFieldSubMessageType<CDemoStringTables_items_t>? _ItemsClientside;
    public IProtobufRepeatedFieldSubMessageType<CDemoStringTables_items_t> ItemsClientside
    { get => _ItemsClientside ??= new ProtobufRepeatedFieldSubMessageType<CDemoStringTables_items_t>(Accessor, 3 /* items_clientside */); }
    public int TableFlags
    { get => Accessor.GetInt32(4 /* table_flags */); set => Accessor.SetInt32(4 /* table_flags */, value); }
}
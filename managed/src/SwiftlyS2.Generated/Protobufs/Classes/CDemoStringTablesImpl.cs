using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoStringTablesImpl : TypedProtobuf<CDemoStringTables>, CDemoStringTables
{
    public CDemoStringTablesImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CDemoStringTables_table_t>? _Tables;
    public IProtobufRepeatedFieldSubMessageType<CDemoStringTables_table_t> Tables
    { get => _Tables ??= new ProtobufRepeatedFieldSubMessageType<CDemoStringTables_table_t>(Accessor, 1 /* tables */); }
}
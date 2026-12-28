using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_SendTableImpl : TypedProtobuf<CSVCMsg_SendTable>, CSVCMsg_SendTable
{
    public CSVCMsg_SendTableImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool IsEnd
    { get => Accessor.GetBool(1 /* is_end */); set => Accessor.SetBool(1 /* is_end */, value); }
    public string NetTableName
    { get => Accessor.GetString(2 /* net_table_name */); set => Accessor.SetString(2 /* net_table_name */, value); }
    public bool NeedsDecoder
    { get => Accessor.GetBool(3 /* needs_decoder */); set => Accessor.SetBool(3 /* needs_decoder */, value); }
    private IProtobufRepeatedFieldSubMessageType<CSVCMsg_SendTable_sendprop_t>? _Props;
    public IProtobufRepeatedFieldSubMessageType<CSVCMsg_SendTable_sendprop_t> Props
    { get => _Props ??= new ProtobufRepeatedFieldSubMessageType<CSVCMsg_SendTable_sendprop_t>(Accessor, 4 /* props */); }
}
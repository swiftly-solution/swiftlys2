using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_GameEventList_descriptor_tImpl : TypedProtobuf<CSVCMsg_GameEventList_descriptor_t>, CSVCMsg_GameEventList_descriptor_t
{
    public CSVCMsg_GameEventList_descriptor_tImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Eventid
    { get => Accessor.GetInt32(1 /* eventid */); set => Accessor.SetInt32(1 /* eventid */, value); }
    public string Name
    { get => Accessor.GetString(2 /* name */); set => Accessor.SetString(2 /* name */, value); }
    private IProtobufRepeatedFieldSubMessageType<CSVCMsg_GameEventList_key_t>? _Keys;
    public IProtobufRepeatedFieldSubMessageType<CSVCMsg_GameEventList_key_t> Keys
    { get => _Keys ??= new ProtobufRepeatedFieldSubMessageType<CSVCMsg_GameEventList_key_t>(Accessor, 3 /* keys */); }
}
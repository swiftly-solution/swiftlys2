using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSource1LegacyGameEventList_descriptor_tImpl : TypedProtobuf<CMsgSource1LegacyGameEventList_descriptor_t>, CMsgSource1LegacyGameEventList_descriptor_t
{
    public CMsgSource1LegacyGameEventList_descriptor_tImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Eventid
    { get => Accessor.GetInt32(1 /* eventid */); set => Accessor.SetInt32(1 /* eventid */, value); }
    public string Name
    { get => Accessor.GetString(2 /* name */); set => Accessor.SetString(2 /* name */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgSource1LegacyGameEventList_key_t>? _Keys;
    public IProtobufRepeatedFieldSubMessageType<CMsgSource1LegacyGameEventList_key_t> Keys
    { get => _Keys ??= new ProtobufRepeatedFieldSubMessageType<CMsgSource1LegacyGameEventList_key_t>(Accessor, 3 /* keys */); }
}
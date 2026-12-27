using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CClientMsg_ClientUIEventImpl : TypedProtobuf<CClientMsg_ClientUIEvent>, CClientMsg_ClientUIEvent
{
    public CClientMsg_ClientUIEventImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public EClientUIEvent Event
    { get => (EClientUIEvent)Accessor.GetInt32(1 /* event */); set => Accessor.SetInt32(1 /* event */, (int)value); }
    public uint EntEhandle
    { get => Accessor.GetUInt32(2 /* ent_ehandle */); set => Accessor.SetUInt32(2 /* ent_ehandle */, value); }
    public uint ClientEhandle
    { get => Accessor.GetUInt32(3 /* client_ehandle */); set => Accessor.SetUInt32(3 /* client_ehandle */, value); }
    public string Data1
    { get => Accessor.GetString(4 /* data1 */); set => Accessor.SetString(4 /* data1 */, value); }
    public string Data2
    { get => Accessor.GetString(5 /* data2 */); set => Accessor.SetString(5 /* data2 */, value); }
}
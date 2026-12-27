using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_CustomGameEventImpl : NetMessage<CUserMsg_CustomGameEvent>, CUserMsg_CustomGameEvent
{
    public CUserMsg_CustomGameEventImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public string EventName
    { get => Accessor.GetString(1 /* event_name */); set => Accessor.SetString(1 /* event_name */, value); }
    public byte[] Data
    { get => Accessor.GetBytes(2 /* data */); set => Accessor.SetBytes(2 /* data */, value); }
}
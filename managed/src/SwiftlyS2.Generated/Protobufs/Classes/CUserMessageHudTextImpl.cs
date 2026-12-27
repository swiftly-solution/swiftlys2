using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageHudTextImpl : NetMessage<CUserMessageHudText>, CUserMessageHudText
{
    public CUserMessageHudTextImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public string Message
    { get => Accessor.GetString(1 /* message */); set => Accessor.SetString(1 /* message */, value); }
}
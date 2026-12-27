using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageSayTextChannelImpl : NetMessage<CUserMessageSayTextChannel>, CUserMessageSayTextChannel
{
    public CUserMessageSayTextChannelImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Player
    { get => Accessor.GetInt32(1 /* player */); set => Accessor.SetInt32(1 /* player */, value); }
    public int Channel
    { get => Accessor.GetInt32(2 /* channel */); set => Accessor.SetInt32(2 /* channel */, value); }
    public string Text
    { get => Accessor.GetString(3 /* text */); set => Accessor.SetString(3 /* text */, value); }
}
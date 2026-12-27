using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageSayTextImpl : NetMessage<CUserMessageSayText>, CUserMessageSayText
{
    public CUserMessageSayTextImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Playerindex
    { get => Accessor.GetInt32(1 /* playerindex */); set => Accessor.SetInt32(1 /* playerindex */, value); }
    public string Text
    { get => Accessor.GetString(2 /* text */); set => Accessor.SetString(2 /* text */, value); }
    public bool Chat
    { get => Accessor.GetBool(3 /* chat */); set => Accessor.SetBool(3 /* chat */, value); }
    public bool Textallchat
    { get => Accessor.GetBool(4 /* textallchat */); set => Accessor.SetBool(4 /* textallchat */, value); }
}
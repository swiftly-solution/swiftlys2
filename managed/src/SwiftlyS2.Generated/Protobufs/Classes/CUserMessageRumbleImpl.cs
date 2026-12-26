using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageRumbleImpl : NetMessage<CUserMessageRumble>, CUserMessageRumble
{
    public CUserMessageRumbleImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Index
    { get => Accessor.GetInt32(1 /* index */); set => Accessor.SetInt32(1 /* index */, value); }
    public int Data
    { get => Accessor.GetInt32(2 /* data */); set => Accessor.SetInt32(2 /* data */, value); }
    public int Flags
    { get => Accessor.GetInt32(3 /* flags */); set => Accessor.SetInt32(3 /* flags */, value); }
}
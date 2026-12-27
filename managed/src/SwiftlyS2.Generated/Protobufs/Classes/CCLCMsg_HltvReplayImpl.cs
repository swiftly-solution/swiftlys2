using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCLCMsg_HltvReplayImpl : NetMessage<CCLCMsg_HltvReplay>, CCLCMsg_HltvReplay
{
    public CCLCMsg_HltvReplayImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Request
    { get => Accessor.GetInt32(1 /* request */); set => Accessor.SetInt32(1 /* request */, value); }
    public float SlowdownLength
    { get => Accessor.GetFloat(2 /* slowdown_length */); set => Accessor.SetFloat(2 /* slowdown_length */, value); }
    public float SlowdownRate
    { get => Accessor.GetFloat(3 /* slowdown_rate */); set => Accessor.SetFloat(3 /* slowdown_rate */, value); }
    public int PrimaryTarget
    { get => Accessor.GetInt32(4 /* primary_target */); set => Accessor.SetInt32(4 /* primary_target */, value); }
    public float EventTime
    { get => Accessor.GetFloat(5 /* event_time */); set => Accessor.SetFloat(5 /* event_time */, value); }
}
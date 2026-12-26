using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CEngineGotvSyncPacketImpl : TypedProtobuf<CEngineGotvSyncPacket>, CEngineGotvSyncPacket
{
    public CEngineGotvSyncPacketImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong MatchId
    { get => Accessor.GetUInt64(1 /* match_id */); set => Accessor.SetUInt64(1 /* match_id */, value); }
    public uint InstanceId
    { get => Accessor.GetUInt32(2 /* instance_id */); set => Accessor.SetUInt32(2 /* instance_id */, value); }
    public uint Signupfragment
    { get => Accessor.GetUInt32(3 /* signupfragment */); set => Accessor.SetUInt32(3 /* signupfragment */, value); }
    public uint Currentfragment
    { get => Accessor.GetUInt32(4 /* currentfragment */); set => Accessor.SetUInt32(4 /* currentfragment */, value); }
    public float Tickrate
    { get => Accessor.GetFloat(5 /* tickrate */); set => Accessor.SetFloat(5 /* tickrate */, value); }
    public uint Tick
    { get => Accessor.GetUInt32(6 /* tick */); set => Accessor.SetUInt32(6 /* tick */, value); }
    public float Rtdelay
    { get => Accessor.GetFloat(8 /* rtdelay */); set => Accessor.SetFloat(8 /* rtdelay */, value); }
    public float Rcvage
    { get => Accessor.GetFloat(9 /* rcvage */); set => Accessor.SetFloat(9 /* rcvage */, value); }
    public float KeyframeInterval
    { get => Accessor.GetFloat(10 /* keyframe_interval */); set => Accessor.SetFloat(10 /* keyframe_interval */, value); }
    public uint Cdndelay
    { get => Accessor.GetUInt32(11 /* cdndelay */); set => Accessor.SetUInt32(11 /* cdndelay */, value); }
}
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CBidirMsg_RebroadcastGameEventImpl : TypedProtobuf<CBidirMsg_RebroadcastGameEvent>, CBidirMsg_RebroadcastGameEvent
{
    public CBidirMsg_RebroadcastGameEventImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool Posttoserver
    { get => Accessor.GetBool(1 /* posttoserver */); set => Accessor.SetBool(1 /* posttoserver */, value); }
    public int Buftype
    { get => Accessor.GetInt32(2 /* buftype */); set => Accessor.SetInt32(2 /* buftype */, value); }
    public uint Clientbitcount
    { get => Accessor.GetUInt32(3 /* clientbitcount */); set => Accessor.SetUInt32(3 /* clientbitcount */, value); }
    public ulong Receivingclients
    { get => Accessor.GetUInt64(4 /* receivingclients */); set => Accessor.SetUInt64(4 /* receivingclients */, value); }
}
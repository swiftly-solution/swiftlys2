using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOLobbyInviteImpl : TypedProtobuf<CSOLobbyInvite>, CSOLobbyInvite
{
    public CSOLobbyInviteImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong GroupId
    { get => Accessor.GetUInt64(1 /* group_id */); set => Accessor.SetUInt64(1 /* group_id */, value); }
    public ulong SenderId
    { get => Accessor.GetUInt64(2 /* sender_id */); set => Accessor.SetUInt64(2 /* sender_id */, value); }
    public string SenderName
    { get => Accessor.GetString(3 /* sender_name */); set => Accessor.SetString(3 /* sender_name */, value); }
}
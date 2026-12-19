using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgInvitationCreatedImpl : TypedProtobuf<CMsgInvitationCreated>, CMsgInvitationCreated
{
    public CMsgInvitationCreatedImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong GroupId
    { get => Accessor.GetUInt64(1 /* group_id */); set => Accessor.SetUInt64(1 /* group_id */, value); }
    public ulong SteamId
    { get => Accessor.GetUInt64(2 /* steam_id */); set => Accessor.SetUInt64(2 /* steam_id */, value); }
}
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCHVacVerificationChangeImpl : TypedProtobuf<CMsgGCHVacVerificationChange>, CMsgGCHVacVerificationChange
{
    public CMsgGCHVacVerificationChangeImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Steamid
    { get => Accessor.GetUInt64(1 /* steamid */); set => Accessor.SetUInt64(1 /* steamid */, value); }
    public uint Appid
    { get => Accessor.GetUInt32(2 /* appid */); set => Accessor.SetUInt32(2 /* appid */, value); }
    public bool IsVerified
    { get => Accessor.GetBool(3 /* is_verified */); set => Accessor.SetBool(3 /* is_verified */, value); }
}
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCHAccountPhoneNumberChangeImpl : TypedProtobuf<CMsgGCHAccountPhoneNumberChange>, CMsgGCHAccountPhoneNumberChange
{
    public CMsgGCHAccountPhoneNumberChangeImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Steamid
    { get => Accessor.GetUInt64(1 /* steamid */); set => Accessor.SetUInt64(1 /* steamid */, value); }
    public uint Appid
    { get => Accessor.GetUInt32(2 /* appid */); set => Accessor.SetUInt32(2 /* appid */, value); }
    public ulong PhoneId
    { get => Accessor.GetUInt64(3 /* phone_id */); set => Accessor.SetUInt64(3 /* phone_id */, value); }
    public bool IsVerified
    { get => Accessor.GetBool(4 /* is_verified */); set => Accessor.SetBool(4 /* is_verified */, value); }
    public bool IsIdentifying
    { get => Accessor.GetBool(5 /* is_identifying */); set => Accessor.SetBool(5 /* is_identifying */, value); }
}
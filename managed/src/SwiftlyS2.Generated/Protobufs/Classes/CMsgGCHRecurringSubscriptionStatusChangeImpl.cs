using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCHRecurringSubscriptionStatusChangeImpl : TypedProtobuf<CMsgGCHRecurringSubscriptionStatusChange>, CMsgGCHRecurringSubscriptionStatusChange
{
    public CMsgGCHRecurringSubscriptionStatusChangeImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Steamid
    { get => Accessor.GetUInt64(1 /* steamid */); set => Accessor.SetUInt64(1 /* steamid */, value); }
    public uint Appid
    { get => Accessor.GetUInt32(2 /* appid */); set => Accessor.SetUInt32(2 /* appid */, value); }
    public ulong Agreementid
    { get => Accessor.GetUInt64(3 /* agreementid */); set => Accessor.SetUInt64(3 /* agreementid */, value); }
    public bool Active
    { get => Accessor.GetBool(4 /* active */); set => Accessor.SetBool(4 /* active */, value); }
}
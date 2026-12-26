using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgIncrementKillCountAttributeImpl : TypedProtobuf<CMsgIncrementKillCountAttribute>, CMsgIncrementKillCountAttribute
{
    public CMsgIncrementKillCountAttributeImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint KillerAccountId
    { get => Accessor.GetUInt32(1 /* killer_account_id */); set => Accessor.SetUInt32(1 /* killer_account_id */, value); }
    public uint VictimAccountId
    { get => Accessor.GetUInt32(2 /* victim_account_id */); set => Accessor.SetUInt32(2 /* victim_account_id */, value); }
    public ulong ItemId
    { get => Accessor.GetUInt64(3 /* item_id */); set => Accessor.SetUInt64(3 /* item_id */, value); }
    public uint EventType
    { get => Accessor.GetUInt32(4 /* event_type */); set => Accessor.SetUInt32(4 /* event_type */, value); }
    public uint Amount
    { get => Accessor.GetUInt32(5 /* amount */); set => Accessor.SetUInt32(5 /* amount */, value); }
}
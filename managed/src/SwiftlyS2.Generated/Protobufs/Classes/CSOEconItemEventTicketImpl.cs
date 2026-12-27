using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOEconItemEventTicketImpl : TypedProtobuf<CSOEconItemEventTicket>, CSOEconItemEventTicket
{
    public CSOEconItemEventTicketImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint AccountId
    { get => Accessor.GetUInt32(1 /* account_id */); set => Accessor.SetUInt32(1 /* account_id */, value); }
    public uint EventId
    { get => Accessor.GetUInt32(2 /* event_id */); set => Accessor.SetUInt32(2 /* event_id */, value); }
    public ulong ItemId
    { get => Accessor.GetUInt64(3 /* item_id */); set => Accessor.SetUInt64(3 /* item_id */, value); }
}
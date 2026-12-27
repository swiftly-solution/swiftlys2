using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOEconRentalHistoryImpl : TypedProtobuf<CSOEconRentalHistory>, CSOEconRentalHistory
{
    public CSOEconRentalHistoryImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint AccountId
    { get => Accessor.GetUInt32(1 /* account_id */); set => Accessor.SetUInt32(1 /* account_id */, value); }
    public ulong CrateItemId
    { get => Accessor.GetUInt64(2 /* crate_item_id */); set => Accessor.SetUInt64(2 /* crate_item_id */, value); }
    public uint CrateDefIndex
    { get => Accessor.GetUInt32(3 /* crate_def_index */); set => Accessor.SetUInt32(3 /* crate_def_index */, value); }
    public uint IssueDate
    { get => Accessor.GetUInt32(4 /* issue_date */); set => Accessor.SetUInt32(4 /* issue_date */, value); }
    public uint ExpirationDate
    { get => Accessor.GetUInt32(5 /* expiration_date */); set => Accessor.SetUInt32(5 /* expiration_date */, value); }
}
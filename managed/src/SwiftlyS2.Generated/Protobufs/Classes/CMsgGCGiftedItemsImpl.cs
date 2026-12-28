using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCGiftedItemsImpl : TypedProtobuf<CMsgGCGiftedItems>, CMsgGCGiftedItems
{
    public CMsgGCGiftedItemsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Accountid
    { get => Accessor.GetUInt32(1 /* accountid */); set => Accessor.SetUInt32(1 /* accountid */, value); }
    public uint Giftdefindex
    { get => Accessor.GetUInt32(2 /* giftdefindex */); set => Accessor.SetUInt32(2 /* giftdefindex */, value); }
    public uint MaxGiftsPossible
    { get => Accessor.GetUInt32(3 /* max_gifts_possible */); set => Accessor.SetUInt32(3 /* max_gifts_possible */, value); }
    public uint NumEligibleRecipients
    { get => Accessor.GetUInt32(4 /* num_eligible_recipients */); set => Accessor.SetUInt32(4 /* num_eligible_recipients */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _RecipientsAccountids;
    public IProtobufRepeatedFieldValueType<uint> RecipientsAccountids
    { get => _RecipientsAccountids ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 5 /* recipients_accountids */); }
}
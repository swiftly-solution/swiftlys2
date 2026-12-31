using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCStorePurchaseInitResponseImpl : TypedProtobuf<CMsgGCStorePurchaseInitResponse>, CMsgGCStorePurchaseInitResponse
{
    public CMsgGCStorePurchaseInitResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Result
    { get => Accessor.GetInt32(1 /* result */); set => Accessor.SetInt32(1 /* result */, value); }
    public ulong TxnId
    { get => Accessor.GetUInt64(2 /* txn_id */); set => Accessor.SetUInt64(2 /* txn_id */, value); }
    public string Url
    { get => Accessor.GetString(3 /* url */); set => Accessor.SetString(3 /* url */, value); }
    private IProtobufRepeatedFieldValueType<ulong>? _ItemIds;
    public IProtobufRepeatedFieldValueType<ulong> ItemIds
    { get => _ItemIds ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 4 /* item_ids */); }
}
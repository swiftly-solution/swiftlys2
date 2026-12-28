using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgDevNewItemRequestImpl : TypedProtobuf<CMsgDevNewItemRequest>, CMsgDevNewItemRequest
{
    public CMsgDevNewItemRequestImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Receiver
    { get => Accessor.GetUInt64(1 /* receiver */); set => Accessor.SetUInt64(1 /* receiver */, value); }
    private CSOItemCriteriaImpl? _Criteria;
    public CSOItemCriteria Criteria
    { get { var instance = _Criteria ??= new CSOItemCriteriaImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* criteria */)); return instance; } }
}
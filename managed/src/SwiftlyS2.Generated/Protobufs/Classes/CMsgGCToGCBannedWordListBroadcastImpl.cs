using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCToGCBannedWordListBroadcastImpl : TypedProtobuf<CMsgGCToGCBannedWordListBroadcast>, CMsgGCToGCBannedWordListBroadcast
{
    public CMsgGCToGCBannedWordListBroadcastImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CMsgGCBannedWordListResponseImpl? _Broadcast;
    public CMsgGCBannedWordListResponse Broadcast
    { get { var instance = _Broadcast ??= new CMsgGCBannedWordListResponseImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* broadcast */)); return instance; } }
}
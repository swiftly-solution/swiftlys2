using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchEndRewardDropsNotificationImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchEndRewardDropsNotification>, CMsgGCCStrike15_v2_MatchEndRewardDropsNotification
{
    public CMsgGCCStrike15_v2_MatchEndRewardDropsNotificationImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CEconItemPreviewDataBlockImpl? _Iteminfo;
    public CEconItemPreviewDataBlock Iteminfo
    { get { var instance = _Iteminfo ??= new CEconItemPreviewDataBlockImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 6 /* iteminfo */)); return instance; } }
}
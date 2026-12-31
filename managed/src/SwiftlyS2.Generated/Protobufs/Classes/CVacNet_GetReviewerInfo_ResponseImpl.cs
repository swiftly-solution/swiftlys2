using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CVacNet_GetReviewerInfo_ResponseImpl : TypedProtobuf<CVacNet_GetReviewerInfo_Response>, CVacNet_GetReviewerInfo_Response
{
    public CVacNet_GetReviewerInfo_ResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CVacnetReviewerInfoImpl? _ReviewerInfo;
    public CVacnetReviewerInfo ReviewerInfo
    { get { var instance = _ReviewerInfo ??= new CVacnetReviewerInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* reviewer_info */)); return instance; } }
}
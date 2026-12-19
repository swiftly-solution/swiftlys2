using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CProductInfo_SetRichPresenceLocalization_ResponseImpl : TypedProtobuf<CProductInfo_SetRichPresenceLocalization_Response>, CProductInfo_SetRichPresenceLocalization_Response
{
    public CProductInfo_SetRichPresenceLocalization_ResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

}
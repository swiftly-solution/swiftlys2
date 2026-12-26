using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_GetEventFavorites_ResponseImpl : TypedProtobuf<CMsgGCCStrike15_v2_GetEventFavorites_Response>, CMsgGCCStrike15_v2_GetEventFavorites_Response
{
    public CMsgGCCStrike15_v2_GetEventFavorites_ResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool AllEvents
    { get => Accessor.GetBool(1 /* all_events */); set => Accessor.SetBool(1 /* all_events */, value); }
    public string JsonFavorites
    { get => Accessor.GetString(2 /* json_favorites */); set => Accessor.SetString(2 /* json_favorites */, value); }
    public string JsonFeatured
    { get => Accessor.GetString(3 /* json_featured */); set => Accessor.SetString(3 /* json_featured */, value); }
}